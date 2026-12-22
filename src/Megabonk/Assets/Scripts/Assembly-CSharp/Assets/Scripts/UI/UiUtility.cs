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
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Mouse;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5418

using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __RawAddr;

namespace Assets.Scripts.UI
{

    public static partial class UiUtility
    {
        // RVA: 0x3F39A0 VA: 0x1803F39A0
        public static void RebuildUi(Transform root)
        {
            // innermost first; the element type is lost in the binary, its two virtual calls match a layout group
            LayoutGroup[] groups = root.GetComponentsInChildren<LayoutGroup>();
            for (int i = groups.Length - 1; i >= 0; i--) LayoutRebuilder.ForceRebuildLayoutImmediate(groups[i].transform as RectTransform);
            LayoutRebuilder.ForceRebuildLayoutImmediate(root.GetComponent<RectTransform>());
        }
    }
}
