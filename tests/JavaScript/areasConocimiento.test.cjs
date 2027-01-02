const test = require('node:test');
const assert = require('node:assert/strict');
const { loadJavaScript } = require('./helpers/moduleLoader.cjs');

// DOM mínimo para probar el flujo sin navegador ni dependencias externas.
class Element {
  constructor() {
    this.value = '';
    this.textContent = '';
    this.dataset = {};
    this.children = [];
    this.listeners = new Map();
    this.classes = new Set();
    this.attributes = new Map();
    this.ownerDocument = { createElement: () => new Element() };
    this.classList = {
      add: name => this.classes.add(name),
      remove: name => this.classes.delete(name),
      contains: name => this.classes.has(name),
      toggle: (name, active) => active ? this.classes.add(name) : this.classes.delete(name),
    };
  }
  addEventListener(type, callback) {
    const listeners = this.listeners.get(type) ?? [];
    listeners.push(callback);
    this.listeners.set(type, listeners);
  }
  async emit(type, properties = {}) {
    const event = { target: this, preventDefault() {}, ...properties };
    return Promise.all((this.listeners.get(type) ?? []).map(callback => callback(event)));
  }
  replaceChildren(...children) { this.children = children; }
  contains(element) { return this.children.includes(element.row ?? element); }
  reset() {}
  setAttribute(name, value) { this.attributes.set(name, value); }
  prepend(element) { element.parent = this; this.children.unshift(element); }
  remove() { if (this.parent) this.parent.children = this.parent.children.filter(x => x !== this); }
  focus() { this.focused = true; }
  closest() { return null; }
  querySelector(selector) {
    if (selector === '[data-validation-summary]') return this.children.find(x => x.attributes.has('data-validation-summary')) ?? null;
    return null;
  }
  querySelectorAll(selector) {
    if (selector === '.is-invalid') return (this.elements ?? []).filter(x => x.classes.has('is-invalid'));
    if (selector === '.invalid-feedback') return (this.elements ?? []).map(x => x.nextElementSibling).filter(Boolean);
    return [];
  }
}

class AreaRow extends Element {
  constructor() {
    super();
    this.fields = new Map([
      ['[data-field="nombre"]', new Element()],
      ['[data-field="id"]', new Element()],
      ['[data-field="descripcion"]', new Element()],
    ]);
  }
  querySelector(selector) { return this.fields.get(selector) ?? null; }
  matches(selector) { return selector === 'tr.area-row'; }
  cloneNode() { return new AreaRow(); }
}

async function loadModule(relativeFile = 'pages/gestionInvestigacion/areasConocimiento/areasConocimientoPage.js') {
  const module = await loadJavaScript(relativeFile, { stubs: {
    'components/ui/feedback/alert.js': { default: {} },
    'components/ui/feedback/emptyState.js': { default: {} },
    'services/gestionInvestigacion/areasConocimientoService.js': { default: {} },
  } });
  return module.default;
}

async function createFixture() {
  const selectors = [
    '#app[data-page="areasConocimientoPage"]', '#sortFilter', 'button#createAreaButton',
    'input#areaSearchInput', 'button#resetAreasFiltersButton', 'tbody#areasTableBody',
    'template#areaRowTemplate', '#areasEmptyState', 'form#areaForm',
    '#areaFormModal', '#areaFormModalTitle', 'input#areaId', 'input#areaNombre',
    '#areaNombreFeedback', 'textarea#areaDescripcion', '#areaDescripcionFeedback', 'button#saveAreaButton',
  ];
  const nodes = new Map(selectors.map(selector => [selector, new Element()]));
  const { readView } = require('./helpers/viewDom.cjs');
  const footer = readView('areasConocimientoPage').querySelector('[data-pagination]');
  nodes.set('[data-pagination]', footer);
  nodes.get('template#areaRowTemplate').content = { firstElementChild: new AreaRow() };
  const calls = { reads: 0, creates: [], updates: [], deletes: [], errors: [], successes: [], hidden: 0, shown: 0 };
  const state = { areas: [], failRead: false, failSave: false, failDelete: false, confirmed: true };
  const service = {
    async getAll() {
      calls.reads++;
      if (state.failRead) throw { code: 'PersistenceRead', status: 500, message: 'Detalle SQL privado' };
      return state.areas;
    },
    async create(request) {
      calls.creates.push(request);
      if (state.failSave) throw state.saveError ?? { code: 'Conflict', status: 409, message: 'Detalle del conflicto' };
    },
    async update(id, request) {
      calls.updates.push({ id, request });
      if (state.failSave) throw state.saveError ?? { code: 'Conflict', status: 409, message: 'Detalle del conflicto' };
    },
    async delete(id) {
      calls.deletes.push(id);
      if (state.failDelete) throw { code: 'BusinessRule', status: 422, message: 'Detalle de negocio' };
      state.areas = state.areas.filter(area => area.id !== id);
    },
  };
  const dependencies = {
    root: { querySelector: selector => nodes.get(selector) ?? null },
    service,
    alerts: {
      error: async message => calls.errors.push(message),
      success: async message => calls.successes.push(message),
      confirm: async () => state.confirmed,
    },
    modalFactory: { getOrCreateInstance: () => ({ show() { calls.shown++; }, hide() { calls.hidden++; } }) },
    emptyState: { createEmptyState: () => new Element() },
    validationErrors: await loadModule('components/ui/forms/validationErrors.js'),
    messages: { ERROR: { GENERIC: 'Error genérico' }, SUCCESS: { SAVE: 'Guardado', UPDATE: 'Actualizado', DELETE: 'Eliminado' } },
  };
  const errorHandler = await loadModule('components/ui/feedback/errorHandlerComponent.js');
  dependencies.handleError = errorHandler.init({ alerts: dependencies.alerts });
  nodes.get('form#areaForm').elements = [nodes.get('input#areaId'), nodes.get('input#areaNombre'), nodes.get('textarea#areaDescripcion')];
  nodes.get('textarea#areaDescripcion').nextElementSibling = nodes.get('#areaDescripcionFeedback');
  nodes.get('#areaDescripcionFeedback').classes.add('invalid-feedback');
  nodes.get('textarea#areaDescripcion').value = 'Descripción de prueba';
  nodes.get('input#areaNombre').nextElementSibling = nodes.get('#areaNombreFeedback');
  nodes.get('#areaNombreFeedback').classes.add('invalid-feedback');
  const triggerAction = async (id, action) => {
    const row = nodes.get('tbody#areasTableBody').children.find(item => Number(item.dataset.areaId) === id);
    const button = {
      row,
      closest: selector => selector === '.area-row' ? row : button,
      getAttribute: () => action,
    };
    return nodes.get('tbody#areasTableBody').emit('click', { target: button });
  };
  return { nodes, calls, state, dependencies, triggerAction };
}

test('importación sin DOM; el arranque carga la lista vacía y registra los eventos', async () => {
  const page = await loadModule();
  const fixture = await createFixture();
  const result = await page.init(fixture.dependencies);
  assert.equal(result.success, true);
  assert.equal(fixture.calls.reads, 1);
  assert.equal(fixture.nodes.get('form#areaForm').listeners.get('submit').length, 1);
  assert.equal(fixture.nodes.get('#areasEmptyState').classList.contains('d-none'), false);
});

test('cada elemento ausente y una plantilla incompleta devuelven fallo sin alertas ni efectos', async () => {
  const page = await loadModule();
  for (const selector of (await createFixture()).nodes.keys()) {
    const fixture = await createFixture();
    fixture.nodes.delete(selector);
    const result = await page.init(fixture.dependencies);
    assert.equal(result.success, false, selector);
    assert.equal(result.reason, 'dom', selector);
    assert.equal(fixture.calls.reads, 0);
    assert.equal(fixture.calls.errors.length, 0);
    assert.ok([...fixture.nodes.values()].every(node => node.listeners.size === 0));
  }
  const fixture = await createFixture();
  fixture.nodes.get('template#areaRowTemplate').content.firstElementChild.fields.clear();
  assert.equal((await page.init(fixture.dependencies)).reason, 'dom');
});

test('Bootstrap ausente devuelve un fallo de dependencia sin registrar eventos', async () => {
  const page = await loadModule();
  const fixture = await createFixture();
  fixture.dependencies.modalFactory = undefined;
  assert.equal((await page.init(fixture.dependencies)).reason, 'dependency');
  assert.equal(fixture.calls.reads, 0);
  assert.ok([...fixture.nodes.values()].every(node => node.listeners.size === 0));
});

test('lista, filtro y limpieza conservan texto externo como texto', async () => {
  const page = await loadModule();
  const fixture = await createFixture();
  fixture.state.areas = [{ id: 1, nombre: '<img src=x onerror=alert(1)>', descripcion: '<b>Descripción de prueba</b>' }, { id: 2, nombre: 'Educación' }];
  await page.init(fixture.dependencies);
  const table = fixture.nodes.get('tbody#areasTableBody');
  assert.equal(table.children[0].querySelector('[data-field="nombre"]').textContent, fixture.state.areas[0].nombre);
  assert.equal(table.children[0].querySelector('[data-field="descripcion"]').textContent, '<b>Descripción de prueba</b>');
  assert.equal(table.children[1].querySelector('[data-field="descripcion"]').textContent, '');
  fixture.nodes.get('input#areaSearchInput').value = ' EDUCACIÓN ';
  await fixture.nodes.get('input#areaSearchInput').emit('input');
  assert.equal(table.children.length, 1);
  assert.equal(table.children[0].dataset.areaId, '2');
  await fixture.nodes.get('button#resetAreasFiltersButton').emit('click');
  assert.equal(table.children.length, 2);
});

test('validación local y fallo de guardado conservan valores y restauran el botón', async () => {
  const page = await loadModule();
  const fixture = await createFixture();
  await page.init(fixture.dependencies);
  const form = fixture.nodes.get('form#areaForm');
  assert.equal((await form.emit('submit'))[0].reason, 'invalid');
  fixture.nodes.get('input#areaNombre').value = 'a'.repeat(151);
  assert.equal((await form.emit('submit'))[0].reason, 'invalid');
  assert.equal(fixture.calls.creates.length, 0);
  fixture.nodes.get('input#areaNombre').value = 'Área de prueba';
  const descripcion = fixture.nodes.get('textarea#areaDescripcion');
  descripcion.value = '   ';
  assert.equal((await form.emit('submit'))[0].reason, 'invalid');
  assert.equal(descripcion.classes.has('is-invalid'), true);
  descripcion.value = 'Descripción de prueba';
  fixture.state.failSave = true;
  assert.equal((await form.emit('submit'))[0].reason, 'request');
  assert.equal(fixture.calls.hidden, 0);
  assert.equal(fixture.nodes.get('input#areaNombre').value, 'Área de prueba');
  assert.equal(fixture.nodes.get('button#saveAreaButton').disabled, false);
});

test('áreas: valida el nombre mientras se escribe y muestra el visto al corregirlo', async () => {
  const page = await loadModule();
  const fixture = await createFixture();
  await page.init(fixture.dependencies);
  const nombre = fixture.nodes.get('input#areaNombre');
  nombre.value = '';
  await nombre.emit('input');
  assert.equal(nombre.classes.has('is-invalid'), true);
  nombre.value = 'Ingeniería';
  await nombre.emit('input');
  assert.equal(nombre.classes.has('is-valid'), true);
});

test('alta y edición distinguen escritura correcta de recarga fallida', async () => {
  const page = await loadModule();
  const fixture = await createFixture();
  fixture.state.areas = [{ id: 1, nombre: 'Anterior', descripcion: 'Descripción anterior' }];
  await page.init(fixture.dependencies);
  await fixture.nodes.get('button#createAreaButton').emit('click');
  fixture.nodes.get('input#areaNombre').value = ' Nueva ';
  assert.equal((await fixture.nodes.get('form#areaForm').emit('submit'))[0].success, true);
  assert.equal(fixture.calls.creates[0].nombre, 'Nueva');
  assert.equal(fixture.calls.creates[0].descripcion, 'Descripción de prueba');
  await fixture.triggerAction(1, 'edit');
  assert.equal(fixture.nodes.get('textarea#areaDescripcion').value, 'Descripción anterior');
  fixture.nodes.get('input#areaNombre').value = 'Editada';
  fixture.state.failRead = true;
  const result = (await fixture.nodes.get('form#areaForm').emit('submit'))[0];
  assert.equal(result.success, true);
  assert.equal(result.reloaded, false);
  assert.equal(fixture.calls.updates[0].id, 1);
  assert.equal(fixture.calls.hidden, 2);
  assert.equal(fixture.calls.successes.length, 2);
  assert.equal(fixture.calls.errors.at(-1), 'No se pudo consultar la información');
});

test('un envío en curso bloquea envíos y aperturas del formulario', async () => {
  const page = await loadModule();
  const fixture = await createFixture();
  let release;
  fixture.dependencies.service.create = () => new Promise(resolve => { release = resolve; });
  await page.init(fixture.dependencies);
  fixture.nodes.get('input#areaNombre').value = 'Área';
  const pending = fixture.nodes.get('form#areaForm').emit('submit');
  assert.equal((await fixture.nodes.get('form#areaForm').emit('submit'))[0].reason, 'busy');
  assert.equal((await fixture.nodes.get('button#createAreaButton').emit('click'))[0].reason, 'busy');
  release();
  await pending;
  assert.equal(fixture.nodes.get('button#saveAreaButton').disabled, false);
});

test('eliminación cancelada, fallida y correcta; no duplica peticiones', async () => {
  const page = await loadModule();
  const fixture = await createFixture();
  fixture.state.areas = [{ id: 1, nombre: 'Área' }];
  await page.init(fixture.dependencies);
  fixture.state.confirmed = false;
  assert.equal((await fixture.triggerAction(1, 'delete'))[0].reason, 'cancelled');
  assert.equal(fixture.calls.deletes.length, 0);
  fixture.state.confirmed = true;
  fixture.state.failDelete = true;
  assert.equal((await fixture.triggerAction(1, 'delete'))[0].reason, 'request');
  assert.equal(fixture.nodes.get('tbody#areasTableBody').children.length, 1);
  fixture.state.failDelete = false;
  const first = fixture.triggerAction(1, 'delete');
  const second = fixture.triggerAction(1, 'delete');
  assert.equal((await second)[0].reason, 'busy');
  assert.equal((await first)[0].success, true);
  assert.equal(fixture.calls.deletes.length, 2);
  assert.equal(fixture.nodes.get('tbody#areasTableBody').children.length, 0);
});

test('fallo de carga inicial devuelve resultado verificable', async () => {
  const page = await loadModule();
  const fixture = await createFixture();
  fixture.state.failRead = true;
  assert.equal((await page.init(fixture.dependencies)).reason, 'request');
  assert.equal(fixture.calls.errors[0], 'No se pudo consultar la información');
});

test('los componentes se inicializan y funcionan sin importar la página', async () => {
  const base = 'pages/gestionInvestigacion/areasConocimiento/';
  const form = await loadModule(base + 'areaConocimientoFormComponent.js');
  const filters = await loadModule(base + 'areasConocimientoFilterComponent.js');
  const list = await loadModule(base + 'areasConocimientoListComponent.js');
  const fixture = await createFixture();
  const elements = {
    form: fixture.nodes.get('form#areaForm'),
    modalElement: fixture.nodes.get('#areaFormModal'),
    modalTitle: fixture.nodes.get('#areaFormModalTitle'),
    idInput: fixture.nodes.get('input#areaId'),
    nombreInput: fixture.nodes.get('input#areaNombre'),
    nombreFeedback: fixture.nodes.get('#areaNombreFeedback'),
    descripcionInput: fixture.nodes.get('textarea#areaDescripcion'),
    descripcionFeedback: fixture.nodes.get('#areaDescripcionFeedback'),
    saveButton: fixture.nodes.get('button#saveAreaButton'),
    searchInput: fixture.nodes.get('input#areaSearchInput'),
    resetFiltersButton: fixture.nodes.get('button#resetAreasFiltersButton'),
    tableBody: fixture.nodes.get('tbody#areasTableBody'),
    rowTemplate: fixture.nodes.get('template#areaRowTemplate'),
    emptyState: fixture.nodes.get('#areasEmptyState'),
  };
  const onSubmit = async () => ({ success: true });
  assert.equal(form.init({ ...elements, nombreInput: null }, fixture.dependencies, fixture.dependencies.handleError, onSubmit), null);
  assert.equal(filters.init({ ...elements, searchInput: null }, fixture.dependencies, fixture.dependencies.handleError, () => {}), null);
  assert.equal(list.init({ ...elements, tableBody: null }, fixture.dependencies, fixture.dependencies.handleError, {}), null);
  assert.ok([...fixture.nodes.values()].every(node => node.listeners.size === 0));

  const formContext = form.init(elements, fixture.dependencies, fixture.dependencies.handleError, onSubmit);
  assert.equal(form.openEdit(formContext, { id: 7, nombre: 'Área independiente', descripcion: 'Descripción independiente' }), true);
  assert.equal(elements.nombreInput.value, 'Área independiente');
  assert.equal((await elements.form.emit('submit'))[0].success, true);

  let filterChanges = 0;
  const filterContext = filters.init(elements, fixture.dependencies, fixture.dependencies.handleError, () => { filterChanges++; });
  elements.searchInput.value = 'Área';
  const areas = [{ id: 7, nombre: 'Área independiente' }];
  assert.equal(filters.filterAreas(filterContext, areas).length, 1);
  await elements.resetFiltersButton.emit('click');
  assert.equal(filterChanges, 1);
  assert.equal(elements.searchInput.value, '');

  const listContext = list.init(elements, fixture.dependencies, fixture.dependencies.handleError, {
    onEdit: async () => ({ success: true }),
    onDelete: async () => ({ success: true }),
  });
  list.renderAreas(listContext, areas);
  assert.equal(elements.tableBody.children.length, 1);
  assert.equal((await fixture.triggerAction(7, 'edit'))[0].success, true);
});

test('validación por campo y validación general permanecen en el formulario sin alertas', async () => {
  const page = await loadModule();
  const fixture = await createFixture();
  await page.init(fixture.dependencies);
  fixture.state.failSave = true;
  fixture.state.saveError = {
    code: 'Validation', status: 400,
    validationErrors: { nombre: ['Revisa el nombre.'] },
  };
  fixture.nodes.get('input#areaNombre').value = 'Área';
  const form = fixture.nodes.get('form#areaForm');
  const first = (await form.emit('submit'))[0];
  assert.equal(first.reason, 'validation');
  assert.equal(first.handled, true);
  assert.equal(fixture.nodes.get('#areaNombreFeedback').textContent, 'Revisa el nombre.');
  assert.equal(form.querySelector('[data-validation-summary]'), null);
  assert.equal(fixture.calls.errors.length, 0);
  assert.equal(fixture.calls.hidden, 0);

  fixture.state.saveError.validationErrors = {
    nombre: ['Corrige este campo.'],
    participantes: ['Revisa los participantes.'],
  };
  await form.emit('submit');
  assert.equal(fixture.nodes.get('#areaNombreFeedback').textContent, 'Corrige este campo.');
  assert.equal(form.querySelector('[data-validation-summary]').textContent, 'Revisa los participantes.');
  assert.equal(fixture.calls.errors.length, 0);

  fixture.state.saveError.validationErrors = null;
  await form.emit('submit');
  assert.equal(form.querySelector('[data-validation-summary]').textContent, 'Los datos proporcionados no son válidos');
  await fixture.nodes.get('button#createAreaButton').emit('click');
  assert.equal(form.querySelector('[data-validation-summary]'), null);
});

test('un fallo de JavaScript en un evento presenta una sola alerta genérica', async () => {
  const page = await loadModule();
  const fixture = await createFixture();
  await page.init(fixture.dependencies);
  fixture.nodes.get('tbody#areasTableBody').replaceChildren = () => { throw new TypeError('Detalle técnico'); };
  const result = (await fixture.nodes.get('input#areaSearchInput').emit('input'))[0];
  assert.equal(result.reason, 'internal');
  assert.equal(result.handled, true);
  assert.equal(fixture.calls.errors.length, 1);
  assert.equal(fixture.calls.errors[0], 'Ha ocurrido un error inesperado');
});

test('un error 500 no puede convertirse en validación ni mostrar el detalle del servidor', async () => {
  const page = await loadModule();
  const fixture = await createFixture();
  await page.init(fixture.dependencies);
  fixture.nodes.get('input#areaNombre').value = 'Área';
  fixture.state.failSave = true;
  fixture.state.saveError = {
    code: 'Validation', status: 500, message: 'Excepción interna',
    validationErrors: { nombre: ['Detalle interno que no debe aparecer'] },
  };
  await fixture.nodes.get('form#areaForm').emit('submit');
  assert.equal(fixture.nodes.get('#areaNombreFeedback').textContent, '');
  assert.equal(fixture.calls.errors.length, 1);
  assert.equal(fixture.calls.errors[0], 'Error interno del servidor');
});

test('los métodos públicos propagan errores y la página los convierte en ClientError', async () => {
  const fixture = await createFixture();
  const { default: filters } = await loadJavaScript('pages/gestionInvestigacion/areasConocimiento/areasConocimientoFilterComponent.js');
  assert.throws(() => filters.filterAreas({ dom: { searchInput: { value: null } } }, []), error => error.name === 'TypeError');

  const { default: list } = await loadJavaScript('pages/gestionInvestigacion/areasConocimiento/areasConocimientoListComponent.js');
  assert.throws(() => list.renderAreas({ dom: {} }, []), error => error.name === 'TypeError');

  const nativeError = new Error('No se pudo abrir el modal');
  fixture.dependencies.modalFactory.getOrCreateInstance = () => ({
    show() { throw nativeError; }, hide() {},
  });
  const received = [];
  const originalHandler = fixture.dependencies.handleError;
  fixture.dependencies.handleError = (error, options) => {
    received.push(error);
    return originalHandler(error, options);
  };
  const page = await loadModule();
  await page.init(fixture.dependencies);
  const result = (await fixture.nodes.get('button#createAreaButton').emit('click'))[0];
  assert.equal(result.reason, 'internal');
  assert.equal(received.length, 1);
  assert.equal(received[0].code, 'ClientError');
  assert.equal(received[0].cause, nativeError);
  assert.equal(fixture.calls.errors.length, 1);
});

test('el componente comunica un fallo asíncrono a onError y restaura el envío', async () => {
  const form = await loadModule('pages/gestionInvestigacion/areasConocimiento/areaConocimientoFormComponent.js');
  const fixture = await createFixture();
  const elements = {
    form: fixture.nodes.get('form#areaForm'),
    modalElement: fixture.nodes.get('#areaFormModal'),
    modalTitle: fixture.nodes.get('#areaFormModalTitle'),
    idInput: fixture.nodes.get('input#areaId'),
    nombreInput: fixture.nodes.get('input#areaNombre'),
    nombreFeedback: fixture.nodes.get('#areaNombreFeedback'),
    descripcionInput: fixture.nodes.get('textarea#areaDescripcion'),
    descripcionFeedback: fixture.nodes.get('#areaDescripcionFeedback'),
    saveButton: fixture.nodes.get('button#saveAreaButton'),
  };
  const original = new Error('Fallo asíncrono');
  const received = [];
  form.init(elements, fixture.dependencies, error => {
    received.push(error);
    return fixture.dependencies.handleError(error);
  }, async () => { throw original; });
  elements.nombreInput.value = 'Área';
  const result = (await elements.form.emit('submit'))[0];
  assert.equal(result.handled, true);
  assert.equal(received.length, 1);
  assert.equal(received[0].code, 'ClientError');
  assert.equal(received[0].cause, original);
  assert.equal(elements.saveButton.disabled, false);
  assert.equal(fixture.calls.errors.length, 1);
});

test('una excepción de inicialización del componente llega a la página como ClientError', async () => {
  const fixture = await createFixture();
  const original = new Error('Fallo de Bootstrap');
  fixture.dependencies.modalFactory.getOrCreateInstance = () => { throw original; };
  let received;
  const handleError = fixture.dependencies.handleError;
  fixture.dependencies.handleError = error => { received = error; return handleError(error); };
  const page = await loadModule();
  const result = await page.init(fixture.dependencies);
  assert.equal(result.handled, true);
  assert.equal(received.code, 'ClientError');
  assert.equal(received.cause, original);
  assert.equal(fixture.calls.reads, 0);
  assert.equal(fixture.calls.errors.length, 1);
});

test('un fallo de confirmación libera la eliminación y se atiende desde el evento de lista', async () => {
  const fixture = await createFixture();
  fixture.state.areas = [{ id: 1, nombre: 'Área' }];
  fixture.dependencies.alerts.confirm = async () => { throw new Error('Fallo de confirmación'); };
  const page = await loadModule();
  await page.init(fixture.dependencies);

  const failed = (await fixture.triggerAction(1, 'delete'))[0];
  assert.equal(failed.reason, 'internal');
  assert.equal(fixture.calls.errors.length, 1);
  assert.equal(fixture.calls.deletes.length, 0);

  fixture.dependencies.alerts.confirm = async () => true;
  const retried = (await fixture.triggerAction(1, 'delete'))[0];
  assert.equal(retried.success, true);
  assert.equal(fixture.calls.deletes.length, 1);
});

test('una respuesta inválida al recargar conserva los datos anteriores y el éxito del guardado', async () => {
  const fixture = await createFixture();
  fixture.state.areas = [{ id: 1, nombre: 'Área existente' }];
  const page = await loadModule();
  await page.init(fixture.dependencies);
  fixture.nodes.get('input#areaNombre').value = 'Área nueva';
  fixture.dependencies.service.getAll = async () => ({ formato: 'incorrecto' });

  const result = (await fixture.nodes.get('form#areaForm').emit('submit'))[0];
  assert.equal(result.success, true);
  assert.equal(result.reloaded, false);
  assert.equal(fixture.calls.errors.length, 1);
  assert.equal(fixture.calls.hidden, 1);
  await fixture.nodes.get('input#areaSearchInput').emit('input');
  assert.equal(fixture.calls.errors.length, 1);
  assert.equal(fixture.nodes.get('tbody#areasTableBody').children.length, 1);
});

test('un fallo de render al recargar no cambia un guardado correcto a guardado fallido', async () => {
  const fixture = await createFixture();
  const page = await loadModule();
  await page.init(fixture.dependencies);
  fixture.nodes.get('input#areaNombre').value = 'Área';
  fixture.nodes.get('tbody#areasTableBody').replaceChildren = () => { throw new Error('Fallo de render'); };
  const result = (await fixture.nodes.get('form#areaForm').emit('submit'))[0];
  assert.equal(result.success, true);
  assert.equal(result.reloaded, false);
  assert.equal(fixture.calls.creates.length, 1);
  assert.equal(fixture.calls.errors.length, 1);
});

test('una validación de campo desconocido se mantiene en el resumen aunque coincida con un nombre heredado', async () => {
  const fixture = await createFixture();
  const page = await loadModule();
  await page.init(fixture.dependencies);
  fixture.nodes.get('input#areaNombre').value = 'Área';
  fixture.state.failSave = true;
  fixture.state.saveError = {
    code: 'Validation', status: 400,
    validationErrors: { constructor: ['Revisa los datos enviados.'] },
  };
  await fixture.nodes.get('form#areaForm').emit('submit');
  assert.equal(fixture.calls.errors.length, 0);
  assert.equal(fixture.nodes.get('form#areaForm').querySelector('[data-validation-summary]').textContent, 'Revisa los datos enviados.');
});
