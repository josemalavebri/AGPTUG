const test = require('node:test');
const assert = require('node:assert/strict');
const { loadJavaScript } = require('./helpers/moduleLoader.cjs');

const flush = () => new Promise(resolve => setImmediate(resolve));

test('comprueba la sesión al abrir la página y al vencimiento indicado por el servidor', async () => {
  const timers = [];
  const urls = [];
  let opened = 0;
  let requests = 0;
  const { default: watcher } = await loadJavaScript('auth/sessionWatcher.js', {
    globals: {
      document: { getElementById: () => ({}) },
      setTimeout: (callback, delay) => { timers.push({ callback, delay }); },
    },
    stubs: {
      'infrastructure/httpClient.js': { default: { get: async url => {
        urls.push(url);
        requests++;
        if (requests === 1) return { data: { remainingMilliseconds: 60000 } };
        throw { status: 401 };
      } } },
      'constants/config.js': { API_BASE_URL: '/api' },
      'components/ui/session/sessionExpired.js': { default: { show() { opened++; } } },
    },
  });

  watcher.init();
  watcher.init();
  await flush();
  assert.deepEqual(urls, ['/api/auth/session']);
  assert.equal(timers[0].delay, 61000);
  assert.equal(opened, 0);

  timers[0].callback();
  await flush();
  assert.equal(opened, 1);
  assert.equal(timers.length, 1);
});

test('no consulta la sesión en la página pública y reintenta fallos de red', async () => {
  const timers = [];
  let requests = 0;
  const { default: watcher } = await loadJavaScript('auth/sessionWatcher.js', {
    globals: {
      document: { getElementById: () => null },
      setTimeout: (callback, delay) => { timers.push({ callback, delay }); },
    },
    stubs: {
      'infrastructure/httpClient.js': { default: { get: async () => { requests++; throw { status: null }; } } },
      'components/ui/session/sessionExpired.js': { default: { show() { throw new Error('No debe abrirse'); } } },
    },
  });

  watcher.init();
  await flush();
  assert.equal(requests, 0);

  const { default: activeWatcher } = await loadJavaScript('auth/sessionWatcher.js', {
    globals: {
      document: { getElementById: () => ({}) },
      setTimeout: (callback, delay) => { timers.push({ callback, delay }); },
    },
    stubs: {
      'infrastructure/httpClient.js': { default: { get: async () => { requests++; throw { status: null }; } } },
      'components/ui/session/sessionExpired.js': { default: { show() { throw new Error('No debe abrirse'); } } },
    },
  });
  activeWatcher.init();
  await flush();
  assert.equal(requests, 1);
  assert.equal(timers[0].delay, 15000);
});
