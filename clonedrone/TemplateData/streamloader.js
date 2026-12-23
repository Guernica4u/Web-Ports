// Chunked, compressed streaming for the large build files.
//
// scripts/package_web.py gzips each big file as ONE stream and splits the compressed bytes into
// fixed-size parts (static hosts such as GitHub Pages cap single files at 100 MB and cannot set
// Content-Encoding). This wraps window.fetch so that when the Unity loader asks for e.g.
// Build/web.data, we fetch the parts in order, concatenate them into one ReadableStream, inflate it
// with DecompressionStream, and hand Unity a normal Response with the *uncompressed* Content-Length
// so its own progress reporting and IndexedDB data cache keep working.
(function () {
  'use strict';

  var manifest = null;          // { files: { "<name>": { size, encoding, parts:[...], partSizes:[...], type } } }
  var totals = { loaded: 0, total: 0 };
  var listeners = [];

  // Progress can fire once per network chunk; coalesce DOM updates to one per frame.
  var emitQueued = false;
  function emit() {
    if (emitQueued) return;
    emitQueued = true;
    var raf = window.requestAnimationFrame || function (fn) { return setTimeout(fn, 16); };
    raf(function () {
      emitQueued = false;
      listeners.forEach(function (fn) { fn(totals.loaded, totals.total); });
    });
  }

  function baseName(url) {
    var u = String(url).split('?')[0].split('#')[0];
    return u.substring(u.lastIndexOf('/') + 1);
  }

  function compressedSize(entry) {
    return (entry.partSizes || []).reduce(function (a, b) { return a + b; }, 0);
  }

  // A dropped part would fail a multi-GB load; retry a couple of times before giving up.
  function fetchPart(url, tries) {
    return realFetch(url, { cache: 'force-cache' }).then(function (res) {
      if (res.ok) return res;
      if (tries > 1) return fetchPart(url, tries - 1);
      throw new Error('HTTP ' + res.status + ' for ' + url);
    }, function (err) {
      if (tries > 1) return fetchPart(url, tries - 1);
      throw err;
    });
  }

  function concatParts(dir, entry) {
    var index = 0;
    var reader = null;
    var cancelled = false;
    return new ReadableStream({
      pull: function (controller) {
        function next() {
          if (cancelled) return Promise.resolve();
          if (reader) {
            return reader.read().then(function (r) {
              if (cancelled) return;
              if (r.done) { reader = null; return next(); }
              totals.loaded += r.value.byteLength; emit();
              controller.enqueue(r.value);
            });
          }
          if (index >= entry.parts.length) { controller.close(); return Promise.resolve(); }
          var partUrl = dir + entry.parts[index++];
          return fetchPart(partUrl, 3).then(function (res) {
            if (cancelled) { res.body.cancel(); return; }
            reader = res.body.getReader();
            return next();
          });
        }
        return next();
      },
      // Unity aborts a request (page hide, retry): stop downloading the remaining parts.
      cancel: function () {
        cancelled = true;
        if (reader) { reader.cancel(); reader = null; }
      }
    });
  }

  var realFetch = window.fetch.bind(window);

  window.WebPortStream = {
    onProgress: function (fn) { listeners.push(fn); },
    // Loads Build/manifest.json if the packager produced one; resolves either way.
    init: function (buildUrl) {
      return realFetch(buildUrl + '/manifest.json', { cache: 'no-cache' })
        .then(function (r) { return r.ok ? r.json() : null; })
        .catch(function () { return null; })
        .then(function (m) {
          manifest = m;
          if (m) {
            Object.keys(m.files).forEach(function (k) {
              totals.total += compressedSize(m.files[k]);
            });
          }
          return m;
        });
    },
    supported: typeof ReadableStream !== 'undefined' && typeof DecompressionStream !== 'undefined'
  };

  window.fetch = function (resource, init) {
    var url = typeof resource === 'string' ? resource : (resource && resource.url);
    var entry = manifest && url && manifest.files[baseName(url)];
    if (!entry) return realFetch(resource, init);

    // Unity's data cache revalidates with If-None-Match; answer from the manifest hash so a
    // cached build is reused without downloading anything.
    var etag = '"' + entry.sha256 + '"';
    var headers = (init && init.headers) || (resource && resource.headers);
    var inm = headers && (typeof headers.get === 'function' ? headers.get('If-None-Match') : (headers['If-None-Match'] || headers['if-none-match']));
    if (inm && inm === etag) {
      // Revalidated more than once (HEAD then GET, or a retry): subtract a file's size only once,
      // otherwise the progress total can go negative.
      if (!entry.cached) {
        entry.cached = true;
        totals.total = Math.max(0, totals.total - compressedSize(entry));
        emit();
      }
      return Promise.resolve(new Response(null, { status: 304, headers: { ETag: etag } }));
    }
    if (init && init.method === 'HEAD') {
      return Promise.resolve(new Response(null, { status: 200, headers: { ETag: etag, 'Content-Length': String(entry.size) } }));
    }

    var dir = url.substring(0, url.lastIndexOf('/') + 1);
    var body = concatParts(dir, entry);
    if (entry.encoding === 'gzip') body = body.pipeThrough(new DecompressionStream('gzip'));
    return Promise.resolve(new Response(body, {
      status: 200,
      headers: {
        'Content-Type': entry.type || 'application/octet-stream',
        'Content-Length': String(entry.size),
        'ETag': etag,
        'Last-Modified': new Date(entry.mtime * 1000).toUTCString()
      }
    }));
  };
})();
