using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements.Experimental;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5590

using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using System;

using static __SharedBodyStubs;

namespace Assets.Scripts.Inventory__Items__Pickups.Pickups
{

    public partial class PowerupConstants
    {
        // RVA: 0x44A700 VA: 0x18044A700
        public static float GetTime(EStatusEffect statusEffect)
        {
            if (statusEffect == EStatusEffect.Haste)
                return PlayerStats.GetStat(EStat.PowerupBoostMultiplier) * 20f;
            if (statusEffect == EStatusEffect.Rage || statusEffect == EStatusEffect.Shield)
                return PlayerStats.GetStat(EStat.PowerupBoostMultiplier) * 15f;
            throw new Exception("No time defined for status effect: " + statusEffect.ToString());
        }
        // RVA: 0x44A610 VA: 0x18044A610
        public static float GetExplosionRadius()
        {
            float real1 = PlayerStats.GetStat(EStat.PowerupBoostMultiplier);
            return real1 * 150.0f;
        }
        // RVA: 0x44A670 VA: 0x18044A670
        public static float GetHasteTime()
        {
            float real1 = PlayerStats.GetStat(EStat.PowerupBoostMultiplier);
            return real1 * 20.0f;
        }
        // RVA: 0x44A650 VA: 0x18044A650
        public static float GetHasteMultiplier()
        {
            float real1 = PlayerStats.GetStat(EStat.PowerupBoostMultiplier);
            return real1 * 1.75f;
        }
        // RVA: 0x44A6E0 VA: 0x18044A6E0
        public static float GetRageTime()
        {
            float real1 = PlayerStats.GetStat(EStat.PowerupBoostMultiplier);
            return real1 * 15.0f;
        }
        // RVA: 0x44A6C0 VA: 0x18044A6C0
        public static float GetRageDamageMultiplier()
        {
            float real1 = PlayerStats.GetStat(EStat.PowerupBoostMultiplier);
            return real1 * 1.5f;
        }
        // RVA: 0x44A6A0 VA: 0x18044A6A0
        public static float GetRageCooldownMultiplier()
        {
            float real1 = PlayerStats.GetStat(EStat.PowerupBoostMultiplier);
            return real1 + real1;
        }
        // RVA: 0x44A6E0 VA: 0x18044A6E0
        public static float GetShieldTime()
        {
            float real1 = PlayerStats.GetStat(EStat.PowerupBoostMultiplier);
            return real1 * 15.0f;
        }
        // RVA: 0x44A6E0 VA: 0x18044A6E0
        public static float GetStonksTime()
        {
            float real1 = PlayerStats.GetStat(EStat.PowerupBoostMultiplier);
            return real1 * 15.0f;
        }
        // RVA: 0x44A6A0 VA: 0x18044A6A0
        public static float GetStonksMultiplier()
        {
            float real1 = PlayerStats.GetStat(EStat.PowerupBoostMultiplier);
            return real1 + real1;
        }
        // RVA: 0x44A630 VA: 0x18044A630
        public static float GetFreezeTime()
        {
            float real1 = PlayerStats.GetStat(EStat.PowerupBoostMultiplier);
            return real1 * 12.0f;
        }
        // RVA: 0x44A690 VA: 0x18044A690
        public static float GetMultiplier()
        {
            return PlayerStats.GetStat(EStat.PowerupBoostMultiplier); /* tail */
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public PowerupConstants() : base()
        {
        }
    }
}
