using Actors.Enemies;
using Inventory__Items__Pickups.Xp_and_Levels;
using UnityEngine;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.MapsAndStages;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5587

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts._Data.Tomes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Progression
{

    public partial class UnlockUtility
    {
        public const float UNLOCKABLE_PRICE_MULTIPLIER = 1.75f;
        // RVA: 0x44EF30 VA: 0x18044EF30
        public static HashSet<TomeData> GetAvailableTomes()
        {
            var set = new HashSet<TomeData>();
            foreach (TomeData t in DataManager.Instance.GetAllTomes()) if (MyAchievements.IsAvailable(t)) set.Add(t);
            if (MyPlayer.Instance != null)
                foreach (ETome t in MyPlayer.Instance.inventory.tomeInventory.tomeLevels.Keys) set.Add(DataManager.Instance.GetTome(t));
            foreach (UnlockableBase u in RunUnlockables.banishedUpgradables) if (u is TomeData t) set.Remove(t);
            return set;
        }
        // RVA: 0x44F470 VA: 0x18044F470
        public static List<WeaponData> GetAvailableWeapons()
        {
            if (ChallengesTracker.HasChallengeModifier("no_weapons")) return new List<WeaponData>();
            var set = new HashSet<WeaponData>();
            foreach (WeaponData w in DataManager.Instance.GetAllWeapons()) if (MyAchievements.IsAvailable(w)) set.Add(w);
            if (MyPlayer.Instance != null)
                foreach (WeaponBase w in MyPlayer.Instance.inventory.weaponInventory.weapons.Values) set.Add(w.weaponData);
            foreach (UnlockableBase u in RunUnlockables.banishedUpgradables) if (u is WeaponData w) set.Remove(w);
            return set.ToList();
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public UnlockUtility() : base()
        {
        }
    }
}
