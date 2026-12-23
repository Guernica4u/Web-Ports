/* Boots the Godot web player for Dome Keeper.
 *
 * Works with the stock Godot 4.3 web export (index.js, index.wasm, index.pck)
 * and with the pack split into parts under 100 MB by tools/package_web.py
 * (which writes pack-parts.js next to this file).
 *
 * No build step: plain browser JS, loaded after index.js.
 */
(function () {
  'use strict';

  var ui = {
    boot: document.getElementById('boot'),
    fill: document.getElementById('bar-fill'),
    pct: document.getElementById('pct'),
    phase: document.getElementById('phase'),
    detail: document.getElementById('detail'),
    retry: document.getElementById('retry'),
    canvas: document.getElementById('canvas'),
    hint: document.getElementById('sound-hint'),
    fullscreen: document.getElementById('fullscreen')
  };

  // The Godot exporter writes GODOT_CONFIG into its index.html. When this page
  // replaces that file, package_web.py copies the object into godot-config.js.
  // These defaults match a standard 4.3 export of index.html/index.pck.
  var config = window.GODOT_CONFIG || {
    executable: 'index',
    mainPack: 'index.pck',
    canvasResizePolicy: 2,
    args: [],
    experimentalVFS: false
  };

  var manifest = window.PACK_PARTS || null;
  var booted = false;

  function fmtBytes(n) {
    if (!n) return '0 B';
    var units = ['B', 'KB', 'MB', 'GB'];
    var i = 0;
    while (n >= 1024 && i < units.length - 1) { n /= 1024; i++; }
    return (i ? n.toFixed(n < 10 ? 1 : 0) : n) + ' ' + units[i];
  }

  function progress(fraction, phase, detail) {
    fraction = Math.max(0, Math.min(1, fraction || 0));
    var percent = Math.round(fraction * 100);
    if (ui.fill) ui.fill.style.width = percent + '%';
    if (ui.pct) ui.pct.textContent = percent + '%';
    if (phase && ui.phase) ui.phase.textContent = phase;
    if (detail !== undefined && ui.detail) ui.detail.textContent = detail || '';
  }

  function errorHints(message) {
    var hints = [];
    if (location.protocol === 'file:') {
      hints.push('Open this page through a web server, not file:// (run: python tools/serve.py).');
    }
    if (/wasm|WebAssembly|MIME/i.test(message)) {
      hints.push('Make sure index.wasm is served as application/wasm.');
    }
    if (/WebGL|context/i.test(message)) {
      hints.push('Check that the browser supports WebGL2 and hardware acceleration is on.');
    }
    if (/HTTP 404|Could not fetch/i.test(message)) {
      hints.push('Make sure the pack part files listed in pack-parts.js are next to index.html.');
    }
    if (!window.crossOriginIsolated) {
      hints.push('This page is not cross-origin isolated. If the build uses threads it needs COOP/COEP headers: tools/serve.py sends them.');
    }
    return hints;
  }

  function fail(err) {
    if (window.console) console.error(err);
    if (booted) return; // the game is running; never bring the boot panel back
    var message = String(err && err.message ? err.message : err);
    if (ui.boot) ui.boot.classList.remove('hidden');
    progress(0, 'Could not start', '');
    if (ui.pct) ui.pct.textContent = '';
    if (ui.detail) {
      ui.detail.textContent = '';
      var msg = document.createElement('div');
      msg.className = 'error';
      msg.textContent = message;
      ui.detail.appendChild(msg);
      var hints = errorHints(message);
      if (hints.length) {
        var list = document.createElement('ul');
        list.className = 'hints';
        hints.forEach(function (hint) {
          var item = document.createElement('li');
          item.textContent = hint;
          list.appendChild(item);
        });
        ui.detail.appendChild(list);
      }
    }
    if (ui.retry) ui.retry.hidden = false;
  }

  // Fetch every pack part, then hand the engine one Blob URL for the whole pack.
  // Blob data stays in the browser's blob store (not the JS heap), so this costs
  // disk/cache rather than a second copy of the pack in memory.
  async function assemblePack(parts) {
    var list = Array.isArray(parts.parts) ? parts.parts : [];
    if (!list.length) return null;
    var base = parts.base || 'parts/';
    if (list.length === 1) return { url: base + list[0].name, size: list[0].size || 0 };

    var total = parts.totalSize || list.reduce(function (n, p) { return n + (p.size || 0); }, 0);
    var blobs = [];
    var done = 0;
    for (var i = 0; i < list.length; i++) {
      var url = base + list[i].name;
      progress(total ? done / total : 0, 'Downloading game data',
        'Part ' + (i + 1) + ' of ' + list.length + ' - ' + list[i].name);
      var response = await fetch(url, { cache: 'force-cache' });
      if (!response.ok) throw new Error('Could not fetch ' + url + ' (HTTP ' + response.status + ')');
      var blob = await response.blob();
      if (list[i].size && blob.size !== list[i].size) {
        throw new Error(list[i].name + ' is ' + blob.size + ' bytes, expected ' + list[i].size + ' (incomplete upload?)');
      }
      blobs.push(blob);
      done += blob.size;
    }
    progress(1, 'Preparing game data', list.length + ' parts, ' + fmtBytes(done));
    return { url: URL.createObjectURL(new Blob(blobs, { type: 'application/octet-stream' })), size: done };
  }

  // 4.3: index.js defines a global Engine. 4.4+: index.js is an ES module.
  async function getEngine() {
    if (window.Engine) return window.Engine;
    try {
      var mod = await import('./index.js');
      return mod.Engine || mod.default || null;
    } catch (e) {
      return null;
    }
  }

  function showSoundHint() {
    if (!ui.hint) return;
    ui.hint.classList.remove('hidden');
    var hide = function () { ui.hint.classList.add('hidden'); };
    window.addEventListener('pointerdown', hide, { once: true });
    window.addEventListener('keydown', hide, { once: true });
    setTimeout(hide, 8000);
  }

  async function boot() {
    if (booted) return;
    // Hard-stop with a clear message when the browser cannot run the game.
    if (window.LoadingErrors && window.LoadingErrors.preflight()) return;
    progress(0, 'Starting', '');

    var Engine = await getEngine();
    if (!Engine) throw new Error('index.js did not provide the Engine class. Is the Godot web export next to this page?');

    var packUrl = config.mainPack || 'index.pck';
    // packloader.js keeps the parts in browser storage; assemblePack() is the plain
    // fetch path when packloader.js is not loaded or the Cache API is unavailable.
    var assembled = manifest ? await (window.PackLoader ? PackLoader.load(manifest, {
      onProgress: function (loaded, total, info) {
        progress(total ? loaded / total : 0, 'Downloading game data',
          (info.cached ? 'Cached part ' : 'Part ') + info.index + ' of ' + info.count + ' - ' + info.name);
      }
    }) : assemblePack(manifest)) : null;
    if (assembled) {
      packUrl = assembled.url;
      // The engine's progress reporting looks the pack up by the name it fetches.
      config.fileSizes = config.fileSizes || {};
      if (!config.fileSizes[packUrl] && assembled.size) config.fileSizes[packUrl] = assembled.size;
    }
    if (ui.canvas) config.canvas = ui.canvas;

    var onProgress = function (current, total) {
      if (total) progress(current / total, 'Loading game', fmtBytes(current) + ' of ' + fmtBytes(total));
    };
    config.onProgress = onProgress;

    var engine = new Engine(config);
    progress(0, 'Loading game', '');

    if (assembled && typeof engine.init === 'function'
        && typeof engine.preloadFile === 'function' && typeof engine.start === 'function') {
      // Godot 4.3 path, checked against the real godot.js: fetch the assembled pack,
      // put it in the virtual FS as index.pck, then run it with --main-pack index.pck.
      // (startGame with a Blob URL as mainPack also works, but the URL would become
      // the pack's path in the virtual FS, which is ugly and version dependent.)
      await engine.init(config.executable || 'index');
      await engine.preloadFile(packUrl, 'index.pck');
      config.args = ['--main-pack', 'index.pck'].concat(config.args || []);
      await engine.start();
    } else if (typeof engine.startGame === 'function') {
      if (assembled) config.mainPack = packUrl;
      await engine.startGame({ canvas: ui.canvas, mainPack: config.mainPack, onProgress: onProgress });
    } else if (typeof engine.init === 'function' || typeof engine.start === 'function') {
      // Older/newer template shapes expose init() and start() separately.
      if (typeof engine.init === 'function') await engine.init(config.executable || 'index');
      if (typeof engine.start === 'function') await engine.start();
    } else {
      throw new Error('The Godot engine object has no startGame() method.');
    }

    booted = true;
    if (ui.boot) ui.boot.classList.add('hidden');
    if (ui.canvas) ui.canvas.focus();
    showSoundHint();
  }

  if (ui.retry) ui.retry.addEventListener('click', function () { location.reload(); });

  if (ui.fullscreen) {
    ui.fullscreen.addEventListener('click', function () {
      // Request on the Godot canvas (not documentElement): the engine tracks
      // fullscreen state on the canvas. Refocus it so keys keep reaching the game.
      var canvas = ui.canvas || document.getElementById('canvas');
      var refocus = function () { if (canvas) canvas.focus(); };
      if (document.fullscreenElement) {
        var p = document.exitFullscreen();
        if (p && p.then) p.then(refocus, refocus); else refocus();
      } else if (canvas && canvas.requestFullscreen) {
        var p = canvas.requestFullscreen();
        if (p && p.then) p.then(refocus, refocus); else refocus();
      } else {
        refocus();
      }
    });
  }

  boot().catch(function (err) {
    // WebGL2 / memory / download errors render their own message and retry.
    if (window.LoadingErrors && window.LoadingErrors.handle(err)) return;
    fail(err);
  });
})();
