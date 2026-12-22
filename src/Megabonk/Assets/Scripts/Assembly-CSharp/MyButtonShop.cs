using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;
using TMPro;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Upgrades;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Menu.Windows;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.ShopItems;
using Assets.Scripts._Data.Tomes;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5040

using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class MyButtonShop : MyButtonNormal
{
    public ShopContainer shopContainer; // 0x88
    public static Action<ShopContainer> A_Clicked; // static @0x0
    public static Action<ShopContainer> A_Select; // static @0x8
    // RVA: 0x554B20 VA: 0x180554B20 Slot: 5
    public override void StartHover()
    {
        if (this.shopContainer == null) return;
        if (this.shopContainer.__field_data == null) return;
        MyButtonShop.A_Select?.Invoke(this.shopContainer);
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 6
    public override void StopHover()
    {
    }
    // RVA: 0x554A30 VA: 0x180554A30 Slot: 7
    public override void OnClick()
    {
        if (this.shopContainer == null) return;
        if (this.shopContainer.__field_data == null) return;
        if (this.selectedAtTime > Time.time - 0.15f) return;
        MyButtonShop.A_Clicked?.Invoke(this.shopContainer);
    }
    // RVA: 0x5515C0 VA: 0x1805515C0
    public MyButtonShop() : base()
    {
        this.hoverScale = 1.05f;
        {} return;
    }
}
