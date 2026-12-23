/* Cache-aware loader for the split game pack.
 *
 * boot.js hands the manifest from pack-parts.js (written by tools/package_web.py) to
 * PackLoader.load(). Every part is fetched once, checked against the sha256 in the
 * manifest, and kept in the Cache API under that hash, so a second visit reads the
 * parts from browser storage instead of the network. When the Cache API is not
 * available (file://, private windows, old browsers) it falls back to plain fetching.
 *
 * window.PACK_PARTS = {
 *   base: "parts/", source: "index.pck", totalSize: 123, partSize: 99,
 *   sha256: "<whole pack>", parts: [{ name, size, sha256 }, ...]
 * }
 *
 * Usage (see boot.js):
 *   var pack = await PackLoader.load(window.PACK_PARTS, {
 *     onProgress: function (loaded, total, info) { ... info.index, info.count, info.cached ... }
 *   });
 *   config.mainPack = pack.url;   // Blob URL of the assembled pack
 *   pack.fromCache; pack.cachedParts; pack.revoke();
 *
 * No build step: plain browser JS, loaded before boot.js.
 */
(function () {
  'use strict';

  var CACHE_NAME = 'domekeeper-pack-v1';
  var KEY_PREFIX = '/.pack-cache/';
  var hasSubtle = !!(window.crypto && window.crypto.subtle && window.crypto.subtle.digest);

  function keyFor(sha256) {
    return new Request(location.origin + KEY_PREFIX + sha256);
  }

  function hex(buffer) {
    var bytes = new Uint8Array(buffer), out = '';
    for (var i = 0; i < bytes.length; i++) out += (bytes[i] < 16 ? '0' : '') + bytes[i].toString(16);
    return out;
  }

  async function sha256(blob) {
    return hex(await crypto.subtle.digest('SHA-256', await blob.arrayBuffer()));
  }

  function openCache() {
    if (!('caches' in window)) return Promise.resolve(null);
    try {
      return caches.open(CACHE_NAME).catch(function () { return null; });
    } catch (e) {
      return Promise.resolve(null);
    }
  }

  // Delete cache entries the current manifest does not list (older game versions).
  function prune(cache, keep) {
    return cache.keys().then(function (requests) {
      var deletions = [];
      requests.forEach(function (request) {
        var at = request.url.indexOf(KEY_PREFIX);
        var sha = at >= 0 ? request.url.slice(at + KEY_PREFIX.length) : null;
        if (!sha || !keep[sha]) deletions.push(cache.delete(request));
      });
      return Promise.all(deletions).then(function () { return deletions.length; });
    }).catch(function () { return 0; });
  }

  function errText(e) {
    return e && e.message ? e.message : String(e);
  }

  // Read a response body, reporting received bytes as they arrive. Falls back to
  // response.blob() when the browser does not expose a readable stream.
  async function readBody(response, onBytes) {
    var body = response.body;
    if (!body || !body.getReader) return response.blob();
    var reader = body.getReader();
    var chunks = [], received = 0;
    for (;;) {
      var step = await reader.read();
      if (step.done) break;
      chunks.push(step.value);
      received += step.value.length;
      if (onBytes) onBytes(received);
    }
    return new Blob(chunks, { type: 'application/octet-stream' });
  }

  async function fetchPart(url, mode, onBytes) {
    var response;
    try {
      response = await fetch(url, { cache: mode || 'no-cache' });
    } catch (e) {
      throw new Error('Could not fetch ' + url + ' (' + errText(e) + ')');
    }
    if (!response.ok) throw new Error('Could not fetch ' + url + ' (HTTP ' + response.status + ')');
    try {
      return await readBody(response, onBytes);
    } catch (e) {
      throw new Error('Could not fetch ' + url + ' (' + errText(e) + ')');
    }
  }

  function sizeError(part, blob) {
    return new Error(part.name + ' is ' + blob.size + ' bytes, expected ' + part.size + ' (incomplete upload?)');
  }

  // Why a blob is not the part the manifest describes, or null when it is.
  async function checkPart(blob, part) {
    if (part.size && blob.size !== part.size) return sizeError(part, blob);
    if (part.sha256 && hasSubtle && (await sha256(blob)) !== part.sha256.toLowerCase()) {
      return new Error(part.name + ' failed its sha256 check (corrupt download, or a stale file on the server)');
    }
    return null;
  }

  // Fetch one part and prove it is the bytes the manifest describes. A mismatch retries
  // once with the HTTP cache bypassed: part names are reused between game versions, so a
  // stale HTTP cache entry is the most likely cause.
  async function fetchChecked(url, part, onBytes) {
    var blob = await fetchPart(url, null, onBytes);
    var problem = await checkPart(blob, part);
    if (problem) {
      blob = await fetchPart(url, 'reload', onBytes);
      problem = await checkPart(blob, part);
      if (problem) throw problem;
    }
    return blob;
  }

  async function store(cache, part, blob, keep) {
    if (!cache || !part.sha256) return;
    try {
      await cache.put(keyFor(part.sha256), new Response(blob, { headers: { 'content-type': 'application/octet-stream' } }));
    } catch (e) {
      // Most likely out of quota: drop everything the current manifest does not need
      // and try once more for this part. A part that cannot be stored is simply fetched
      // again next time; the game keeps running either way.
      var freed = await prune(cache, keep);
      if (!freed) return;
      try {
        await cache.put(keyFor(part.sha256), new Response(blob, { headers: { 'content-type': 'application/octet-stream' } }));
      } catch (e2) { /* keep playing without the cache */ }
    }
  }

  /* Load every part, validate it, cache it and return a Blob URL for the whole pack.
   * options.onProgress(loaded, total, info) is called after every part.
   * options.cache = false skips browser storage. */
  async function load(manifest, options) {
    options = options || {};
    var report = typeof options.onProgress === 'function' ? options.onProgress : function () { };
    var list = manifest && Array.isArray(manifest.parts) ? manifest.parts : [];
    if (!list.length) throw new Error('pack-parts.js lists no parts');
    var base = manifest.base || 'parts/';
    var total = manifest.totalSize || list.reduce(function (n, part) { return n + (part.size || 0); }, 0);
    var keep = {};
    list.forEach(function (part) { if (part.sha256) keep[part.sha256] = 1; });

    var cache = options.cache === false || !hasSubtle ? null : await openCache();
    if (cache) prune(cache, keep);

    var blobs = [], loaded = 0, cachedParts = 0;
    for (var i = 0; i < list.length; i++) {
      var part = list[i];
      var blob = null;
      var fromCache = false;

      if (cache) {
        try {
          var hit = await cache.match(keyFor(part.sha256));
          if (hit) {
            blob = await hit.blob();
            if (part.size && blob.size !== part.size) {
              cache.delete(keyFor(part.sha256)); // damaged entry, fetch it again
              blob = null;
            } else {
              fromCache = true;
              cachedParts++;
            }
          }
        } catch (e) {
          blob = null;
        }
      }

      if (!blob) {
        var before = loaded, seen = loaded;
        blob = await fetchChecked(base + part.name, part, function (bytes) {
          // A validation retry restarts the part; never let the bar go backwards.
          seen = Math.max(seen, before + bytes);
          report(seen, total, { index: i + 1, count: list.length, name: part.name, cached: false });
        });
        await store(cache, part, blob, keep);
      }

      blobs.push(blob);
      loaded += blob.size;
      report(loaded, total, { index: i + 1, count: list.length, name: part.name, cached: fromCache });
    }

    if (manifest.totalSize && loaded !== manifest.totalSize) {
      throw new Error('the parts add up to ' + loaded + ' bytes, expected ' + manifest.totalSize);
    }

    var url = URL.createObjectURL(new Blob(blobs, { type: 'application/octet-stream' }));
    return {
      url: url,
      size: loaded,
      parts: list.length,
      cachedParts: cachedParts,
      fromCache: cachedParts === list.length,
      revoke: function () { URL.revokeObjectURL(url); }
    };
  }

  // Drop every cached part (a "clear cached game data" menu entry, or before an update).
  function clearCache() {
    return openCache().then(function (cache) {
      if (!cache) return 0;
      return cache.keys().then(function (requests) {
        return Promise.all(requests.map(function (request) { return cache.delete(request); })).then(function () {
          return requests.length;
        });
      });
    });
  }

  window.PackLoader = {
    load: load,
    clearCache: clearCache,
    cacheName: CACHE_NAME,
    canValidate: hasSubtle
  };
})();
