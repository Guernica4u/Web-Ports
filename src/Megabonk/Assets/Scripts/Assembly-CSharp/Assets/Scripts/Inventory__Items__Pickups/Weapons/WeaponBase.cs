using System.Linq;
using TMPro;
using UnityEngine;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;
using Utility;
using System.Collections;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts._Data.MapsAndStages;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5554

using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{

    public partial class WeaponBase
    {
        [global::System.NonSerialized] public float usedWeaponAtTime; // 0x10
        public WeaponData weaponData; // 0x18
        public int level; // 0x20
        [global::System.NonSerialized] public Dictionary<EStat, float> weaponStats; // 0x28
        [global::System.NonSerialized] public List<List<StatModifier>> upgrades; // 0x30
        [global::System.NonSerialized] public WeaponPassive passive; // 0x38
        public static Action<EStat, EWeapon> A_WeaponStatUpdate; // static @0x0
        [global::System.NonSerialized] public bool __field_enabled; // 0x40
        public bool enabled
        {
            // RVA: 0x3653E0 VA: 0x1803653E0
            get
            {
                return this.__field_enabled;
            }
            // RVA: 0x36FC20 VA: 0x18036FC20
            set
            {
                this.__field_enabled = value;
            }
        }
        // RVA: 0x432260 VA: 0x180432260
        public WeaponBase(WeaponData data) : base()
        {
            this.weaponStats = new Dictionary<EStat, float>();
            this.__field_enabled = true;
            this.level = 1;
            this.weaponData = data;
            this.upgrades = new List<List<StatModifier>>();
            if (data.eWeapon == EWeapon.BloodMagic) this.passive = new WeaponPassiveBloodMagic(this);
            else if (data.eWeapon == EWeapon.Dice) this.passive = new WeaponPassiveDice(this);
            this.passive?.Init();
            foreach (EStat s in data.baseStats.Keys.ToList()) this.UpdateStat(s);
        }
        // RVA: 0x430F40 VA: 0x180430F40
        public void Cleanup()
        {
            if (this.passive == null)
            {
                return;
            }
            this.passive.Cleanup();
        }
        // RVA: 0x36EC40 VA: 0x18036EC40
        public void Disable()
        {
            this.__field_enabled = false;
        }
        // RVA: 0x430F60 VA: 0x180430F60
        public void Enable()
        {
            this.__field_enabled = true;
        }
        // RVA: 0x432110 VA: 0x180432110
        public void Use()
        {
            if (this.__field_enabled)
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real1 = MyTime.time;
                float real2 = this.usedWeaponAtTime;
                RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
                float real3 = WeaponUtility.GetWeaponCooldown(this);
                if ((real3 + real2 >= real1) == false)
                {
                    WeaponUtility.WeaponAttack(this);
                    float real4 = MyTime.time;
                    this.usedWeaponAtTime = real4;
                }
            }
        }
        // RVA: 0x431F60 VA: 0x180431F60
        public void Upgrade(List<StatModifier> upgradeOffer)
        {
            this.level += 1;
            if (upgradeOffer == null || upgradeOffer.Count == 0) return;
            this.upgrades.Add(upgradeOffer);
            foreach (StatModifier m in upgradeOffer) this.UpdateStat(m.stat);
        }
        // RVA: 0x431840 VA: 0x180431840
        public void UpdateStat(EStat stat)
        {
            this.weaponStats[stat] = this.ComputeStat(stat, null);
            WeaponBase.A_WeaponStatUpdate?.Invoke(stat, this.weaponData.eWeapon);
        }
        // RVA: 0x430FE0 VA: 0x180430FE0
        public float GetTestUpdateStat(EStat stat, StatModifier testUpgrade) => this.ComputeStat(stat, testUpgrade);
        // RVA: 0x431710 VA: 0x180431710
        public float GetValue(EStat stat)
        {
            if (this.weaponStats == null)
            {
                throw new NullReferenceException();
            }
            float real1 = this.weaponStats[stat];
            float real2 = stat != EStat.AttackSpeed ? real1 : (0.01f > real1 ? 0.01f : real1);
            return real2;
        }
        // RVA: 0x432250 VA: 0x180432250
        public void WeaponPassiveChanged(EStat stat)
        {
            this.UpdateStat(stat); return;
        }
        // RVA: 0x430F70 VA: 0x180430F70
        public float GetBaseValue(EStat stat)
        {
            if (this.weaponData == null)
            {
                throw new NullReferenceException();
            }
            return this.weaponData.GetBaseStat(stat); /* tail */
        }
        // RVA: 0x430EB0 VA: 0x180430EB0
        public void ApplyStatModifier(StatModifier modifier, int amount, ref float flatValues, ref float additionValues, ref float multiplicationValues)
        {
            if (modifier.modifyType == EStatModifyType.Flat) flatValues += modifier.GetModificationTotal(amount);
            else if (modifier.modifyType == EStatModifyType.Addition) additionValues += modifier.GetModificationTotal(amount);
            else if (modifier.modifyType == EStatModifyType.Multiplication) multiplicationValues *= modifier.GetModificationTotal(amount);
        }
        // RVA: 0x431780 VA: 0x180431780
        public bool IsCooldown()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.time;
            float real2 = this.usedWeaponAtTime;
            RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
            float real3 = WeaponUtility.GetWeaponCooldown(this);
            return (real3 + real2 >= real1) == true;
        }
        // RVA: 0x430F90 VA: 0x180430F90
        public float GetCooldown()
        {
            RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
            return WeaponUtility.GetWeaponCooldown(this); /* tail */
        }
    }
}
