const test = require('node:test');
const assert = require('node:assert/strict');
const { loadJavaScript } = require('./helpers/moduleLoader.cjs');
const { ViewDocument } = require('./helpers/viewDom.cjs');

test('las fechas de calendario conservan el día y las marcas de tiempo usan la zona indicada', async () => {
  const { formatCalendarDate, formatLocalizedDate } = await loadJavaScript('utils/presentation/date.js');
  assert.equal(formatCalendarDate('2026-01-01'), '01/01/2026');
  const options = { day: '2-digit', month: '2-digit', year: 'numeric', timeZone: 'UTC' };
  assert.equal(formatLocalizedDate('2025-12-31T23:30:00-05:00', options), '01/01/2026');
  assert.equal(formatLocalizedDate('inválida', options, '—'), '—');
});

test('los selects mantienen la opción inicial y las selecciones múltiples', async () => {
  const { renderOptions, getSelectedNumericValues } = await loadJavaScript('components/ui/forms/formControls.js');
  const document = new ViewDocument('<select id="single"></select><select id="multiple" multiple></select>');
  const items = [{ value: 1, label: 'Primera' }, { value: 2, label: 'Segunda' }];
  const single = document.getElementById('single');
  renderOptions(single, items, { placeholder: { label: 'Seleccione', disabled: true, selected: true } });
  assert.equal(single.options[0].disabled, true);
  assert.equal(single.options[0].selected, true);

  const multiple = document.getElementById('multiple');
  renderOptions(multiple, items, { selectedIds: [1, 2] });
  assert.deepEqual([...getSelectedNumericValues(multiple)], [1, 2]);
  renderOptions(multiple, items, { selectedIds: [2] });
  assert.deepEqual([...getSelectedNumericValues(multiple)], [2]);
});
