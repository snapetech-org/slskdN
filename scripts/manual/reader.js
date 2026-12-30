'use strict';
const byId = id => document.getElementById(id);
const {pages, sections, revision} = JSON.parse(byId('data').textContent);
const [entry, query, statusLine, topics, outline, menu] =
  ['article', 'q', 'status', 'topics', 'outline', 'menu'].map(byId);
const home = 'docs/README.md';
const narrow = matchMedia('(max-width: 760px)');
const theme = byId('theme');
function setTheme(dark) {
  document.documentElement.dataset.theme = dark ? 'dark' : 'light';
  theme.textContent = dark ? 'Light mode' : 'Dark mode';
}
setTheme(matchMedia('(prefers-color-scheme: dark)').matches);
theme.onclick = () => setTheme(document.documentElement.dataset.theme !== 'dark');
menu.open = !narrow.matches;
narrow.onchange = () => { menu.open = !narrow.matches; };

function link(label, route, className) {
  const node = document.createElement('a');
  node.href = '#/' + route;
  node.textContent = label;
  if (className) node.className = className;
  return node;
}
for (const [path, name] of [[home,'Manual home'], ...sections, ['docs/index.md','All documents A–Z']]) {
  topics.append(link(name, path));
}
byId('revision').textContent = revision === 'main' ? 'Working copy · main' : 'Revision ' + revision.slice(0, 10);
function render() {
  window.clearTimeout(timer);
  query.value = '';
  const [path, anchor] = location.hash.slice(2).split('#');
  const key = Object.hasOwn(pages, path) ? path : home;
  const page = pages[key];
  document.title = page.name + ' · slskdN manual';
  byId('source').href = 'https://github.com/snapetech-org/slskdN/blob/' + revision + '/' + key;
  statusLine.textContent = page.engineering ? 'Engineering notes · Check current guides before using design examples.' : '';
  if (path && path !== key) statusLine.textContent = 'Unknown topic. Choose a guide below.';
  // Only the build-time Markdown renderer supplies HTML. User input is always text.
  entry.innerHTML = page.body;
  outline.replaceChildren();
  for (const heading of entry.querySelectorAll('h2[id], h3[id]')) {
    outline.append(link(heading.textContent, key + '#' + heading.id));
  }
  for (const a of topics.children) {
    if (a.hash === '#/' + (page.section || key)) a.setAttribute('aria-current', 'page');
    else a.removeAttribute('aria-current');
  }
  if (narrow.matches) menu.open = false;
  const target = anchor && Array.from(entry.querySelectorAll('[id]')).find(el => el.id === anchor);
  if (target) target.scrollIntoView();
  else window.scrollTo(0, 0);
}

function rank(index, value) {
  const terms = value.toLowerCase().trim().split(/\s+/);
  const hits = [];
  for (const item of index) {
    if (!terms.every(term => item.text.includes(term))) continue;
    const history = item.key === 'docs/CHANGELOG.md' || item.key === 'docs/index.md';
    const score = terms.filter(term => item.title.includes(term)).length * 8
      + terms.filter(term => item.key.toLowerCase().includes(term)).length * 3
      + Number(item.text.includes(value.toLowerCase())) * 2
      + Math.min(3, item.text.split(terms[0], 4).length - 1)
      - Number(item.engineering) * 4 - Number(history) * 5;
    hits.push({...item, score, offset: item.text.indexOf(terms[0])});
  }
  return hits.sort((a, b) => b.score - a.score || a.name.localeCompare(b.name));
}

let index;
let timer;
function search() {
  const value = query.value.trim();
  if (!value) return render();
  if (!index) {
    const temp = document.createElement('template');
    index = Object.entries(pages).map(([key, page]) => {
      temp.innerHTML = page.body;
      const plain = temp.content.textContent.replace(/\s+/g, ' ');
      return {key, plain, text: plain.toLowerCase(), title: page.name.toLowerCase(),
              name: page.name, engineering: page.engineering};
    });
  }
  const results = rank(index, value);
  statusLine.textContent = results.length ? results.length + ' matching pages' : 'No matches. Try a shorter term or a setting name.';
  outline.replaceChildren();
  entry.replaceChildren();
  for (const result of results) {
    const excerpt = document.createElement('p');
    excerpt.className = 'excerpt';
    const start = Math.max(0, result.offset - 65);
    excerpt.textContent = (start ? '…' : '') + result.plain.slice(start, start + 210) + '…';
    entry.append(link(result.name, result.key, 'hit'), excerpt);
  }
  window.scrollTo(0, 0);
}
query.addEventListener('input', () => {
  clearTimeout(timer);
  timer = setTimeout(search, 110);
});
document.addEventListener('keydown', event => {
  if (event.key === '/' && event.target !== query && !event.ctrlKey && !event.metaKey) {
    event.preventDefault();
    query.focus();
  } else if (event.key === 'Escape' && (query.value || event.target === query)) {
    query.blur();
    render();
  }
});
document.addEventListener('click', event => {
  const target = event.target.closest('a');
  if (target && target.getAttribute('href') === location.hash) {
    event.preventDefault();
    render();
  }
});
window.addEventListener('hashchange', render);
render();
