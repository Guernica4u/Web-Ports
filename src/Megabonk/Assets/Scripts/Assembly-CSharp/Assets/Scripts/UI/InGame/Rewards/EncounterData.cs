using System.Linq;
using TMPro;
using UnityEngine.UI;
using Easing = UnityEngine.UIElements.Experimental.Easing;
using Actors.Enemies;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Menu.Windows;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5432

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Upgrades;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.UI.InGame.Rewards
{

    public partial class EncounterData : ScriptableObject
    {
        public EEncounter encounterType; // 0x18
        public EncounterOffer[] offers; // 0x20
        public LocalizedString localizedName; // 0x28
        public LocalizedString localizedDescription; // 0x30
        // RVA: 0x3DED60 VA: 0x1803DED60
        public string GetName()
        {
            if (this.localizedName == null)
            {
                throw new NullReferenceException();
            }
            return this.localizedName.GetLocalizedString(); /* tail */
        }
        // RVA: 0x38A740 VA: 0x18038A740
        public string GetDescription()
        {
            LocalizedString localizedString1 = this.localizedDescription;
            if (localizedString1 == null)
            {
                throw new NullReferenceException();
            }
            return localizedString1.GetLocalizedString(); /* tail */
        }
        // RVA: 0x3DED80 VA: 0x1803DED80
        public EncounterOffer[] GetOffers()
        {
            if (this.encounterType == EEncounter.BalanceShrine) return this.offers = EncounterUtility.GetBalanceShrineOffers(2).ToArray();
            if (this.encounterType != EEncounter.RandomStats) return this.offers;
            EncounterOffer[] res = EncounterUtility.GetRandomStatOffers(3, ChargeShrine.lastRewardShrine.__field_isGolden, true).ToArray();
            if (MyPlayer.Instance.inventory.itemInventory.GetItem(EItem.Wrench) is ItemWrench w)
                foreach (EncounterOffer o in res)
                    foreach (EffectStat e in o.effects)
                        if (e.statModifier != null) e.statModifier.modification *= w.GetChargeRewardMultiplier();
            return this.offers = res;
        }
        // RVA: 0x3DF040 VA: 0x1803DF040
        public bool HasRarity()
        {
            return this.encounterType == EEncounter.RandomStats;
        }
        // RVA: 0x3804B0 VA: 0x1803804B0
        public EncounterData() : base()
        {
        }
    }
}
