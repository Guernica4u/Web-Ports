// Low-graphics mode for the Dome Keeper web port (W6, speed job).
//
// What it does: on weak machines it lowers the render resolution and asks the game to
// use its own quality options (reduced particles, no vignette, no world backgrounds,
// half-res rendering, 30 fps cap). It changes no gameplay value. The player can switch
// it off (the choice is stored in localStorage), and `?low=1` / `?low=0` overrides it
// for one visit.
//
// Load it BEFORE boot.js (it edits window.GODOT_CONFIG, which boot.js reads) - see the
// index.html patch in swarm/domekeeper/W6-speed.md.
(function () {
  'use strict';

  var KEY = 'domekeeper.low';
  var params = new URLSearchParams(location.search);

  function stored() {
    try {
      var value = localStorage.getItem(KEY);
      return value === null ? null : value === '1';
    } catch (e) {
      return null;
    }
  }

  function store(value) {
    try { localStorage.setItem(KEY, value ? '1' : '0'); } catch (e) { }
  }

  function looksWeak() {
    var cores = navigator.hardwareConcurrency || 0;
    var memory = navigator.deviceMemory || 0;       // Chromium only; 0 in Firefox/Safari
    if (cores > 0 && cores <= 4) return true;        // Chromebook class: 2-4 slow cores
    if (memory > 0 && memory <= 4) return true;
    try {
      var probe = document.createElement('canvas');
      var gl = probe.getContext('webgl2') || probe.getContext('webgl');
      if (gl) {
        var ext = gl.getExtension('WEBGL_debug_renderer_info');
        var renderer = String(ext ? gl.getParameter(ext.UNMASKED_RENDERER_WEBGL) : gl.getParameter(gl.RENDERER));
        if (/swiftshader|llvmpipe|softpipe|software|basic render/i.test(renderer)) return true;
      }
    } catch (e) { }
    return false;
  }

  var forced = params.get('low');
  var low = forced === '1' ? true : forced === '0' ? false : stored();
  if (low === null) low = looksWeak();
  store(low);

  if (low) {
    var config = window.GODOT_CONFIG = window.GODOT_CONFIG || {};
    // After '--' so the engine treats it as a project arg (OS.get_cmdline_user_args).
    config.args = (config.args || []).concat(['--', '--low']);

    // The canvas keeps its full CSS size; only the framebuffer shrinks. Godot sizes its
    // canvas from devicePixelRatio, so halving it quarters the pixels to shade. The
    // measured win depends on the GPU (see W6-speed.md); it is the main lever on
    // Chromebook-class integrated graphics.
    if (!params.get('dpr')) {
      var dpr = Math.min(window.devicePixelRatio || 1, 1);
      Object.defineProperty(window, 'devicePixelRatio', { get: function () { return dpr * 0.5; } });
    }
  }

  window.WebPortLowMode = {
    isOn: function () { return low; },
    set: function (value) {
      store(!!value);
      location.reload();   // Godot reads the render scale and options at boot
    }
  };
})();
