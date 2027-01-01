import { Store } from './store.js';
import { tile, COLOURS, PATTERNS } from './tiles.js';
import { toDay, fromDay, addDays, isDue, streak, monthDays, weekday } from './logic.js';

const store = new Store();
const $ = id => document.getElementById(id);
const DAY_NAMES = ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday'];
const format = (day, opts) => new Intl.DateTimeFormat('en-GB', opts).format(fromDay(day));
const longDay = day => format(day, { weekday: 'long', day: 'numeric', month: 'long' });
const plural = (n, word) => `${n} ${word}${n === 1 ? '' : 's'}`;

// Small element builder. Text goes in as text, never as HTML.
function h(tag, props = {}, ...children) {
  const el = document.createElement(tag);
  for (const [k, v] of Object.entries(props)) {
    if (k.startsWith('on')) el.addEventListener(k.slice(2), v);
    else if (k === 'class') el.className = v;
    else if (v !== false && v != null) el.setAttribute(k, v === true ? '' : v);
  }
  el.append(...children.filter(c => c != null));
  return el;
}

// ---- Data ----
const habits = () => [...store.records.values()]
  .filter(r => r.kind === 'habit' && !r.data.deleted)
  .sort((a, b) => a.data.created - b.data.created)
  .map(r => ({ id: r.id, ...r.data }));
const tickId = (habit, day) => `${habit.id}:${day}`;
const isDone = (habit, day) => store.records.get(tickId(habit, day))?.data.done === true;
function firstDone(habit, today) {
  let first = today;
  for (const r of store.records.values())
    if (r.kind === 'tick' && r.data.done && r.data.habit === habit.id && r.data.day < first) first = r.data.day;
  return first;
}
const streakOf = (habit, today) => streak(habit, d => isDone(habit, d), today, firstDone(habit, today));

async function save(id, kind, data) {
  const write = store.put(id, kind, data); // memory changes at once, disk follows
  render();
  try { await write; } catch (e) {
    console.error(e);
    setStatus('bad', 'This phone could not save the change. Check its free space.');
    return;
  }
  sync();
}
let justLaid = null; // the one tile to animate
function toggle(habit, day) {
  const done = !isDone(habit, day);
  justLaid = done ? tickId(habit, day) : null;
  save(tickId(habit, day), 'tick', { habit: habit.id, day, done });
}

// ---- Sync ----
function setStatus(kind, text) { $('status').className = kind; $('status').textContent = text; }
function showStatus(reached) {
  const waiting = store.dirty().length;
  if (reached) setStatus('ok', 'Synced with home');
  else if (waiting) setStatus('wait', `Saved on this phone. ${plural(waiting, 'change')} will sync at home.`);
  else setStatus('wait', 'Away from home. Everything is saved.');
}
let again = false;
let busy = false;
async function sync() {
  if (busy) { again = true; return; }
  busy = true;
  try {
    do {
      again = false;
      try { await store.sync(); render(); showStatus(true); }
      catch { showStatus(false); }
    } while (again);
  } finally { busy = false; }
}

// ---- Today ----
function tileButton(habit, day, today, extra = '') {
  const done = isDone(habit, day);
  const id = tickId(habit, day);
  const cls = ['tile', extra, done && 'done', !isDue(habit, day) && 'rest', id === justLaid && 'laid'].filter(Boolean).join(' ');
  return h('button', {
    class: cls, type: 'button', 'aria-pressed': String(done),
    'aria-label': `${habit.name}, ${day === today ? 'today' : longDay(day)}`,
    'data-key': extra + id, disabled: day > today,
    onclick: () => toggle(habit, day),
  }, done ? tile(habit.pattern, habit.colour) : null);
}

function renderToday(today) {
  const list = habits();
  $('date').textContent = longDay(today);
  const due = list.filter(x => isDue(x, today));
  const left = due.filter(x => !isDone(x, today)).length;
  $('left').textContent = !list.length ? '' : !due.length ? 'Nothing planned today'
    : left ? `${left} left today` : 'All done for today';
  $('empty').hidden = list.length > 0;
  $('list').hidden = !list.length;

  const days = Array.from({ length: 7 }, (_, i) => addDays(today, i - 6));
  const head = h('div', { class: 'row head', 'aria-hidden': 'true' },
    ...days.map(d => h('span', {}, d === today ? 'Today' : DAY_NAMES[weekday(d)].slice(0, 2))));
  $('list').replaceChildren(head, ...list.map(x => {
    const s = streakOf(x, today);
    return h('section', { class: 'row' },
      h('button', { class: 'name', type: 'button', 'data-key': 'name' + x.id, onclick: () => openDetail(x.id) },
        h('span', {}, x.name),
        h('small', {}, s > 1 ? `${s} in a row` : 'History')),
      ...days.map(d => tileButton(x, d, today, d === today ? 'big' : '')));
  }));
}

// ---- One habit's history ----
let open = null; // { id, year, month }
function openDetail(id) {
  const d = new Date();
  open = { id, year: d.getFullYear(), month: d.getMonth() };
  render();
  $('detail').showModal();
}
function moveMonth(n) {
  const d = new Date(open.year, open.month + n, 1);
  open.year = d.getFullYear(); open.month = d.getMonth();
  render();
}
function renderDetail(today) {
  if (!open) return;
  const habit = habits().find(x => x.id === open.id);
  if (!habit) { $('detail').close(); return; }
  const days = monthDays(open.year, open.month);
  const count = days.filter(d => isDone(habit, d)).length;
  const s = streakOf(habit, today);
  $('detail-name').textContent = habit.name;
  $('detail-sum').textContent = `${plural(count, 'day')} done this month. ${s ? `${s} in a row now.` : 'No streak right now.'}`;
  $('month').textContent = format(days[0], { month: 'long', year: 'numeric' });
  $('next').disabled = days.at(-1) >= today;
  $('grid').replaceChildren(
    ...DAY_NAMES.map(n => h('span', { class: 'wd', 'aria-hidden': 'true' }, n.slice(0, 2))),
    ...Array.from({ length: weekday(days[0]) }, () => h('span')),
    ...days.map(d => {
      const b = tileButton(habit, d, today, 'cell');
      if (!isDone(habit, d)) b.textContent = String(Number(d.slice(8)));
      return b;
    }));
}

// ---- Add or edit ----
let editing = null;
function choices(legend, name, items, selected) {
  return h('fieldset', { class: 'choices' }, h('legend', {}, legend),
    ...items.map((it, i) => h('label', { title: it.name },
      h('input', { type: 'radio', name, value: i, 'aria-label': it.name, checked: i === selected }),
      h('span', { class: 'swatch' }))));
}
function openEdit(habit) {
  editing = habit;
  const n = habits().length;
  const v = habit ?? { name: '', days: [0, 1, 2, 3, 4, 5, 6], colour: n % COLOURS.length, pattern: n % PATTERNS.length };
  $('edit-title').textContent = habit ? 'Edit habit' : 'New habit';
  $('save').textContent = habit ? 'Save changes' : 'Add habit';
  $('remove').hidden = !habit;
  $('name').value = v.name;
  $('error').textContent = '';
  $('picks').replaceChildren(
    h('fieldset', { class: 'days' }, h('legend', {}, 'Which days?'),
      ...DAY_NAMES.map((d, i) => h('label', {},
        h('input', { type: 'checkbox', name: 'day', value: i, 'aria-label': d, checked: v.days.includes(i) }),
        h('span', {}, d.slice(0, 2))))),
    choices('Colour', 'colour', COLOURS, v.colour),
    choices('Tile', 'pattern', PATTERNS, v.pattern));
  paintSwatches();
  $('edit').showModal();
  if (!habit) $('name').focus();
}
const picked = name => Number(document.querySelector(`input[name=${name}]:checked`).value);
function paintSwatches() {
  const colour = picked('colour'), pattern = picked('pattern');
  document.querySelectorAll('input[name=colour]').forEach((el, i) => el.nextSibling.replaceChildren(tile(pattern, i)));
  document.querySelectorAll('input[name=pattern]').forEach((el, i) => el.nextSibling.replaceChildren(tile(i, colour)));
}
function submitEdit(e) {
  e.preventDefault();
  const name = $('name').value.trim();
  const days = [...document.querySelectorAll('input[name=day]:checked')].map(x => Number(x.value));
  if (!name) { $('error').textContent = 'Give the habit a name.'; $('name').focus(); return; }
  if (!days.length) { $('error').textContent = 'Pick at least one day.'; return; }
  // A random id, so two phones can add habits offline without clashing.
  const { id, ...old } = editing ?? { id: crypto.randomUUID(), created: Date.now() };
  $('edit').close();
  save(id, 'habit', { ...old, name, days, colour: picked('colour'), pattern: picked('pattern') });
}
function removeHabit() {
  if (!confirm(`Delete "${editing.name}" and its history?`)) return;
  const { id, ...data } = editing;
  $('edit').close();
  save(id, 'habit', { ...data, deleted: true });
}

// ---- Start ----
function render() {
  const key = document.activeElement?.dataset?.key;
  const today = toDay(new Date());
  renderToday(today);
  renderDetail(today);
  justLaid = null;
  if (key) document.querySelector(`[data-key="${CSS.escape(key)}"]`)?.focus({ preventScroll: true });
}

$('add').onclick = () => openEdit(null);
$('prev').onclick = () => moveMonth(-1);
$('next').onclick = () => moveMonth(1);
$('close').onclick = () => $('detail').close();
$('detail').onclose = () => { open = null; };
$('change').onclick = () => openEdit(habits().find(x => x.id === open.id));
$('form').onsubmit = submitEdit;
$('picks').onchange = paintSwatches;
$('cancel').onclick = () => $('edit').close();
$('remove').onclick = removeHabit;

try {
  await store.open();
  render();
  sync();
  addEventListener('online', sync);
  // Opening the app again: pick up a new day and other devices' changes.
  document.addEventListener('visibilitychange', () => {
    if (document.visibilityState === 'visible') { render(); sync(); }
  });
  setInterval(() => { if (document.visibilityState === 'visible') { render(); sync(); } }, 60_000);
  navigator.storage?.persist?.(); // ask the phone not to clear our data
} catch (e) {
  console.error(e);
  setStatus('bad', 'This browser is blocking storage. Turn off private browsing and reload.');
}
if ('serviceWorker' in navigator) navigator.serviceWorker.register('/sw.js').catch(console.error);
else setStatus('bad', 'Offline use needs the secure https address.');
