(function () {
  'use strict';

  var cfg = window.WEBPORT_CONFIG;
  var canvas = document.getElementById('unity-canvas');
  var bar = document.getElementById('loader-bar');
  var barFill = document.getElementById('bar-fill');
  var statusEl = document.getElementById('loader-status');
  var detailEl = document.getElementById('loader-detail');
  var loaderEl = document.getElementById('loader');
  var menu = document.getElementById('menu');
  var menuButton = document.getElementById('menu-button');
  var fullscreenButton = document.getElementById('fullscreen-button');

  var booted = false;

  function mb(n) { return (n / 1048576).toFixed(n >= 104857600 ? 0 : 1); }

  // ---------------------------------------------------------------- toast
  var toastEl = null;
  function toast(text) {
    if (!toastEl) {
      toastEl = document.createElement('div');
      toastEl.id = 'toast';
      toastEl.setAttribute('role', 'status');
      document.body.appendChild(toastEl);
    }
    toastEl.textContent = text; toastEl.classList.add('show');
    clearTimeout(toast.t); toast.t = setTimeout(function () { toastEl.classList.remove('show'); }, 3500);
  }

  // ---------------------------------------------------------------- errors
  function describe(err) {
    if (err === null || err === undefined) return 'Unknown error';
    if (typeof err === 'string') return err;
    var text = err.message || String(err);
    if (err.name && err.message) text = err.name + ': ' + err.message;
    if (err.stack) text += '\n\n' + err.stack;
    return text;
  }

  function showError(err) {
    document.getElementById('error-text').textContent = describe(err);
    document.getElementById('error').hidden = false;
    loaderEl.hidden = true;
  }

  document.getElementById('error-reload').addEventListener('click', function () { location.reload(); });

  // Uncaught exceptions before the engine runs are fatal to the page, so show them. Once the
  // game is running, keep playing and only warn: Unity reports its own fatal errors through
  // showBanner, and a stray rejection from a browser API must not take the game down.
  window.addEventListener('error', function (e) {
    if (e && e.target && e.target !== window) return;   // failed <script>/<img> have their own handlers
    var msg = e.error || e.message;
    if (booted) { console.error('[WebPort]', msg); toast('Script error: ' + (e.message || 'see console')); }
    else showError(msg);
  });
  window.addEventListener('unhandledrejection', function (e) {
    if (booted) { console.error('[WebPort] unhandled rejection:', e.reason); return; }
    showError(e.reason);
  });

  // ---------------------------------------------------------------- menu
  function setMenu(open) {
    menu.hidden = !open;
    menuButton.setAttribute('aria-expanded', open ? 'true' : 'false');
  }
  menuButton.addEventListener('click', function (e) { e.stopPropagation(); setMenu(menu.hidden); });
  document.addEventListener('click', function (e) {
    if (menu.hidden || menu.contains(e.target) || e.target === menuButton) return;
    setMenu(false);
  });
  document.addEventListener('keydown', function (e) {
    if (e.key === 'Escape' && !menu.hidden) setMenu(false);
  });

  // ---------------------------------------------------------------- fullscreen
  function fullscreenElement() { return document.fullscreenElement || document.webkitFullscreenElement || null; }
  function refreshFullscreen() { fullscreenButton.textContent = fullscreenElement() ? 'Exit fullscreen' : 'Fullscreen'; }
  function toggleFullscreen() {
    var root = document.documentElement;
    var request = root.requestFullscreen || root.webkitRequestFullscreen;
    var exit = document.exitFullscreen || document.webkitExitFullscreen;
    var result;
    try {
      if (fullscreenElement()) { if (exit) result = exit.call(document); }
      else if (request) result = request.call(root);
      else { toast('Fullscreen is not available in this browser.'); return; }
    } catch (err) { toast('Fullscreen failed: ' + (err.message || err)); return; }
    if (result && typeof result.catch === 'function') {
      result.catch(function (err) { toast('Fullscreen failed: ' + ((err && err.message) || err)); });
    }
  }
  document.addEventListener('fullscreenchange', refreshFullscreen);
  document.addEventListener('webkitfullscreenchange', refreshFullscreen);
  refreshFullscreen();

  var importInput = document.getElementById('import-file');
  menu.addEventListener('click', function (e) {
    var action = e.target && e.target.dataset && e.target.dataset.action;
    if (!action) return;
    setMenu(false);
    try {
      if (action === 'fullscreen') {
        toggleFullscreen();
      } else if (action === 'export') {
        toast('Exported ' + WebPortSaves.exportSaves() + ' save files.');
      } else if (action === 'import') {
        importInput.click();
      }
    } catch (err) { toast(err.message); }
    canvas.focus();
  });
  importInput.addEventListener('change', function () {
    var f = importInput.files[0];
    importInput.value = '';
    if (!f) return;
    WebPortSaves.importSaves(f).then(function (n) {
      toast('Imported ' + n + ' files. Restarting…');
      setTimeout(function () { location.reload(); }, 1200);   // the game caches save data in memory
    }, function (err) { toast('Import failed: ' + err.message); });
  });

  function pref(name, def) {
    try { var v = localStorage.getItem('webport.' + name); return v === null ? def : v === '1'; } catch (e) { return def; }
  }
  function setPref(name, v) { try { localStorage.setItem('webport.' + name, v ? '1' : '0'); } catch (e) { } }

  var optTouch = document.getElementById('opt-touch');
  var optPad = document.getElementById('opt-gamepad');
  optTouch.checked = pref('touch', WebPortInput.isTouchDevice());
  optPad.checked = pref('gamepad', true);
  optTouch.addEventListener('change', function () { setPref('touch', optTouch.checked); WebPortInput.setTouchEnabled(optTouch.checked); });
  optPad.addEventListener('change', function () { setPref('gamepad', optPad.checked); WebPortInput.setGamepadEnabled(optPad.checked); });

  // ---------------------------------------------------------------- bridge hooks
  var wp = (window.WebPort = window.WebPort || {});
  wp.onGameplayActive = function () { WebPortInput.onGameplayActive(); };
  // The game's Exit buttons call here on WebGL: try to close the tab, and when the browser
  // refuses (a tab can only be closed by script if a script opened it) say so and stay out
  // of the way until the player dismisses the message. A toast is too short for that.
  var closeNoticeEl = null;
  function hideCloseNotice() {
    if (closeNoticeEl) closeNoticeEl.hidden = true;
  }
  function showCloseNotice() {
    if (!closeNoticeEl) {
      closeNoticeEl = document.createElement('div');
      closeNoticeEl.id = 'close-notice';
      closeNoticeEl.setAttribute('role', 'status');
      closeNoticeEl.style.cssText = 'position:fixed;left:50%;bottom:24px;transform:translateX(-50%);z-index:10000;' +
        'display:flex;gap:12px;align-items:center;max-width:90vw;padding:10px 14px;border-radius:8px;' +
        'background:rgba(8,12,18,.96);border:1px solid rgba(255,255,255,.25);color:#fff;' +
        'font:14px/1.4 system-ui,sans-serif;box-shadow:0 6px 24px rgba(0,0,0,.45);';
      var text = document.createElement('span');
      text.textContent = 'The browser will not let this tab close itself. Close the tab to exit, or keep playing.';
      var dismiss = document.createElement('button');
      dismiss.type = 'button';
      dismiss.textContent = 'Keep playing';
      dismiss.style.cssText = 'flex:none;background:#ff9c1a;color:#111;border:0;border-radius:6px;padding:6px 10px;font-weight:600;cursor:pointer;';
      dismiss.addEventListener('click', function () { hideCloseNotice(); canvas.focus(); });
      closeNoticeEl.appendChild(text);
      closeNoticeEl.appendChild(dismiss);
      document.body.appendChild(closeNoticeEl);
    }
    closeNoticeEl.hidden = false;
  }

  wp.onRequestClose = function () {
    hideCloseNotice();
    try { window.close(); } catch (e) { }
    // window.close() is synchronous and silently refused for most tabs, so check the result
    // rather than assuming the tab is gone.
    setTimeout(function () { if (!window.closed) showCloseNotice(); }, 250);
  };

  // Chrome's requestPointerLock() returns a Promise that rejects when the lock is refused (no user
  // gesture, tab not focused). Unity calls it whenever the game locks the cursor and never handles
  // the rejection, which its global error handler then reports as a fatal error. Mark it handled.
  var requestPointerLock = HTMLCanvasElement.prototype.requestPointerLock;
  HTMLCanvasElement.prototype.requestPointerLock = function () {
    var result;
    try { result = requestPointerLock.apply(this, arguments); } catch (e) { console.warn('[WebPort] pointer lock refused:', e.message); return; }
    if (result && typeof result.catch === 'function') result.catch(function (e) { console.warn('[WebPort] pointer lock refused:', e.message); });
    return result;
  };

  // ---------------------------------------------------------------- boot
  var downloaded = 0, downloadTotal = 0, unityProgress = 0, barValue = 0, done = false;

  function render() {
    var downloading = downloadTotal > 0 && downloaded < downloadTotal;
    var frac = downloading ? downloaded / downloadTotal : unityProgress;
    if (!done) frac = Math.min(frac, 0.99);   // 100% only when the engine is actually up
    barValue = Math.max(barValue, frac);
    barFill.style.width = (barValue * 100).toFixed(1) + '%';
    bar.setAttribute('aria-valuenow', String(Math.round(barValue * 100)));
    if (downloading) {
      statusEl.textContent = 'Downloading game data…';
      detailEl.textContent = mb(downloaded) + ' / ' + mb(downloadTotal) + ' MB (compressed)';
    } else if (unityProgress < 0.9) {
      statusEl.textContent = 'Loading…';
      detailEl.textContent = downloadTotal ? mb(downloaded) + ' MB downloaded' : '';
    } else {
      statusEl.textContent = 'Starting the engine…';
      detailEl.textContent = 'Compiling WebAssembly and loading the first scene';
    }
  }

  WebPortStream.onProgress(function (loaded, total) { downloaded = loaded; downloadTotal = total; render(); });

  // A throwaway context counts against the browser's WebGL context limit, so release it.
  var probe = document.createElement('canvas').getContext('webgl2');
  if (!probe) {
    showError('This browser does not support WebGL 2.0, which the game needs.');
    return;
  }
  var loseProbe = probe.getExtension('WEBGL_lose_context');
  if (loseProbe) loseProbe.loseContext();

  if (!WebPortStream.supported) {
    showError('This browser lacks ReadableStream/DecompressionStream. Use a current Chrome, Edge, Firefox or Safari.');
    return;
  }

  WebPortStream.init(cfg.buildUrl).then(function () {
    render();
    var script = document.createElement('script');
    script.src = cfg.loaderUrl;
    script.onerror = function () { showError('Could not load ' + cfg.loaderUrl + '. Is the build present next to index.html?'); };
    script.onload = function () {
      if (typeof window.createUnityInstance !== 'function') {
        showError('The build loader did not define createUnityInstance.');
        return;
      }
      window.createUnityInstance(canvas, {
        arguments: [],
        dataUrl: cfg.dataUrl,
        frameworkUrl: cfg.frameworkUrl,
        codeUrl: cfg.codeUrl,
        streamingAssetsUrl: cfg.streamingAssetsUrl,
        companyName: cfg.companyName,
        productName: cfg.productName,
        productVersion: cfg.productVersion,
        matchWebGLToCanvasSize: true,
        // Unity 6: persist Application.persistentDataPath to IndexedDB on every file modification.
        autoSyncPersistentDataPath: true,
        devicePixelRatio: Math.min(window.devicePixelRatio || 1, 2),
        showBanner: function (msg, type) {
          if (type === 'error') showError(msg); else console.warn('[Unity]', msg);
        }
      }, function (p) { unityProgress = p; render(); }).then(function (instance) {
        window.unityInstance = instance;
        done = true; unityProgress = 1; barValue = 1;
        barFill.style.width = '100%';
        bar.setAttribute('aria-valuenow', '100');
        loaderEl.hidden = true;
        booted = true;
        WebPortInput.attach(canvas);
        WebPortInput.setTouchEnabled(optTouch.checked);
        WebPortInput.setGamepadEnabled(optPad.checked);
        canvas.focus();
      }).catch(function (err) { showError(err); });
    };
    document.body.appendChild(script);
  });

  // Keep keyboard focus on the game after using the overlay.
  canvas.addEventListener('pointerdown', function () { canvas.focus(); });
})();
