const test = require('node:test');

const assert = require('node:assert/strict');

const { loadJavaScript } = require('./helpers/moduleLoader.cjs');

const { readView, ViewDocument } = require('./helpers/viewDom.cjs');
async function createFixture({ startError = null, sendError = null, cancelError = null, missingDom = false } = {}) {
  const document = missingDom ? new ViewDocument('') : readView('similitudPage');
  const handlers = new Map(), errors = [], calls = [], timers = [];
  const connection = { state: 'Disconnected', on: (name, handler) => handlers.set(name, handler), onclose: handler => handlers.set('close', handler), onreconnecting: handler => handlers.set('reconnecting', handler), onreconnected: handler => handlers.set('reconnected', handler),
    async start() { calls.push('start'); if (startError)
      throw startError; this.state = 'Connected'; },
    async send(method, value) { calls.push({ method, value }); if (sendError)
      throw sendError; },
    async invoke(method) { calls.push({ method }); if (cancelError)
      throw cancelError; },
  };
  const signalR = {
    HubConnectionBuilder: class {
      withUrl(url) {
        assert.equal(url, '/hubs/propuestas');
        return this;
      }
      withAutomaticReconnect() {
        return this;
      }
      build() {
        return connection;
      }
    },
  };
  const alerts = { error: async (message) => errors.push(message) };
  const { default: handler } = await loadJavaScript('components/ui/feedback/errorHandlerComponent.js', { stubs: { 'components/ui/feedback/alert.js': { default: alerts } } });
  const { default: page } = await loadJavaScript('pages/herramientas/similitud/similitudPage.js', { globals: { URL, setTimeout: callback => { timers.push(callback); return timers.length; }, clearTimeout() { } } });
  const result = await page.init({ root: document, signalR, handleError: handler.init({ alerts }) });
  return { document, handlers, errors, calls, result, connection, flush: () => { while (timers.length)
      timers.shift()(); } };
}

test('similitud: importa sin crear conexión ni consultar el DOM; inicializa una vez', async () => {
  await loadJavaScript('pages/herramientas/similitud/similitudPage.js');
  const fixture = await createFixture();
  assert.equal(fixture.result.success, true);
  assert.deepEqual(fixture.calls, ['start']);
  assert.equal(fixture.document.getElementById('btnBuscar').disabled, false);
  assert.equal(fixture.document.getElementById('btnCancelar').disabled, true);
});

test('similitud: DOM ausente y conexión fallida se atienden sin eventos duplicados', async () => {
  const missing = await createFixture({ missingDom: true });
  assert.equal(missing.result.reason, 'dom');
  assert.equal(missing.calls.length, 0);
  const failed = await createFixture({ startError: new Error('Detalle privado') });
  assert.equal(failed.result.handled, true);
  assert.equal(failed.errors.length, 1);
  assert.equal(failed.errors[0], 'Ha ocurrido un error inesperado');
});

test('similitud: busca, recibe resultados y finaliza con controles restaurados', async () => {
  const fixture = await createFixture();
  const doc = fixture.document;
  doc.getElementById('txtPropuestas').value = 'Propuesta de prueba';
  await doc.getElementById('btnBuscar').emit('click');
  await doc.getElementById('btnBuscar').emit('click');
  assert.equal(fixture.calls.filter(x => x.method === 'CompararPropuestasNombre').length, 1);
  fixture.handlers.get('ActualizarTop100')([{ nombre: '<img src=x onerror=alert(1)>', porcentajeSimilitud: 90, uri: 'javascript:alert(1)' }]);
  fixture.flush();
  assert.ok(doc.getElementById('resultadosPropuestas').innerHTML.includes('&lt;img'));
  assert.ok(!doc.getElementById('resultadosPropuestas').innerHTML.includes('href="javascript:'));
  await fixture.handlers.get('ProcesoFinalizado')();
  assert.equal(doc.getElementById('btnBuscar').disabled, false);
  assert.equal(doc.getElementById('btnCancelar').disabled, true);
  assert.equal(fixture.errors.length, 0);
});

test('similitud: un envío fallido restaura controles y muestra un único genérico', async () => {
  const fixture = await createFixture({ sendError: new Error('Fallo de SignalR') });
  fixture.document.getElementById('txtPropuestas').value = 'Prueba';
  const result = (await fixture.document.getElementById('btnBuscar').emit('click'))[0];
  assert.equal(result.handled, true);
  assert.equal(fixture.errors.length, 1);
  assert.equal(fixture.document.getElementById('btnBuscar').disabled, false);
  assert.equal(fixture.document.getElementById('btnCancelar').disabled, true);
});

test('similitud: la cancelación fallida se puede reintentar y el servidor no expone detalles', async () => {
  const fixture = await createFixture({ cancelError: new Error('Detalle de cancelación') });
  const doc = fixture.document;
  doc.getElementById('txtPropuestas').value = 'Prueba';
  await doc.getElementById('btnBuscar').emit('click');
  await doc.getElementById('btnCancelar').emit('click');
  assert.equal(doc.getElementById('btnCancelar').disabled, false);
  assert.equal(fixture.errors.length, 1);
  await fixture.handlers.get('ErrorBusqueda')('Excepción privada del servidor');
  assert.equal(fixture.errors.length, 2);
  assert.equal(fixture.errors[1], 'Ha ocurrido un error inesperado');
  assert.equal(doc.getElementById('btnBuscar').disabled, false);
});

test('similitud: desconexión y reconexión actualizan estado sin reinicializar', async () => {
  const fixture = await createFixture();
  fixture.connection.state = 'Disconnected';
  await fixture.handlers.get('close')();
  assert.equal(fixture.document.getElementById('btnBuscar').disabled, true);
  await fixture.handlers.get('reconnecting')();
  assert.equal(fixture.document.getElementById('connectionStatus').textContent, 'Reconectando...');
  fixture.connection.state = 'Connected';
  await fixture.handlers.get('reconnected')();
  assert.equal(fixture.document.getElementById('btnBuscar').disabled, false);
  assert.equal(fixture.calls.length, 1);
});
