const fs = require('node:fs');

const path = require('node:path');

const voidTags = new Set(['input', 'br', 'hr', 'img', 'meta', 'link', 'area', 'base', 'embed', 'param', 'source', 'track', 'wbr']);

const decode = text => text.replace(/&quot;/g, '"').replace(/&#39;/g, "'").replace(/&lt;/g, '<').replace(/&gt;/g, '>').replace(/&amp;/g, '&');
class ViewElement {
  constructor(tagName, ownerDocument) {
    this.tagName = tagName.toUpperCase();
    this.ownerDocument = ownerDocument;
    this.children = [];
    this.parentElement = null;
    this.attributes = new Map();
    this.listeners = new Map();
    this.dataset = {};
    this.style = {};
    this._text = '';
    this._value = '';
    this.checked = false;
    this.selected = false;
    this.disabled = false;
    this.required = false;
    this.files = [];
    this.classList = { add: (...names) => this.setClasses([...new Set([...this.classes(), ...names])]), remove: (...names) => this.setClasses(this.classes().filter(x => !names.includes(x))), contains: name => this.classes().includes(name), toggle: (name, force) => { const enabled = force ?? !this.classes().includes(name); enabled ? this.classList.add(name) : this.classList.remove(name); return enabled; } };
    if (tagName === 'template')
      this.content = new ViewElement('fragment', ownerDocument);
  }
  classes() { return (this.className ?? '').split(/\s+/).filter(Boolean); }
  setClasses(names) { this.className = names.join(' '); }
  setAttribute(name, value) { this.attributes.set(name, String(value)); if (name === 'id')
    this.id = String(value); if (name === 'class')
    this.className = String(value); if (name === 'value')
    this._value = String(value); if (name.startsWith('data-'))
    this.dataset[name.slice(5).replace(/-([a-z])/g, (_, x) => x.toUpperCase())] = String(value).startsWith('@') ? '1' : String(value); if (['checked', 'selected', 'disabled', 'required'].includes(name))
    this[name] = true; }
  getAttribute(name) { if (name === 'id')
    return this.id ?? null; if (name === 'class')
    return this.className ?? null; if (name.startsWith('data-')) {
    const value = this.dataset[name.slice(5).replace(/-([a-z])/g, (_, x) => x.toUpperCase())];
    if (value !== undefined)
      return String(value);
  } return this.attributes.get(name) ?? null; }
  removeAttribute(name) { this.attributes.delete(name); if (['checked', 'selected', 'disabled', 'required'].includes(name))
    this[name] = false; }
  get value() { if (this.tagName === 'SELECT')
    return this.options.find(x => x.selected)?.value ?? this._value; return this._value; }
  set value(value) { this._value = String(value ?? ''); if (this.tagName === 'SELECT')
    this.options.forEach(x => x.selected = x.value === this._value); }
  get textContent() { return this._text + this.children.map(x => x.textContent).join(''); }
  set textContent(value) { this._text = String(value ?? ''); this.children = []; }
  get innerHTML() { return this._html ?? this.textContent; }
  set innerHTML(value) { this._html = String(value); this._text = ''; this.children = []; parse(String(value), this.ownerDocument, this); }
  get childNodes() { return this.children; }
  get firstElementChild() { return this.children[0] ?? null; }
  get nextElementSibling() { const list = this.parentElement?.children ?? []; return list[list.indexOf(this) + 1] ?? null; }
  get options() { return this.querySelectorAll('option'); }
  get selectedOptions() { return this.options.filter(x => x.selected); }
  get elements() { return this.querySelectorAll('input,select,textarea,button'); }
  appendChild(node) { if (node.tagName === 'FRAGMENT') {
    for (const child of [...node.children])
      this.appendChild(child);
    return node;
  } node.remove(); node.parentElement = this; this.children.push(node); return node; }
  append(...nodes) { nodes.forEach(x => this.appendChild(typeof x === 'string' ? this.ownerDocument.createTextNode(x) : x)); }
  prepend(node) { node.remove(); node.parentElement = this; this.children.unshift(node); }
  replaceChildren(...nodes) { this.children = []; this._text = ''; this.append(...nodes); }
  remove() { if (this.parentElement)
    this.parentElement.children = this.parentElement.children.filter(x => x !== this); this.parentElement = null; }
  insertAdjacentElement(where, node) { if (!this.parentElement)
    return; node.parentElement = this.parentElement; const index = this.parentElement.children.indexOf(this); this.parentElement.children.splice(where === 'afterend' ? index + 1 : index, 0, node); }
  matches(selector) {
    if (selector.includes(','))
      return selector.split(',').some(x => this.matches(x.trim()));
    const checked = selector.endsWith(':checked');
    selector = selector.replace(/:(checked|selected|disabled|enabled|not\([^)]*\))/g, '');
    const tag = selector.match(/^[a-zA-Z][\w-]*/)?.[0];
    if (tag && this.tagName !== tag.toUpperCase())
      return false;
    for (const [, id] of selector.matchAll(/#([\w-]+)/g))
      if (this.id !== id)
        return false;
    for (const [, name] of selector.matchAll(/\.([\w-]+)/g))
      if (!this.classes().includes(name))
        return false;
    for (const [, key, value] of selector.matchAll(/\[([^=\]\s]+)(?:=["']?([^"'\]]*)["']?)?\]/g)) {
      const actual = this.getAttribute(key);
      if (actual === null)
        return false;
      if (value !== undefined && actual !== value)
        return false;
    }
    return !checked || this.checked || this.selected;
  }
  querySelectorAll(selector) {
    const result = [];
    const segments = selector.trim().split(/\s+(?![^\[]*\])/);
    const last = segments.pop();
    const visit = node => { for (const child of node.children) {
      if (child.matches(last)) {
        let ancestor = child.parentElement;
        let matches = true;
        for (let i = segments.length - 1; i >= 0; i--) {
          while (ancestor && !ancestor.matches(segments[i]))
            ancestor = ancestor.parentElement;
          if (!ancestor) {
            matches = false;
            break;
          }
          ancestor = ancestor.parentElement;
        }
        if (matches)
          result.push(child);
      }
      visit(child);
    } };
    if (selector.includes(','))
      return [...new Set(selector.split(',').flatMap(x => this.querySelectorAll(x.trim())))];
    visit(this);
    return result;
  }
  querySelector(selector) { return this.querySelectorAll(selector)[0] ?? null; }
  closest(selector) { let n = this; while (n) {
    if (n.matches(selector))
      return n;
    n = n.parentElement;
  } return null; }
  contains(node) { return node === this || this.children.some(x => x.contains(node)); }
  cloneNode(deep) { const node = new ViewElement(this.tagName.toLowerCase(), this.ownerDocument); for (const [key, value] of this.attributes)
    node.setAttribute(key, value); node._text = this._text; node._value = this._value; node.className = this.className; if (deep) {
    this.children.forEach(x => node.appendChild(x.cloneNode(true)));
    if (this.content)
      this.content.children.forEach(x => node.content.appendChild(x.cloneNode(true)));
  } return node; }
  addEventListener(type, callback, options) { const list = this.listeners.get(type) ?? []; list.push({ callback, once: options?.once }); this.listeners.set(type, list); }
  async emit(type, extra = {}) { const event = { target: this, preventDefault() { }, stopPropagation() { }, ...extra }; const list = [...(this.listeners.get(type) ?? [])]; this.listeners.set(type, list.filter(x => !x.once)); return Promise.all(list.map(x => x.callback(event))); }
  dispatchEvent(event) { this.emit(event.type, { target: this }); return true; }
  checkValidity() { return !this.validationMessage && (!this.required || Boolean(this.value)) && this.elements.every(x => x.checkValidity()); }
  reportValidity() { return this.checkValidity(); }
  setCustomValidity(message) { this.validationMessage = message; }
  focus() { this.ownerDocument.activeElement = this; }
  reset() { this.elements.forEach(x => { x.value = x.getAttribute('value') ?? ''; x.checked = x.attributes.has('checked'); }); }
}
function parse(html, doc, parent) {
  const stack = [parent];
  for (const token of html.match(/<!--[\s\S]*?-->|<[^>]*>|[^<]+/g) ?? []) {
    if (token.startsWith('<!--') || token.startsWith('<!'))
      continue;
    if (token.startsWith('</')) {
      if (stack.length > 1)
        stack.pop();
      continue;
    }
    if (token.startsWith('<')) {
      const tag = token.match(/^<([\w-]+)/)?.[1];
      if (!tag)
        continue;
      const node = doc.createElement(tag);
      const attributes = token.slice(tag.length + 1).replace(/\/?\s*>$/, '');
      for (const [, key, quoted, single, bare] of attributes.matchAll(/([^\s=<>\/]+)(?:\s*=\s*(?:"([^"]*)"|'([^']*)'|([^\s>]+)))?/g))
        node.setAttribute(key, decode(quoted ?? single ?? bare ?? ''));
      stack.at(-1).appendChild(node);
      if (!voidTags.has(tag.toLowerCase()) && !token.endsWith('/>'))
        stack.push(node.content ?? node);
    }
    else
      stack.at(-1)._text += decode(token);
  }
}
class ViewDocument extends ViewElement {
  constructor(html) { super('document', null); this.ownerDocument = this; parse(html, this, this); }
  createElement(tag) { return new ViewElement(tag, this); }
  createDocumentFragment() { return this.createElement('fragment'); }
  createTextNode(text) { const node = this.createElement('text'); node.textContent = text; return node; }
  getElementById(id) { return this.querySelector('#' + id); }
}

const projectRoot = path.resolve(__dirname, '../../..');
function readView(name) {
  const root = path.join(projectRoot, 'src/AGPTUG.Web/Views');
  const walk = dir => fs.readdirSync(dir, { withFileTypes: true }).flatMap(x => x.isDirectory() ? walk(path.join(dir, x.name)) : [path.join(dir, x.name)]);
  const file = walk(root).find(file => path.basename(file).toLowerCase() === name.toLowerCase() + '.cshtml');
  if (!file)
    throw new Error('Vista ausente: ' + name);
  function expand(file, seen = new Set()) { if (seen.has(file))
    return ''; seen.add(file); return fs.readFileSync(file, 'utf8').replace(/<partial\s+name="~\/Views\/([^"]+)"[^>]*\/>/g, (_match, relative) => expand(path.join(root, relative), new Set(seen))).replace(/@await\s+Html\.PartialAsync\("~\/Views\/([^"]+)"\)/g, (_match, relative) => expand(path.join(root, relative), seen)); }
  return new ViewDocument(expand(file));
}
module.exports = { ViewDocument, ViewElement, readView };
