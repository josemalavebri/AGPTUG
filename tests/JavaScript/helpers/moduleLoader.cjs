const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');

const moduleRoot = path.resolve(__dirname, '../../../src/AGPTUG.Web/wwwroot/js');

async function loadJavaScript(relativeFile, { globals = {}, stubs = {} } = {}) {
  const context = vm.createContext({ console, ...globals });
  const modules = new Map();
  const load = async file => {
    if (modules.has(file)) return modules.get(file);
    const relative = path.relative(moduleRoot, file).replaceAll('\\', '/');
    const stub = stubs[relative];
    const module = stub
      ? new vm.SyntheticModule(Object.keys(stub), function() {
        Object.entries(stub).forEach(([key, value]) => this.setExport(key, value));
      }, { context, identifier: file })
      : new vm.SourceTextModule(fs.readFileSync(file, 'utf8'), { context, identifier: file });
    modules.set(file, module);
    return module;
  };
  const module = await load(path.resolve(moduleRoot, relativeFile));
  await module.link((specifier, referencing) => load(path.resolve(path.dirname(referencing.identifier), specifier)));
  await module.evaluate();
  return module.namespace;
}

module.exports = { loadJavaScript };
