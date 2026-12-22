using System;
using System.Collections.Generic;
using Assets.Scripts.Actors.Enemies;
using UnityEngine;

// Hand-ported from the recovered bodies; lost values were read from the machine code.
namespace Assets.Scripts.Camera
{
    public partial class MinimapCamera
    {
        // Enemy minimap icons follow their enemy. The decompiled body lost the KeyValuePair
        // types; the native code checks the icon GameObject (Dictionary value) and the Enemy
        // (key) against null, then copies Enemy.renderer.transform.position -- Enemy.renderer
        // is the field at 0x30 -- into the icon's transform position.
        public void UpdateEnemyMinimapIcons()
        {
            foreach (KeyValuePair<Enemy, GameObject> pair in this.enemyIconDictionary)
            {
                if (pair.Value == null) continue;
                if (pair.Key == null) continue;
                pair.Value.transform.position = pair.Key.renderer.transform.position;
            }
        }
    }
}

public partial class MinimapUi
{
    // Reconstructed guard: the recovered class has no OnEnable. The live OnRotationUpdated
    // (PortUiA.cs) is the recovered unguarded loop, so this sanitizes directionLetters
    // (null array and null entries) as soon as the component is enabled, before the first
    // rotation event can reach it.
    private void OnEnable()
    {
        if (this.directionLetters == null)
        {
            this.directionLetters = Array.Empty<Transform>();
            return;
        }
        int kept = 0;
        for (int i = 0; i < this.directionLetters.Length; i++)
        {
            if (this.directionLetters[i] != null) this.directionLetters[kept++] = this.directionLetters[i];
        }
        if (kept != this.directionLetters.Length) Array.Resize(ref this.directionLetters, kept);
    }
}
