using System.Collections;
using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Actors.Enemies;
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
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5749

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utility;

namespace Assets.Scripts.Game.Combat
{

    public partial class DamageUtility
    {
        public const string enemyDamageSource = "Enemy";
        public static DamageContainer reuseDc; // static @0x0
        // RVA: 0x470420 VA: 0x180470420
        public static DamageContainer GetPlayerDamage(Enemy enemy, Vector3 direction, DcFlags flags)
        {
            RuntimeHelpers.RunClassConstructor(typeof(EnemyStats).TypeHandle);
            float real1 = EnemyStats.GetDamage(enemy);
            if (enemy != null)
            {
                goto L_1804706aa;
            }
            L_1804706a9:
            throw new NullReferenceException();
            L_1804706aa:
            EnemyData enemyData1 = enemy.__field_enemyData;
            if (enemyData1 == null)
            {
                throw new NullReferenceException();
            }
            float real2 = enemyData1.GetKnockback();
            EnemyData enemyData2 = enemy.__field_enemyData;
            if (enemyData2 == null)
            {
                throw new NullReferenceException();
            }
            if ((enemy.__field_enemyData).isPoison)
            {
                object obj14;
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 == null)
                {
                    throw new NullReferenceException();
                }
                if (myPlayer1.inventory == null)
                {
                    throw new NullReferenceException();
                }
                PlayerStatusEffects playerStatusEffects1 = myPlayer1.inventory.statusEffects;
                if (playerStatusEffects1 == null)
                {
                    throw new NullReferenceException();
                }
                playerStatusEffects1.PoisonPlayer(6.0f);
            }
            RuntimeHelpers.RunClassConstructor(typeof(DamageUtility).TypeHandle);
            DamageContainer damageContainer1 = DamageUtility.reuseDc;
            if (damageContainer1 == null)
            {
                throw new NullReferenceException();
            }
            damageContainer1.Reuse(0f, "Enemy");
            damageContainer1.flags = flags;
            damageContainer1.enemy = enemy;
            float real3 = direction.x;
            float real4 = direction.y;
            damageContainer1.direction.x = real3;
            damageContainer1.direction.y = real4;
            float real5 = direction.z;
            damageContainer1.direction.z = real5;
            damageContainer1.knockback = real2;
            float real6 = PlayerStats.GetStat(EStat.Armor);
            float real7 = (unchecked((sbyte)(unchecked((int)(flags)))) & 8) != 0 ? real6 * 0.75f : (unchecked((sbyte)(unchecked((int)(flags)))) & 2) == 0 ? real6 : real6 * 0.5f;
            float real8 = (unchecked((sbyte)(unchecked((int)(flags)))) & 16) == 0 ? real7 : 0f;
            float real9 = (1.0f - real8) * real1;
            float real10 = (1.0f > real9) == true ? 1.0f : ((real9) > (2.1474836e+09f)) == false ? real9 : 2.1474836e+09f;
            float real11 = PlayerStats.GetStat(EStat.DamageReductionMultiplier);
            float real12 = real1 - real10;
            damageContainer1.damageBlockedByArmor = (real12 >= -2147483648f && real12 < 2147483648f ? unchecked((int)real12) : int.MinValue);
            damageContainer1.damage = (1.0f - real11) * real10;
            return damageContainer1;
        }
        // RVA: 0x4706B0 VA: 0x1804706B0
        public static DamageContainer GetPlayerDamage(float damage, float knockback, Vector3 direction, Enemy enemy, string damageSource, DcFlags flags)
        {
            RuntimeHelpers.RunClassConstructor(typeof(DamageUtility).TypeHandle);
            DamageContainer damageContainer1 = DamageUtility.reuseDc;
            if (damageContainer1 == null)
            {
                throw new NullReferenceException();
            }
            damageContainer1.Reuse(0f, damageSource);
            damageContainer1.flags = flags;
            damageContainer1.enemy = enemy;
            float real1 = direction.x;
            float real2 = direction.y;
            damageContainer1.direction.x = real1;
            damageContainer1.direction.y = real2;
            float real3 = direction.z;
            damageContainer1.direction.z = real3;
            damageContainer1.knockback = knockback;
            float real4 = PlayerStats.GetStat(EStat.Armor);
            float real5 = (unchecked((sbyte)(unchecked((int)(flags)))) & 8) != 0 ? real4 * 0.75f : (unchecked((sbyte)(unchecked((int)(flags)))) & 2) == 0 ? real4 : real4 * 0.5f;
            float real6 = (unchecked((sbyte)(unchecked((int)(flags)))) & 16) == 0 ? real5 : 0f;
            float real7 = (1.0f - real6) * damage;
            float real8 = (1.0f > real7) == true ? 1.0f : ((real7) > (2.1474836e+09f)) == false ? real7 : 2.1474836e+09f;
            float real9 = PlayerStats.GetStat(EStat.DamageReductionMultiplier);
            float real10 = damage - real8;
            damageContainer1.damageBlockedByArmor = (real10 >= -2147483648f && real10 < 2147483648f ? unchecked((int)real10) : int.MinValue);
            damageContainer1.damage = (1.0f - real9) * real8;
            return damageContainer1;
        }
        // RVA: 0x470230 VA: 0x180470230
        public static bool CheckEvade(Enemy enemy)
        {
            float evasion = PlayerStats.GetStat(EStat.Evasion);
            double roll = MyRandom.random.NextDouble();
            return Math.Max(0f, evasion) >= roll;
        }
        // RVA: 0x4702D0 VA: 0x1804702D0
        public static bool GetCritDamageMultiplier(float critChance, out float multiplier)
        {
            multiplier = 1.0f;
            RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
            double real1 = Math.Floor((double)(critChance));
            float real2;
            int num1;
            if (1 != 0)
            {
                num1 = (real1 >= -2147483648d && real1 < 2147483648d ? unchecked((int)real1) : int.MinValue);
                real2 = (float)((real1 >= -2147483648d && real1 < 2147483648d ? unchecked((int)real1) : int.MinValue));
            }
            else
            {
                int num2 = (real1 >= -2147483648d && real1 < 2147483648d ? unchecked((int)real1) : int.MinValue);
                float real3 = (float)((real1 >= -2147483648d && real1 < 2147483648d ? unchecked((int)real1) : int.MinValue));
                RuntimeHelpers.RunClassConstructor(typeof(MyRandom).TypeHandle);
                num1 = num2;
                real2 = real3;
            }
            if (MyRandom.random == null)
            {
                throw new NullReferenceException();
            }
            double real4 = MyRandom.random.NextDouble();
            double real5 = (double)(critChance - real2);
            int num3 = (((real5 > real4) == false) ? num1 : (num1 + 0x1));
            int num4;
            if (num3 == 0)
            {
                num4 = 0;
            }
            else
            {
                float real6;
                if (num3 == 1)
                {
                    real6 = 2.0f;
                }
                else
                {
                    float real7 = Mathf.Pow((float)(num3) * 0.5f, 2.0f);
                    float real8 = (float)(num3) + 1.0f;
                    real6 = real7 + ((float)(num3) + 1.0f);
                }
                multiplier = real6;
                num4 = 1;
            }
            return unchecked((byte)(num4)) != 0;
        }
        // RVA: 0x4701B0 VA: 0x1804701B0
        public static void ApplyExecute(DamageContainer dc)
        {
            object obj1;
            if (dc != null)
            {
                goto L_180470223;
            }
            L_180470222:
            throw new NullReferenceException();
            L_180470223:
            dc.damageEffect = EDamageEffect.Execute;
            dc.isExecute = true;
            if (dc.enemy == null)
            {
                throw new NullReferenceException();
            }
            bool flag1 = dc.enemy.IsBoss();
            if (dc.enemy == null)
            {
                throw new NullReferenceException();
            }
            if (!(flag1))
            {
                EnemyData enemyData1 = dc.enemy.__field_enemyData;
                if (enemyData1 == null)
                {
                    throw new NullReferenceException();
                }
                if ((dc.enemy.__field_enemyData).canBeExecuted)
                {
                    dc.damage = dc.enemy.__field_hp;
                    return;
                }
            }
            dc.damage = dc.enemy.maxHp * 0.02f;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public DamageUtility() : base()
        {
        }
        // RVA: 0x470830 VA: 0x180470830
        static DamageUtility()
        {
            DamageContainer damageContainer1 = new DamageContainer(0f, "Enemy");
            DamageUtility.reuseDc = damageContainer1;
        }
    }
}
