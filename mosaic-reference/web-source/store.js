// Everything is saved on the phone first. The server is only a meeting point.
// Each record: { id, kind, data, updated, dirty }. dirty = not yet on the server.

function openIdb(name) {
  return new Promise((ok, fail) => {
    const r = indexedDB.open(name, 1);
    r.onupgradeneeded = () => {
      r.result.createObjectStore('records', { keyPath: 'id' });
      r.result.createObjectStore('meta');
    };
    r.onsuccess = () => ok(r.result);
    r.onerror = () => fail(r.error);
  });
}
const done = tx => new Promise((ok, fail) => {
  tx.oncomplete = () => ok();
  tx.onerror = tx.onabort = () => fail(tx.error);
});
const result = req => new Promise((ok, fail) => {
  req.onsuccess = () => ok(req.result);
  req.onerror = () => fail(req.error);
});

// Take a server record unless the phone has a newer change of its own.
export const shouldTake = (mine, theirs) => !mine || theirs.updated >= mine.updated;

export class Store {
  records = new Map();
  serverId = null;
  since = 0;
  #running = null;

  async open(name = 'mosaic') { this.db = await openIdb(name); await this.load(); }

  async load() {
    const tx = this.db.transaction(['records', 'meta']);
    const [all, sync] = await Promise.all([
      result(tx.objectStore('records').getAll()), result(tx.objectStore('meta').get('sync'))]);
    this.records = new Map(all.map(r => [r.id, r]));
    ({ serverId: this.serverId, since: this.since } = sync ?? { serverId: null, since: 0 });
  }

  async #write(records) {
    const tx = this.db.transaction(['records', 'meta'], 'readwrite');
    for (const r of records) tx.objectStore('records').put(r);
    tx.objectStore('meta').put({ serverId: this.serverId, since: this.since }, 'sync');
    await done(tx);
  }

  async put(id, kind, data) {
    // Always later than the version it replaces, even if the phone's clock is slow.
    const updated = Math.max(Date.now(), (this.records.get(id)?.updated ?? 0) + 1);
    const r = { id, kind, data, updated, dirty: true };
    this.records.set(id, r);
    await this.#write([r]);
  }

  dirty() { return [...this.records.values()].filter(r => r.dirty); }

  // Only one sync at a time. Throws when the server can't be reached.
  sync() { return this.#running ??= this.#sync().finally(() => { this.#running = null; }); }

  async #sync() {
    for (let attempt = 0; attempt < 2; attempt++) {
      const res = await fetch('/api/sync', {
        method: 'POST',
        headers: { 'content-type': 'application/json' },
        body: JSON.stringify({
          serverId: this.serverId, since: this.since,
          changes: this.dirty().map(({ dirty, ...r }) => r),
        }),
        signal: AbortSignal.timeout(8000),
      });
      if (!res.ok) throw new Error(`Server answered ${res.status}`);
      const reply = await res.json();
      this.serverId = reply.serverId;

      if (reply.reset) { // new or restored server: send it everything we have
        this.since = 0;
        const all = [...this.records.values()].map(r => ({ ...r, dirty: true }));
        for (const r of all) this.records.set(r.id, r);
        await this.#write(all);
        continue;
      }
      this.since = reply.rev;
      const taken = reply.records
        .filter(r => shouldTake(this.records.get(r.id), r))
        .map(r => ({ ...r, dirty: false }));
      for (const r of taken) this.records.set(r.id, r);
      await this.#write(taken);
      return;
    }
    throw new Error('Server kept asking for a reset');
  }
}
