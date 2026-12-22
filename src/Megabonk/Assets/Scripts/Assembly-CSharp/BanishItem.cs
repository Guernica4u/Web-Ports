using System.Collections.Generic;
using System.Linq;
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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5175

using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using System;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class BanishItem : MonoBehaviour
{
    public RawImage icon; // 0x20
    public AudioSource audioSource; // 0x28
    // RVA: 0x37F7D0 VA: 0x18037F7D0
    public void Set(UnlockableBase unlockable)
    {
        this.icon.texture = unlockable.GetIcon();
        this.audioSource.Play();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public BanishItem() : base()
    {
        {} return;
    }
}
