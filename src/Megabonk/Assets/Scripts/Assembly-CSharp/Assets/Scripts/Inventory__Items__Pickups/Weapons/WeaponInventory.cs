using System.Linq;
using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Game.Spawning.New.Summoners;
using Assets.Scripts.Game.Spawning.New.Timelines;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data;
using Utility;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts._Data.Tomes;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5555

using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{

    public partial class WeaponInventory
    {
        [global::System.NonSerialized] public bool isMaxed; // 0x10
        [global::System.NonSerialized] public bool hasAimableWeapon; // 0x11
        public Dictionary<EWeapon, WeaponBase> weapons; // 0x18
        public static Action<WeaponBase> A_WeaponAdded; // static @0x0
        public static Action<WeaponBase> A_WeaponRemoved; // static @0x8
        public static Action<WeaponBase> A_WeaponToggled; // static @0x10
        // RVA: 0x4325E0 VA: 0x1804325E0
        public void AddWeapon(WeaponData weaponData, List<StatModifier> upgradeOffer)
        {
            unsafe
            {
                object obj7;
                Dictionary<EWeapon, WeaponBase> dictionary21;
                RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
                if (ChallengesTracker.HasChallengeModifier("no_weapons"))
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (weaponData == null)
                {
                    return;
                }
                if (weaponData != null)
                {
                    goto L_180432801;
                }
                L_180432800:
                throw new NullReferenceException();
                L_180432801:
                if (this.weapons == null)
                {
                    throw new NullReferenceException();
                }
                EWeapon eWeapon1 = weaponData.eWeapon;
                if (!(this.weapons.ContainsKey(weaponData.eWeapon)))
                {
                    if (DataManager.Instance == null)
                    {
                        throw new NullReferenceException();
                    }
                    Dictionary<EWeapon, WeaponBase> dictionary22 = this.weapons;
                    WeaponData weaponData1 = DataManager.Instance.GetWeapon(eWeapon1);
                    WeaponBase weaponBase1 = new WeaponBase(weaponData1);
                    if (dictionary22 == null)
                    {
                        throw new NullReferenceException();
                    }
                    dictionary22.Add(eWeapon1, weaponBase1);
                }
                else
                {
                    if (this.weapons == null)
                    {
                        throw new NullReferenceException();
                    }
                    Dictionary<EWeapon, WeaponBase> dictionary23 = this.weapons;
                    var obj14 = this.weapons[eWeapon1];
                    if (obj14 == null)
                    {
                        throw new NullReferenceException();
                    }
                    obj14.Upgrade(upgradeOffer);
                }
                this.CheckMaxed();
                if (weaponData.hasCrosshair)
                {
                    this.hasAimableWeapon = true;
                }
                Action<WeaponBase> action11 = WeaponInventory.A_WeaponAdded;
                if (action11 != null)
                {
                    if (this.weapons == null)
                    {
                        throw new NullReferenceException();
                    }
                    Action<WeaponBase> action12 = WeaponInventory.A_WeaponAdded;
                    var obj17 = this.weapons[eWeapon1];
                    action12.Invoke(obj17);
                }
                return;
            }
        }
        // RVA: 0x4330B0 VA: 0x1804330B0
        public void ToggleWeapon(EWeapon eWeapon, bool enable)
        {
            if (!this.weapons.TryGetValue(eWeapon, out WeaponBase w)) return;
            w.__field_enabled = enable;
            WeaponInventory.A_WeaponToggled?.Invoke(w);
        }
        // RVA: 0x3321E0 VA: 0x1803321E0
        public void RemoveWeapon()
        {
        }
        // RVA: 0x432E40 VA: 0x180432E40
        public void Tick()
        {
            foreach (WeaponBase w in this.weapons.Values)
            {
                if (!w.__field_enabled || w.usedWeaponAtTime + WeaponUtility.GetWeaponCooldown(w) >= MyTime.time) continue;
                WeaponUtility.WeaponAttack(w);
                w.usedWeaponAtTime = MyTime.time;
            }
        }
        // RVA: 0x432AD0 VA: 0x180432AD0
        public int GetNumWeapons()
        {
            if (this.weapons == null)
            {
                throw new NullReferenceException();
            }
            return (int)(this.weapons.Count);
        }
        // RVA: 0x432B20 VA: 0x180432B20
        public int GetWeaponLevel(EWeapon eWeapon) => this.weapons.TryGetValue(eWeapon, out WeaponBase w) ? w.level : 0;
        // RVA: 0x432810 VA: 0x180432810
        public void CheckMaxed() => this.isMaxed = this.AllMaxed();
        // RVA: 0x432BC0 VA: 0x180432BC0
        public bool IsMaxLevel(EWeapon eWeapon)
            => this.weapons.TryGetValue(eWeapon, out WeaponBase weapon) && weapon.level >= weapon.weaponData.GetMaxLevel();
        // RVA: 0x432C80 VA: 0x180432C80
        public bool IsMaxed()
            => this.weapons.Count >= InventoryUtility.GetNumAvailableWeaponSlots() && this.AllMaxed();
        // RVA: 0x432BB0 VA: 0x180432BB0
        public bool HasAimableWeapon()
        {
            return this.hasAimableWeapon;
        }
        // RVA: 0x432990 VA: 0x180432990
        public void Cleanup()
        {
            foreach (WeaponBase weapon in this.weapons.Values) weapon.passive?.Cleanup();
        }
        // RVA: 0x4331A0 VA: 0x1804331A0
        public WeaponInventory() : base()
        {
            Dictionary<EWeapon, WeaponBase> dictionary21 = new Dictionary<EWeapon, WeaponBase>();
            this.weapons = dictionary21;
        }
    }
}
