using System.Collections;
using System.Linq;
using TMPro;
using Rewired;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Progression;
using Assets.Scripts._Data.ShopItems;
using Actors.Enemies;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5156

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class TabVerticalNavigation : MonoBehaviour
{
    public GameObject buttonsParent; // 0x20
    // RVA: 0x377FC0 VA: 0x180377FC0
    public void Set(Button tabButton)
    {
        var buttons = new List<Button>();
        foreach (Transform child in this.buttonsParent.transform)
        {
            Button b = child.GetComponent<Button>();
            if (b != null && b.gameObject.activeSelf) buttons.Add(b);
        }
        for (int i = 0; i < buttons.Count; i++)
        {
            var nav = new Navigation { mode = Navigation.Mode.Explicit };
            nav.selectOnUp = i == 0 ? tabButton : buttons[i - 1];
            if (i < buttons.Count - 1) nav.selectOnDown = buttons[i + 1];
            buttons[i].navigation = nav;
        }
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public TabVerticalNavigation() : base()
    {
        {} return;
    }
}
