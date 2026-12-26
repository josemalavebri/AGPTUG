const test = require('node:test');
const assert = require('node:assert/strict');
const { loadJavaScript } = require('./helpers/moduleLoader.cjs');

async function loadApi(fetch) {
  let shown = 0, hidden = 0;
  const { default: api } = await loadJavaScript('infrastructure/apiClient.js', {
    globals: { fetch, AbortController, setTimeout, clearTimeout, TypeError, FormData, URLSearchParams },
    stubs: {
      'constants/config.js': { TIMEOUT: 5, API_BASE_URL: '/api' },
      'components/ui/feedback/loader.js': { default: { show() { shown++; }, hide() { hidden++; } } },
    },
  });
  return { api, loader: () => ({ shown, hidden }) };
}

test('el transporte conserva código, estado y campos de validación hasta apiClient', async () => {
  const fixture = await loadApi(async () => ({
    ok: false, status: 400,
    headers: { get: () => 'application/json; charset=utf-8' },
    json: async () => ({ error: { code: 'Validation', message: 'Revisa los datos.', validationErrors: { nombre: ['Nombre obligatorio.'] } } }),
  }));
  await assert.rejects(fixture.api.post('/prueba', { nombre: '' }), error => {
    assert.equal(error.code, 'Validation');
    assert.equal(error.status, 400);
    assert.equal(error.validationErrors.nombre[0], 'Nombre obligatorio.');
    assert.equal(error.userMessage, 'Los datos proporcionados no son válidos');
    return true;
  });
  assert.deepEqual(fixture.loader(), { shown: 1, hidden: 1 });
});

test('una respuesta HTTP de error sin JSON conserva la categoría y oculta su contenido', async () => {
  const fixture = await loadApi(async () => ({
    ok: false, status: 403,
    headers: { get: () => 'text/html' },
    json: async () => { throw new Error('No debe leer HTML como JSON'); },
  }));
  await assert.rejects(fixture.api.get('/prueba'), error => {
    assert.equal(error.status, 403);
    assert.equal(error.userMessage, 'No tiene permisos para realizar esta acción');
    return true;
  });
  assert.deepEqual(fixture.loader(), { shown: 1, hidden: 1 });
});

test('un fallo de red y un tiempo de espera restauran el loader y mantienen sus mensajes', async () => {
  const network = await loadApi(async () => { throw new TypeError('Error del navegador'); });
  await assert.rejects(network.api.get('/prueba'), error => error.code === 'Network' && error.userMessage === 'Error de conexión con el servidor');
  assert.deepEqual(network.loader(), { shown: 1, hidden: 1 });

  const timeout = await loadApi((_url, options) => new Promise((_resolve, reject) => {
    options.signal.addEventListener('abort', () => reject({ name: 'AbortError' }));
  }));
  await assert.rejects(timeout.api.get('/prueba'), error => error.code === 'Timeout' && error.userMessage === 'La solicitud ha tardado demasiado');
  assert.deepEqual(timeout.loader(), { shown: 1, hidden: 1 });
});

test('una escritura 204 termina correctamente sin intentar leer un cuerpo JSON', async () => {
  const fixture = await loadApi(async () => ({
    ok: true, status: 204,
    headers: { get: () => { throw new Error('No debe consultar el cuerpo'); } },
  }));
  assert.equal(await fixture.api.post('/prueba', { nombre: 'Área' }), null);
  assert.deepEqual(fixture.loader(), { shown: 1, hidden: 1 });
});

test('un 401 en una página autenticada abre el aviso de sesión y conserva el error', async () => {
  let opened = 0;
  const { default: api } = await loadJavaScript('infrastructure/apiClient.js', {
    globals: { document: { getElementById: id => id === 'appShell' ? {} : null } },
    stubs: {
      'infrastructure/httpClient.js': { default: { get: async () => { throw { status: 401, code: 'HTTP_ERROR' }; } } },
      'components/ui/feedback/loader.js': { default: { show() {}, hide() {} } },
      'components/ui/session/sessionExpired.js': { default: { show() { opened++; } } },
    },
  });

  await assert.rejects(api.get('/prueba'), error => error.status === 401 && error.sessionExpired === true);
  assert.equal(opened, 1);
});

test('el acceso y los errores de permisos no abren el aviso de sesión', async () => {
  let opened = 0;
  const { default: api } = await loadJavaScript('infrastructure/apiClient.js', {
    globals: { document: { getElementById: () => ({}) } },
    stubs: {
      'infrastructure/httpClient.js': { default: {
        post: async () => { throw { status: 401, code: 'InvalidCredentials' }; },
        get: async () => { throw { status: 403, code: 'Forbidden' }; },
      } },
      'components/ui/feedback/loader.js': { default: { show() {}, hide() {} } },
      'components/ui/session/sessionExpired.js': { default: { show() { opened++; } } },
    },
  });

  await assert.rejects(api.post('/auth', {}), error => error.sessionExpired === undefined);
  await assert.rejects(api.get('/prueba'), error => error.status === 403 && error.sessionExpired === undefined);
  assert.equal(opened, 0);
});
