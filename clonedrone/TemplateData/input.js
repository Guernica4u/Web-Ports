// Touch controls and gamepad mapping.
//
// The game reads all input through Rewired, whose WebGL platform module is not part of the shipped
// game, so Rewired only sees Unity's keyboard/mouse. Rather than reimplementing Rewired, both layers
// here emit synthetic DOM keyboard/mouse events on the canvas using the game's default bindings
// (recovered from the Rewired keyboard map in Gameplay.unity):
//   WASD move, Space jump, Shift jetpack/dash, F ability, E use, T transfer, 1-4 weapons,
//   Q next weapon, LeftAlt emote, Esc pause, Tab stats, LMB attack, RMB secondary.
//
// Pointer lock: while the pointer is locked the browser keeps the Esc that releases it, so
// the game never sees its Pause binding. onPointerLockChange forwards a synthetic Esc when
// the lock is lost and the game still believes it is in gameplay (see the comment there).
(function () {
  'use strict';

  var KEYS = {
    KeyW: ['w', 87], KeyA: ['a', 65], KeyS: ['s', 83], KeyD: ['d', 68],
    KeyE: ['e', 69], KeyF: ['f', 70], KeyQ: ['q', 81], KeyT: ['t', 84],
    Digit1: ['1', 49], Digit2: ['2', 50], Digit3: ['3', 51], Digit4: ['4', 52],
    Space: [' ', 32], ShiftLeft: ['Shift', 16], AltLeft: ['Alt', 18],
    Escape: ['Escape', 27], Tab: ['Tab', 9], Enter: ['Enter', 13],
    ArrowUp: ['ArrowUp', 38], ArrowDown: ['ArrowDown', 40], ArrowLeft: ['ArrowLeft', 37], ArrowRight: ['ArrowRight', 39]
  };

  var canvas = null;
  var held = {};          // code -> number of sources holding it (touch + gamepad may overlap)
  var mouseHeld = {};     // mouse button -> number of sources holding it
  var cursor = { x: 0, y: 0 };

  function keyEvent(type, code) {
    var k = KEYS[code];
    if (!k) return;
    var ev = new KeyboardEvent(type, { code: code, key: k[0], bubbles: true, cancelable: true });
    // keyCode/which are read-only and not settable through the constructor everywhere.
    Object.defineProperty(ev, 'keyCode', { get: function () { return k[1]; } });
    Object.defineProperty(ev, 'which', { get: function () { return k[1]; } });
    (canvas || window).dispatchEvent(ev);
  }

  function press(code) { held[code] = (held[code] || 0) + 1; if (held[code] === 1) keyEvent('keydown', code); }
  function release(code) {
    if (!held[code]) return;
    held[code]--;
    if (held[code] === 0) keyEvent('keyup', code);
  }
  function setKey(code, down, state) {
    // `state` is a per-source map so each source toggles a key at most once.
    if (!!state[code] === down) return;
    state[code] = down;
    if (down) press(code); else release(code);
  }

  function center() {
    var r = canvas.getBoundingClientRect();
    return { x: r.left + r.width / 2, y: r.top + r.height / 2 };
  }

  function mouseEvent(type, button, x, y, dx, dy) {
    var ev = new MouseEvent(type, {
      bubbles: true, cancelable: true, view: window, button: button || 0,
      buttons: Object.keys(mouseHeld).reduce(function (m, b) { return mouseHeld[b] ? m | (b == 0 ? 1 : b == 2 ? 2 : 4) : m; }, 0),
      clientX: x, clientY: y, movementX: dx || 0, movementY: dy || 0
    });
    canvas.dispatchEvent(ev);
  }

  function mouseButton(button, down) {
    // Reference-counted like `held`: the touch overlay and the gamepad can hold the same
    // button, and one of them releasing must not release the other.
    var count = mouseHeld[button] || 0;
    if (down) {
      mouseHeld[button] = count + 1;
      if (count) return;
    } else {
      if (!count) return;
      if (count > 1) { mouseHeld[button] = count - 1; return; }
      delete mouseHeld[button];
    }
    var p = window.WebPort && window.WebPort.gameplayActive ? center() : cursor;
    mouseEvent(down ? 'mousedown' : 'mouseup', button, p.x, p.y);
    if (!down && button === 0) mouseEvent('click', 0, p.x, p.y);
  }

  function look(dx, dy) {
    if (window.WebPort && window.WebPort.gameplayActive) {
      var c = center();
      mouseEvent('mousemove', 0, c.x, c.y, dx, dy);
    } else {
      var r = canvas.getBoundingClientRect();
      cursor.x = Math.min(r.right - 1, Math.max(r.left, cursor.x + dx));
      cursor.y = Math.min(r.bottom - 1, Math.max(r.top, cursor.y + dy));
      mouseEvent('mousemove', 0, cursor.x, cursor.y, dx, dy);
      drawCursor();
    }
  }

  var cursorEl = null;
  function drawCursor() {
    if (!cursorEl) {
      cursorEl = document.createElement('div');
      cursorEl.id = 'virtual-cursor';
      document.body.appendChild(cursorEl);
    }
    cursorEl.style.transform = 'translate(' + cursor.x + 'px,' + cursor.y + 'px)';
    cursorEl.hidden = false;
    clearTimeout(drawCursor.t);
    drawCursor.t = setTimeout(function () { cursorEl.hidden = true; }, 3000);
  }

  // ---------------------------------------------------------------- touch
  var touchState = {};
  var touchRoot = null;
  var touchEnabled = false;

  function setupTouch() {
    touchRoot = document.getElementById('touch');

    // Movement stick -> WASD.
    var stick = document.getElementById('touch-stick');
    var knob = stick.querySelector('.stick-knob');
    var stickId = null, origin = null;
    function stickMove(t) {
      var dx = t.clientX - origin.x, dy = t.clientY - origin.y;
      var max = stick.clientWidth / 2, len = Math.hypot(dx, dy);
      if (len > max) { dx *= max / len; dy *= max / len; }
      knob.style.transform = 'translate(' + dx + 'px,' + dy + 'px)';
      var nx = dx / max, ny = dy / max, dead = 0.3;
      setKey('KeyW', ny < -dead, touchState); setKey('KeyS', ny > dead, touchState);
      setKey('KeyA', nx < -dead, touchState); setKey('KeyD', nx > dead, touchState);
    }
    function stickEnd() {
      stickId = null; knob.style.transform = '';
      ['KeyW', 'KeyA', 'KeyS', 'KeyD'].forEach(function (k) { setKey(k, false, touchState); });
    }
    stick.addEventListener('touchstart', function (e) {
      e.preventDefault(); e.stopPropagation();
      if (stickId !== null) return;
      var t = e.changedTouches[0]; stickId = t.identifier;
      var r = stick.getBoundingClientRect(); origin = { x: r.left + r.width / 2, y: r.top + r.height / 2 };
      stickMove(t);
    }, { passive: false });
    stick.addEventListener('touchmove', function (e) {
      e.preventDefault(); e.stopPropagation();
      for (var i = 0; i < e.changedTouches.length; i++) if (e.changedTouches[i].identifier === stickId) stickMove(e.changedTouches[i]);
    }, { passive: false });
    function stickEndIfMine(e) {
      for (var i = 0; i < e.changedTouches.length; i++) if (e.changedTouches[i].identifier === stickId) stickEnd();
    }
    stick.addEventListener('touchend', function (e) { e.preventDefault(); stickEndIfMine(e); }, { passive: false });
    stick.addEventListener('touchcancel', stickEndIfMine);

    // Look pad -> relative mouse motion.
    var lookPad = document.getElementById('touch-look');
    var lookId = null, last = null;
    lookPad.addEventListener('touchstart', function (e) {
      e.preventDefault(); e.stopPropagation();
      if (lookId !== null) return;
      var t = e.changedTouches[0]; lookId = t.identifier; last = { x: t.clientX, y: t.clientY };
    }, { passive: false });
    lookPad.addEventListener('touchmove', function (e) {
      e.preventDefault(); e.stopPropagation();
      for (var i = 0; i < e.changedTouches.length; i++) {
        var t = e.changedTouches[i];
        if (t.identifier !== lookId) continue;
        look((t.clientX - last.x) * 1.5, (t.clientY - last.y) * 1.5);
        last = { x: t.clientX, y: t.clientY };
      }
    }, { passive: false });
    function lookEnd(e) {
      for (var i = 0; i < e.changedTouches.length; i++) if (e.changedTouches[i].identifier === lookId) lookId = null;
    }
    lookPad.addEventListener('touchend', lookEnd);
    lookPad.addEventListener('touchcancel', lookEnd);

    // Buttons -> keys / mouse buttons.
    Array.prototype.forEach.call(touchRoot.querySelectorAll('button'), function (b) {
      function down(e) {
        e.preventDefault(); e.stopPropagation(); b.classList.add('active');
        if (b.dataset.key) setKey(b.dataset.key, true, touchState);
        if (b.dataset.mouse) mouseButton(+b.dataset.mouse, true);
      }
      function up(e) {
        e.preventDefault(); b.classList.remove('active');
        if (b.dataset.key) setKey(b.dataset.key, false, touchState);
        if (b.dataset.mouse) mouseButton(+b.dataset.mouse, false);
      }
      b.addEventListener('touchstart', down, { passive: false });
      b.addEventListener('touchend', up, { passive: false });
      b.addEventListener('touchcancel', up, { passive: false });
    });
  }

  function refreshTouch() {
    if (!touchRoot) return;
    touchRoot.hidden = !touchEnabled;
    // Movement/combat controls only during gameplay; menus are tapped directly on the canvas.
    touchRoot.classList.toggle('menus', !(window.WebPort && window.WebPort.gameplayActive));
  }

  // ---------------------------------------------------------------- gamepad
  var padState = {};      // key code -> held by the gamepad
  var padMouse = {};      // mouse button -> held by the gamepad in gameplay
  var padMenuClick = {};  // mouse button -> held by the gamepad as a menu click
  var gamepadEnabled = true;
  // Standard mapping button index -> action
  var PAD_KEYS = { 0: 'Space', 1: 'KeyF', 2: 'KeyE', 3: 'KeyQ', 4: 'ShiftLeft', 5: 'KeyT', 8: 'Tab', 9: 'Escape', 10: 'AltLeft',
                   12: 'Digit1', 13: 'Digit2', 14: 'Digit3', 15: 'Digit4' };
  var PAD_MOUSE = { 7: 0, 6: 2 }; // RT attack, LT secondary

  // Like setKey, but for a mouse button: each source toggles a button at most once, so a
  // source can be released wholesale when the pad goes away or the game changes mode.
  function setMouse(button, down, state) {
    if (!!state[button] === down) return;
    state[button] = down;
    mouseButton(button, down);
  }

  function releasePad() {
    Object.keys(padState).forEach(function (k) { setKey(k, false, padState); });
    Object.keys(padMouse).forEach(function (b) { setMouse(+b, false, padMouse); });
    Object.keys(padMenuClick).forEach(function (b) { setMouse(+b, false, padMenuClick); });
  }

  function pollPads() {
    requestAnimationFrame(pollPads);
    if (!gamepadEnabled || !canvas || !navigator.getGamepads) return;
    var pads = navigator.getGamepads();
    var pad = null;
    for (var i = 0; i < pads.length; i++) if (pads[i] && pads[i].connected) { pad = pads[i]; break; }
    if (!pad) { releasePad(); return; }   // unplugged mid-press must not leave inputs held

    var inGame = window.WebPort && window.WebPort.gameplayActive;
    var lx = pad.axes[0] || 0, ly = pad.axes[1] || 0, rx = pad.axes[2] || 0, ry = pad.axes[3] || 0;
    var dead = 0.35;
    setKey('KeyW', ly < -dead, padState); setKey('KeyS', ly > dead, padState);
    setKey('KeyA', lx < -dead, padState); setKey('KeyD', lx > dead, padState);

    function curve(v) { return Math.abs(v) < 0.12 ? 0 : Math.sign(v) * Math.pow(Math.abs(v), 1.6); }
    var sx = curve(rx), sy = curve(ry);
    if (!inGame) { sx += curve(lx); sy += curve(ly); }   // menus: either stick drives the cursor
    if (sx || sy) look(sx * (inGame ? 18 : 14), sy * (inGame ? 12 : 14));

    Object.keys(PAD_KEYS).forEach(function (idx) {
      var b = pad.buttons[idx];
      var code = PAD_KEYS[idx];
      // In menus A clicks the cursor (below). Space must still be released there, or
      // leaving gameplay with A held leaves Jump stuck down.
      setKey(code, (inGame || idx !== '0') && !!(b && b.pressed), padState);
    });
    Object.keys(PAD_MOUSE).forEach(function (idx) {
      var b = pad.buttons[idx];
      setMouse(PAD_MOUSE[idx], inGame && !!(b && b.value > 0.4), padMouse);
    });
    setMouse(0, !inGame && !!(pad.buttons[0] && pad.buttons[0].pressed), padMenuClick);
  }

  // ---------------------------------------------------------------- pointer lock
  var pointerLocked = false;
  var pointerUnlockToken = 0;
  function onPointerLockChange() {
    var locked = document.pointerLockElement === canvas;
    var was = pointerLocked;
    pointerLocked = locked;
    pointerUnlockToken++;
    if (locked || !was) return;
    // The browser reserves Esc to release pointer lock and never delivers that keydown to the
    // page, so the game cannot see its Pause binding. If the game still believes it is in
    // gameplay shortly after the unlock, forward a synthetic Esc. If the game opened a menu
    // itself, WebPortRuntime has already reported gameplayActive = false and nothing is sent.
    var token = pointerUnlockToken;
    setTimeout(function () {
      if (token !== pointerUnlockToken) return;   // re-locked meanwhile: the unlock was not final
      if (document.pointerLockElement || !window.WebPort || !window.WebPort.gameplayActive) return;
      keyEvent('keydown', 'Escape');
      keyEvent('keyup', 'Escape');
    }, 250);
  }

  // Tab is the stats key: without this the browser moves focus to the toolbar button and the
  // next Space (jump) activates it instead of reaching the game.
  function keepCanvasKeys(e) {
    if (e.code === 'Tab' && (document.activeElement === canvas || document.pointerLockElement === canvas)) e.preventDefault();
  }

  // ---------------------------------------------------------------- public
  window.WebPortInput = {
    attach: function (c) {
      canvas = c;
      var r = c.getBoundingClientRect(); cursor = { x: r.left + r.width / 2, y: r.top + r.height / 2 };
      pointerLocked = document.pointerLockElement === c;
      setupTouch();
      document.addEventListener('pointerlockchange', onPointerLockChange);
      document.addEventListener('keydown', keepCanvasKeys);
      requestAnimationFrame(pollPads);
    },
    setTouchEnabled: function (on) { touchEnabled = on; refreshTouch(); },
    setGamepadEnabled: function (on) {
      gamepadEnabled = on;
      if (!on) releasePad();
    },
    onGameplayActive: refreshTouch,
    // Coarse primary pointer only: a touchscreen laptop with a mouse should not get the touch
    // overlay by default (the look pad covers the canvas and eats mouse clicks). The menu
    // checkbox still turns it on.
    isTouchDevice: function () { return matchMedia('(pointer: coarse)').matches; }
  };
})();
