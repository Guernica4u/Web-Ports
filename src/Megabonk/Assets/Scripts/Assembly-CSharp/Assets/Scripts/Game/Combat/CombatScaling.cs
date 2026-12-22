using System;
using System.Collections.Generic;
using System.Linq;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts._Data.MapsAndStages;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5748

using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

namespace Assets.Scripts.Game.Combat
{

    public static partial class CombatScaling
    {
        public static float speedMultiplicationPerMinute; // static @0x0
        public static float hpMultiplicationPerMinute; // static @0x4
        public static float damageMultiplicationPerMinute; // static @0x8
        public static float knockbackResistancePerMinute; // static @0xc
        public static float stageSpeedMultiplier; // static @0x10
        public static float stageDamageMultiplier; // static @0x14
        public static float stageKnockbackResMultiplier; // static @0x18
        // RVA: 0x46FA50 VA: 0x18046FA50
        public static float GetMinutes()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            return MyTime.difficultyTimer / 60.0f;
        }
        // RVA: 0x46FF00 VA: 0x18046FF00
        public static float GetStageMultiplier()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            return (float)(MapController.index);
        }
        // RVA: 0x46FF90 VA: 0x18046FF90
        public static float GetStageSpeedMultiplier()
        {
            int i = MapController.index;
            return i == 0 ? 0f : i == 1 ? 0.18f : i == 2 ? 0.46f : Mathf.Pow(5f, i) - 1f;
        }
        // RVA: 0x46FDD0 VA: 0x18046FDD0
        public static float GetStageHpMultiplier()
        {
            int i = MapController.index;
            if (i == 0) return 0f;
            if (i == 1 || i == 2)
                return (PlayerStats.GetStat(EStat.Difficulty) * 0.45f + 1f) * (i == 1 ? 27f : 145f);
            return Mathf.Pow(20f, i) - 1f;
        }
        // RVA: 0x46FCE0 VA: 0x18046FCE0
        public static float GetStageDamageMultiplier()
        {
            int i = MapController.index;
            return i == 0 ? 0f : i == 1 ? 2f : i == 2 ? 4f : Mathf.Pow(20f, i) - 1f;
        }
        // RVA: 0x46FAB0 VA: 0x18046FAB0
        public static float GetSpeedMultiplierAddition(out float baseAddition, out float swarmAddition, out float stageAddition)
        {
            baseAddition = BaseAddition(speedMultiplicationPerMinute);
            swarmAddition = Mathf.Clamp(GetFinalSwarmMultiplier() * 0.5f, 0f, 20f);
            stageAddition = GetStageSpeedMultiplier();
            return baseAddition + swarmAddition + stageAddition;
        }
        // RVA: 0x46F6B0 VA: 0x18046F6B0
        public static float GetHpMultiplierAddition(out float baseAddition, out float swarmAddition, out float stageAddition)
        {
            baseAddition = BaseAddition(hpMultiplicationPerMinute);
            swarmAddition = Mathf.Pow(4f, MyTime.finalSwarmTimer / 60f) - 1f;
            stageAddition = GetStageHpMultiplier();
            return baseAddition + swarmAddition + stageAddition;
        }
        // RVA: 0x46F320 VA: 0x18046F320
        public static float GetDamageMultiplierAddition(out float baseAddition, out float swarmAddition, out float stageAddition)
        {
            baseAddition = BaseAddition(damageMultiplicationPerMinute);
            swarmAddition = Mathf.Pow(2f, MyTime.finalSwarmTimer / 60f) - 1f;
            stageAddition = GetStageDamageMultiplier();
            return baseAddition + swarmAddition + stageAddition;
        }
        // RVA: 0x46F920 VA: 0x18046F920
        public static float GetKnockbackResistanceMultiplierAddition(out float baseAddition, out float swarmAddition, out float stageAddition)
        {
            RuntimeHelpers.RunClassConstructor(typeof(CombatScaling).TypeHandle);
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = CombatScaling.knockbackResistancePerMinute;
            float real2 = MyTime.difficultyTimer / 60.0f;
            float real3 = PlayerStats.GetStat(EStat.EnemyScalingMultiplier);
            float real4 = real3 * (real1 * real2);
            baseAddition = real4;
            float real5 = CombatScaling.GetFinalSwarmMultiplier();
            swarmAddition = real5;
            float real6 = CombatScaling.GetStageMultiplier();
            float real7 = real6 * CombatScaling.stageKnockbackResMultiplier;
            stageAddition = real7;
            return baseAddition + 0f + swarmAddition + real7;
        }
        // RVA: 0x46F640 VA: 0x18046F640
        public static float GetFinalSwarmMultiplier()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = Mathf.Pow(4.0f, MyTime.finalSwarmTimer / 60.0f);
            return real1 - 1.0f;
        }
        // RVA: 0x46F5D0 VA: 0x18046F5D0
        public static float GetFinalSwarmHpMultiplier()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = Mathf.Pow(4.0f, MyTime.finalSwarmTimer / 60.0f);
            return real1 - 1.0f;
        }
        // RVA: 0x46F560 VA: 0x18046F560
        public static float GetFinalSwarmDamageMultiplier()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = Mathf.Pow(2.0f, MyTime.finalSwarmTimer / 60.0f);
            return real1 - 1.0f;
        }
        // RVA: 0x470080 VA: 0x180470080
        public static float GetSwarmSpeedMultiplier()
        {
            float real2;
            RuntimeHelpers.RunClassConstructor(typeof(CombatScaling).TypeHandle);
            float real1 = CombatScaling.GetFinalSwarmMultiplier();
            if ((0f > real1 * 0.5f) == true)
            {
                real2 = 0f;
                return real2;
            }
            if (((real1 * 0.5f) > (20.0f)) == false)
            {
                real2 = real1 * 0.5f;
                return real2;
            }
            return 20.0f;
        }
        // RVA: 0x4700F0 VA: 0x1804700F0
        static CombatScaling()
        {
            CombatScaling.speedMultiplicationPerMinute = 0.025f;
            CombatScaling.hpMultiplicationPerMinute = 0.1f;
            CombatScaling.damageMultiplicationPerMinute = 0.028f;
            CombatScaling.knockbackResistancePerMinute = 0.028f;
            CombatScaling.stageSpeedMultiplier = 0.15f;
            CombatScaling.stageDamageMultiplier = 0.5f;
            CombatScaling.stageKnockbackResMultiplier = 0.5f;
        }
    }
}
