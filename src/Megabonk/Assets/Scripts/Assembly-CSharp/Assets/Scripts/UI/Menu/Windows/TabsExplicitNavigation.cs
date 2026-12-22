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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5424

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

namespace Assets.Scripts.UI.Menu.Windows
{

    public partial class TabsExplicitNavigation : MonoBehaviour
    {
        public Selectable topButton; // 0x20
        public Selectable[] bottomButtons; // 0x28
        public Transform content; // 0x30
        public bool manualRefresh; // 0x38
        // RVA: 0x3F2330 VA: 0x1803F2330
        public void Start()
        {
            if (this.manualRefresh)
            {
                return;
            }
            this.Refresh(); return;
        }
        // RVA: 0x3F1B60 VA: 0x1803F1B60
        public void Refresh()
        {
            var items = new List<Selectable>();
            foreach (Transform child in this.content)
            {
                Selectable s = child.gameObject.activeSelf ? child.GetComponent<Selectable>() : null;
                if (s != null) items.Add(s);
            }
            if (items.Count == 0) return;
            if (this.topButton != null) this.SetNavigation(this.topButton, items[0], NavDirection.Down);
            for (int i = 0; i < items.Count - 1; i++) this.SetNavigation(items[i], items[i + 1], NavDirection.Down);
            Selectable last = items[items.Count - 1];
            Navigation nav = last.navigation;
            nav.selectOnDown = null;
            last.navigation = nav;
            if (this.bottomButtons == null) return;
            foreach (Selectable b in this.bottomButtons) if (b.gameObject.activeInHierarchy) this.SetNavigation(last, b, NavDirection.Down);
        }
        // RVA: 0x3F21D0 VA: 0x1803F21D0
        public void SetNavigation(Selectable parent, Selectable toButton, TabsExplicitNavigation.NavDirection direction)
        {
            Navigation from = parent.navigation, to = toButton.navigation;
            switch (direction)
            {
                case NavDirection.Up: from.selectOnUp = toButton; to.selectOnDown = parent; break;
                case NavDirection.Down: from.selectOnDown = toButton; to.selectOnUp = parent; break;
                case NavDirection.Left: from.selectOnLeft = toButton; break;
                case NavDirection.Right: from.selectOnRight = toButton; break;
            }
            parent.navigation = from;
            toButton.navigation = to;
        }
        // RVA: 0x3321F0 VA: 0x1803321F0
        public TabsExplicitNavigation() : base()
        {
            {} return;
        }

        public enum NavDirection
        {
            Up = 0,
            Down = 1,
            Left = 2,
            Right = 3,
        }
    }
}
