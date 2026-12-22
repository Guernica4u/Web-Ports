using System.Linq;
using Actors.Enemies;
using Inventory__Items__Pickups.Xp_and_Levels;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Tomes;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5557

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Pool;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{

    public static partial class WeaponUtility
    {
        public static Action<DamageContainer> A_CreateDamageContainerPreAttack; // static @0x0
        public static StatComponents itemModifier; // static @0x8
        public static DamageContainer weaponDc; // static @0x10
        public static DamageContainer otherDc; // static @0x18
        public static List<int> availableIndexes; // static @0x20
        // RVA: 0x434A50 VA: 0x180434A50
        public static DamageContainer GetDamageContainer(WeaponBase weaponBase, ProjectileBase projectile, Enemy enemy, Vector3 direction, float forceDamage = -1.0f)
        {
            unsafe
            {
                object obj13;
                WeaponData weaponData1;
                object obj22;
                float num2;
                object obj28;
                float real19;
                float real23;
                RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
                if (weaponBase != null)
                {
                    goto L_180434fd8;
                }
                L_180434fd7:
                throw new NullReferenceException();
                L_180434fd8:
                if (weaponBase.weaponData == null)
                {
                    throw new NullReferenceException();
                }
                DamageContainer damageContainer1 = WeaponUtility.weaponDc;
                if (damageContainer1 == null)
                {
                    throw new NullReferenceException();
                }
                damageContainer1.Reuse(weaponBase.weaponData.procCoefficient, weaponBase.weaponData.__field_damageSourceName);
                var obj15 = direction.x;
                float real1 = direction.z;
                DamageContainer damageContainer2 = WeaponUtility.weaponDc;
                float real2 = direction.x;
                float real3 = direction.y;
                float real4 = direction.x;
                float real5 = direction.y;
                Vector3 vector31 = VectorExtensions.XZVector(new Vector3 { x = real2, y = real3, z = real1 });
                if (damageContainer2 == null)
                {
                    throw new NullReferenceException();
                }
                float real9 = vector31.x;
                float real10 = vector31.x;
                float real11 = vector31.y;
                float real12 = vector31.y;
                damageContainer2.direction.x = real10;
                damageContainer2.direction.y = real12;
                float real13 = vector31.z;
                damageContainer2.direction.z = real13;
                DamageContainer damageContainer3 = WeaponUtility.weaponDc;
                if (damageContainer3 == null)
                {
                    throw new NullReferenceException();
                }
                damageContainer3.enemy = enemy;
                if (weaponBase.weaponData == null)
                {
                    throw new NullReferenceException();
                }
                DamageContainer damageContainer4 = WeaponUtility.weaponDc;
                if (damageContainer4 == null)
                {
                    throw new NullReferenceException();
                }
                EElement eElement1 = weaponBase.weaponData.element;
                damageContainer4.element = eElement1;
                if (weaponBase.weaponStats == null)
                {
                    throw new NullReferenceException();
                }
                DamageContainer damageContainer5 = WeaponUtility.weaponDc;
                float real14 = weaponBase.weaponStats[((global::Assets.Scripts.Menu.Shop.EStat)((int)(24)))];
                float real15 = PlayerStats.GetStat(EStat.KnockbackMultiplier);
                if (damageContainer5 == null)
                {
                    throw new NullReferenceException();
                }
                damageContainer5.knockback = real15 * real14;
                DamageContainer damageContainer6 = WeaponUtility.weaponDc;
                if (damageContainer6 == null)
                {
                    throw new NullReferenceException();
                }
                damageContainer6.canProcJoe = true;
                float real16 = PlayerStats.GetStat(EStat.CritChance);
                if (weaponBase.weaponStats == null)
                {
                    throw new NullReferenceException();
                }
                float real17 = weaponBase.weaponStats[((global::Assets.Scripts.Menu.Shop.EStat)((int)(18)))];
                float num1 = default;
                DamageContainer damageContainer7 = WeaponUtility.weaponDc;
                RuntimeHelpers.RunClassConstructor(typeof(DamageUtility).TypeHandle);
                if (DamageUtility.GetCritDamageMultiplier(real16 + real17, out num1))
                {
                    if (damageContainer7 == null)
                    {
                        throw new NullReferenceException();
                    }
                    damageContainer7.crit = true;
                    num2 = num1;
                }
                else
                {
                    num2 = 1.0f;
                }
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
                ItemInventory itemInventory1 = myPlayer1.inventory.itemInventory;
                if (itemInventory1 == null)
                {
                    throw new NullReferenceException();
                }
                StatComponents statComponents1 = (itemInventory1).PreAttack(WeaponUtility.weaponDc, WeaponUtility.itemModifier);
                RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
                float real18 = global::WebPort.Raw.Abs(forceDamage - -1.0f);
                if (((real18) > 0.01f) == true)
                {
                    real19 = forceDamage;
                }
                else
                {
                    if (weaponBase.weaponStats == null)
                    {
                        throw new NullReferenceException();
                    }
                    float real20 = weaponBase.weaponStats[((global::Assets.Scripts.Menu.Shop.EStat)((int)(12)))];
                    if (weaponBase.weaponData == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (weaponBase.weaponData.eWeapon != EWeapon.Aegis)
                    {
                        WeaponData weaponData2 = weaponBase.weaponData;
                        real19 = real20;
                    }
                    else
                    {
                        float real21 = PlayerStats.GetStat(EStat.Thorns);
                        real19 = real21 + real20;
                    }
                }
                float real22 = WeaponUtility.GetNewDamage(real19, WeaponUtility.itemModifier);
                DamageContainer damageContainer8 = WeaponUtility.weaponDc;
                if (damageContainer8 == null)
                {
                    throw new NullReferenceException();
                }
                if (!WeaponUtility.weaponDc.crit)
                {
                    real23 = real22;
                }
                else
                {
                    float real24 = PlayerStats.GetStat(EStat.CritDamage);
                    if (weaponBase.weaponStats == null)
                    {
                        throw new NullReferenceException();
                    }
                    float real25 = weaponBase.weaponStats[((global::Assets.Scripts.Menu.Shop.EStat)((int)(19)))];
                    real23 = (real24 + real25) * num2 * real22;
                }
                DamageContainer damageContainer9 = WeaponUtility.weaponDc;
                if (damageContainer9 == null)
                {
                    throw new NullReferenceException();
                }
                damageContainer9.damage = real23;
                DamageContainer damageContainer10 = WeaponUtility.weaponDc;
                if (damageContainer10 == null)
                {
                    throw new NullReferenceException();
                }
                if (WeaponUtility.weaponDc.isExecute)
                {
                    DamageContainer damageContainer11 = WeaponUtility.weaponDc;
                    DamageUtility.ApplyExecute(damageContainer11);
                }
                return WeaponUtility.weaponDc;
            }
        }
        // RVA: 0x434FF0 VA: 0x180434FF0
        public static DamageContainer GetDamageContainer(DamageContainer recycleDc, float baseDamage, float procCoefficient, string damageSourceName, Vector3 direction, Enemy enemy)
        {
            unsafe
            {
                float num2;
                object obj13;
                RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
                DamageContainer damageContainer1 = WeaponUtility.otherDc;
                if (damageContainer1 != null)
                {
                    goto L_1804353b3;
                }
                L_1804353b2:
                throw new NullReferenceException();
                L_1804353b3:
                damageContainer1.Reuse(procCoefficient, damageSourceName);
                DamageContainer damageContainer2 = WeaponUtility.otherDc;
                if (damageContainer2 == null)
                {
                    throw new NullReferenceException();
                }
                float real1 = direction.x;
                float real2 = direction.y;
                damageContainer2.direction.x = real1;
                damageContainer2.direction.y = real2;
                float real3 = direction.z;
                damageContainer2.direction.z = real3;
                DamageContainer damageContainer3 = WeaponUtility.otherDc;
                if (damageContainer3 == null)
                {
                    float real4 = direction.x;
                    throw new NullReferenceException();
                }
                damageContainer3.enemy = enemy;
                RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
                if (damageSourceName == PlayerHealth.thornsDamageSource)
                {
                    DamageContainer damageContainer4 = WeaponUtility.otherDc;
                    if (damageContainer4 == null)
                    {
                        throw new NullReferenceException();
                    }
                    damageContainer4.canProcJoe = true;
                }
                float real5 = PlayerStats.GetStat(EStat.CritChance);
                float num1 = default;
                DamageContainer damageContainer5 = WeaponUtility.otherDc;
                RuntimeHelpers.RunClassConstructor(typeof(DamageUtility).TypeHandle);
                if (DamageUtility.GetCritDamageMultiplier(real5, out num1))
                {
                    if (damageContainer5 == null)
                    {
                        throw new NullReferenceException();
                    }
                    damageContainer5.crit = true;
                    num2 = num1;
                }
                else
                {
                    num2 = 1.0f;
                }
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
                ItemInventory itemInventory1 = myPlayer1.inventory.itemInventory;
                if (itemInventory1 == null)
                {
                    throw new NullReferenceException();
                }
                StatComponents statComponents1 = (itemInventory1).PreAttack(WeaponUtility.otherDc, WeaponUtility.itemModifier);
                float real6 = WeaponUtility.GetNewDamage(baseDamage, WeaponUtility.itemModifier);
                DamageContainer damageContainer6 = WeaponUtility.otherDc;
                if (damageContainer6 == null)
                {
                    throw new NullReferenceException();
                }
                float real7;
                if (!WeaponUtility.otherDc.crit)
                {
                    real7 = real6;
                }
                else
                {
                    float real8 = PlayerStats.GetStat(EStat.CritDamage);
                    real7 = real8 * num2 * real6;
                }
                DamageContainer damageContainer7 = WeaponUtility.otherDc;
                if (damageContainer7 == null)
                {
                    throw new NullReferenceException();
                }
                damageContainer7.damage = real7;
                DamageContainer damageContainer8 = WeaponUtility.otherDc;
                if (damageContainer8 == null)
                {
                    throw new NullReferenceException();
                }
                if (WeaponUtility.otherDc.isExecute)
                {
                    DamageContainer damageContainer9 = WeaponUtility.otherDc;
                    DamageUtility.ApplyExecute(damageContainer9);
                }
                return WeaponUtility.otherDc;
            }
        }
        // RVA: 0x435C50 VA: 0x180435C50
        public static float GetWeaponDamage(WeaponBase weaponBase, float forceDamage)
        {
            RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
            float real1 = global::WebPort.Raw.Abs(forceDamage - -1.0f);
            if (((real1) > 0.01f) == true)
            {
                float real2 = forceDamage;
                return real2;
            }
            if (weaponBase != null)
            {
                if (weaponBase.weaponStats == null)
                {
                    Dictionary<EStat, float> dictionary21 = weaponBase.weaponStats;
                }
                else
                {
                    float real3 = weaponBase.weaponStats[((global::Assets.Scripts.Menu.Shop.EStat)((int)(12)))];
                    if (weaponBase.weaponData == null)
                    {
                        WeaponData weaponData1 = weaponBase.weaponData;
                    }
                    else
                    {
                        if (weaponBase.weaponData.eWeapon != EWeapon.Aegis)
                        {
                            WeaponData weaponData2 = weaponBase.weaponData;
                            return real3;
                        }
                        float real4 = PlayerStats.GetStat(EStat.Thorns);
                        return real4 + real3;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x435770 VA: 0x180435770
        public static float GetNewDamage(float baseDamage, StatComponents itemModifierStatComponents)
        {
            if (!itemModifierStatComponents.hasModifications) return PlayerStats.GetStat(EStat.DamageMultiplier) * baseDamage;
            if (GameManager.Instance.GetPlayerInventory() == null) throw new Exception("Failed to get stat: " + EStat.DamageMultiplier);
            return MyPlayer.Instance.inventory.playerStats.statValuesMap[EStat.DamageMultiplier].GetFinalValue(itemModifierStatComponents) * baseDamage;
        }
        // RVA: 0x4354B0 VA: 0x1804354B0
        public static float GetDamage(WeaponBase weaponBase)
        {
            if (weaponBase != null)
            {
                if (weaponBase.weaponStats == null)
                {
                    var obj3 = weaponBase.weaponStats;
                }
                else
                {
                    float real1 = weaponBase.weaponStats[((global::Assets.Scripts.Menu.Shop.EStat)((int)(12)))];
                    if (weaponBase.weaponData == null)
                    {
                        WeaponData weaponData1 = weaponBase.weaponData;
                    }
                    else
                    {
                        float real2;
                        if (weaponBase.weaponData.eWeapon != EWeapon.Aegis)
                        {
                            WeaponData weaponData2 = weaponBase.weaponData;
                            real2 = real1;
                        }
                        else
                        {
                            float real3 = PlayerStats.GetStat(EStat.Thorns);
                            real2 = real3 + real1;
                        }
                        float real4 = PlayerStats.GetStat(EStat.DamageMultiplier);
                        return real4 * real2;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x435560 VA: 0x180435560
        public static float GetDamage(float damage)
        {
            float real1 = PlayerStats.GetStat(EStat.DamageMultiplier);
            return real1 * damage;
        }
        // RVA: 0x435590 VA: 0x180435590
        public static float GetDcCritMultiplier(float critChance, DamageContainer dc)
        {
            float num1 = default;
            RuntimeHelpers.RunClassConstructor(typeof(DamageUtility).TypeHandle);
            if (DamageUtility.GetCritDamageMultiplier(critChance, out num1))
            {
                if (dc == null)
                {
                    throw new NullReferenceException();
                }
                dc.crit = true;
                return num1;
            }
            return 1.0f;
        }
        // RVA: 0x4347A0 VA: 0x1804347A0
        public static float GetAttackSizeMultiplier(WeaponBase weaponBase)
        {
            if (weaponBase != null)
            {
                if (weaponBase.weaponStats == null)
                {
                    var obj3 = weaponBase.weaponStats;
                }
                else
                {
                    float real1 = weaponBase.weaponStats[((global::Assets.Scripts.Menu.Shop.EStat)((int)(9)))];
                    float real2 = PlayerStats.GetStat(EStat.SizeMultiplier);
                    if (weaponBase.weaponData == null)
                    {
                        WeaponData weaponData1 = weaponBase.weaponData;
                    }
                    else
                    {
                        float real3 = weaponBase.weaponData.maxSizeMultiplier;
                        float real4 = (real3 > 1.0f) == false ? real2 * real1 : ((real2 * real1) > (real3)) == false ? real2 * real1 : real3;
                        return real4;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4346F0 VA: 0x1804346F0
        public static int GetAttackQuantity(WeaponBase weaponBase)
        {
            if (weaponBase != null)
            {
                WeaponData weaponData1;
                if (weaponBase.weaponData == null)
                {
                    weaponData1 = weaponBase.weaponData;
                }
                else
                {
                    if (weaponBase.weaponData.eWeapon == EWeapon.Shotgun)
                    {
                        return 2;
                    }
                    if (weaponBase.weaponStats == null)
                    {
                        weaponData1 = weaponBase.weaponData;
                        var obj2 = weaponBase.weaponStats;
                    }
                    else
                    {
                        float real1 = weaponBase.weaponStats[((global::Assets.Scripts.Menu.Shop.EStat)((int)(16)))];
                        float real2 = PlayerStats.GetStat(EStat.Projectiles);
                        float real3 = (float)((real2 >= -2147483648f && real2 < 2147483648f ? unchecked((int)real2) : int.MinValue)) + real1;
                        float real4 = (real3 > 1.0f ? real3 : 1.0f);
                        return (real4 >= -2147483648f && real4 < 2147483648f ? unchecked((int)real4) : int.MinValue);
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x435930 VA: 0x180435930
        public static int GetProjectileBounces(WeaponBase weaponBase)
        {
            if (weaponBase != null)
            {
                if (weaponBase.weaponStats == null)
                {
                    var obj1 = weaponBase.weaponStats;
                }
                else
                {
                    float real1 = weaponBase.weaponStats[((global::Assets.Scripts.Menu.Shop.EStat)((int)(45)))];
                    float real2 = PlayerStats.GetStat(EStat.ProjectileBounces);
                    int num1 = (real2 >= -2147483648f && real2 < 2147483648f ? unchecked((int)real2) : int.MinValue);
                    return num1 + (real1 >= -2147483648f && real1 < 2147483648f ? unchecked((int)real1) : int.MinValue);
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4359B0 VA: 0x1804359B0
        public static float GetProjectileSpeed(WeaponBase weaponBase)
        {
            if (weaponBase != null)
            {
                if (weaponBase.weaponStats == null)
                {
                    var obj1 = weaponBase.weaponStats;
                }
                else
                {
                    float real1 = weaponBase.weaponStats[((global::Assets.Scripts.Menu.Shop.EStat)((int)(11)))];
                    float real2 = PlayerStats.GetStat(EStat.ProjectileSpeedMultiplier);
                    return real2 * real1;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x435630 VA: 0x180435630
        public static float GetDuration(WeaponBase weaponBase)
        {
            if (weaponBase != null)
            {
                if (weaponBase.weaponStats == null)
                {
                    var obj3 = weaponBase.weaponStats;
                }
                else
                {
                    float real1 = weaponBase.weaponStats[((global::Assets.Scripts.Menu.Shop.EStat)((int)(10)))];
                    float real2 = PlayerStats.GetStat(EStat.DurationMultiplier);
                    if (weaponBase.weaponData == null)
                    {
                        WeaponData weaponData1 = weaponBase.weaponData;
                    }
                    else
                    {
                        float real3 = weaponBase.weaponData.maxDuration;
                        float real4 = (real3 > 0f) == false ? real2 * real1 : ((real2 * real1) > (real3)) == false ? real2 * real1 : real3;
                        return real4;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x434840 VA: 0x180434840
        public static float GetBurstInterval(WeaponBase weaponBase)
        {
            if (weaponBase != null)
            {
                WeaponData weaponData1;
                if (weaponBase.weaponData == null)
                {
                    weaponData1 = weaponBase.weaponData;
                }
                else
                {
                    float real1;
                    if ((0f >= weaponBase.weaponData.burstTime) == true)
                    {
                        WeaponData weaponData2 = weaponBase.weaponData;
                        real1 = 0f;
                        return real1;
                    }
                    RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
                    int num1 = WeaponUtility.GetAttackQuantity(weaponBase);
                    float real2 = PlayerStats.GetStat(EStat.AttackSpeed);
                    if (weaponBase.weaponData == null)
                    {
                        var obj9 = weaponBase.weaponData;
                    }
                    else
                    {
                        float real3 = weaponBase.weaponData.minBurstInterval / real2;
                        float real4 = Time.fixedDeltaTime;
                        if (weaponBase.weaponData == null)
                        {
                            weaponData1 = weaponBase.weaponData;
                        }
                        else
                        {
                            float real5 = weaponBase.weaponData.burstTime / (float)(num1) / real2;
                            float real6 = (real3 > real4 ? real3 : real4);
                            float real7 = Time.fixedDeltaTime;
                            real1 = ((real5 > real6 ? real5 : real6) > real7 ? (real5 > real6 ? real5 : real6) : real7);
                            return real1;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x435A20 VA: 0x180435A20
        public static float GetWeaponCooldown(WeaponBase weaponBase)
        {
            object obj17;
            object obj18;
            float real5;
            if (weaponBase != null)
            {
                goto L_180435c3c;
            }
            L_180435c3b:
            throw new NullReferenceException();
            L_180435c3c:
            if (weaponBase.weaponData == null)
            {
                throw new NullReferenceException();
            }
            if (weaponBase.weaponStats == null)
            {
                throw new NullReferenceException();
            }
            float real2 = weaponBase.weaponData.endCooldown;
            float real3 = weaponBase.weaponStats[((global::Assets.Scripts.Menu.Shop.EStat)((int)(15)))];
            float real4 = PlayerStats.GetStat(EStat.AttackSpeed);
            RuntimeHelpers.RunClassConstructor(typeof(WeaponUtility).TypeHandle);
            int num1 = WeaponUtility.GetAttackQuantity(weaponBase);
            if (weaponBase.weaponData == null)
            {
                throw new NullReferenceException();
            }
            if ((0f >= weaponBase.weaponData.burstTime) == true)
            {
                WeaponData weaponData1 = weaponBase.weaponData;
                real5 = 0.0f;
            }
            else
            {
                int num2 = WeaponUtility.GetAttackQuantity(weaponBase);
                float real6 = PlayerStats.GetStat(EStat.AttackSpeed);
                if (weaponBase.weaponData == null)
                {
                    throw new NullReferenceException();
                }
                float real7 = weaponBase.weaponData.minBurstInterval / real6;
                float real8 = Time.fixedDeltaTime;
                if (weaponBase.weaponData == null)
                {
                    throw new NullReferenceException();
                }
                float real9 = weaponBase.weaponData.burstTime / (float)(num2) / real6;
                float real10 = (real7 > real8 ? real7 : real8);
                float real11 = Time.fixedDeltaTime;
                real5 = ((real9 > real10 ? real9 : real10) > real11 ? (real9 > real10 ? real9 : real10) : real11);
            }
            float real12 = (float)(num1) * real5;
            float real13 = Time.fixedDeltaTime;
            float real14 = real2 / ((0.01f > real3 ? 0.01f : real3) * real4) + (float)(num1) * real5;
            return (real14 > real13 ? real14 : real13);
        }
        // RVA: 0x434950 VA: 0x180434950
        public static float GetCritChance(WeaponBase weaponBase)
        {
            if (weaponBase == null)
            {
                return PlayerStats.GetStat(EStat.CritChance); /* tail */
            }
            float real1 = PlayerStats.GetStat(EStat.CritChance);
            if (weaponBase.weaponStats == null)
            {
                throw new NullReferenceException();
            }
            float real2 = weaponBase.weaponStats[((global::Assets.Scripts.Menu.Shop.EStat)((int)(18)))];
            return real1 + real2;
        }
        // RVA: 0x4349D0 VA: 0x1804349D0
        public static float GetCritDamageMultiplier(WeaponBase weaponBase)
        {
            if (weaponBase == null)
            {
                return PlayerStats.GetStat(EStat.CritDamage); /* tail */
            }
            float real1 = PlayerStats.GetStat(EStat.CritDamage);
            if (weaponBase.weaponStats == null)
            {
                throw new NullReferenceException();
            }
            float real2 = weaponBase.weaponStats[((global::Assets.Scripts.Menu.Shop.EStat)((int)(19)))];
            return real1 + real2;
        }
        // RVA: 0x4356D0 VA: 0x1804356D0
        public static float GetKnockback(WeaponBase weaponBase)
        {
            if (weaponBase != null)
            {
                if (weaponBase.weaponStats == null)
                {
                    var obj1 = weaponBase.weaponStats;
                }
                else
                {
                    float real1 = weaponBase.weaponStats[((global::Assets.Scripts.Menu.Shop.EStat)((int)(24)))];
                    float real2 = PlayerStats.GetStat(EStat.KnockbackMultiplier);
                    return real2 * real1;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4353C0 VA: 0x1804353C0
        public static float GetDamageProjectile(ProjectileBase projectile)
        {
            if (projectile != null)
            {
                WeaponBase weaponBase1;
                if (projectile.weaponBase == null)
                {
                    weaponBase1 = projectile.weaponBase;
                }
                else
                {
                    int num1 = projectile.bounces;
                    Dictionary<EStat, float> dictionary21 = projectile.weaponBase.weaponStats;
                    if (dictionary21 == null)
                    {
                        weaponBase1 = projectile.weaponBase;
                    }
                    else
                    {
                        int num2;
                        float real3;
                        float real11;
                        float real7;
                        WeaponBase weaponBase2 = projectile.weaponBase;
                        float real1 = dictionary21[((global::Assets.Scripts.Menu.Shop.EStat)((int)(12)))];
                        float real2 = PlayerStats.GetStat(EStat.DamageMultiplier);
                        if (num1 < 8)
                        {
                            num2 = 0;
                            real3 = real2 * real1;
                            real11 = 1.0f;
                        }
                        else
                        {
                            int num3 = 0;
                            float real4 = real2 * real1;
                            float real5 = 1.0f;
                            while (true)
                            {
                                float real6;
                                if ((real4 > real5) == true)
                                {
                                    real6 = real4;
                                }
                                else
                                {
                                    real6 = (real5 > real5) == true ? real5 : (real5 > real5) == true ? real5 : (real5 > real5) == true ? real5 : (real5 > real5) == true ? real5 : (real5 > real5) == true ? real5 : (real5 > real5) == true ? real5 : real5;
                                }
                                if (!(num3 + 8 < (num1 - 0x7)))
                                {
                                    num2 = num3 + 8;
                                    real3 = real6;
                                    real11 = real5;
                                    break;
                                }
                                num3 += 8;
                                real4 = real6;
                            }
                        }
                        if (num2 >= num1)
                        {
                            real7 = real3;
                        }
                        else
                        {
                            int num4 = num2;
                            float real8 = real3;
                            while (true)
                            {
                                float real10 = (real8 > real11) == true ? real8 : real11;
                                if (!(num4 + 1 < num1))
                                {
                                    real7 = real10;
                                    break;
                                }
                                num4 += 1;
                                real8 = real10;
                            }
                        }
                        return real7;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x435D30 VA: 0x180435D30
        public static float GetWeaponRange(WeaponBase weaponBase)
        {
            float real1 = !FinalFightController.isFightingFinalBoss ? 1.0f : 1.33f;
            if (weaponBase != null)
            {
                if (weaponBase.weaponData == null)
                {
                    var obj1 = weaponBase.weaponData;
                }
                else
                {
                    return real1 * weaponBase.weaponData.spawnProjectileRange;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x435760 VA: 0x180435760
        public static int GetMaxProjectilesPoolSize(EWeapon weapon)
        {
            return 250;
        }
        // RVA: 0x435750 VA: 0x180435750
        public static int GetMaxProjectileHitsPoolSize(EWeapon weapon)
        {
            return 10;
        }
        // RVA: 0x435750 VA: 0x180435750
        public static int GetMaxProjectileDonePoolSize(EWeapon weapon)
        {
            return 10;
        }
        // RVA: 0x435740 VA: 0x180435740
        public static int GetMaxAttacksPoolSize(EWeapon weapon)
        {
            return 100;
        }
        // RVA: 0x436000 VA: 0x180436000
        public static void WeaponAttack(WeaponBase weapon)
        {
            if (weapon != null)
            {
                if (weapon.weaponData == null)
                {
                    var obj5 = weapon.weaponData;
                }
                else
                {
                    if (weapon.weaponData.isAura)
                    {
                        var obj6 = weapon.weaponData;
                        return;
                    }
                    RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
                    PoolManager poolManager1 = PoolManager.Instance;
                    if (poolManager1 != null)
                    {
                        WeaponAttack weaponAttack1 = poolManager1.GetAttack(weapon);
                        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                        if (!(weaponAttack1 != null))
                        {
                            return;
                        }
                        if (weaponAttack1 != null)
                        {
                            GameObject gameObject1 = weaponAttack1.gameObject;
                            if (gameObject1 != null)
                            {
                                gameObject1.SetActive(true);
                                Transform transform1 = weaponAttack1.transform;
                                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                                MyPlayer myPlayer1 = MyPlayer.Instance;
                                if (myPlayer1 != null)
                                {
                                    Transform transform2 = myPlayer1.transform;
                                    if (transform2 != null)
                                    {
                                        float real1;
                                        float real2;
                                        float real3;
                                        object obj14;
                                        Vector3 vector31 = transform2.position;
                                        if (weapon.weaponData == null)
                                        {
                                            real1 = vector31.z;
                                            real2 = vector31.y;
                                            real3 = vector31.x;
                                            obj14 = weapon.weaponData;
                                        }
                                        else
                                        {
                                            float real4 = weapon.weaponData.spawnOffset.x + vector31.x;
                                            float real5 = weapon.weaponData.spawnOffset.y + vector31.y;
                                            float real6 = weapon.weaponData.spawnOffset.z + vector31.z;
                                            if (transform1 == null)
                                            {
                                                real1 = vector31.z;
                                                real2 = vector31.y;
                                                real3 = vector31.x;
                                                obj14 = weapon.weaponData;
                                            }
                                            else
                                            {
                                                float real10 = weapon.weaponData.spawnOffset.x + vector31.x;
                                                float real11 = weapon.weaponData.spawnOffset.x + vector31.x;
                                                float real12 = weapon.weaponData.spawnOffset.y;
                                                float real13 = weapon.weaponData.spawnOffset.z;
                                                transform1.position = new Vector3 { x = real10, y = real5, z = real6 };
                                                weaponAttack1.SetAttack(weapon, MyPlayer.Instance);
                                                return;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x435DA0 VA: 0x180435DA0
        public static void LightningStrike(Enemy enemy, int bounces, DamageContainer dc, float bounceRange, float bounceProcCoefficient)
        {
            GameObject o = PoolManager.Instance.lightningStrikePool.Get();
            if (o != null) o.transform.position = enemy.GetCenterPosition() + VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere) * 0.25f;
            enemy.DamageFromPlayerWeapon(dc);
            if (bounces > 0) ChainLightning(enemy, bounces, bounceRange, dc, bounceProcCoefficient);
        }
        // RVA: 0x4340F0 VA: 0x1804340F0
        public static void ChainLightning(Enemy initialEnemy, int numBounces, float bounceRange, DamageContainer sourceDc, float bounceProcCoefficient)
        {
            float damage = sourceDc.damage;
            Vector3 at = initialEnemy.GetCenterPosition();
            var hit = new HashSet<GameObject> { initialEnemy.gameObject };
            var points = new List<Vector3> { at };
            for (int b = 0; b < numBounces; b++)
            {
                int n = EnemyTargeting.GetEnemiesInRadiusSafe(null, at, bounceRange, out Collider[] found);
                var can = new List<int>();
                for (int i = 0; i < n; i++) if (found[i] && !hit.Contains(found[i].gameObject)) can.Add(i);
                if (can.Count <= 0) break;
                if (!EnemyManager.Instance.GetEnemy(found[can[UnityEngine.Random.Range(0, can.Count)]], out Enemy e)) break;
                at = e.GetCenterPosition();
                e.DamageFromPlayerOther(new DamageContainer(bounceProcCoefficient, sourceDc.damageSource) { damage = damage * 0.5f, enemy = e, element = EElement.Lightning });
                hit.Add(e.gameObject);
                points.Add(at);
            }
            if (points.Count <= 1) return;
            GameObject o = PoolManager.Instance.chainLightningPool.Get();
            if (o != null) o.GetComponent<ChainLightning>().Set(points);
        }
        // RVA: 0x4361F0 VA: 0x1804361F0
        static WeaponUtility()
        {
            StatComponents statComponents1 = new StatComponents();
            WeaponUtility.itemModifier = statComponents1;
            DamageContainer damageContainer1 = new DamageContainer(0f, "");
            WeaponUtility.weaponDc = damageContainer1;
            DamageContainer damageContainer2 = new DamageContainer(0f, "");
            WeaponUtility.otherDc = damageContainer2;
            List<int> list11 = new List<int>();
            WeaponUtility.availableIndexes = list11;
        }
    }
}
