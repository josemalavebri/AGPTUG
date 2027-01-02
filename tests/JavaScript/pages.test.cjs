const test = require('node:test');

const assert = require('node:assert/strict');

const fs = require('node:fs');

const path = require('node:path');

const { loadJavaScript } = require('./helpers/moduleLoader.cjs');

const { ViewDocument, readView } = require('./helpers/viewDom.cjs');

const { pageFiles, createPageFixture, root, sample } = require('./helpers/pageFixture.cjs');
test('propuestas históricas muestra CD como Sí o No y conserva el valor desconocido', async () => {
  const { default: list } = await loadJavaScript('pages/herramientas/propuestasHistoricas/propuestasHistoricasListComponent.js');
  const dom = {
    container: { innerHTML: '', classList: { toggle() {} } },
    emptyState: { classList: { toggle() {} } },
  };
  const context = { dom };
  list.renderPropuestas(context, [{ ...sample, cd: '1' }, { ...sample, cd: '0' }, { ...sample, cd: null }]);
  assert.match(dom.container.innerHTML, /badge badge-success">Sí<\/span>/);
  assert.match(dom.container.innerHTML, /badge badge-secondary">No<\/span>/);
  assert.match(dom.container.innerHTML, /<td>—<\/td>/);
});
for (const file of pageFiles) {
  const name = path.basename(file, '.js');
  test(name + ': carga inicial sobre los parciales Razor reales', async () => { const fixture = await createPageFixture(file); assert.equal(fixture.result.success, true, JSON.stringify(fixture.errors)); assert.equal(fixture.errors.length, 0); });
  test(name + ': DOM ausente se rechaza antes de peticiones y eventos', async () => { const fixture = await createPageFixture(file, { rootDocument: new ViewDocument('') }); assert.equal(fixture.result.success, false); assert.equal(fixture.calls.length, 0); assert.equal(fixture.errors.length, 0); });
  if (name !== 'authPage') {
    test(name + ': un fallo de servicio se presenta una sola vez', async () => { const fixture = await createPageFixture(file, { failure: { code: 'Network', status: null, message: 'Detalle técnico' } }); assert.equal(fixture.result.success, false); assert.equal(fixture.result.handled, true); assert.equal(fixture.errors.length, 1); assert.equal(fixture.errors[0].message, 'Error de conexión con el servidor'); });
    test(name + ': renderiza registros de prueba', async () => { const fixture = await createPageFixture(file, { records: true }); assert.equal(fixture.result.success, true, JSON.stringify(fixture.errors)); assert.equal(fixture.errors.length, 0); });
  }
}

test('detallePropuestaPage: navega entre las fichas y sus versiones sin habilitar descargas', async () => {
  const fixture = await createPageFixture(pageFile('detallePropuestaPage'), { responses: {
    'services/gestionAcademica/propuestaService.js:getById': (id) => id === 1
      ? { ...sample, propuestaPilotoAntecedenteId: 2 }
      : { ...sample, id: 2, esPiloto: true, cicloAcademico: 'Ciclo de inicio de prueba',
          versiones: [{ numeroVersion: 1, titulo: 'Piloto de origen', alcance: 'Alcance del piloto' }] },
    'services/gestionAcademica/pilotoService.js:getDetail': {
      cicloInicio: 'Ciclo de inicio de prueba', estadoVigencia: 'Vigente', activo: false,
    },
  } });
  assert.equal(fixture.result.success, true);
  const principal = fixture.document.getElementById('detallePropuestaPrincipal');
  const antecedente = fixture.document.getElementById('detallePropuestaAntecedente');
  const heading = antecedente.querySelector('[data-ficha-encabezado]');
  assert.equal(principal.hidden, false);
  assert.equal(antecedente.hidden, true);
  assert.match(antecedente.textContent, /Ciclo de inicio de prueba.*Piloto de origen.*Alcance del piloto/s);
  assert.doesNotMatch(antecedente.textContent, /Inactivo|Descargar/);
  assert.equal(antecedente.querySelectorAll('button').length, 1);

  fixture.browser.location.hash = principal.querySelector('[data-ficha-enlace]').href;
  fixture.browser.dispatchEvent(new Event('hashchange'));
  assert.equal(principal.hidden, true);
  assert.equal(antecedente.hidden, false);
  assert.equal(fixture.document.activeElement, heading);

  fixture.browser.location.hash = antecedente.querySelector('[data-ficha-enlace]').href;
  fixture.browser.dispatchEvent(new Event('hashchange'));
  assert.equal(principal.hidden, false);
  assert.equal(antecedente.hidden, true);
  assert.equal(fixture.errors.length, 0);
});

test('detallePropuestaPage: rechaza una plantilla incompleta antes de consultar servicios', async () => {
  const document = readView('detallePropuestaPage');
  document.getElementById('app').dataset.propuestaId = '1';
  document.getElementById('detallePropuestaVersion').content.querySelector('[data-field="alcance"]').remove();

  const fixture = await createPageFixture(pageFile('detallePropuestaPage'), { rootDocument: document });

  assert.equal(fixture.result.reason, 'dom');
  assert.equal(fixture.calls.length, 0);
  assert.equal(fixture.errors.length, 0);
});

test('detallePropuestaPage: conserva la ficha principal si falla la consulta del antecedente', async () => {
  const fixture = await createPageFixture(pageFile('detallePropuestaPage'), {
    responses: {
      'services/gestionAcademica/propuestaService.js:getById': (id) => {
        if (id === 2) throw { code: 'Network' };
        return { ...sample, propuestaPilotoAntecedenteId: 2 };
      },
    },
  });

  assert.equal(fixture.result.success, true);
  assert.equal(fixture.document.getElementById('detallePropuestaPrincipal').hidden, false);
  assert.equal(fixture.document.getElementById('detallePropuestaAntecedente'), null);
  assert.match(fixture.document.getElementById('detallePropuestaEstado').textContent, /No se pudo cargar el piloto antecedente/);
  assert.equal(fixture.errors.length, 0);
});

test('todos los módulos de pages pueden importarse sin documento ni bootstrap global', async () => {
  const walk = dir => fs.readdirSync(dir, { withFileTypes: true }).flatMap(x => x.isDirectory() ? walk(path.join(dir, x.name)) : x.name.endsWith('.js') ? [path.join(dir, x.name)] : []);
  for (const file of walk(path.join(root, 'pages')))
    await loadJavaScript(path.relative(root, file));
});

test('usuarioFormValidation: reúne las reglas del alta sin depender del DOM', async () => {
  const { default: validation } = await loadJavaScript('pages/gestionUsuarios/usuarios/usuarioFormValidation.js');
  const errors = validation.validate({
    cedula: '123', nombres: 'José7', apellidos: 'Pérez',
    correoPersonal: 'correo-invalido', correoInstitucional: 'institucional-invalido',
    telefono: '123', carreraId: 0, rolesIds: [1, 1], password: 'abc'
  }, { requirePassword: true });
  assert.deepEqual(Object.keys(errors).sort(), [
    'cedula', 'nombres', 'correoPersonal', 'correoInstitucional',
    'telefono', 'carreraId', 'rolesIds', 'password'
  ].sort());
});

test('usuarioFormValidation: acepta nombres válidos y omite cédula y contraseña en edición', async () => {
  const { default: validation } = await loadJavaScript('pages/gestionUsuarios/usuarios/usuarioFormValidation.js');
  const errors = validation.validate({
    nombres: "María José", apellidos: "Pérez-Gómez", correoPersonal: 'persona@example.test',
    correoInstitucional: null, telefono: '0912345678', carreraId: 1, rolesIds: [1, 2]
  });
  assert.equal(Object.keys(errors).length, 0);
});

test('validadores de formularios: aplican reglas propias y comunes sin depender del DOM', async () => {
  const cases = [
    ['gestionAcademica/estudiantes/estudianteFormValidation.js', {
      cedula: '123', nombres: '', apellidos: 'Pérez', correoPersonal: 'mal',
      correoInstitucional: '', telefono: '123', carreraId: 0
    }, ['cedula', 'nombres', 'correoPersonal', 'correoInstitucional', 'telefono', 'carreraId']],
    ['gestionAcademica/ciclosAcademicos/cicloAcademicoFormValidation.js', {
      nombre: 'Ciclo', fechaInicio: '2026-12-31', fechaFin: '2026-01-01', estadoCicloId: 1
    }, ['fechaFin']],
    ['gestionUsuarios/perfilesDocentes/perfilDocenteFormValidation.js', {
      personaId: 0, tituloTercerNivel: '', tituloCuartoNivel: 'x'.repeat(201),
      tipoTrabajoTitulacionId: 0, areasConocimientoIds: []
    }, ['personaId', 'tituloTercerNivel', 'tituloCuartoNivel', 'tipoTrabajoTitulacionId', 'areasConocimientoIds']],
    ['gestionInvestigacion/lineasInvestigacion/sublineaInvestigacionFormValidation.js', {
      nombre: '', descripcion: 'x'.repeat(501), lineaInvestigacionId: 0
    }, ['nombre', 'descripcion', 'lineaInvestigacionId']],
    ['gestionAcademica/propuestas/propuestaFormValidation.js', {
      estudiantesIds: [1, 1], propuestaPilotoAntecedenteId: null, sublineaInvestigacionId: 0,
      tieneDocenteAuspiciante: true, docenteAuspicia: '', esProyectoFci: true,
      nombreFci: '', titulo: '', objetivoGeneral: '', objetivosEspecificos: '', alcance: '', documento: null
    }, ['estudiantesIds', 'sublineaInvestigacionId', 'docenteAuspicia', 'nombreFci', 'titulo', 'objetivoGeneral', 'objetivosEspecificos', 'alcance']]
  ];
  for (const [file, request, fields] of cases) {
    const { default: validation } = await loadJavaScript('pages/' + file);
    assert.deepEqual(Object.keys(validation.validate(request)).sort(), fields.sort(), file);
  }
});

test('propuestaFormValidation: rechaza números en el docente auspiciante', async () => {
  const { default: validation } = await loadJavaScript('pages/gestionAcademica/propuestas/propuestaFormValidation.js');
  const request = {
    estudiantesIds: [1], propuestaPilotoAntecedenteId: null, sublineaInvestigacionId: 1,
    tieneDocenteAuspiciante: true, docenteAuspicia: 'María Pérez', esProyectoFci: false,
    nombreFci: null, titulo: 'Propuesta', objetivoGeneral: 'Objetivo',
    objetivosEspecificos: 'Objetivos', alcance: 'Alcance', documento: null
  };
  assert.equal(Object.keys(validation.validate(request)).length, 0);
  for (const docenteAuspicia of ['María Pérez 2', 'María Pérez ٢'])
    assert.equal(validation.validate({ ...request, docenteAuspicia }).docenteAuspicia,
      'El nombre del docente auspiciante no puede contener números.');
});

test('formulario de propuesta: elimina números al escribir o pegar el docente auspiciante', async () => {
  const fixture = await createPageFixture(path.join(root, 'pages/gestionAcademica/propuestas/crearPropuestaPage.js'));
  assert.equal(fixture.result.success, true);
  const input = fixture.document.querySelector('#docenteAuspicia');
  input.value = 'María 2 Pérez ٢';
  await input.emit('input');
  assert.equal(input.value, 'María  Pérez ');
  input.value = 'Ana 3';
  await input.emit('change');
  assert.equal(input.value, 'Ana ');
});

test('formulario de propuesta: filtra sublíneas según la línea seleccionada', async () => {
  const responses = {
    'services/gestionInvestigacion/lineasInvestigacionService.js:getAll': [
      { id: 1, nombre: 'Línea A' }, { id: 2, nombre: 'Línea B' }
    ],
    'services/gestionInvestigacion/sublineasInvestigacionService.js:getAll': [
      { id: 11, nombre: 'Sublínea A', lineaInvestigacionId: 1 },
      { id: 22, nombre: 'Sublínea B', lineaInvestigacionId: 2 }
    ]
  };
  const fixture = await createPageFixture(pageFile('crearPropuestaPage'), { responses });
  const linea = fixture.document.getElementById('lineaInvestigacion');
  const sublinea = fixture.document.getElementById('sublineaInvestigacion');
  assert.equal(sublinea.disabled, true);
  linea.value = '1';
  await linea.emit('change');
  assert.equal(sublinea.disabled, false);
  assert.deepEqual(Array.from(sublinea.options, option => option.value), ['', '11']);
  sublinea.value = '11';
  linea.value = '2';
  await linea.emit('change');
  assert.equal(sublinea.value, '');
  assert.deepEqual(Array.from(sublinea.options, option => option.value), ['', '22']);
  linea.value = '';
  await linea.emit('change');
  assert.equal(sublinea.disabled, true);
});

test('editar propuesta: conserva la línea correspondiente a la sublínea actual', async () => {
  const responses = {
    'services/gestionInvestigacion/lineasInvestigacionService.js:getAll': [{ id: 2, nombre: 'Línea B' }],
    'services/gestionInvestigacion/sublineasInvestigacionService.js:getAll': [
      { id: 22, nombre: 'Sublínea B', lineaInvestigacionId: 2 }
    ],
    'services/gestionAcademica/propuestaService.js:getById': {
      ...sample, versionActual: { ...sample.versionActual, sublineaInvestigacionId: 22 }
    }
  };
  const fixture = await createPageFixture(pageFile('editarPropuestaPage'), { responses });
  assert.equal(fixture.document.getElementById('lineaInvestigacion').value, '2');
  assert.equal(fixture.document.getElementById('sublineaInvestigacion').value, '22');
});

test('perfilUsuarioFormValidation: valida confirmación y campos académicos solo cuando corresponden', async () => {
  const { default: validation } = await loadJavaScript('pages/gestionUsuarios/perfilUsuario/perfilUsuarioFormValidation.js');
  assert.deepEqual(Object.keys(validation.validatePassword({
    contrasenaActual: '', nuevaContrasena: 'abc', confirmarContrasena: 'distinta'
  })).sort(), ['contrasenaActual', 'nuevaContrasena', 'confirmarContrasena'].sort());
  const profile = {
    tienePerfilDocente: false, cedula: '0912345678', nombres: 'Ana', apellidos: 'Pérez',
    correoPersonal: 'ana@example.test', correoInstitucional: null, telefono: '0912345678',
    tituloTercerNivel: '', tituloCuartoNivel: null, tipoTrabajoTitulacionId: 0, areasConocimientoIds: []
  };
  assert.equal(Object.keys(validation.validateProfile(profile)).length, 0);
  assert.deepEqual(Object.keys(validation.validateProfile({ ...profile, tienePerfilDocente: true })).sort(),
    ['tituloTercerNivel', 'tipoTrabajoTitulacionId', 'areasConocimientoIds'].sort());
});

test('acceso y revisión: validan sus campos antes de enviar', async () => {
  const { default: auth } = await loadJavaScript('pages/auth/authFormValidation.js');
  assert.deepEqual(Object.keys(auth.validate({ identificador: '', password: '' })).sort(), ['identificador', 'password']);
  const { default: review } = await loadJavaScript('pages/revisionAcademica/revisiones/detalle/revisionDetalleFormValidation.js');
  assert.deepEqual(Object.keys(review.validateVersion({
    sublineaInvestigacionId: 0, titulo: '', objetivoGeneral: '', objetivosEspecificos: '', alcance: ''
  })).sort(), ['sublineaInvestigacionId', 'titulo', 'objetivoGeneral', 'objetivosEspecificos', 'alcance'].sort());
  assert.ok(review.validateObservation('x'.repeat(1001)));
  assert.equal(review.validateObservation('Observación válida'), null);
});

const formCases = [
  ['crearUsuarioPage', 'usuarioForm', 'usuarioService.js', 'create'],
  ['editarUsuarioPage', 'usuarioForm', 'usuarioService.js', 'update'],
  ['crearPerfilDocentePage', 'perfilDocenteForm', 'perfilDocenteService.js', 'create'],
  ['editarPerfilDocentePage', 'perfilDocenteForm', 'perfilDocenteService.js', 'update'],
  ['ciclosAcademicosPage', 'cicloForm', 'cicloAcademicoService.js', 'create'],
  ['estudiantesPage', 'estudianteForm', 'estudianteService.js', 'create'],
  ['crearPropuestaPage', 'propuestaForm', 'propuestaService.js', 'create'],
  ['editarPropuestaPage', 'propuestaForm', 'propuestaService.js', 'update'],
  ['authPage', 'loginForm', 'authService.js', 'login'],
  ['perfilUsuarioPage', 'formPerfilUsuario', 'perfilUsuarioService.js', 'updateProfile'],
  ['perfilUsuarioPage', 'formCambiarContrasena', 'perfilUsuarioService.js', 'updatePassword'],
  ['lineasInvestigacionPage', 'lineaForm', 'lineasInvestigacionService.js', 'create'],
  ['lineasInvestigacionPage', 'sublineaForm', 'sublineasInvestigacionService.js', 'create'],
];
for (const [name, formId, method] of [
  ['crearUsuarioPage', 'usuarioForm', 'create'],
  ['estudiantesPage', 'estudianteForm', 'create']
]) {
  test(name + ': envía correo personal y estudiantil por separado', async () => {
    const fixture = await createPageFixture(pageFile(name));
    const form = fixture.document.getElementById(formId);
    fillForm(form, fixture.document);
    await form.emit('submit');
    const write = fixture.calls.find(call => call.method === method);
    assert.ok(write);
    assert.equal(write.args[0].correoPersonal, 'prueba@example.test');
    assert.equal(write.args[0].correoInstitucional, 'prueba@example.test');
  });
}
function fillForm(form, document) {
  const estudiante = form.querySelector('#estudiante1');
  if (estudiante && !estudiante.dataset.selectionId) {
    estudiante.dataset.selectionId = '1';
    estudiante.value = 'Persona Prueba';
  }
  for (const input of form.elements) {
    if (input.tagName === 'BUTTON' || input.getAttribute('readonly') != null)
      continue;
    const type = input.getAttribute('type');
    if (type === 'hidden')
      continue;
    if (input.tagName === 'SELECT') {
      let option = input.options.find(x => x.value === '1');
      if (!option) {
        option = document.createElement('option');
        option.value = '1';
        option.textContent = 'Prueba';
        input.appendChild(option);
      }
      input.value = input.id === 'estudiante2' ? '' : '1';
      continue;
    }
    if (type === 'checkbox')
      continue;
    const key = (input.id ?? '').toLowerCase();
    input.value = type === 'date' ? (key.includes('fin') ? '2026-12-31' : '2026-01-01') : key.includes('correo') ? 'prueba@example.test' : key.includes('cedula') ? '0102030405' : key.includes('telefono') ? '0999999999' : key.includes('contrasena') ? 'Prueba2026!' : 'Prueba';
  }
}
async function selectDocente(fixture) {
  await fixture.document.getElementById('buscarPersonaButton').emit('click');
  await fixture.document.getElementById('usuarioSearchResults').children[0].emit('click');
}
for (const prefijo of ['linea', 'sublinea']) {
  test("lineasInvestigacionPage: exige descripción en " + prefijo, async () => {
    const fixture = await createPageFixture(pageFile('lineasInvestigacionPage'));
    const form = fixture.document.getElementById(prefijo + 'Form');
    const descripcion = fixture.document.getElementById(prefijo + 'Descripcion');
    fillForm(form, fixture.document);
    descripcion.value = '   ';

    await form.emit('submit');

    assert.ok(descripcion.classList.contains('is-invalid'));
    assert.ok(!fixture.calls.some(call => call.method === 'create'));

    descripcion.value = '  Descripción de prueba  ';
    await form.emit('submit');

    const write = fixture.calls.find(call => call.method === 'create');
    assert.equal(write?.args[0].descripcion, 'Descripción de prueba');
  });
}

for (const [name, formId, serviceName, method] of formCases) {
  test(name + ': validación del servidor queda en el formulario y permite reintentar', async () => {
    const file = pageFiles.find(x => path.basename(x, '.js') === name);
    const service = fs.readdirSync(path.join(root, 'services'), { recursive: true }).find(x => String(x).replaceAll('\\', '/').endsWith('/' + serviceName));
    const key = 'services/' + String(service).replaceAll('\\', '/') + ':' + method;
    const failure = { code: 'Validation', status: 400, validationErrors: { nombre: ['Revisa los datos enviados.'] } };
    const responses = { [key]: () => { throw failure; } };
    if (name === 'crearPerfilDocentePage')
      responses['services/gestionUsuarios/perfilDocenteService.js:getPersonasDisponibles'] = [sample];
    const fixture = await createPageFixture(file, { responses });
    assert.equal(fixture.result.success, true, JSON.stringify(fixture.errors));
    const form = fixture.document.getElementById(formId);
    assert.ok(form, 'Formulario ausente: ' + formId);
    fillForm(form, fixture.document);
    if (name === 'crearPerfilDocentePage') await selectDocente(fixture);
    await form.emit('submit');
    const writes = fixture.calls.filter(call => call.method === method);
    assert.equal(writes.length, 1, JSON.stringify({ calls: fixture.calls.map(x => x.method), text: form.textContent.slice(-300) }));
    assert.equal(fixture.errors.length, 0, JSON.stringify(fixture.errors));
    assert.ok(form.querySelector('[data-validation-summary]') || form.querySelector('.is-invalid'), 'Falta validación en el formulario');
    responses[key] = async () => undefined;
    await form.emit('submit');
    assert.equal(fixture.calls.filter(call => call.method === method).length, 2);
  });
}
for (const [name, formId, serviceName, method] of formCases) {
  test(name + ': bloquea envíos simultáneos y libera el formulario al terminar', async () => {
    const file = pageFiles.find(x => path.basename(x, '.js') === name);
    const service = fs.readdirSync(path.join(root, 'services'), { recursive: true }).find(x => String(x).replaceAll('\\', '/').endsWith('/' + serviceName));
    const key = 'services/' + String(service).replaceAll('\\', '/') + ':' + method;
    let finish;
    const responses = { [key]: () => new Promise(resolve => { finish = resolve; }) };
    if (name === 'crearPerfilDocentePage')
      responses['services/gestionUsuarios/perfilDocenteService.js:getPersonasDisponibles'] = [sample];
    const fixture = await createPageFixture(file, { responses });
    const form = fixture.document.getElementById(formId);
    fillForm(form, fixture.document);
    if (name === 'crearPerfilDocentePage') await selectDocente(fixture);
    const pending = form.emit('submit');
    assert.equal(typeof finish, 'function');
    const blocked = (await form.emit('submit'))[0];
    assert.equal(blocked.reason, 'busy');
    assert.equal(fixture.calls.filter(call => call.method === method).length, 1);
    finish();
    await pending;
    assert.equal(fixture.errors.length, 0);
  });
}
for (const [name, formId, serviceName] of [['ciclosAcademicosPage', 'cicloForm', 'cicloAcademicoService.js'], ['estudiantesPage', 'estudianteForm', 'estudianteService.js']]) {
  test(name + ': un guardado correcto conserva éxito si falla la recarga', async () => {
    const file = pageFiles.find(x => path.basename(x, '.js') === name);
    const service = fs.readdirSync(path.join(root, 'services'), { recursive: true }).find(x => String(x).replaceAll('\\', '/').endsWith('/' + serviceName));
    const responses = {};
    const fixture = await createPageFixture(file, { responses });
    const form = fixture.document.getElementById(formId);
    fillForm(form, fixture.document);
    responses['services/' + String(service).replaceAll('\\', '/') + ':getAll'] = () => { throw { code: 'Network', status: null }; };
    const result = (await form.emit('submit'))[0];
    assert.equal(result.success, true);
    assert.equal(result.reloaded, false);
    assert.equal(fixture.calls.filter(call => call.method === 'create').length, 1);
    assert.equal(fixture.errors.length, 1);
  });
}

const pageFile = name => pageFiles.find(file => path.basename(file, '.js') === name);
function fakeTimers() {
  const tasks = new Map();
  let id = 0;
  return { runtime: { setTimeout(callback) { tasks.set(++id, callback); return id; }, clearTimeout(id) { tasks.delete(id); } }, async flush() { const callbacks = [...tasks.values()]; tasks.clear(); return Promise.all(callbacks.map(callback => callback())); } };
}
for (const [name, id] of [['estudiantesPage', 'saveEstudianteButton'], ['crearPropuestaPage', 'buscarEstudiante'], ['lineasInvestigacionPage', 'sublineaRowTemplate']]) {
  test(name + ': rechaza DOM incompleto de componentes hijos antes de registrar eventos', async () => {
    const document = readView(name);
    document.getElementById(id).remove();
    const fixture = await createPageFixture(pageFile(name), { rootDocument: document });
    assert.equal(fixture.result.success, false);
    assert.equal(fixture.result.reason, 'dom');
    assert.equal(fixture.calls.length, 0);
    assert.equal(fixture.errors.length, 0);
    assert.equal(document.querySelectorAll('*').reduce((count, element) => count + [...element.listeners.values()].flat().length, 0), 0);
  });
}

test('estudiantesPage: un fallo de inicialización muestra solo el mensaje genérico', async () => {
  const fixture = await createPageFixture(pageFile('estudiantesPage'), { dependencies: { bootstrap: {} } });
  assert.equal(fixture.result.success, false);
  assert.equal(fixture.result.handled, true);
  assert.equal(fixture.calls.length, 0);
  assert.equal(fixture.errors.length, 1);
  assert.equal(fixture.errors[0].message, 'Ha ocurrido un error inesperado');
});
for (const obsoleteFails of [false, true]) {
  test('propuestasHistoricasPage: descarta ' + (obsoleteFails ? 'el error' : 'la respuesta') + ' de una petición anterior', async () => {
    const responses = {}, fixture = await createPageFixture(pageFile('propuestasHistoricasPage'), { responses });
    const pending = [];
    responses['services/herramientas/propuestasHistoricasService.js:getAll'] = () => new Promise((resolve, reject) => pending.push({ resolve, reject }));
    const select = fixture.document.querySelector('[data-pagination-size]');
    select.value = '20';
    const first = select.emit('change');
    select.value = '50';
    const second = select.emit('change');
    assert.equal(pending.length, 2);
    pending[1].resolve({ items: [{ ...sample, titulo: 'Resultado vigente' }], page: 1, pageSize: 50, totalRecords: 1, totalPages: 1 });
    await second;
    if (obsoleteFails)
      pending[0].reject({ code: 'Network' });
    else
      pending[0].resolve({ items: [{ ...sample, titulo: 'Resultado obsoleto' }], page: 1, pageSize: 20, totalRecords: 1, totalPages: 1 });
    await first;
    const text = fixture.document.getElementById('propuestasHistoricasContainer').textContent;
    assert.ok(text.includes('Resultado vigente'));
    assert.ok(!text.includes('Resultado obsoleto'));
    assert.equal(fixture.errors.length, 0);
  });
}
for (const [kind, buttonId, inputId, resultsId, selectId, service] of [
  ['estudiante', '[data-estudiante-target="estudiante1"]', 'buscarEstudiante', 'estudianteSearchResults', 'estudiante1', 'estudianteService.js'],
  ['piloto', '#buscarPilotoButton', 'buscarPiloto', 'pilotoSearchResults', 'pilotoAnterior', 'pilotoService.js']
]) {
  test('selector de ' + kind + ': busca y entrega el registro elegido al formulario', async () => {
    const timer = fakeTimers(), responses = {}, fixture = await createPageFixture(pageFile('crearPropuestaPage'), { responses, runtime: timer.runtime });
    const key = 'services/gestionAcademica/' + service + ':' + (kind === 'estudiante' ? 'getParaSelector' : 'getAll');
    responses[key] = [{ ...sample, id: 4, titulo: 'Piloto elegido', estadoVigencia: 'Vigente', nombres: 'Estudiante', apellidos: 'Elegido' }];
    await fixture.document.querySelector(buttonId).emit('click');
    const input = fixture.document.getElementById(inputId);
    input.value = 'Elegido';
    await input.emit('input');
    await timer.flush();
    const button = fixture.document.getElementById(resultsId).querySelector('button');
    assert.ok(button, 'Falta resultado de búsqueda');
    await button.emit('click');
    const field = fixture.document.getElementById(selectId);
    assert.equal(field.tagName, 'INPUT');
    assert.notEqual(field.getAttribute('readonly'), null);
    assert.equal(field.dataset.selectionId, '4');
    assert.match(field.value, /elegido/i);
    if (kind === 'piloto') {
      await fixture.document.getElementById('quitarPilotoButton').emit('click');
      assert.equal(field.dataset.selectionId, '');
      assert.equal(field.value, '');
    }
    assert.equal(fixture.errors.length, 0);
  });
  test('selector de ' + kind + ': descarta errores anteriores al cierre del modal', async () => {
    const timer = fakeTimers(), responses = {}, fixture = await createPageFixture(pageFile('crearPropuestaPage'), { responses, runtime: timer.runtime });
    let rejectRequest;
    let requests = 0;
    responses['services/gestionAcademica/' + service + ':' + (kind === 'estudiante' ? 'getParaSelector' : 'getAll')] = () => {
      if (++requests === 1) return [];
      return new Promise((_resolve, reject) => { rejectRequest = reject; });
    };
    await fixture.document.querySelector(buttonId).emit('click');
    const input = fixture.document.getElementById(inputId);
    input.value = 'Prueba';
    await input.emit('input');
    const pending = timer.flush();
    await fixture.document.getElementById(kind === 'estudiante' ? 'estudianteSelectorModal' : 'pilotoSelectorModal').emit('hidden.bs.modal');
    rejectRequest({ code: 'Network' });
    await pending;
    assert.equal(fixture.errors.length, 0);
  });
}

test('selector de estudiante: al abrir y limpiar muestra primero los registros recientes', async () => {
  const service = 'services/gestionAcademica/estudianteService.js';
  const responses = { [service + ':getParaSelector']: [{ ...sample, id: 9, nombres: 'Estudiante', apellidos: 'Reciente' }] };
  const fixture = await createPageFixture(pageFile('crearPropuestaPage'), { responses });
  const results = fixture.document.getElementById('estudianteSearchResults');
  await fixture.document.querySelector('[data-estudiante-target="estudiante1"]').emit('click');
  const initialCall = fixture.calls.filter(call => call.service === service && call.method === 'getParaSelector').at(-1);
  assert.equal(initialCall.args[0], '');
  assert.ok(results.querySelector('button'));
  const searchInput = fixture.document.getElementById('buscarEstudiante');
  searchInput.value = 'Ana';
  await fixture.document.getElementById('limpiarBusquedaEstudiante').emit('click');
  assert.equal(searchInput.value, '');
  const clearCall = fixture.calls.filter(call => call.service === service && call.method === 'getParaSelector').at(-1);
  assert.equal(clearCall.args[0], '');
  assert.ok(results.querySelector('button'));
});

test('estudianteService: el selector envía el término a su endpoint específico', async () => {
  const calls = [];
  const { default: service } = await loadJavaScript('services/gestionAcademica/estudianteService.js', {
    stubs: { 'infrastructure/apiClient.js': { default: {
      getParams: async (route, params) => {
        calls.push({ route, params });
        return { data: [] };
      }
    } } }
  });
  assert.equal((await service.getParaSelector('Ana')).length, 0);
  assert.equal(calls[0].route, '/Estudiantes/selector');
  assert.equal(calls[0].params.buscar, 'Ana');
});

test('crearPropuestaPage: un piloto nuevo no envía un antecedente seleccionado', async () => {
  const fixture = await createPageFixture(pageFile('crearPropuestaPage'));
  const form = fixture.document.getElementById('propuestaForm');
  fillForm(form, fixture.document);
  const antecedente = fixture.document.getElementById('pilotoAnterior');
  antecedente.dataset.selectionId = '1';
  antecedente.value = 'Piloto previo';
  const esPiloto = fixture.document.getElementById('esPiloto');
  esPiloto.checked = true;
  await esPiloto.emit('change');
  assert.equal(antecedente.value, '');
  assert.equal(antecedente.dataset.selectionId, '');
  assert.equal(antecedente.disabled, true);
  assert.equal(fixture.document.getElementById('buscarPilotoButton').disabled, true);
  await form.emit('submit');
  const write = fixture.calls.find(call => call.method === 'create');
  assert.equal(write.args[0].esPiloto, true);
  assert.equal(write.args[0].propuestaPilotoAntecedenteId, null);
});

test('editarPropuestaPage: muestra los participantes activos sin consultar el catálogo', async () => {
  const fixture = await createPageFixture(pageFile('editarPropuestaPage'), { responses: {
    'services/gestionAcademica/propuestaService.js:getById': {
      ...sample, participantes: [{ estudianteId: 4 }, { estudianteId: 5 }]
    },
    'services/gestionAcademica/estudianteService.js:getById': (id) => ({
      ...sample, id, activo: id === 4
    })
  } });
  assert.equal(fixture.result.success, true);
  assert.equal(fixture.document.getElementById('estudiante1').value, 'Persona Prueba - 0000000000');
  assert.equal(fixture.document.getElementById('estudiante1').dataset.selectionId, '4');
  assert.equal(fixture.document.getElementById('estudiante2').value, '');
  assert.deepEqual(fixture.calls.filter(call => call.service.endsWith('/estudianteService.js'))
    .map(call => [call.method, ...call.args]), [['getById', 4], ['getById', 5]]);
});

test('editarPropuestaPage: distingue piloto propio de antecedente y bloquea ambos campos', async () => {
  const responses = {
    'services/gestionAcademica/propuestaService.js:getById': { ...sample, esPiloto: false, propuestaPilotoAntecedenteId: 4 },
    'services/gestionAcademica/pilotoService.js:getDetail': { id: 4, activo: true },
  };
  const fixture = await createPageFixture(pageFile('editarPropuestaPage'), { responses });
  assert.equal(fixture.result.success, true);
  assert.equal(fixture.document.getElementById('esPiloto').checked, false);
  assert.equal(fixture.document.getElementById('esPiloto').disabled, true);
  assert.equal(fixture.document.getElementById('pilotoAnterior').value, 'Piloto #4');
  assert.equal(fixture.document.getElementById('pilotoAnterior').dataset.selectionId, '4');
  assert.equal(fixture.document.getElementById('pilotoAnterior').disabled, true);
});

test('editarPropuestaPage: no muestra un antecedente inactivo y bloquea el guardado', async () => {
  const responses = {
    'services/gestionAcademica/propuestaService.js:getById': { ...sample, esPiloto: false, propuestaPilotoAntecedenteId: 4 },
    'services/gestionAcademica/pilotoService.js:getDetail': () => null,
  };
  const fixture = await createPageFixture(pageFile('editarPropuestaPage'), { responses });
  assert.equal(fixture.result.success, true);
  assert.equal(fixture.document.getElementById('pilotoAnterior').value, '');
  assert.equal(fixture.document.getElementById('guardarPropuestaButton').disabled, true);
});

test('editarPropuestaPage: muestra el indicador de piloto devuelto por la API', async () => {
  const responses = { 'services/gestionAcademica/propuestaService.js:getById': { ...sample, esPiloto: true, propuestaPilotoAntecedenteId: null } };
  const fixture = await createPageFixture(pageFile('editarPropuestaPage'), { responses });
  assert.equal(fixture.result.success, true);
  assert.equal(fixture.document.getElementById('esPiloto').checked, true);
  assert.equal(fixture.document.getElementById('esPiloto').disabled, true);
  assert.equal(fixture.document.getElementById('pilotoAnterior').value, '');
});

test('editarPropuestaPage: bloquea el guardado después de dos versiones', async () => {
  const responses = { 'services/gestionAcademica/propuestaService.js:getById': {
    ...sample, versionActual: { ...sample.versionActual, numeroVersion: 2 }
  } };
  const fixture = await createPageFixture(pageFile('editarPropuestaPage'), { responses });
  const button = fixture.document.getElementById('guardarPropuestaButton');
  assert.equal(button.disabled, true);
  await fixture.document.getElementById('propuestaForm').emit('submit');
  assert.equal(fixture.calls.some(call => call.method === 'update'), false);
});

test('líneas: la consulta de sublíneas se reutiliza y un fallo permite reintentar', async () => {
  const responses = {}, fixture = await createPageFixture(pageFile('lineasInvestigacionPage'), { responses, records: true });
  const table = fixture.document.getElementById('lineasTableBody');
  const button = table.querySelector('[data-action="toggle-sublineas"]');
  const key = 'services/gestionInvestigacion/sublineasInvestigacionService.js:getByLineaId';
  responses[key] = () => { throw { code: 'Network' }; };
  await table.emit('click', { target: button });
  assert.equal(fixture.errors.length, 1);
  await table.emit('click', { target: button });
  responses[key] = [];
  await table.emit('click', { target: button });
  await table.emit('click', { target: button });
  await table.emit('click', { target: button });
  assert.equal(fixture.calls.filter(call => call.method === 'getByLineaId').length, 2);
  assert.equal(fixture.errors.length, 1);
});

test('propuestas: elimina una fila y libera el bloqueo de eliminación', async () => {
  const fixture = await createPageFixture(pageFile('propuestasPage'), { records: true });
  const container = fixture.document.getElementById('propuestasContainer');
  const button = container.querySelector('[data-action="delete"]');
  assert.ok(button);
  await container.emit('click', { target: button });
  assert.equal(fixture.calls.filter(call => call.method === 'delete').length, 1);
  assert.equal(fixture.errors.length, 0);
  assert.equal(container.querySelector('[data-action="delete"]'), null);
});

test('propuestas: filtra por antecedente y Limpiar restaura ambas opciones', async () => {
  const responses = {
    'services/gestionAcademica/propuestaService.js:getAll': [
      { ...sample, id: 1, tieneAntecedentePiloto: true, vigente: true },
      { ...sample, id: 2, tieneAntecedentePiloto: false, vigente: false }
    ]
  };
  const fixture = await createPageFixture(pageFile('propuestasPage'), { responses });
  const document = fixture.document;
  const container = document.getElementById('propuestasContainer');
  const antecedente = document.getElementById('antecedenteFilter');
  const vigencia = document.getElementById('vigenciaFilter');
  const ids = () => container.querySelectorAll('.propuesta-item').map(item => item.dataset.propuestaId);
  assert.deepEqual(ids(), [1, 2]);
  antecedente.value = 'true';
  await antecedente.emit('change');
  assert.deepEqual(ids(), [1]);
  antecedente.value = 'false';
  await antecedente.emit('change');
  assert.deepEqual(ids(), [2]);
  vigencia.value = 'true';
  await vigencia.emit('change');
  assert.deepEqual(ids(), []);
  await document.getElementById('resetFiltersButton').emit('click');
  assert.equal(antecedente.value, '');
  assert.equal(vigencia.value, '');
  assert.deepEqual(ids(), [1, 2]);
});

test('editarUsuarioPage: funciona sin el campo de contraseña que Razor omite en edición', async () => {
  const document = readView('editarUsuarioPage');
  document.getElementById('passwordGroup').remove();
  const fixture = await createPageFixture(pageFile('editarUsuarioPage'), { rootDocument: document });
  assert.equal(fixture.result.success, true);
  const form = document.getElementById('usuarioForm');
  fillForm(form, document);
  await form.emit('submit');
  const write = fixture.calls.find(call => call.method === 'update');
  assert.ok(write);
  assert.equal(Object.hasOwn(write.args[1], 'password'), false);
  assert.equal(Object.hasOwn(write.args[1], 'cedula'), false);
  assert.equal(Object.hasOwn(write.args[1], 'activo'), false);
  assert.equal(document.getElementById('cedulaInput').readOnly, true);
  assert.equal(fixture.errors.length, 0);
});

test('crearUsuarioPage: muestra cédula y correos repetidos junto a cada campo', async () => {
  const fixture = await createPageFixture(pageFile('crearUsuarioPage'), {
    responses: { 'services/gestionUsuarios/usuarioService.js:create': () => {
      throw { code: 'Validation', status: 400, validationErrors: {
        cedula: ['La cédula ya está registrada.'],
        correoPersonal: ['El correo personal ya está registrado.'],
        correoInstitucional: ['El correo institucional ya está registrado.']
      } };
    } }
  });
  const form = fixture.document.getElementById('usuarioForm');
  fillForm(form, fixture.document);
  await form.emit('submit');
  for (const id of ['cedulaInput', 'correoInput', 'correoInstitucionalInput'])
    assert.equal(fixture.document.getElementById(id).classList.contains('is-invalid'), true);
  assert.equal(fixture.document.getElementById('nombresInput').classList.contains('is-valid'), true);
  assert.equal(fixture.document.getElementById('apellidosInput').classList.contains('is-valid'), true);
  const cedula = fixture.document.getElementById('cedulaInput');
  cedula.value = '0912345678';
  await cedula.emit('input');
  assert.equal(cedula.classList.contains('is-invalid'), false);
  assert.equal(cedula.classList.contains('is-valid'), true);
  assert.equal(fixture.errors.length, 0);
  assert.equal(fixture.successes.length, 0);
});

test('crearUsuarioPage: muestra un visto verde al corregir el campo y filtra caracteres', async () => {
  const fixture = await createPageFixture(pageFile('crearUsuarioPage'), {
    responses: { 'services/gestionUsuarios/usuarioService.js:create': (request) => {
      if (!request.nombres)
        throw { code: 'Validation', status: 400, validationErrors: { nombres: ['Los nombres son obligatorios.'] } };
      return sample;
    } }
  });
  const document = fixture.document;
  const form = document.getElementById('usuarioForm');
  fillForm(form, document);
  const nombres = document.getElementById('nombresInput');
  const apellidos = document.getElementById('apellidosInput');
  const cedula = document.getElementById('cedulaInput');
  const telefono = document.getElementById('telefonoInput');
  nombres.value = '';
  await form.emit('submit');
  assert.equal(nombres.classList.contains('is-invalid'), true);
  assert.equal(apellidos.classList.contains('is-valid'), true);

  nombres.value = 'José 1234';
  await nombres.emit('input');
  assert.equal(nombres.value, 'José ');
  assert.equal(nombres.classList.contains('is-invalid'), false);
  assert.equal(nombres.classList.contains('is-valid'), true);
  apellidos.value = 'Pérez7';
  await apellidos.emit('input');
  assert.equal(apellidos.value, 'Pérez');
  cedula.value = '09A12345678';
  await cedula.emit('input');
  assert.equal(cedula.value, '0912345678');
  telefono.value = '09B12345678';
  await telefono.emit('input');
  assert.equal(telefono.value, '0912345678');
  await form.emit('submit');
  assert.equal(nombres.classList.contains('is-valid'), true);
  assert.equal(fixture.calls.filter(call => call.method === 'create').length, 2);
});

test('crearUsuarioPage: valida cada campo mientras se edita y marca los valores correctos', async () => {
  const fixture = await createPageFixture(pageFile('crearUsuarioPage'));
  const document = fixture.document;
  const form = document.getElementById('usuarioForm');
  fillForm(form, document);

  for (const [id, invalidValue, validValue, event] of [
    ['correoInput', 'correo-invalido', 'persona@example.test', 'input'],
    ['telefonoInput', '123', '0912345678', 'input'],
    ['cedulaInput', '123', '0912345678', 'input'],
    ['contrasenaInput', 'abc', 'Prueba2026!', 'input'],
    ['carreraSelect', '0', '1', 'change']
  ]) {
    const input = document.getElementById(id);
    input.value = invalidValue;
    await input.emit(event);
    assert.equal(input.classList.contains('is-invalid'), true, id);
    input.value = validValue;
    await input.emit(event);
    assert.equal(input.classList.contains('is-invalid'), false, id);
    assert.equal(input.classList.contains('is-valid'), true, id);
  }
  const optionalEmail = document.getElementById('correoInstitucionalInput');
  optionalEmail.value = '';
  await optionalEmail.emit('input');
  assert.equal(optionalEmail.classList.contains('is-invalid'), false);
  assert.equal(optionalEmail.classList.contains('is-valid'), false);
  assert.equal(fixture.calls.filter(call => call.method === 'create').length, 0);
});

test('crearUsuarioPage: reúne errores obligatorios y duplicados en un envío', async () => {
  const fixture = await createPageFixture(pageFile('crearUsuarioPage'), {
    responses: { 'services/gestionUsuarios/usuarioService.js:create': () => {
      throw { code: 'Validation', status: 400, validationErrors: {
        nombres: ['Los nombres son obligatorios.'],
        correoPersonal: ['El correo personal ya está registrado.'],
        telefono: ['El teléfono debe contener exactamente 10 dígitos.']
      } };
    } }
  });
  const document = fixture.document;
  const form = document.getElementById('usuarioForm');
  fillForm(form, document);
  document.getElementById('nombresInput').value = '';
  document.getElementById('telefonoInput').value = '123';
  await form.emit('submit');
  assert.equal(fixture.calls.filter(call => call.method === 'create').length, 1);
  for (const id of ['nombresInput', 'correoInput', 'telefonoInput'])
    assert.equal(document.getElementById(id).classList.contains('is-invalid'), true);
  assert.equal(fixture.errors.length, 0);
});

test('estudiantesPage: valida cédula y correo al editar y marca su corrección', async () => {
  const fixture = await createPageFixture(pageFile('estudiantesPage'));
  const document = fixture.document;
  const cedula = document.getElementById('estudianteCedula');
  const correo = document.getElementById('estudianteCorreoPersonal');
  assert.ok(cedula && correo);
  cedula.value = '12A';
  await cedula.emit('input');
  assert.equal(cedula.value, '12');
  assert.equal(cedula.classList.contains('is-invalid'), true);
  cedula.value = '0912345678';
  await cedula.emit('input');
  assert.equal(cedula.classList.contains('is-valid'), true);
  correo.value = 'mal';
  await correo.emit('input');
  assert.equal(correo.classList.contains('is-invalid'), true);
  correo.value = 'persona@example.test';
  await correo.emit('input');
  assert.equal(correo.classList.contains('is-valid'), true);
});

test('ciclos: valida fechas al editar y muestra el visto solo con datos correctos', async () => {
  const ciclos = await createPageFixture(pageFile('ciclosAcademicosPage'));
  const inicio = ciclos.document.getElementById('fechaInicioInput');
  const fin = ciclos.document.getElementById('fechaFinInput');
  inicio.value = '2026-12-31';
  fin.value = '2026-01-01';
  await fin.emit('change');
  assert.equal(fin.classList.contains('is-invalid'), true);
  fin.value = '2027-01-01';
  await fin.emit('change');
  assert.equal(fin.classList.contains('is-valid'), true);
});

test('líneas y sublíneas: muestran errores y vistos al editar sus campos', async () => {
  const fixture = await createPageFixture(pageFile('lineasInvestigacionPage'));
  const linea = fixture.document.getElementById('lineaNombre');
  linea.value = '';
  await linea.emit('input');
  assert.equal(linea.classList.contains('is-invalid'), true);
  linea.value = 'Investigación aplicada';
  await linea.emit('input');
  assert.equal(linea.classList.contains('is-valid'), true);

  const sublinea = fixture.document.getElementById('sublineaNombre');
  sublinea.value = '';
  await sublinea.emit('input');
  assert.equal(sublinea.classList.contains('is-invalid'), true);
  sublinea.value = 'Sistemas';
  await sublinea.emit('input');
  assert.equal(sublinea.classList.contains('is-valid'), true);
});

test('perfil docente y propuesta: muestran errores condicionales mientras se edita', async () => {
  const perfil = await createPageFixture(pageFile('crearPerfilDocentePage'));
  const titulo = perfil.document.getElementById('tituloTercerNivelInput');
  titulo.value = '';
  await titulo.emit('input');
  assert.equal(titulo.classList.contains('is-invalid'), true);
  titulo.value = 'Licenciatura';
  await titulo.emit('input');
  assert.equal(titulo.classList.contains('is-valid'), true);

  const propuesta = await createPageFixture(pageFile('crearPropuestaPage'));
  const tituloPropuesta = propuesta.document.getElementById('propuestaTitulo');
  tituloPropuesta.value = '';
  await tituloPropuesta.emit('input');
  assert.equal(tituloPropuesta.classList.contains('is-invalid'), true);
  tituloPropuesta.value = 'Tema de investigación';
  await tituloPropuesta.emit('input');
  assert.equal(tituloPropuesta.classList.contains('is-valid'), true);
  const esFci = propuesta.document.getElementById('esProyectoFci');
  const nombreFci = propuesta.document.getElementById('nombreFci');
  esFci.checked = true;
  await esFci.emit('change');
  assert.equal(nombreFci.classList.contains('is-invalid'), true);
  nombreFci.value = 'Proyecto';
  await nombreFci.emit('input');
  assert.equal(nombreFci.classList.contains('is-valid'), true);
});

test('acceso y perfil de usuario: validan campos comunes mientras se escribe', async () => {
  const auth = await createPageFixture(pageFile('authPage'));
  const identificador = auth.document.getElementById('correo');
  identificador.value = '';
  await identificador.emit('input');
  assert.equal(identificador.classList.contains('is-invalid'), true);
  identificador.value = '0912345678';
  await identificador.emit('input');
  assert.equal(identificador.classList.contains('is-valid'), false);
  assert.equal(identificador.classList.contains('is-invalid'), false);

  const perfil = await createPageFixture(pageFile('perfilUsuarioPage'));
  const nombres = perfil.document.getElementById('nombres');
  nombres.value = '123';
  await nombres.emit('input');
  assert.equal(nombres.value, '');
  assert.equal(nombres.classList.contains('is-invalid'), true);
  nombres.value = 'María';
  await nombres.emit('input');
  assert.equal(nombres.classList.contains('is-valid'), true);
});

test('authPage: contraseña incorrecta se muestra bajo su campo sin alerta', async () => {
  const fixture = await createPageFixture(pageFile('authPage'), {
    responses: {
      'services/auth/authService.js:login': () => {
        throw { status: 401, code: 'InvalidCredentials' };
      }
    }
  });
  const form = fixture.document.getElementById('loginForm');
  const identificador = fixture.document.getElementById('correo');
  const password = fixture.document.getElementById('password');
  identificador.value = 'ausente@example.test';
  password.value = 'clave-de-prueba';

  await form.emit('submit');

  assert.equal(identificador.classList.contains('is-invalid'), false);
  assert.equal(password.classList.contains('is-invalid'), true);
  assert.equal(identificador.parentElement.nextElementSibling.textContent, '');
  assert.equal(password.parentElement.nextElementSibling.textContent, 'La contraseña no es correcta');
  assert.equal(fixture.errors.length, 0);
  await password.emit('input');
  assert.equal(password.classList.contains('is-invalid'), false);
});

test('authPage: cuenta ausente se muestra bajo el identificador sin alerta', async () => {
  const fixture = await createPageFixture(pageFile('authPage'), {
    responses: {
      'services/auth/authService.js:login': () => {
        throw { status: 401, code: 'AccountNotFound' };
      }
    }
  });
  const form = fixture.document.getElementById('loginForm');
  const identificador = fixture.document.getElementById('correo');
  const password = fixture.document.getElementById('password');
  identificador.value = 'ausente@example.test';
  password.value = 'clave-de-prueba';

  await form.emit('submit');

  assert.equal(identificador.classList.contains('is-invalid'), true);
  assert.equal(password.classList.contains('is-invalid'), false);
  assert.equal(identificador.parentElement.nextElementSibling.textContent,
    'El correo electrónico o cédula que ingresaste no está conectado a una cuenta.');
  assert.equal(password.parentElement.nextElementSibling.textContent, '');
  assert.equal(fixture.errors.length, 0);
  await identificador.emit('input');
  assert.equal(identificador.classList.contains('is-invalid'), false);
  assert.equal(identificador.classList.contains('is-valid'), false);
});

test('authPage: un fallo del servidor conserva la alerta general', async () => {
  const fixture = await createPageFixture(pageFile('authPage'), {
    responses: {
      'services/auth/authService.js:login': () => {
        throw { status: 500, code: 'InternalError' };
      }
    }
  });
  const form = fixture.document.getElementById('loginForm');
  fixture.document.getElementById('correo').value = 'usuario@example.test';
  fixture.document.getElementById('password').value = 'clave-de-prueba';

  await form.emit('submit');

  assert.equal(fixture.errors.length, 1);
  assert.equal(fixture.document.getElementById('correo').classList.contains('is-invalid'), false);
});

test('usuariosPage: envía filtros, orden y paginación; Limpiar restaura la consulta', async () => {
  const fixture = await createPageFixture(pageFile('usuariosPage'), { responses: {
    'services/gestionUsuarios/usuarioService.js:getRolesDisponibles': [{ id: 2, nombre: 'Coordinador' }]
  } });
  const queries = () => fixture.calls.filter(x => x.method === 'getAll' && x.service.includes('usuarioService')).map(x => x.args[0]);
  assert.deepEqual({ ...queries()[0] }, { orden: 'Desc' });
  fixture.document.getElementById('perfilDocenteFilter').value = 'true';
  await fixture.document.getElementById('perfilDocenteFilter').emit('change');
  fixture.document.getElementById('rolFilter').value = '2';
  await fixture.document.getElementById('rolFilter').emit('change');
  const pageSize = fixture.document.querySelector('[data-pagination-size]');
  pageSize.value = '20';
  await pageSize.emit('change');
  fixture.document.getElementById('sortFilter').value = 'Asc';
  await fixture.document.getElementById('sortFilter').emit('change');
  assert.deepEqual({ ...queries().at(-1) }, { orden: 'Asc', tienePerfilDocente: 'true', rolId: '2', pageSize: 20 });
  await fixture.document.getElementById('resetFiltersButton').emit('click');
  assert.deepEqual({ ...queries().at(-1) }, { orden: 'Desc' });
});

test('usuariosPage: al navegar conserva los criterios y envía la página', async () => {
  const fixture = await createPageFixture(pageFile('usuariosPage'), { responses: {
    'services/gestionUsuarios/usuarioService.js:getAll': query => ({
      items: [], page: query.page ?? 1, pageSize: 10, totalRecords: 11, totalPages: 2,
      hasPreviousPage: (query.page ?? 1) > 1, hasNextPage: (query.page ?? 1) < 2
    })
  } });
  fixture.document.getElementById('perfilDocenteFilter').value = 'false';
  await fixture.document.getElementById('perfilDocenteFilter').emit('change');
  const next = fixture.document.querySelector('[data-pagination-list]').querySelectorAll('button').at(-1);
  await next.emit('click');
  const calls = fixture.calls.filter(x => x.method === 'getAll' && x.service.includes('usuarioService'));
  assert.deepEqual({ ...calls.at(-1).args[0] }, { orden: 'Desc', tienePerfilDocente: 'false', page: 2 });
  assert.equal(fixture.document.querySelector('[data-pagination-summary]').textContent, 'Mostrando 11–11 de 11 registros');
  assert.equal(fixture.document.querySelector('[aria-current="page"]').textContent, '2');
});

test('usuariosPage: recupera la primera página si el listado queda vacío', async () => {
  let total = 11;
  const fixture = await createPageFixture(pageFile('usuariosPage'), { responses: {
    'services/gestionUsuarios/usuarioService.js:getAll': ({ page = 1 }) => ({
      items: [], page, pageSize: 10, totalRecords: total, totalPages: Math.ceil(total / 10),
      hasPreviousPage: page > 1, hasNextPage: page * 10 < total
    })
  } });
  const next = fixture.document.querySelector('[data-pagination-list]').querySelectorAll('button').at(-1);
  total = 0;
  await next.emit('click');
  const queries = fixture.calls.filter(x => x.method === 'getAll').map(x => x.args[0]);
  assert.deepEqual(queries.map(query => query.page ?? 1), [1, 2, 1]);
  assert.equal(fixture.document.querySelector('[data-pagination-summary]').textContent, '0 registros');
  assert.equal(fixture.document.querySelector('[data-pagination-nav]').hidden, true);
});

for (const [pageName, serviceName] of [
  ['areasConocimientoPage', 'areasConocimientoService.js'],
  ['lineasInvestigacionPage', 'lineasInvestigacionService.js'],
  ['perfilesDocentesPage', 'perfilDocenteService.js'],
  ['estudiantesPage', 'estudianteService.js'],
  ['ciclosAcademicosPage', 'cicloAcademicoService.js'],
  ['pilotosPage', 'pilotoService.js'],
  ['propuestasPage', 'propuestaService.js'],
  ['asignacionesPage', 'asignacionService.js'],
  ['revisionesPage', 'revisionService.js'],
  ['revisoresPage', 'revisorService.js'],
  ['propuestasHistoricasPage', 'propuestasHistoricasService.js']
]) {
  test(`${pageName}: el selector consulta el orden ascendente`, async () => {
    const file = pageName === 'areasConocimientoPage'
      ? path.join(root, 'pages/gestionInvestigacion/areasConocimiento/areasConocimientoPage.js')
      : pageFile(pageName);
    const fixture = await createPageFixture(file);
    const select = fixture.document.getElementById('sortFilter');
    assert.ok(select);
    select.value = 'Asc';
    await select.emit('change');
    const calls = fixture.calls.filter(call => call.service.endsWith(serviceName) && call.method === 'getAll');
    assert.equal(calls.at(-1).args[0].orden, 'Asc');
  });
}

for (const [pageName, serviceName, resetId] of [
  ['areasConocimientoPage', 'areasConocimientoService.js', 'resetAreasFiltersButton'],
  ['lineasInvestigacionPage', 'lineasInvestigacionService.js', 'resetLineasFiltersButton'],
  ['perfilesDocentesPage', 'perfilDocenteService.js', 'resetFiltersButton'],
  ['estudiantesPage', 'estudianteService.js', 'resetFiltersButton'],
  ['ciclosAcademicosPage', 'cicloAcademicoService.js', 'resetFiltersButton'],
  ['pilotosPage', 'pilotoService.js', 'resetFiltersButton'],
  ['propuestasPage', 'propuestaService.js', 'resetFiltersButton'],
  ['revisionesPage', 'revisionService.js', 'resetFiltersButton']
]) {
  test(`${pageName}: Limpiar restaura Desc con una sola consulta`, async () => {
    const file = pageName === 'areasConocimientoPage'
      ? path.join(root, 'pages/gestionInvestigacion/areasConocimiento/areasConocimientoPage.js')
      : pageFile(pageName);
    const fixture = await createPageFixture(file);
    const select = fixture.document.getElementById('sortFilter');
    select.value = 'Asc';
    await select.emit('change');
    const calls = () => fixture.calls.filter(call => call.service.endsWith(serviceName) && call.method === 'getAll');
    const before = calls().length;
    await fixture.document.getElementById(resetId).emit('click');
    assert.equal(select.value, 'Desc');
    assert.equal(calls().length, before + 1);
    assert.equal(calls().at(-1).args[0].orden, 'Desc');
  });
}

test('areasConocimientoPage: Limpiar descarta una respuesta anterior en Asc', async () => {
  const responses = {};
  const fixture = await createPageFixture(path.join(root, 'pages/gestionInvestigacion/areasConocimiento/areasConocimientoPage.js'), { responses });
  const pending = [];
  responses['services/gestionInvestigacion/areasConocimientoService.js:getAll'] = () =>
    new Promise(resolve => pending.push(resolve));
  const select = fixture.document.getElementById('sortFilter');
  select.value = 'Asc';
  const first = select.emit('change');
  const reset = fixture.document.getElementById('resetAreasFiltersButton').emit('click');
  assert.equal(pending.length, 2);
  pending[1]([{ ...sample, nombre: 'Área vigente' }]);
  await reset;
  pending[0]([{ ...sample, nombre: 'Área obsoleta' }]);
  await first;
  const rendered = fixture.document.getElementById('areasTableBody').textContent;
  assert.ok(rendered.includes('Área vigente'));
  assert.ok(!rendered.includes('Área obsoleta'));
});

test('usuariosPage: edita y desactiva solo perfiles existentes y ofrece el alta separada', async () => {
  const responses = { 'services/gestionUsuarios/usuarioService.js:getAll': [
    { ...sample, id: 1, personaId: 11, perfilDocenteId: null },
    { ...sample, id: 2, personaId: 22, perfilDocenteId: 33 }
  ] };
  const fixture = await createPageFixture(pageFile('usuariosPage'), { responses });
  const headers = fixture.document.querySelectorAll('table thead th');
  assert.equal(headers[0].textContent, 'ID');
  assert.equal(headers[1].textContent, 'Cédula');
  assert.equal(headers[2].textContent, 'Nombres');
  assert.equal(headers[4].textContent, 'Correo personal');
  assert.equal(headers.some(header => header.textContent === 'Correo institucional'), false);
  assert.equal(headers[6].textContent, 'Acciones usuario');
  assert.equal(headers[7].textContent, 'Acciones perfil');
  assert.equal(headers[8].textContent, 'Detalle');
  assert.ok(fixture.document.querySelector('a[asp-controller="PerfilDocente"][asp-action="Crear"]'));
  const container = fixture.document.getElementById('usuarioContainer');
  const rows = container.querySelectorAll('.usuario-item');
  assert.equal(rows.length, 2);
  assert.equal(rows[0].querySelector('td').classList.contains('usuario-id'), true);
  assert.equal(rows[0].querySelectorAll('td')[1].textContent, sample.cedula);
  assert.equal(rows[0].querySelectorAll('td')[2].textContent.trim(), `${sample.nombres} ${sample.apellidos}`);
  assert.equal(rows[0].querySelector('.usuario-correo-institucional'), null);
  assert.ok(rows[0].querySelectorAll('td')[6].querySelector('[data-action="edit"]'));
  assert.ok(rows[0].querySelectorAll('td')[7].querySelector('[data-action="perfil-edit"]'));
  const detailButton = rows[0].querySelectorAll('td')[8].querySelector('[data-action="detail"]');
  assert.ok(detailButton.querySelector('.bi-eye'));
  assert.equal(detailButton.getAttribute('aria-label'), 'Ver detalle del usuario');
  assert.equal(rows[0].querySelector('[data-action="perfil-edit"]').disabled, true);
  assert.equal(rows[0].querySelector('[data-action="perfil-delete"]').disabled, true);
  assert.equal(rows[0].querySelector('.usuario-perfil-sin-accion'), null);
  assert.equal(rows[1].querySelector('[data-action="perfil-edit"]').disabled, false);
  assert.equal(rows[1].querySelector('[data-action="perfil-delete"]').disabled, false);
  assert.equal(rows[0].querySelector('.usuario-perfil-estado').tagName, 'TD');
  assert.equal(rows[0].querySelector('.usuario-perfil-estado').classList.contains('bg-secondary-subtle'), false);
  assert.equal(rows[0].querySelector('.usuario-perfil-estado span').textContent, 'No');
  assert.equal(rows[0].querySelector('.usuario-perfil-estado span').classList.contains('bg-secondary-subtle'), true);
  assert.equal(rows[1].querySelector('.usuario-perfil-estado span').textContent, 'Sí');
  assert.equal(rows[1].querySelector('.usuario-perfil-estado span').classList.contains('bg-success-subtle'), true);
  await container.emit('click', { target: rows[0].querySelector('[data-action="perfil-edit"]') });
  assert.equal(fixture.browser.location.href, '');
  await container.emit('click', { target: rows[1].querySelector('[data-action="perfil-edit"]') });
  assert.equal(fixture.browser.location.href, '/PerfilDocente/Editar/33');
  await container.emit('click', { target: rows[1].querySelector('[data-action="perfil-delete"]') });
  assert.ok(fixture.calls.some(call => call.service.endsWith('/perfilDocenteService.js') &&
    call.method === 'delete' && call.args[0] === 33));
  assert.equal(fixture.calls.some(call => call.service.endsWith('/usuarioService.js') && call.method === 'delete'), false);
  assert.equal(fixture.errors.length, 0);
});

test('usuariosPage: reactiva desde la fila y actualiza el listado', async () => {
  let perfilInactivo = true;
  const fixture = await createPageFixture(pageFile('usuariosPage'), {
    responses: {
      'services/gestionUsuarios/usuarioService.js:getAll': () => [
        { ...sample, personaId: 22, tienePerfilDocenteInactivo: perfilInactivo, perfilDocenteId: perfilInactivo ? null : 33 },
        { ...sample, id: 2, personaId: 23 }
      ],
      'services/gestionUsuarios/perfilDocenteService.js:reactivar': () => { perfilInactivo = false; }
    }
  });
  const container = fixture.document.getElementById('usuarioContainer');
  const buttons = container.querySelectorAll('[data-action="perfil-reactivar"]');
  assert.equal(buttons[0].disabled, false);
  assert.equal(buttons[1].disabled, true);
  await container.emit('click', { target: buttons[0] });
  assert.deepEqual(fixture.calls.find(call => call.method === 'reactivar').args, [22]);
  assert.equal(container.querySelector('[data-action="perfil-reactivar"]').disabled, true);
});

test('usuariosPage: detalle muestra Usuario, Persona y Perfil Docente sin contraseña', async () => {
  const usuario = {
    ...sample, id: 2, personaId: 22, perfilDocenteId: 33, carrera: 'Sistemas',
    correoPersonal: 'personal@example.test', correoInstitucional: 'institucional@example.test',
    fechaCreacion: '2025-01-01T12:00:00Z', ultimoAcceso: null, personaActiva: true,
    roles: [
      { nombre: 'Revisor' }, { nombre: 'Coordinador' }, { nombre: 'Administrador' },
      { nombre: 'Dev' }, { nombre: 'Docente' }
    ], contrasenaHash: 'NO_MOSTRAR'
  };
  const perfil = {
    id: 33, personaId: 22, activo: true, tituloTercerNivel: 'Ingeniería',
    tituloCuartoNivel: null, tipoTrabajoTitulacion: 'Proyecto', areasConocimiento: ['Sistemas', 'Matemática']
  };
  const fixture = await createPageFixture(pageFile('usuariosPage'), { responses: {
    'services/gestionUsuarios/usuarioService.js:getAll': [usuario],
    'services/gestionUsuarios/usuarioService.js:getById': usuario,
    'services/gestionUsuarios/perfilDocenteService.js:getById': perfil
  } });
  const container = fixture.document.getElementById('usuarioContainer');
  await container.emit('click', { target: container.querySelector('[data-action="detail"]') });
  const modal = fixture.document.getElementById('usuarioDetalleModal');
  assert.equal(modal.classList.contains('show'), true);
  assert.equal(fixture.document.getElementById('usuarioDetalleSinPerfil').classList.contains('d-none'), true);
  assert.equal(fixture.document.getElementById('usuarioDetallePerfilDatos').classList.contains('d-none'), false);
  assert.equal(modal.querySelector('[data-detail="usuarioId"]').textContent, '2');
  assert.equal(modal.querySelector('[data-detail="personaId"]'), null);
  assert.equal(modal.querySelector('[data-detail="correoPersonal"]').textContent, 'personal@example.test');
  assert.equal(modal.querySelector('[data-detail="carrera"]').textContent, 'Sistemas');
  const roleNames = ['Revisor', 'Coordinador', 'Administrador', 'Dev', 'Docente'];
  const roleClasses = [
    'usuario-rol--revisor', 'usuario-rol--coordinador', 'usuario-rol--administrador',
    'usuario-rol--dev', 'usuario-rol--otro'
  ];
  const tableRoles = container.querySelectorAll('.usuario-roles .usuario-rol');
  const detailRoles = modal.querySelectorAll('[data-detail="roles"] li');
  assert.deepEqual(detailRoles.map(item => item.textContent), roleNames);
  assert.deepEqual(tableRoles.map(item => item.textContent), roleNames);
  roleClasses.forEach((roleClass, index) => {
    assert.equal(tableRoles[index].classList.contains(roleClass), true);
    assert.equal(detailRoles[index].classList.contains(roleClass), true);
  });
  assert.equal(modal.querySelector('[data-detail="roles"] ul').classList.contains('usuario-detalle__tokens--roles'), true);
  assert.equal(modal.querySelector('[data-detail="perfilId"]'), null);
  assert.deepEqual(modal.querySelectorAll('[data-detail="areasConocimiento"] li').map(item => item.textContent),
    ['Sistemas', 'Matemática']);
  assert.equal(modal.querySelector('[data-detail="areasConocimiento"] ul').classList.contains('usuario-detalle__tokens--areas'), true);
  assert.equal(modal.querySelector('[data-detail="tituloCuartoNivel"]').textContent, 'No');
  assert.equal(modal.querySelector('[data-detail="tituloCuartoNivel"] span').classList.contains('bg-secondary-subtle'), true);
  assert.equal(modal.querySelector('[data-detail="correoPersonal"] span'), null);
  assert.ok(modal.querySelector('.usuario-detalle__section-heading h3').textContent === 'Información general');
  assert.equal(modal.querySelector('[data-detail="usuarioActivo"]'), null);
  assert.equal(modal.querySelector('[data-detail="personaActiva"]'), null);
  assert.equal(modal.querySelector('[data-detail="perfilActivo"]'), null);
  assert.equal(modal.querySelector('[data-detail="ultimoAcceso"]'), null);
  assert.equal(modal.textContent.includes('NO_MOSTRAR'), false);
  assert.equal(fixture.calls.filter(call => call.method === 'getById').length, 2);
  assert.equal(fixture.errors.length, 0);
});

test('usuariosPage: detalle sin perfil no consulta otro perfil y rechaza datos cruzados', async () => {
  const usuario = { ...sample, personaId: 22, perfilDocenteId: null, personaActiva: true };
  const responses = {
    'services/gestionUsuarios/usuarioService.js:getAll': [usuario],
    'services/gestionUsuarios/usuarioService.js:getById': usuario
  };
  const fixture = await createPageFixture(pageFile('usuariosPage'), { responses });
  const container = fixture.document.getElementById('usuarioContainer');
  await container.emit('click', { target: container.querySelector('[data-action="detail"]') });
  const modal = fixture.document.getElementById('usuarioDetalleModal');
  assert.equal(fixture.document.getElementById('usuarioDetallePerfil').classList.contains('d-none'), false);
  assert.equal(fixture.document.getElementById('usuarioDetalleSinPerfil').classList.contains('d-none'), false);
  assert.equal(fixture.document.getElementById('usuarioDetalleSinPerfil').textContent.trim(), 'No posee un perfil docente.');
  assert.equal(fixture.document.getElementById('usuarioDetallePerfilDatos').classList.contains('d-none'), true);
  assert.equal(modal.querySelector('[data-detail="roles"]').textContent, 'No');
  assert.equal(modal.querySelector('[data-detail="roles"] span').classList.contains('bg-secondary-subtle'), true);
  assert.equal(fixture.calls.some(call => call.service.endsWith('/perfilDocenteService.js') && call.method === 'getById'), false);

  responses['services/gestionUsuarios/usuarioService.js:getAll'] = [{ ...usuario, perfilDocenteId: 33 }];
  responses['services/gestionUsuarios/perfilDocenteService.js:getById'] = { id: 33, personaId: 99 };
  const invalidFixture = await createPageFixture(pageFile('usuariosPage'), { responses });
  const invalidContainer = invalidFixture.document.getElementById('usuarioContainer');
  await invalidContainer.emit('click', { target: invalidContainer.querySelector('[data-action="detail"]') });
  assert.equal(invalidFixture.document.getElementById('usuarioDetalleModal').classList.contains('show'), false);
  assert.equal(invalidFixture.errors.length, 1);
});

test('crearUsuarioPage: el perfil opcional no carga catálogos ni se envía cuando está apagado', async () => {
  const fixture = await createPageFixture(pageFile('crearUsuarioPage'));
  const form = fixture.document.getElementById('usuarioForm');
  assert.equal(fixture.document.getElementById('usuarioPerfilDocenteFields').classList.contains('d-none'), true);
  assert.equal(fixture.calls.some(call => call.method === 'getTiposTrabajoTitulacion'), false);
  fillForm(form, fixture.document);
  await form.emit('submit');
  const write = fixture.calls.find(call => call.method === 'create');
  assert.ok(write);
  assert.equal(Object.hasOwn(write.args[0], 'perfilDocente'), false);
});

test('crearUsuarioPage: el toggle agrega el perfil al mismo alta y conserva los catálogos', async () => {
  const responses = {
    'services/gestionUsuarios/perfilDocenteService.js:getTiposTrabajoTitulacion': [{ id: 1, nombre: 'Proyecto' }],
    'services/gestionUsuarios/perfilDocenteService.js:getAreasConocimiento': [{ id: 1, nombre: 'Sistemas' }]
  };
  const fixture = await createPageFixture(pageFile('crearUsuarioPage'), { responses });
  const toggle = fixture.document.getElementById('crearPerfilDocenteToggle');
  toggle.checked = true;
  await toggle.emit('change');
  assert.equal(toggle.getAttribute('aria-expanded'), 'true');
  assert.equal(fixture.document.getElementById('usuarioPerfilDocenteFields').classList.contains('d-none'), false);
  assert.equal(fixture.document.getElementById('usuarioTituloTercerNivelInput').disabled, false);
  const form = fixture.document.getElementById('usuarioForm');
  fillForm(form, fixture.document);
  await form.emit('submit');
  const write = fixture.calls.find(call => call.method === 'create');
  assert.ok(write);
  assert.deepEqual(Array.from(write.args[0].perfilDocente.areasConocimientoIds), [1]);
  assert.equal(write.args[0].perfilDocente.tipoTrabajoTitulacionId, 1);
  assert.equal(fixture.calls.filter(call => call.method === 'create').length, 1);
  toggle.checked = false;
  await toggle.emit('change');
  toggle.checked = true;
  await toggle.emit('change');
  assert.equal(fixture.calls.filter(call => call.method === 'getTiposTrabajoTitulacion').length, 1);
});

test('crearUsuarioPage: un perfil incompleto bloquea el alta y muestra sus errores', async () => {
  const fixture = await createPageFixture(pageFile('crearUsuarioPage'));
  const toggle = fixture.document.getElementById('crearPerfilDocenteToggle');
  toggle.checked = true;
  await toggle.emit('change');
  const form = fixture.document.getElementById('usuarioForm');
  fillForm(form, fixture.document);
  fixture.document.getElementById('usuarioTituloTercerNivelInput').value = '';
  await form.emit('submit');
  assert.equal(fixture.calls.some(call => call.method === 'create'), false);
  assert.equal(fixture.document.getElementById('usuarioTituloTercerNivelInput').classList.contains('is-invalid'), true);
});

test('crearUsuarioPage: los errores anidados del servidor aparecen en el campo de perfil', async () => {
  const responses = {
    'services/gestionUsuarios/perfilDocenteService.js:getTiposTrabajoTitulacion': [{ id: 1, nombre: 'Proyecto' }],
    'services/gestionUsuarios/perfilDocenteService.js:getAreasConocimiento': [{ id: 1, nombre: 'Sistemas' }],
    'services/gestionUsuarios/usuarioService.js:create': () => { throw {
      code: 'Validation', status: 400,
      validationErrors: { 'perfilDocente.tituloTercerNivel': ['Título no admitido.'] }
    }; }
  };
  const fixture = await createPageFixture(pageFile('crearUsuarioPage'), { responses });
  const toggle = fixture.document.getElementById('crearPerfilDocenteToggle');
  toggle.checked = true;
  await toggle.emit('change');
  const form = fixture.document.getElementById('usuarioForm');
  fillForm(form, fixture.document);
  await form.emit('submit');
  assert.equal(fixture.document.getElementById('usuarioTituloTercerNivelInput').classList.contains('is-invalid'), true);
  assert.equal(fixture.document.getElementById('usuarioTituloTercerNivelInput').classList.contains('is-valid'), false);
  assert.equal(toggle.classList.contains('is-invalid'), false);
});

test('crearUsuarioPage: al apagar el perfil conserva el usuario y omite los datos académicos', async () => {
  const fixture = await createPageFixture(pageFile('crearUsuarioPage'));
  const toggle = fixture.document.getElementById('crearPerfilDocenteToggle');
  toggle.checked = true;
  await toggle.emit('change');
  const form = fixture.document.getElementById('usuarioForm');
  fillForm(form, fixture.document);
  toggle.checked = false;
  await toggle.emit('change');
  assert.equal(fixture.document.getElementById('usuarioTipoTrabajoSelect').disabled, true);
  await form.emit('submit');
  const write = fixture.calls.find(call => call.method === 'create');
  assert.ok(write);
  assert.equal(Object.hasOwn(write.args[0], 'perfilDocente'), false);
});

test('crearUsuarioPage: un fallo de catálogos desactiva el toggle sin perder el formulario', async () => {
  const responses = {
    'services/gestionUsuarios/perfilDocenteService.js:getTiposTrabajoTitulacion': () => { throw new Error('Catálogo no disponible'); }
  };
  const fixture = await createPageFixture(pageFile('crearUsuarioPage'), { responses });
  const toggle = fixture.document.getElementById('crearPerfilDocenteToggle');
  toggle.checked = true;
  await toggle.emit('change');
  assert.equal(toggle.checked, false);
  assert.equal(fixture.document.getElementById('usuarioPerfilDocenteFields').classList.contains('d-none'), true);
  const form = fixture.document.getElementById('usuarioForm');
  fillForm(form, fixture.document);
  await form.emit('submit');
  assert.equal(fixture.calls.filter(call => call.method === 'create').length, 1);
  assert.equal(fixture.errors.length, 1);
});

test('las pantallas de perfil docente regresan al listado de usuarios', async () => {
  for (const name of ['crearPerfilDocentePage', 'editarPerfilDocentePage']) {
    const fixture = await createPageFixture(pageFile(name), {
      responses: { 'services/gestionUsuarios/perfilDocenteService.js:getPersonasDisponibles': [sample] }
    });
    const form = fixture.document.getElementById('perfilDocenteForm');
    fillForm(form, fixture.document);
    if (name === 'crearPerfilDocentePage') await selectDocente(fixture);
    await form.emit('submit');
    assert.equal(fixture.browser.location.href, '/Usuario');
    assert.equal(fixture.document.querySelectorAll('a[asp-controller="Usuario"][asp-action="Index"]').length, 2);
  }
});

test('usuariosPage: explica por qué se bloquea la desactivación del usuario', async () => {
  const fixture = await createPageFixture(pageFile('usuariosPage'), {
    responses: {
      'services/gestionUsuarios/usuarioService.js:getAll': [{ ...sample, id: 44 }],
      'services/gestionUsuarios/usuarioService.js:delete': () => { throw { status: 409, code: 'Conflict' }; }
    }
  });
  const container = fixture.document.getElementById('usuarioContainer');
  await container.emit('click', { target: container.querySelector('[data-action="delete"]') });
  assert.equal(fixture.errors.length, 1);
  assert.match(fixture.errors[0].message, /revisiones pendientes/);
  assert.equal(fixture.successes.length, 0);
});

test('perfilUsuarioPage: usuario sin perfil docente puede guardar datos personales', async () => {
  const fixture = await createPageFixture(pageFile('perfilUsuarioPage'), {
    responses: { 'services/gestionUsuarios/perfilUsuarioService.js:getProfile': {
      ...sample, tienePerfilDocente: false
    } }
  });
  assert.equal(fixture.result.success, true);
  assert.equal(fixture.document.getElementById('seccionAcademica').classList.contains('d-none'), true);
  const form = fixture.document.getElementById('formPerfilUsuario');
  fillForm(form, fixture.document);
  await form.emit('submit');
  const write = fixture.calls.find(call => call.method === 'updateProfile');
  assert.ok(write);
  assert.equal(write.args[0].tienePerfilDocente, false);
});

test('perfilUsuarioPage: conserva la edición académica cuando existe perfil docente', async () => {
  const fixture = await createPageFixture(pageFile('perfilUsuarioPage'), {
    responses: { 'services/gestionUsuarios/perfilUsuarioService.js:getProfile': {
      ...sample, tienePerfilDocente: true, tipoTrabajoTitulacionId: 1
    } }
  });
  assert.equal(fixture.document.getElementById('seccionAcademica').classList.contains('d-none'), false);
  assert.equal(fixture.document.getElementById('tituloTercerNivel').disabled, false);
  const form = fixture.document.getElementById('formPerfilUsuario');
  fillForm(form, fixture.document);
  await form.emit('submit');
  const write = fixture.calls.find(call => call.method === 'updateProfile');
  assert.ok(write);
  assert.equal(write.args[0].tienePerfilDocente, true);
});

test('crearPerfilDocentePage: preselecciona el usuario enviado desde la lista', async () => {
  const document = readView('crearPerfilDocentePage');
  const fixture = await createPageFixture(pageFile('crearPerfilDocentePage'), {
    rootDocument: document,
    dependencies: { browser: { document, location: { search: '?personaId=22', href: '' } } },
    responses: { 'services/gestionUsuarios/perfilDocenteService.js:getPersonasDisponibles': [
      { id: 22, nombres: 'Ana', apellidos: 'Pérez', cedula: '0912345678' }
    ] }
  });
  assert.equal(fixture.result.success, true);
  assert.equal(document.getElementById('personaSeleccionada').value, 'Ana Pérez - 0912345678');
});

test('crearPerfilDocentePage: busca un usuario en el modal y lo selecciona', async () => {
  const document = readView('crearPerfilDocentePage');
  const fixture = await createPageFixture(pageFile('crearPerfilDocentePage'), {
    rootDocument: document,
    responses: { 'services/gestionUsuarios/perfilDocenteService.js:getPersonasDisponibles': [
      { id: 22, nombres: 'Ana', apellidos: 'Pérez', cedula: '0912345678', correo: 'ana@example.test' },
      { id: 23, nombres: 'Luis', apellidos: 'Gómez', cedula: '0912345679', correo: 'luis@example.test' }
    ] }
  });
  assert.equal(fixture.result.success, true);
  const field = document.getElementById('personaSeleccionada');
  const form = document.getElementById('perfilDocenteForm');
  assert.equal(field.tagName, 'INPUT');
  assert.notEqual(field.getAttribute('readonly'), null);
  assert.equal(field.value, '');
  fillForm(form, document);
  await form.emit('submit');
  assert.equal(fixture.calls.some(call => call.method === 'create'), false);
  assert.equal(field.classList.contains('is-invalid'), true);
  await document.getElementById('buscarPersonaButton').emit('click');
  assert.equal(document.getElementById('usuarioSelectorModal').classList.contains('show'), true);
  const search = document.getElementById('buscarUsuario');
  search.value = 'ana';
  await search.emit('input');
  await new Promise(resolve => setTimeout(resolve, 400));
  const results = document.getElementById('usuarioSearchResults');
  assert.equal(results.children.length, 1);
  assert.match(results.textContent, /Ana Pérez/);
  await results.children[0].emit('click');
  assert.equal(field.value, 'Ana Pérez - 0912345678');
  assert.equal(document.getElementById('usuarioSelectorModal').classList.contains('show'), false);
  assert.equal(fixture.errors.length, 0);
  await form.emit('submit');
  assert.equal(fixture.calls.find(call => call.method === 'create').args[0].personaId, 22);
});

test('crearPerfilDocentePage: indica cuando la búsqueda no encuentra usuarios', async () => {
  const document = readView('crearPerfilDocentePage');
  const fixture = await createPageFixture(pageFile('crearPerfilDocentePage'), {
    rootDocument: document,
    responses: { 'services/gestionUsuarios/perfilDocenteService.js:getPersonasDisponibles': [] }
  });
  assert.equal(fixture.result.success, true);
  await document.getElementById('buscarPersonaButton').emit('click');
  const search = document.getElementById('buscarUsuario');
  search.value = 'inexistente';
  await search.emit('input');
  await new Promise(resolve => setTimeout(resolve, 400));
  assert.equal(document.getElementById('usuarioSearchEmpty').classList.contains('d-none'), false);
  assert.equal(document.getElementById('usuarioSearchResults').children.length, 0);
});

test('crearPerfilDocentePage: reactiva desde el modal y vuelve a usuarios solo si guarda', async () => {
  const document = readView('crearPerfilDocentePage');
  let attempts = 0;
  const fixture = await createPageFixture(pageFile('crearPerfilDocentePage'), {
    rootDocument: document,
    dependencies: { browser: { document, location: { search: '?personaId=22', href: '' } } },
    responses: { 'services/gestionUsuarios/perfilDocenteService.js:getPersonasDisponibles': [
      { id: 22, nombres: 'Ana', apellidos: 'Pérez', cedula: '0912345678', tienePerfilInactivo: true },
      { id: 23, nombres: 'Luis', apellidos: 'Gómez', cedula: '0912345679', tienePerfilInactivo: false }
    ], 'services/gestionUsuarios/perfilDocenteService.js:reactivar': () => {
      if (++attempts === 1) throw { status: 409, code: 'Conflict' };
    } }
  });
  assert.equal(fixture.result.success, true);
  const notice = document.getElementById('perfilInactivoNotice');
  const button = document.getElementById('savePerfilDocenteButton');
  const form = document.getElementById('perfilDocenteForm');
  fillForm(form, document);
  assert.equal(notice.classList.contains('d-none'), false);
  assert.match(notice.textContent, /elige «Reactivar perfil»/);
  assert.match(button.textContent, /Crear perfil docente/);
  await form.emit('submit');
  assert.equal(fixture.calls.some(call => call.method === 'create'), false);
  await document.getElementById('buscarPersonaButton').emit('click');
  const result = document.getElementById('usuarioSearchResults').children[0];
  assert.match(result.textContent, /Ya tiene un perfil docente inactivo/);
  assert.match(result.textContent, /Reactivar perfil/);
  await result.emit('click');
  assert.equal(fixture.options.browser.location.href, '');
  assert.equal(document.getElementById('usuarioSelectorModal').classList.contains('show'), true);
  await result.emit('click');
  assert.equal(attempts, 2);
  const write = fixture.calls.find(call => call.method === 'reactivar');
  assert.deepEqual(write.args, [22]);
  assert.equal(fixture.calls.some(call => call.method === 'create'), false);
  assert.equal(fixture.options.browser.location.href, '/Usuario');
  assert.equal(document.getElementById('usuarioSelectorModal').classList.contains('show'), false);
  await document.getElementById('buscarPersonaButton').emit('click');
  await document.getElementById('usuarioSearchResults').children[1].emit('click');
  assert.equal(notice.classList.contains('d-none'), true);
  assert.match(button.textContent, /Crear perfil docente/);
});

test('perfilesDocentesPage: explica el conflicto al desactivar un perfil asignado', async () => {
  const fixture = await createPageFixture(pageFile('perfilesDocentesPage'), {
    responses: {
      'services/gestionUsuarios/perfilDocenteService.js:getAll': [{ ...sample, id: 33 }],
      'services/gestionUsuarios/perfilDocenteService.js:delete': () => { throw { status: 409, code: 'Conflict' }; }
    }
  });
  const container = fixture.document.getElementById('perfilDocenteContainer');
  await container.emit('click', { target: container.querySelector('[data-action="delete"]') });
  assert.equal(fixture.errors.length, 1);
  assert.match(fixture.errors[0].message, /asignaciones de revisión vigentes/);
  assert.equal(fixture.successes.length, 0);
});

test('perfilUsuarioPage: una contraseña distinta se valida localmente y permite corregirla', async () => {
  const fixture = await createPageFixture(pageFile('perfilUsuarioPage'));
  const form = fixture.document.getElementById('formCambiarContrasena');
  fillForm(form, fixture.document);
  const confirmation = fixture.document.getElementById('confirmarContrasena');
  confirmation.value = 'Distinta';
  await form.emit('submit');
  assert.equal(confirmation.classList.contains('is-invalid'), true);
  assert.equal(fixture.calls.filter(call => call.method === 'updatePassword').length, 0);
  assert.equal(fixture.errors.length, 0);
  confirmation.value = fixture.document.getElementById('nuevaContrasena').value;
  await confirmation.emit('input');
  assert.equal(confirmation.classList.contains('is-valid'), true);
  await form.emit('submit');
  assert.equal(fixture.calls.filter(call => call.method === 'updatePassword').length, 1);
  assert.equal(fixture.errors.length, 0);
});

test('estudiantesPage: una respuesta de listado inválida se atiende como error interno', async () => {
  const fixture = await createPageFixture(pageFile('estudiantesPage'), { responses: { 'services/gestionAcademica/estudianteService.js:getAll': { detalle: 'Respuesta incorrecta' } } });
  assert.equal(fixture.result.success, false);
  assert.equal(fixture.result.handled, true);
  assert.equal(fixture.errors.length, 1);
  assert.equal(fixture.errors[0].message, 'Ha ocurrido un error inesperado');
});
for (const [kind, inputId, loadingId, errorId, service] of [
  ['estudiante', 'buscarEstudiante', 'estudianteSearchLoading', 'estudianteSearchError', 'estudianteService.js'],
  ['piloto', 'buscarPiloto', 'pilotoSearchLoading', 'pilotoSearchError', 'pilotoService.js']
]) {
  test('selector de ' + kind + ': un fallo retira la carga y permite volver a buscar', async () => {
    const timer = fakeTimers(), responses = {}, fixture = await createPageFixture(pageFile('crearPropuestaPage'), { responses, runtime: timer.runtime });
    const key = 'services/gestionAcademica/' + service + ':' + (kind === 'estudiante' ? 'getParaSelector' : 'getAll');
    responses[key] = () => { throw new Error('Detalle privado'); };
    const input = fixture.document.getElementById(inputId);
    input.value = 'Prueba';
    await input.emit('input');
    await timer.flush();
    assert.equal(fixture.errors.length, 1);
    assert.equal(fixture.errors[0].message, 'Ha ocurrido un error inesperado');
    assert.equal(fixture.document.getElementById(loadingId).classList.contains('d-none'), true);
    assert.equal(fixture.document.getElementById(errorId).classList.contains('d-none'), false);
    responses[key] = [];
    await input.emit('input');
    await timer.flush();
    assert.equal(fixture.errors.length, 1);
    assert.equal(fixture.document.getElementById(errorId).classList.contains('d-none'), true);
  });
}

test('editarPropuestaPage: un identificador inválido conserva el error atendido del arranque', async () => {
  const document = readView('editarPropuestaPage');
  document.getElementById('app').dataset.propuestaId = 'inválido';
  const fixture = await createPageFixture(pageFile('editarPropuestaPage'), { rootDocument: document });
  assert.equal(fixture.result.success, false);
  assert.equal(fixture.result.handled, true);
  assert.equal(fixture.errors.length, 1);
  assert.equal(fixture.calls.length, 0);
});

test('revisionesPage: bloquea confirmaciones repetidas y conserva éxito si falla la recarga', async () => {
  const responses = { 'services/revisionAcademica/revisionService.js:getAll': [{ ...sample, asignacionId: 5, versionPropuestaId: 6 }] };
  const fixture = await createPageFixture(pageFile('revisionesPage'), { responses });
  assert.equal(fixture.result.success, true);
  const table = fixture.document.getElementById('revisionTableBody');
  const action = table.querySelector('[data-action="update-state"][data-state-id="1"]');
  assert.ok(action);
  await table.emit('click', { target: action });
  fixture.document.getElementById('revisionObservation').value = 'Observación de prueba';
  let finish;
  responses['services/revisionAcademica/revisionService.js:create'] = () => new Promise(resolve => { finish = resolve; });
  responses['services/revisionAcademica/revisionService.js:getAll'] = () => { throw { code: 'Network' }; };
  const button = fixture.document.getElementById('confirmRevisionState');
  const pending = button.emit('click');
  assert.equal(typeof finish, 'function');
  assert.equal((await button.emit('click'))[0].reason, 'busy');
  finish();
  const result = (await pending)[0];
  assert.equal(result.success, true);
  assert.equal(result.reloaded, false);
  assert.equal(fixture.calls.filter(call => call.method === 'create').length, 1);
  assert.equal(fixture.errors.length, 1);
  assert.equal(button.disabled, false);
});

test('propuestasHistoricasPage cancela la búsqueda pendiente al limpiar filtros', async () => {
  const timer = fakeTimers();
  const fixture = await createPageFixture(pageFile('propuestasHistoricasPage'), { runtime: timer.runtime });
  const search = fixture.document.getElementById('searchInput');
  search.value = 'Consulta pendiente';
  await search.emit('input');
  await fixture.document.getElementById('resetFiltersButton').emit('click');
  await timer.flush();

  const searches = fixture.calls.filter(call => call.method === 'getAll');
  assert.equal(searches.length, 2);
  assert.equal(searches.at(-1).args[0].search, '');
  assert.equal(fixture.errors.length, 0);
});

for (const config of [
  { kind: 'estudiante', page: 'crearPropuestaPage', open: '[data-estudiante-target="estudiante1"]', input: 'buscarEstudiante', clear: 'limpiarBusquedaEstudiante', results: 'estudianteSearchResults', key: 'services/gestionAcademica/estudianteService.js:getParaSelector' },
  { kind: 'piloto', page: 'crearPropuestaPage', open: '#buscarPilotoButton', input: 'buscarPiloto', clear: 'limpiarBusquedaPiloto', results: 'pilotoSearchResults', key: 'services/gestionAcademica/pilotoService.js:getAll' },
  { kind: 'usuario', page: 'crearPerfilDocentePage', open: '#buscarPersonaButton', input: 'buscarUsuario', clear: 'limpiarBusquedaUsuario', results: 'usuarioSearchResults', key: 'services/gestionUsuarios/perfilDocenteService.js:getPersonasDisponibles' }
]) {
  test('selector de ' + config.kind + ': limita a cinco al abrir, buscar, limpiar y escribir un carácter', async () => {
    const timer = fakeTimers();
    const records = Array.from({ length: 8 }, (_, index) => ({ ...sample, id: 8 - index, nombres: 'Coincide', apellidos: String(index), titulo: 'Coincide ' + index, estadoVigencia: 'Vigente' }));
    const responses = { [config.key]: config.kind === 'piloto' ? [{ ...sample, activo: false }, { ...sample, estadoVigencia: 'Vencido' }, ...records] : records };
    const fixture = await createPageFixture(pageFile(config.page), { responses, runtime: timer.runtime });
    await fixture.document.querySelector(config.open).emit('click');
    const results = fixture.document.getElementById(config.results);
    assert.equal(results.children.length, 5);
    assert.ok(results.textContent.includes('Coincide 0'));
    assert.ok(!results.textContent.includes('Coincide 5'));
    const input = fixture.document.getElementById(config.input);
    input.value = 'Coincide';
    await input.emit('input');
    await timer.flush();
    assert.equal(results.children.length, 5);
    input.value = 'C';
    await input.emit('input');
    assert.equal(results.children.length, 5);
    if (config.kind !== 'usuario') {
      const lastCall = fixture.calls.filter(call => call.service + ':' + call.method === config.key).at(-1);
      assert.equal(config.kind === 'piloto' ? lastCall.args[0].buscar : lastCall.args[0], '');
    }
    input.value = 'Pendiente';
    await input.emit('input');
    await fixture.document.getElementById(config.clear).emit('click');
    await timer.flush();
    assert.equal(input.value, '');
    assert.equal(results.children.length, 5);
    assert.equal(fixture.errors.length, 0);
  });
}

test('selector de estudiante: conserva deshabilitado al elegido en el otro campo', async () => {
  const fixture = await createPageFixture(pageFile('crearPropuestaPage'), { responses: {
    'services/gestionAcademica/estudianteService.js:getParaSelector': [{ ...sample, id: 4 }]
  } });
  await fixture.document.querySelector('[data-estudiante-target="estudiante2"]').emit('click');
  await fixture.document.getElementById('estudianteSearchResults').children[0].emit('click');
  assert.equal(fixture.document.getElementById('estudiante2').dataset.selectionId, '4');
  await fixture.document.querySelector('[data-estudiante-target="estudiante1"]').emit('click');
  assert.equal(fixture.document.getElementById('estudianteSearchResults').children[0].disabled, true);
  await fixture.document.getElementById('quitarEstudiante2Button').emit('click');
  assert.equal(fixture.document.getElementById('estudiante2').value, '');
  assert.equal(fixture.document.getElementById('estudiante2').dataset.selectionId, '');
});


test('selector de estudiante: rechaza referencias propias incompletas antes de inicializar', async () => {
  const { default: domModule } = await loadJavaScript('pages/gestionAcademica/propuestas/propuestasDom.js');
  const { default: selector } = await loadJavaScript('pages/gestionAcademica/propuestas/estudianteSelectorModal.js');
  const document = readView('crearPropuestaPage');
  const validDom = domModule.initEstudianteSelectorModalDom(document);
  assert.equal(selector.validateDom(validDom), true);
  for (const missing of ['estudiante1Element', 'estudiante2Element', 'bySelector', 'dataEstudianteTargetElement']) {
    const dom = { ...validDom, [missing]: null };
    assert.equal(selector.validateDom(dom), false, missing);
    assert.equal(selector.init(dom, {}, () => {}), null, missing);
  }
  assert.equal(selector.validateDom({ ...validDom, dataEstudianteTargetElement: [] }), false);
  assert.equal(selector.validateDom({ ...validDom, bySelector: {} }), false);
});

for (const acceptedResult of [true, undefined]) {
  test('selector compartido: conserva el modal al rechazar y permite reintentar con ' + String(acceptedResult), async () => {
    const { default: domModule } = await loadJavaScript('pages/gestionAcademica/propuestas/propuestasDom.js');
    const { default: selector } = await loadJavaScript('components/ui/forms/searchSelectorModal.js', {
      globals: { setTimeout, clearTimeout }
    });
    const document = readView('crearPropuestaPage');
    const dom = domModule.initEstudianteSelectorModalDom(document);
    let result = false;
    let attempts = 0;
    const errors = [];
    const item = { id: 4 };
    const modal = {
      show: () => dom.modalElement.classList.add('show'),
      hide: () => dom.modalElement.classList.remove('show')
    };
    const context = selector.init(dom, { bootstrap: { Modal: { getOrCreateInstance: () => modal } } },
      error => errors.push(error), {
        loadItems: async () => [item],
        createResult: () => document.createElement('button'),
        onSelect: async selected => {
          assert.equal(selected, item);
          attempts++;
          return result;
        }
      });
    await selector.open(context);
    const button = dom.results.children[0];
    assert.equal((await button.emit('click'))[0], false);
    assert.equal(dom.modalElement.classList.contains('show'), true);
    assert.equal(dom.results.children[0], button);
    result = acceptedResult;
    assert.equal((await button.emit('click'))[0], true);
    assert.equal(dom.modalElement.classList.contains('show'), false);
    assert.equal(attempts, 2);
    assert.equal(errors.length, 0);
  });
}
