const test = require('node:test');
const assert = require('node:assert/strict');
const { loadJavaScript } = require('./helpers/moduleLoader.cjs');

test('el modal se abre una vez, limpia el usuario y redirige al confirmar', async () => {
  let resolveModal;
  const options = [];
  const browser = { location: { href: '/Usuarios' } };
  let removed = 0;
  const { default: sessionExpired } = await loadJavaScript('components/ui/session/sessionExpired.js', {
    stubs: { 'auth/authStorage.js': { default: {} } },
  });

  const first = sessionExpired.show({
    browser,
    storage: { removeUser() { removed++; } },
    swal: { fire(option) {
      options.push(option);
      return new Promise(resolve => { resolveModal = resolve; });
    } },
  });
  await sessionExpired.show({ browser });

  assert.equal(removed, 1);
  assert.equal(options.length, 1);
  assert.equal(options[0].allowOutsideClick, false);
  assert.equal(options[0].allowEscapeKey, false);
  assert.equal(browser.location.href, '/Usuarios');

  resolveModal({ isConfirmed: true });
  await first;
  assert.equal(browser.location.href, '/Auth/Index');
});

test('si falla el modal, muestra el aviso nativo y permite volver al acceso', async () => {
  const shown = [];
  const browser = { location: { href: '/Usuarios' }, alert: message => shown.push(message) };
  const { default: sessionExpired } = await loadJavaScript('components/ui/session/sessionExpired.js', {
    stubs: { 'auth/authStorage.js': { default: {} } },
  });

  await sessionExpired.show({
    browser,
    storage: { removeUser() {} },
    swal: { fire: async () => { throw new Error('Modal no disponible'); } },
  });

  assert.equal(shown.length, 1);
  assert.equal(browser.location.href, '/Auth/Index');
});
