using System;
using System.Collections.Generic;
using UnityEngine;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Audio.Music;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Managers;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;

// Hand-ported runtime members for InteractableShadyGuy and MusicController.
//
// Every body below was checked against the native x64 code (tools/disasm.py). The decompiler
// turned the compiler's implicit null checks into explicit `throw new NullReferenceException()`
// (and `Delegate.Remove` casts into `throw new InvalidCastException()`). Those throws are NOT
// original logic: the original C# has plain dereferences there, so a missing reference really did
// NRE on the desktop build. The bodies below restore the original code. For the per-frame
// MusicController paths a missing scene reference is logged once and skipped instead of killing
// the frame loop in the browser; those spots are marked with a comment.
public partial class InteractableShadyGuy
{
}

public partial class MusicController
{
    private static readonly HashSet<string> Mr_logged = new HashSet<string>();

    private static void Mr_Log(string message)
    {
        if (Mr_logged.Add(message)) Debug.LogWarning("[Mu] " + message);
    }

    private void Mr_ResetPitchToDefault()
    {
        if (this.musicSource == null)
        {
            Mr_Log("UpdatePitch: musicSource is null");
            return;
        }
        // `!=` on floats is true for NaN, matching the original ucomiss jp/je pair.
        if (this.musicSource.pitch != this.defaultPitch) this.musicSource.pitch = this.defaultPitch;
    }
}
