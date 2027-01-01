import test from 'node:test';
import assert from 'node:assert/strict';
import { openDb, isValidSync } from '../db.js';
import { createApp } from '../server.js';
import { streak, addDays, weekday, monthDays } from '../public/logic.js';
import { shouldTake } from '../public/store.js';

const tick = (id, done, updated) => ({ id, kind: 'tick', data: { done }, updated });

test('a second phone receives what the first one sent', () => {
  const db = openDb(':memory:');
  const a = db.sync({ since: 0, changes: [tick('x', true, 10)] });
  const b = db.sync({ since: 0, changes: [] });
  assert.deepEqual(b.records, [tick('x', true, 10)]);
  assert.deepEqual(db.sync({ serverId: a.serverId, since: a.rev, changes: [] }).records, []);
});

test('a late sync of an older change loses, and the phone is told the winner', () => {
  const db = openDb(':memory:');
  const { rev, serverId } = db.sync({ since: 0, changes: [tick('x', true, 20)] });
  const late = db.sync({ serverId, since: rev, changes: [tick('x', false, 10)] });
  assert.deepEqual(late.records, [tick('x', true, 20)]);
});

test('sending the same change twice is harmless', () => {
  const db = openDb(':memory:');
  const first = db.sync({ since: 0, changes: [tick('x', true, 10)] });
  const second = db.sync({ since: 0, changes: [tick('x', true, 10)] });
  assert.equal(second.rev, first.rev);
});

test('a wiped or restored server asks for everything again', () => {
  const db = openDb(':memory:');
  assert.equal(db.sync({ serverId: 'another', since: 5, changes: [] }).reset, true);
  const { serverId } = db.sync({ since: 0, changes: [] });
  assert.equal(db.sync({ serverId, since: 99, changes: [] }).reset, true);
});

test('bad sync data is refused', () => {
  assert.equal(isValidSync({ since: 0, changes: [tick('x', true, 1)] }), true);
  for (const bad of [null, {}, { since: -1, changes: [] }, { since: 0, changes: [{ id: 'x' }] }, { since: 0, changes: [null] }])
    assert.equal(isValidSync(bad), false);
});

test('an edit made on the phone during a sync is kept', () => {
  assert.equal(shouldTake({ updated: 11 }, { updated: 10 }), false);
  assert.equal(shouldTake({ updated: 10 }, { updated: 10 }), true);
  assert.equal(shouldTake(undefined, { updated: 1 }), true);
});

test('streaks: today can still be open, rest days are skipped, gaps end it', () => {
  const daily = { days: [0, 1, 2, 3, 4, 5, 6] }, weekdays = { days: [0, 1, 2, 3, 4] };
  const on = (...d) => day => d.includes(day);
  assert.equal(streak(daily, on('2026-12-30', '2026-12-31'), '2027-01-01', '2026-12-30'), 2);
  assert.equal(streak(daily, on('2026-12-29', '2026-12-31', '2027-01-01'), '2027-01-01', '2026-12-29'), 2);
  // Friday and Monday, with a weekend between
  assert.equal(streak(weekdays, on('2027-01-01', '2027-01-04'), '2027-01-04', '2027-01-01'), 2);
});

test('dates cross months, years and clock changes', () => {
  assert.equal(addDays('2026-12-31', 1), '2027-01-01');
  assert.equal(addDays('2027-03-29', -1), '2027-03-28');
  assert.equal(weekday('2027-01-01'), 4);
  assert.equal(monthDays(2028, 1).length, 29);
});

test('http: serves the app, refuses odd paths and non-JSON posts', async t => {
  const server = createApp(openDb(':memory:')).listen(0);
  t.after(() => { server.close(); server.closeAllConnections(); });
  await new Promise(r => server.once('listening', r));
  const url = `http://localhost:${server.address().port}`;
  assert.equal((await fetch(url)).status, 200);
  assert.doesNotMatch(await (await fetch(url + '/sw.js')).text(), /__VERSION__/);
  assert.equal((await fetch(url + '/..%2fdb.js')).status, 404);
  assert.equal((await fetch(url + '/api/sync', { method: 'POST', body: '{}' })).status, 415);
  const post = body => fetch(url + '/api/sync', { method: 'POST', headers: { 'content-type': 'application/json' }, body });
  assert.equal((await post('{oops')).status, 400);
  assert.equal((await post(JSON.stringify({ since: 0, changes: [] }))).status, 200);
});
