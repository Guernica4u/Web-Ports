// Prototype: stop the Unity services' analytics/crash uploads from being attempted
// from the page. They can never succeed in this port (no account, no CORS), and every
// attempt is a console error. Must run before the Unity loader script.
(function () {
  'use strict';
  var BLOCKED = /(^|\.)(cloud\.unity3d\.com|loggly\.com)$/i;
  function hostOf(u) {
    try { return new URL(String(u), location.href).hostname; } catch (e) { return ''; }
  }
  function blocked(u) { return BLOCKED.test(hostOf(u)); }

  var origFetch = window.fetch;
  if (origFetch) {
    window.fetch = function (input, init) {
      var url = typeof input === 'string' ? input : (input && input.url) || '';
      if (blocked(url)) {
        return Promise.resolve(new Response(null, { status: 204, statusText: 'No Content' }));
      }
      return origFetch.apply(this, arguments);
    };
  }

  var origOpen = XMLHttpRequest.prototype.open;
  XMLHttpRequest.prototype.open = function (method, url) {
    this.__webportBlocked = blocked(url);
    return origOpen.apply(this, arguments);
  };
  var origSend = XMLHttpRequest.prototype.send;
  XMLHttpRequest.prototype.send = function () {
    if (this.__webportBlocked) {
      var xhr = this;
      setTimeout(function () {
        try {
          Object.defineProperty(xhr, 'readyState', { value: 4, configurable: true });
          Object.defineProperty(xhr, 'status', { value: 204, configurable: true });
          xhr.dispatchEvent(new Event('load'));
          xhr.dispatchEvent(new Event('loadend'));
        } catch (e) { /* best effort */ }
      }, 0);
      return;
    }
    return origSend.apply(this, arguments);
  };
})();
