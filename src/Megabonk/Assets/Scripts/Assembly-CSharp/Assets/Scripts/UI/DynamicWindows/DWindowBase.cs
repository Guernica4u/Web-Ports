using System.Collections.Generic;
using System.Linq;
using TMPro;
using Assets.Scripts._Data.Tomes;
using Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Mouse;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5447

using Assets.Scripts.Managers;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.UI.DynamicWindows
{

    public partial class DWindowBase : MonoBehaviour
    {
        [global::System.NonSerialized] public int rebuildAfterFrames; // 0x20
        // RVA: 0x3DB550 VA: 0x1803DB550
        public void QueueRebuild()
        {
            this.rebuildAfterFrames = 3;
        }
        // RVA: 0x3DB370 VA: 0x1803DB370
        public void LateUpdate()
        {
            if (this.rebuildAfterFrames < 0 || --this.rebuildAfterFrames != 0) return;
            UiUtility.RebuildUi(this.transform);
            ButtonManager.Refresh();
        }
        // RVA: 0x3DB560 VA: 0x1803DB560
        public DWindowBase() : base()
        {
            this.rebuildAfterFrames = -1;
            {} return;
        }
    }
}
