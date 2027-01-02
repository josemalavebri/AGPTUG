const fs = require('node:fs'), path = require('node:path');

const root = path.resolve('src/AGPTUG.Web/wwwroot/js');

const { readView } = require('./viewDom.cjs');

const { loadJavaScript } = require('./moduleLoader.cjs');

const walk = dir => fs.readdirSync(dir, { withFileTypes: true }).flatMap(x => x.isDirectory() ? walk(path.join(dir, x.name)) : x.name.endsWith('.js') ? [path.join(dir, x.name)] : []);

const pageFiles = walk(path.join(root, 'pages')).filter(x => x.endsWith('Page.js') && !x.includes(path.sep + 'areasConocimiento' + path.sep));

const sample = { id: 1, propuestaId: 1, personaId: 1, nombre: 'Prueba', titulo: 'Propuesta de prueba', nombres: 'Persona', apellidos: 'Prueba', cedula: '0000000000', correo: 'prueba@example.test', telefono: '0000000000', carreraId: 1, activo: true, roles: [], rolesIds: [], areasConocimiento: [], tiposTrabajosTitulacion: [], tiposTrabajoTitulacion: [], estudiantes: [], participantes: [], versionActual: { id: 1, titulo: 'Prueba', participantes: [], estudiantesIds: [] }, versiones: [], historial: [], asignacion: { id: 1 }, propuesta: { id: 1 }, cicloAcademico: null, resumen: {}, totalAsignaciones: 0, revisionesPendientes: 0, revisionesEnProceso: 0, revisionesFinalizadas: 0 };
class Modal {
  constructor(element) { this.element = element; }
  show() { this.element?.classList.add('show'); }
  hide() { this.element?.classList.remove('show'); }
  static getOrCreateInstance(element) { return new Modal(element); }
  static getInstance(element) { return new Modal(element); }
}
async function createPageFixture(file, { failure = null, records = false, rootDocument = null, responses = {}, dependencies = {}, runtime = {} } = {}) {
  const name = path.basename(file, '.js');
  const document = rootDocument ?? readView(name);
  if (!rootDocument && name === 'detallePropuestaPage')
    document.getElementById('app').dataset.propuestaId = '1';
  const calls = [], errors = [], successes = [];
  const browser = Object.assign(new EventTarget(), {
    document,
    bootstrap: { Modal },
    location: { search: '?propuestaId=1', pathname: '/', href: '', origin: 'http://test.local', hash: '' },
    matchMedia: () => ({ matches: false, addEventListener() { } }),
  });
  document.defaultView = browser;
  const stubs = {};
  for (const service of walk(path.join(root, 'services'))) {
    const relative = path.relative(root, service).replaceAll('\\', '/');
    stubs[relative] = { default: new Proxy({}, { get(_target, method) {
          return async (...args) => {
            calls.push({ service: relative, method, args });
            if (failure)
              throw failure;
            const key = relative + ':' + String(method);
            if (Object.hasOwn(responses, key)) {
              const value = typeof responses[key] === 'function' ? responses[key](...args) : responses[key];
              if (['usuariosPage', 'asignarRevisorPage'].includes(name) && method === 'getAll' && Array.isArray(value))
                return { items: value, totalRecords: value.length, totalPages: value.length ? 1 : 0, page: 1, pageSize: 10 };
              return value;
            }
            if (method === 'getEstados' || method === 'getByLineaId')
              return [];
            if (method === 'getAll')
              if (['usuariosPage', 'asignarRevisorPage'].includes(name) && relative.includes('usuarioService'))
                return { items: records ? [sample] : [], totalRecords: records ? 1 : 0, totalPages: records ? 1 : 0, page: 1, pageSize: 10 };
            if (method === 'getAll')
              return relative.includes('propuestasHistoricas') ? { items: records ? [sample] : [], totalRecords: records ? 1 : 0, totalPages: records ? 1 : 0, page: 1, pageSize: 10 } : records ? [sample] : [];
            if (method === 'getRolesDisponibles')
              return [];
            if (/^get(Personas|Tipos|Areas|Catalog)/.test(String(method)))
              return [];
            if (method === 'getDashboardAcademico')
              return { cicloAcademico: null, resumen: {} };
            if (method === 'get')
              return { novedades: [], revisiones: [], revisores: [] };
            return sample;
          };
        } }) };
  }
  const alerts = { error: async (message) => errors.push({ message }), success: async (message) => successes.push(message), confirm: async () => true, toast: async () => { } };
  stubs['components/ui/feedback/alert.js'] = { default: alerts };
  const globals = { document, window: browser, bootstrap: browser.bootstrap, URLSearchParams, URL, Event, setTimeout, clearTimeout, requestAnimationFrame: callback => callback(), Option: function (text, value) { const option = document.createElement('option'); option.textContent = text; option.value = value; return option; }, ...runtime };
  const { default: page } = await loadJavaScript(path.relative(root, file), { globals, stubs });
  const { default: handler } = await loadJavaScript('components/ui/feedback/errorHandlerComponent.js', { stubs: { 'components/ui/feedback/alert.js': { default: alerts } } });
  const options = { root: document, browser, bootstrap: browser.bootstrap, handleError: handler.init({ alerts }), ...dependencies };
  const result = await page.init(options);
  return { page, document, browser, options, result, calls, errors, successes };
}
module.exports = { pageFiles, createPageFixture, sample, root };
