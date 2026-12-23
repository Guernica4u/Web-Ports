// Save export/import and persistence for the web port. Unity mounts
// Application.persistentDataPath on IDBFS (IndexedDB); WebPort.jslib publishes that FS as
// window.WebPort once the game boots.
//
// Export format: { format: "clonedrone-webport-saves", version: 1,
//                  files: { "<relative path>": "<base64>" }, playerPrefs: "<base64>" | null }
// Desktop saves (%USERPROFILE%\AppData\LocalLow\Doborog\Clone Drone in the Danger Zone) can be
// imported too: scripts/saves_from_desktop.py packs that folder into the same JSON.
(function () {
  'use strict';

  var FORMAT = 'clonedrone-webport-saves';
  var VERSION = 1;
  // Engine/browser caches, not save data (mirrors scripts/saves_from_desktop.py).
  var SKIP_DIRS = { Cookies: 1, Unity: 1, HTTPCache: 1, Library: 1 };
  var SKIP_FILES = { Library: 1, 'Player.log': 1 };

  function toBase64(bytes) {
    var s = '';
    for (var i = 0; i < bytes.length; i += 0x8000) s += String.fromCharCode.apply(null, bytes.subarray(i, i + 0x8000));
    return btoa(s);
  }
  function fromBase64(b64) {
    var s = atob(b64), out = new Uint8Array(s.length);
    for (var i = 0; i < s.length; i++) out[i] = s.charCodeAt(i);
    return out;
  }

  function walk(FS, dir, rel, out) {
    FS.readdir(dir).forEach(function (name) {
      if (name === '.' || name === '..') return;
      var full = dir + '/' + name, r = rel ? rel + '/' + name : name;
      var st;
      try { st = FS.stat(full); } catch (e) { return; }   // deleted while we walk
      if (FS.isDir(st.mode)) {
        if (!rel && SKIP_DIRS[name]) return;
        walk(FS, full, r, out);
      } else {
        if (!rel && SKIP_FILES[name]) return;
        try { out[r] = toBase64(FS.readFile(full)); } catch (e) { /* unreadable entry */ }
      }
    });
    return out;
  }

  function requireFS() {
    var wp = window.WebPort;
    if (!wp || !wp.FS) throw new Error('The game has not finished starting yet.');
    return wp;
  }

  // PlayerPrefs live on the same IDBFS mount as the persistent data path.
  function playerPrefsPath(wp) {
    return wp.saveRoot + '/PlayerPrefs';
  }

  // Ask the browser not to evict IndexedDB under storage pressure. Best effort: Chrome grants
  // this silently, Firefox may prompt, Safari does not support it.
  function requestPersistence() {
    try {
      if (navigator.storage && navigator.storage.persist) {
        Promise.resolve(navigator.storage.persist()).catch(function () { });
      }
    } catch (e) { /* not supported */ }
  }

  window.WebPortSaves = {
    requestPersistence: requestPersistence,

    exportSaves: function () {
      var wp = requireFS();
      var files = walk(wp.FS, wp.persistentDataPath, '', {});
      var playerPrefs = null;
      try {
        // When saveRoot is the persistent data path itself the walk already collected
        // PlayerPrefs; only add it separately when it lives elsewhere on the mount.
        var pp = playerPrefsPath(wp);
        if (files.PlayerPrefs === undefined && wp.FS.analyzePath(pp).exists) {
          playerPrefs = toBase64(wp.FS.readFile(pp));
        }
      } catch (e) { /* no prefs yet */ }

      var stamp = new Date().toISOString().replace(/:/g, '-').slice(0, 19);
      var blob = new Blob([JSON.stringify({
        format: FORMAT,
        version: VERSION,
        exported: new Date().toISOString(),
        files: files,
        playerPrefs: playerPrefs
      })], { type: 'application/json' });
      var a = document.createElement('a');
      a.href = URL.createObjectURL(blob);
      a.download = 'clone-drone-saves-' + stamp + '.json';
      document.body.appendChild(a);
      a.click();
      setTimeout(function () { URL.revokeObjectURL(a.href); a.remove(); }, 1000);
      return Object.keys(files).length;
    },

    importSaves: function (file) {
      requestPersistence();
      // Always return a promise: callers use .then(), so a synchronous throw (game not
      // started yet) would escape them as an uncaught error.
      return Promise.resolve().then(function () {
        requireFS();
        return file.text();
      }).then(function (text) {
        var wp = requireFS();
        var data;
        try { data = JSON.parse(text); } catch (e) { throw new Error('This is not a save file (invalid JSON).'); }
        if (!data || data.format !== FORMAT) throw new Error('Not a Clone Drone web-port save file.');
        if (typeof data.version === 'number' && data.version > VERSION) {
          throw new Error('This save file comes from a newer version of the web port.');
        }
        if (!data.files || typeof data.files !== 'object' || Array.isArray(data.files)) {
          throw new Error('The save file has no files section.');
        }

        // Decode and check every entry before touching the filesystem, so a damaged file
        // cannot leave a half-applied import behind.
        var writes = [];
        Object.keys(data.files).forEach(function (rel) {
          var parts = rel.split('/');
          if (!rel || rel.charAt(0) === '/' || parts.indexOf('..') >= 0 || SKIP_DIRS[parts[0]]) return;
          if (typeof data.files[rel] !== 'string') throw new Error('Bad entry in save file: ' + rel);
          var bytes;
          try { bytes = fromBase64(data.files[rel]); } catch (e) { throw new Error('Bad entry in save file: ' + rel); }
          writes.push([rel, bytes]);
        });
        var prefs = null;
        if (typeof data.playerPrefs === 'string' && data.playerPrefs) {
          try { prefs = fromBase64(data.playerPrefs); } catch (e) { throw new Error('Bad PlayerPrefs entry in save file.'); }
        }

        // Merge, do not delete: an older export must not wipe newer saves it does not know.
        writes.forEach(function (w) {
          var full = wp.persistentDataPath + '/' + w[0];
          wp.FS.mkdirTree(full.substring(0, full.lastIndexOf('/')));
          wp.FS.writeFile(full, w[1]);
        });
        if (prefs) {
          var pp = playerPrefsPath(wp);
          wp.FS.mkdirTree(pp.substring(0, pp.lastIndexOf('/')));
          wp.FS.writeFile(pp, prefs);
        }
        return new Promise(function (resolve, reject) {
          wp.sync(function (err) { if (err) reject(err); else resolve(writes.length); });
        });
      });
    }
  };

  // Persist the virtual filesystem to IndexedDB. webport.js enables Unity's
  // autoSyncPersistentDataPath, which already persists on every file write; this is the
  // safety net for files still open and for builds where that option is off.
  function flush() {
    var wp = window.WebPort;
    if (wp && wp.sync) wp.sync();
  }
  document.addEventListener('visibilitychange', function () {
    if (document.visibilityState === 'hidden') flush();
  });
  window.addEventListener('pagehide', flush);
  setInterval(function () {
    if (document.visibilityState !== 'hidden') flush();
  }, 3000);
})();
