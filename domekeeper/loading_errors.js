/* Clear loading-page errors for Dome Keeper: no WebGL2, too little memory,
 * failed download.
 *
 * Load before boot.js. Exposes window.LoadingErrors:
 *   LoadingErrors.preflight()  -> true when a hard blocker was shown
 *   LoadingErrors.handle(err)  -> true when err was classified and shown
 *   LoadingErrors.classify(err)-> 'webgl2' | 'memory' | 'download' | null
 *
 * boot.js keeps its own generic fail() as the fallback: if this file is
 * missing or does not recognise an error, the old behaviour is unchanged.
 * The retry button is boot.js's own #retry (it reloads the page), so a retry
 * after a download failure reuses the parts PackLoader already cached.
 *
 * No build step: plain browser JS.
 */
(function () {
  'use strict';

  var WEBGL2 = 'webgl2';
  var MEMORY = 'memory';
  var DOWNLOAD = 'download';

  var installed = false;

  var COPY = {};
  COPY[WEBGL2] = {
    title: 'WebGL2 is not available',
    why: 'Dome Keeper draws with WebGL2, but this browser could not create a WebGL2 context.',
    hints: [
      'Use a current Chrome, Edge, Firefox or Safari.',
      'Turn on hardware acceleration in the browser settings, then reload.',
      'Update the graphics driver. Remote desktops and some virtual machines only offer WebGL1.',
      'If the browser is managed, check that WebGL is not disabled by policy (chrome://gpu shows why).'
    ],
    retry: 'Retry'
  };
  COPY[MEMORY] = {
    title: 'Not enough memory',
    why: 'The browser ran out of memory while loading Dome Keeper. The game data is about 1.2 GB and has to share the browser\'s ~2 GB wasm memory with the game.',
    hints: [
      'Close other tabs and applications, then retry.',
      'Use a 64-bit browser; 32-bit browsers run out much sooner.',
      'Disable memory-hungry extensions, or try a fresh private window.',
      'On a phone or tablet, close background apps first.'
    ],
    retry: 'Retry'
  };
  COPY[DOWNLOAD] = {
    title: 'Download failed',
    why: 'Part of the game data could not be downloaded.',
    hints: [
      'Check the connection and retry - parts that already downloaded are cached.',
      'If it says HTTP 404, a pack part is missing on the server.',
      'If it says sha256 or size mismatch, the server file is stale or incomplete: retry once, then clear cached game data.',
      'If it says quota, free up browser storage for this site.'
    ],
    retry: 'Retry download'
  };

  function byId(id) { return document.getElementById(id); }

  function errText(e) {
    if (!e) return '';
    if (typeof e === 'string') return e;
    if (e.message) return String(e.message);
    return String(e);
  }

  function bootPanelVisible() {
    var boot = byId('boot');
    return !!boot && !boot.classList.contains('hidden');
  }

  // 'webgl2' | 'memory' | 'download' | null
  function classify(e) {
    var m = errText(e);
    if (!m) return null;
    if (/webgl2|webgl|opengl|gles|context creation|could not create.*context|failed to create.*context/i.test(m)) {
      return WEBGL2;
    }
    if (/out of memory|outofmemory|\boom\b|could not allocate|cannot enlarge memory|memory access out of bounds|array buffer allocation failed|webassembly\.memory|abort\(/i.test(m)) {
      return MEMORY;
    }
    if (/fetch|http \d{3}|network|offline|download|sha256|bytes, expected|parts add up|load failed|quota/i.test(m)) {
      return DOWNLOAD;
    }
    return null;
  }

  // A throwaway WebGL2 context is the only reliable check; release it at once
  // so it does not use up one of the browser's context slots.
  function webgl2Available() {
    try {
      var canvas = document.createElement('canvas');
      var gl = canvas.getContext('webgl2');
      if (!gl) return false;
      var lose = gl.getExtension('WEBGL_lose_context');
      if (lose) lose.loseContext();
      return true;
    } catch (e) {
      return false;
    }
  }

  function memoryFacts() {
    var deviceGB = (typeof navigator !== 'undefined' && navigator.deviceMemory) || 0;
    var heapMB = 0;
    try {
      if (typeof performance !== 'undefined' && performance.memory && performance.memory.jsHeapSizeLimit) {
        heapMB = performance.memory.jsHeapSizeLimit / 1048576;
      }
    } catch (e) { /* not available outside Chromium */ }
    return { deviceGB: deviceGB, heapMB: heapMB };
  }

  // Only refuse devices that cannot plausibly fit the pack. Chromium reports
  // deviceMemory; Firefox and Safari report nothing, so they are never refused
  // here - they get the classified error if they actually run out.
  function memoryTooSmall() {
    var m = memoryFacts();
    if (m.deviceGB && m.deviceGB <= 2) return 'This device reports about ' + m.deviceGB + ' GB of RAM.';
    if (m.heapMB && m.heapMB < 256) return 'This browser limits JavaScript to about ' + Math.round(m.heapMB) + ' MB.';
    return null;
  }

  function render(kind, reason) {
    var copy = COPY[kind];
    var boot = byId('boot');
    if (boot) boot.classList.remove('hidden');
    var phase = byId('phase');
    if (phase) phase.textContent = copy.title;
    var pct = byId('pct');
    if (pct) pct.textContent = '';
    var detail = byId('detail');
    if (detail) {
      detail.textContent = '';
      var msg = document.createElement('div');
      msg.className = 'error';
      var text = copy.why;
      if (reason) {
        reason = String(reason);
        if (reason.length > 300) reason = reason.slice(0, 300) + '...';
        text += '\n' + reason;
      }
      msg.textContent = text;
      detail.appendChild(msg);
      var list = document.createElement('ul');
      list.className = 'hints';
      copy.hints.forEach(function (hint) {
        var item = document.createElement('li');
        item.textContent = hint;
        list.appendChild(item);
      });
      detail.appendChild(list);
    }
    var retry = byId('retry');
    if (retry) {
      retry.hidden = false;
      retry.textContent = copy.retry;
    }
  }

  // Runs once, at the start of boot.js's boot(): hard-stop before the engine is
  // created when the browser cannot possibly run the game.
  function preflight() {
    install();
    if (!bootPanelVisible()) return false; // already playing
    if (!webgl2Available()) {
      render(WEBGL2, '');
      return true;
    }
    var mem = memoryTooSmall();
    if (mem) {
      render(MEMORY, mem);
      return true;
    }
    return false;
  }

  // Classify an error thrown during boot/download. Returns false when it is not
  // one of ours, so boot.js's generic fail() still runs.
  function handle(e) {
    var kind = classify(e);
    if (!kind) return false;
    if (!bootPanelVisible()) return false; // never cover a running game
    render(kind, errText(e));
    return true;
  }

  function install() {
    if (installed) return;
    installed = true;
    // Some wasm aborts are raised outside the boot() promise; catch those too.
    window.addEventListener('unhandledrejection', function (ev) {
      handle(ev && ev.reason);
    });
    window.addEventListener('error', function (ev) {
      handle(ev && (ev.error || ev.message));
    });
  }

  window.LoadingErrors = {
    preflight: preflight,
    handle: handle,
    classify: classify,
    install: install,
    webgl2Available: webgl2Available,
    memoryFacts: memoryFacts
  };
})();
