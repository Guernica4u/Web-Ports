/* Persistent-storage request for the IndexedDB save data (D7/D9 page patch).
 *
 * Platform.gd already asks at boot from inside the game, but browsers may only
 * grant persistence after a user gesture, so this page-side copy retries once on
 * the first input and logs the storage estimate. No-op where unsupported. */
(function () {
  'use strict';
  if (!(navigator.storage && navigator.storage.persist)) return;

  function logEstimate() {
    if (!navigator.storage.estimate) return;
    navigator.storage.estimate().then(function (e) {
      var mb = function (n) { return (n / 1048576).toFixed(1); };
      console.log('[wb] storage: ' + mb(e.usage) + ' MB used of ' + mb(e.quota) + ' MB quota');
    }).catch(function () {});
  }

  function request(why) {
    navigator.storage.persisted().then(function (already) {
      if (already) { console.log('[wb] storage: already persistent (' + why + ')'); logEstimate(); return; }
      navigator.storage.persist().then(function (granted) {
        console.log('[wb] storage.persist(' + why + ') -> ' + granted);
        logEstimate();
      }).catch(function () {});
    }).catch(function () {});
  }

  request('load');

  var once = function () {
    window.removeEventListener('pointerdown', once, true);
    window.removeEventListener('keydown', once, true);
    request('first input');
  };
  window.addEventListener('pointerdown', once, true);
  window.addEventListener('keydown', once, true);
})();
