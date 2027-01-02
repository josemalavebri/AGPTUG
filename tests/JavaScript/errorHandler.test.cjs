const test = require('node:test');
const assert = require('node:assert/strict');
const { loadJavaScript } = require('./helpers/moduleLoader.cjs');

async function createHandler() {
  const shown = [];
  const { default: component } = await loadJavaScript('components/ui/feedback/errorHandlerComponent.js', {
    stubs: { 'components/ui/feedback/alert.js': { default: {} } },
  });
  return { shown, handleError: component.init({ alerts: { error: async message => shown.push(message) } }) };
}

test('clasifica los códigos conocidos y nunca muestra message ni userMessage sin revisar', async () => {
  const { shown, handleError } = await createHandler();
  const messages = (await loadJavaScript('constants/messages.js')).MESSAGES.ERROR;
  const codes = {
    Network: 'NETWORK', Timeout: 'TIMEOUT', Validation: 'VALIDATION',
    BadRequest: 'VALIDATION', InvalidOperation: 'BUSINESS_RULE', BusinessRule: 'BUSINESS_RULE',
    Conflict: 'CONFLICT', Concurrency: 'CONCURRENCY', Unauthorized: 'UNAUTHORIZED',
    Forbidden: 'FORBIDDEN', UnauthorizedAction: 'FORBIDDEN', NotFound: 'NOT_FOUND',
    PersistenceRead: 'PERSISTENCE_READ', PersistenceWrite: 'PERSISTENCE_WRITE',
    Infrastructure: 'INFRASTRUCTURE', InternalError: 'INTERNAL', InvalidCredentials: 'INVALID_CREDENTIALS',
  };
  for (const [code, key] of Object.entries(codes)) {
    const result = await handleError({ code, message: 'Detalle privado', userMessage: 'Texto no revisado' });
    assert.equal(shown.at(-1), messages[key], code);
    assert.equal(result.handled, true);
  }
  for (const error of [null, undefined, 'Texto técnico', new TypeError('Error local'), {}, { code: 'constructor' }, { code: 'Unknown', userMessage: 'Privado' }]) {
    await handleError(error);
    assert.equal(shown.at(-1), messages.GENERIC);
  }
});

test('usa estado HTTP cuando no hay código reconocido y oculta validaciones con estado 500', async () => {
  const { shown, handleError } = await createHandler();
  const messages = (await loadJavaScript('constants/messages.js')).MESSAGES.ERROR;
  for (const [status, expected] of [[401, 'UNAUTHORIZED'], [403, 'FORBIDDEN'], [404, 'NOT_FOUND'], [409, 'CONFLICT'], [503, 'INFRASTRUCTURE'], [500, 'INTERNAL']]) {
    await handleError({ code: 'HTTP_ERROR', status, message: 'Detalle privado' });
    assert.equal(shown.at(-1), messages[expected]);
  }
  await handleError({ code: 'InvalidCredentials', status: 401, message: 'Detalle privado' });
  assert.equal(shown.at(-1), messages.INVALID_CREDENTIALS);
  let validationCalls = 0;
  await handleError({ code: 'Validation', status: 500 }, { renderValidation: () => { validationCalls++; return true; } });
  assert.equal(validationCalls, 0);
  assert.equal(shown.at(-1), messages.INTERNAL);
});

test('validación atendida no genera alerta; fallo del renderizador muestra genérico', async () => {
  const { shown, handleError } = await createHandler();
  const error = { code: 'Validation', status: 400 };
  assert.equal((await handleError(error, { renderValidation: () => true })).reason, 'validation');
  assert.equal(shown.length, 0);
  await handleError(error, { renderValidation: () => { throw new Error('DOM roto'); } });
  assert.equal(shown.length, 1);
  assert.equal(shown[0], 'Ha ocurrido un error inesperado');
  await handleError(error, { renderValidation: () => false });
  assert.equal(shown[1], 'Los datos proporcionados no son válidos');
});

test('apiClient normaliza errores nulos, primitivos y objetos congelados y restaura el loader', async () => {
  for (const thrown of [null, undefined, 'Error técnico', Object.freeze({ code: 'PersistenceWrite', message: 'Detalle SQL', status: 500 })]) {
    let shown = 0, hidden = 0;
    const { default: api } = await loadJavaScript('infrastructure/apiClient.js', { stubs: {
      'infrastructure/httpClient.js': { default: { get: async () => { throw thrown; } } },
      'components/ui/feedback/loader.js': { default: { show() { shown++; }, hide() { hidden++; } } },
    } });
    await assert.rejects(api.get('/prueba'), error => {
      assert.equal(error.cause, thrown);
      assert.equal(error.userMessage, thrown?.code === 'PersistenceWrite' ? 'No se pudo guardar la información' : 'Ha ocurrido un error inesperado');
      return true;
    });
    assert.equal(shown, 1);
    assert.equal(hidden, 1);
  }
});

async function runMain({ init, importError, globalError, pageName = 'examplePage', missingInit = false } = {}) {
  const errors = [], listeners = new Map();
  let received;
  await loadJavaScript('app/main.js', {
    globals: { document: {
      getElementById: () => ({ dataset: { page: pageName } }),
      querySelectorAll: () => [],
      addEventListener: (type, listener) => listeners.set(type, listener),
    } },
    stubs: {
      'components/ui/feedback/alert.js': { default: { error: async message => errors.push(message) } },
      'components/ui/feedback/loader.js': { default: { init() { if (globalError) throw globalError; } } },
      'components/ui/navigation/sidebar.js': { initSidebar() {} },
      'components/ui/forms/fieldRequirement.js': { default: { init() {} } },
      'auth/sessionWatcher.js': { default: { init() {} } },
      'app/routes.js': { publicPages: ['errorPage', 'notFoundPage', 'accessDeniedPage'], pages: { examplePage: async () => {
        if (importError) throw importError;
        if (missingInit) return { default: {} };
        return { default: { init: async dependencies => {
          received = dependencies;
          return init ? init(dependencies) : { success: true };
        } } };
      } } },
    },
  });
  const result = await listeners.get('DOMContentLoaded')();
  return { result, errors, received };
}

test('main inyecta el gestor y no duplica un error atendido durante init', async () => {
  const execution = await runMain({ init: dependencies => dependencies.handleError({ code: 'Network' }) });
  assert.equal(typeof execution.received.handleError, 'function');
  assert.equal(execution.errors.length, 1);
  assert.equal(execution.errors[0], 'Error de conexión con el servidor');
});

test('main presenta fallos de importación, componentes globales e inicialización incompleta', async () => {
  for (const options of [
    { importError: new Error('Importación rota') },
    { globalError: new Error('Sidebar roto') },
    { init: async () => ({ success: false, reason: 'dom' }) },
  ]) {
    const execution = await runMain(options);
    assert.equal(execution.errors.length, 1);
    assert.equal(execution.errors[0], 'Ha ocurrido un error inesperado');
    assert.equal(execution.result.handled, true);
  }
});

test('el gestor inyectado sigue disponible en acciones posteriores a init', async () => {
  let action;
  const execution = await runMain({ init: dependencies => {
    action = () => dependencies.handleError({ code: 'Timeout' });
    return { success: true };
  } });
  assert.equal(execution.errors.length, 0);
  await action();
  assert.equal(execution.errors.length, 1);
  assert.equal(execution.errors[0], 'La solicitud ha tardado demasiado');
});

test('si falla la alerta compartida, usa la alerta nativa con un mensaje genérico', async () => {
  const shown = [];
  const { default: component } = await loadJavaScript('components/ui/feedback/errorHandlerComponent.js', {
    stubs: { 'components/ui/feedback/alert.js': { default: {} } },
  });
  const handleError = component.init({
    alerts: { error: async () => { throw new Error('SweetAlert no disponible'); } },
    fallbackAlert: message => shown.push(message),
  });
  const result = await handleError({ code: 'PersistenceRead', message: 'Detalle SQL' });
  assert.equal(result.handled, true);
  assert.equal(shown[0], 'Ha ocurrido un error inesperado');
});

test('ClientError conserva la causa y se interpreta como un fallo interno genérico', async () => {
  const { default: errors } = await loadJavaScript('infrastructure/errors.js');
  const original = new TypeError('Detalle técnico privado');
  const error = errors.createClientError(original);
  assert.equal(error.name, 'ClientError');
  assert.equal(error.code, 'ClientError');
  assert.equal(error.cause, original);
  assert.ok(error.stack);
  assert.equal(errors.createClientError(error), error);
  const { shown, handleError } = await createHandler();
  const result = await handleError(error);
  assert.equal(result.reason, 'internal');
  assert.equal(result.handled, true);
  assert.equal(shown.length, 1);
  assert.equal(shown[0], 'Ha ocurrido un error inesperado');
});

test('un estado de autenticación no se representa como validación aunque el código sea incoherente', async () => {
  const { shown, handleError } = await createHandler();
  let validations = 0;
  const result = await handleError({ code: 'Validation', status: 401 }, {
    renderValidation: () => { validations++; return true; },
  });
  assert.equal(validations, 0);
  assert.equal(result.handled, true);
  assert.equal(shown[0], 'No autorizado, inicie sesión nuevamente');
});

test('una sesión expirada atendida por el modal no muestra otra alerta', async () => {
  const { shown, handleError } = await createHandler();
  const result = await handleError({ status: 401, sessionExpired: true });
  assert.equal(result.reason, 'sessionExpired');
  assert.equal(result.handled, true);
  assert.equal(shown.length, 0);
});

test('si fallan ambas alertas, el error queda atendido sin rechazo ni reintento de main', async () => {
  const { default: component } = await loadJavaScript('components/ui/feedback/errorHandlerComponent.js', {
    stubs: { 'components/ui/feedback/alert.js': { default: {} } },
  });
  const handleError = component.init({
    alerts: { error: async () => { throw new Error('Alerta rota'); } },
    fallbackAlert: () => { throw new Error('Alerta nativa bloqueada'); },
  });
  const result = await handleError(null);
  assert.equal(result.handled, true);
  assert.equal(result.displayed, false);
});

test('main distingue páginas sin JavaScript de rutas o módulos mal registrados', async () => {
  for (const pageName of [undefined, '', 'errorPage', 'notFoundPage', 'accessDeniedPage']) {
    const execution = await runMain({ pageName });
    assert.equal(execution.errors.length, 0);
  }
  for (const options of [{ pageName: 'paginaInexistente' }, { missingInit: true }]) {
    const execution = await runMain(options);
    assert.equal(execution.errors.length, 1);
    assert.equal(execution.result.reason, 'initialization');
  }
});

test('los estados HTTP incompatibles tienen prioridad sobre los códigos de negocio', async () => {
  const { shown, handleError } = await createHandler();
  const examples = [
    [{ code: 'Conflict', status: 401 }, 'No autorizado, inicie sesión nuevamente'],
    [{ code: 'Validation', status: 403 }, 'No tiene permisos para realizar esta acción'],
    [{ code: 'InternalError', status: 404 }, 'Recurso no encontrado'],
    [{ code: 'PersistenceRead', status: 503 }, 'Ocurrió un error en un servicio del sistema'],
  ];
  for (const [error, message] of examples) {
    await handleError(error);
    assert.equal(shown.at(-1), message);
  }
});
