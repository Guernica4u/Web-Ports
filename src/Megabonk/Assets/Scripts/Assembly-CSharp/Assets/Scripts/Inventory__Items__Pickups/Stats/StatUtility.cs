using System.Linq;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts._Data.Tomes;
using Utility;
using Actors.Enemies;
using Inventory__Items__Pickups.Xp_and_Levels;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts._Data;
using Assets.Scripts._Data.MapsAndStages;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5585

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{

    public static partial class StatUtility
    {
        // RVA: 0x44E840 VA: 0x18044E840
        public static string GetUpgradeDescriptionWeapon(List<StatModifier> modifiers, WeaponData weaponData)
        {
            if (modifiers == null)
            {
                throw new NullReferenceException();
            }
            int num1 = 0;
            string text1 = "";
            while (!(num1 >= global::WebPort.Raw.L(modifiers)._size))
            {
                string obj2;
                if (num1 <= 0)
                {
                    obj2 = text1;
                }
                else
                {
                    string text2 = string.Concat(text1, "\n");
                    obj2 = text2;
                }
                StatModifier statModifier1 = modifiers[num1];
                string text3 = StatUtility.GetUpgradeDescriptionWeaponModifier(statModifier1, weaponData, "#ffffff");
                string text4 = string.Concat(obj2, text3);
                num1 += 1;
                text1 = text4;
            }
            return text1;
        }
        // RVA: 0x44E500 VA: 0x18044E500
        public static string GetUpgradeDescriptionTome(List<StatModifier> modifiers, TomeData tomeData)
        {
            if (modifiers == null)
            {
                throw new NullReferenceException();
            }
            int num1 = 0;
            string text1 = "";
            while (!(num1 >= global::WebPort.Raw.L(modifiers)._size))
            {
                string obj2;
                if (num1 <= 0)
                {
                    obj2 = text1;
                }
                else
                {
                    string text2 = string.Concat(text1, "\n");
                    obj2 = text2;
                }
                StatModifier statModifier1 = modifiers[num1];
                string text3 = StatUtility.GetUpgradeDescriptionTomeModifier(statModifier1, tomeData, "#ffffff");
                string text4 = string.Concat(obj2, text3);
                num1 += 1;
                text1 = text4;
            }
            return text1;
        }
        // RVA: 0x44E5E0 VA: 0x18044E5E0
        public static string GetUpgradeDescriptionWeaponModifier(StatModifier modifier, WeaponData weaponData, string color = "#ffffff")
        {
            if (modifier != null)
            {
                string text1 = Tooltip.GetTooltipString(modifier.stat, "#ffe88a");
                if (weaponData != null)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                    MyPlayer myPlayer1 = MyPlayer.Instance;
                    if (myPlayer1 != null)
                    {
                        object obj11;
                        if (myPlayer1.inventory == null)
                        {
                            obj11 = myPlayer1.inventory;
                        }
                        else
                        {
                            WeaponInventory weaponInventory1 = myPlayer1.inventory.weaponInventory;
                            if (weaponInventory1 == null)
                            {
                                obj11 = myPlayer1.inventory;
                            }
                            else if (weaponInventory1.weapons == null)
                            {
                                obj11 = myPlayer1.inventory;
                                var obj13 = weaponInventory1.weapons;
                            }
                            else
                            {
                                var obj14 = weaponInventory1.weapons[weaponData.eWeapon];
                                if (obj14 != null)
                                {
                                    float real1 = obj14.GetValue(modifier.stat);
                                    float real2 = obj14.GetTestUpdateStat(modifier.stat, modifier);
                                    string[] textArray1 = new string[6];
                                    if (textArray1 != null)
                                    {
                                        if (!(unchecked((uint)(textArray1.Length)) <= 0))
                                        {
                                            textArray1[0x0] = text1;
                                            if (!(unchecked((uint)(textArray1.Length)) <= 1))
                                            {
                                                textArray1[0x1] = ": ";
                                                string text2 = StatUtility.GetWeaponModificationString(modifier.modifyType, modifier.stat, real1, true);
                                                if (!(unchecked((uint)(textArray1.Length)) <= 2))
                                                {
                                                    textArray1[0x2] = text2;
                                                    if (!(unchecked((uint)(textArray1.Length)) <= 3))
                                                    {
                                                        textArray1[0x3] = " <sprite name=arrow> <color=green>";
                                                        string text3 = StatUtility.GetWeaponModificationString(modifier.modifyType, modifier.stat, real2, true);
                                                        if (!(unchecked((uint)(textArray1.Length)) <= 4))
                                                        {
                                                            textArray1[0x4] = text3;
                                                            if (!(unchecked((uint)(textArray1.Length)) <= 5))
                                                            {
                                                                textArray1[0x5] = "</color>";
                                                                return string.Concat(textArray1); /* tail */
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                        throw new IndexOutOfRangeException();
                                    }
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x44E1F0 VA: 0x18044E1F0
        public static string GetUpgradeDescriptionTomeModifier(StatModifier modifier, TomeData tomeData, string color = "#ffffff")
        {
            TomeInventory tomes = GameManager.Instance.GetPlayerInventory()?.tomeInventory;
            float before = 0f, after = modifier.modification;
            bool addOne = true;
            if (tomeData != null && tomes != null && tomes.HasTome(tomeData.eTome))
            {
                before = tomes.tomeUpgrade[tomeData.eTome].modification;
                after = before + modifier.modification;
                addOne = false;
            }
            return Tooltip.GetTooltipString(modifier.stat, "#ffe88a") + ": "
                + GetModificationString(modifier.modifyType, modifier.stat, before, addOne, false)
                + " <sprite name=arrow> <color=green>"
                + GetModificationString(modifier.modifyType, modifier.stat, after, addOne, false) + "</color>";
        }
        // RVA: 0x44DFA0 VA: 0x18044DFA0
        public static string GetUpgradeDescriptionStat(StatModifier modifier, string color = "#ffffff")
        {
            if (modifier != null)
            {
                string text1 = Tooltip.GetTooltipString(modifier.stat, "#ffe88a");
                string text2 = StatUtility.GetModificationString(modifier.modifyType, modifier.stat, modifier.modification, true, true);
                string[] textArray1 = new string[5];
                if (textArray1 != null)
                {
                    if (unchecked((uint)(textArray1.Length)) <= 0)
                    {
                        throw new IndexOutOfRangeException();
                    }
                    textArray1[0x0] = "<b><color=";
                    if (unchecked((uint)(textArray1.Length)) <= 1)
                    {
                        throw new IndexOutOfRangeException();
                    }
                    textArray1[0x1] = color;
                    if (unchecked((uint)(textArray1.Length)) <= 2)
                    {
                        throw new IndexOutOfRangeException();
                    }
                    textArray1[0x2] = ">";
                    if (unchecked((uint)(textArray1.Length)) <= 3)
                    {
                        throw new IndexOutOfRangeException();
                    }
                    textArray1[0x3] = text2;
                    if (unchecked((uint)(textArray1.Length)) <= 4)
                    {
                        throw new IndexOutOfRangeException();
                    }
                    textArray1[0x4] = "</color></b>";
                    string text3 = string.Concat(textArray1);
                    Dictionary<string, string> dictionary21 = new Dictionary<string, string>();
                    string text4 = string.Concat(text3, " ", text1);
                    if (dictionary21 != null)
                    {
                        dictionary21.Add("upgrade", text4);
                        return LocalizationUtility.GetLocalizedString("Game_Ui", "SHRINE_CHARGE_UPGRADE", dictionary21); /* tail */
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x44D8F0 VA: 0x18044D8F0
        public static string EncapsulateNumber(string number, string color)
        {
            string[] textArray1 = new string[5];
            if (textArray1 == null)
            {
                throw new NullReferenceException();
            }
            if (!(unchecked((uint)(textArray1.Length)) <= 0))
            {
                textArray1[0x0] = "<b><color=";
                if (!(unchecked((uint)(textArray1.Length)) <= 1))
                {
                    textArray1[0x1] = color;
                    if (!(unchecked((uint)(textArray1.Length)) <= 2))
                    {
                        textArray1[0x2] = ">";
                        if (!(unchecked((uint)(textArray1.Length)) <= 3))
                        {
                            textArray1[0x3] = number;
                            if (!(unchecked((uint)(textArray1.Length)) <= 4))
                            {
                                textArray1[0x4] = "</color></b>";
                                return string.Concat(textArray1); /* tail */
                            }
                        }
                    }
                }
            }
            throw new IndexOutOfRangeException();
        }
        // RVA: 0x44DA10 VA: 0x18044DA10
        public static string EncapsulateNumber(float number, string color)
        {
            float real1 = number;
            object obj3 = (object)(real1);
            string text1 = string.Format("<b><color={0}>{1}</color></b>", color, obj3);
            return text1;
        }
        // RVA: 0x44DA80 VA: 0x18044DA80
        public static string GetModificationString(StatModifier modifier, bool addOneToMultiplication = true)
            => GetModificationString(modifier.modifyType, modifier.stat, modifier.modification, addOneToMultiplication, true);
        // RVA: 0x44DAC0 VA: 0x18044DAC0
        public static string GetModificationString(EStatModifyType modifyType, EStat stat, float value, bool addOneToMultiplication = true, bool usePrefix = true)
        {
            string prefix = "", suffix = "";
            if (modifyType == EStatModifyType.Flat)
            {
                if (IsPercentStat(stat)) { value *= 100f; suffix = "%"; }
                else if (value >= 0f) prefix = "+";
            }
            else if (modifyType == EStatModifyType.Multiplication)
            {
                suffix = "x";
                if (addOneToMultiplication) value += 1f;
            }
            else if ((int)modifyType == 0) { value *= 100f; suffix = "%"; }

            if (!usePrefix) prefix = "";
            double rounded = Math.Round(value, 2);
            if (suffix == "x") return prefix + MyStringUtil.ShowOnlyDecimals((float)rounded) + suffix;
            double oneDecimal = Math.Round(rounded, 1);
            return string.Format(oneDecimal == Math.Floor(oneDecimal) ? "{0}{1:N0}{2}" : "{0}{1:N1}{2}", prefix, rounded, suffix);
        }
        // RVA: 0x44E920 VA: 0x18044E920
        public static string GetWeaponModificationString(EStatModifyType modifyType, EStat stat, float value, bool addOneToMultiplication = true)
        {
            if (stat != EStat.DurationMultiplier)
            {
                if (stat != EStat.ProjectileSpeedMultiplier)
                {
                    if (stat != EStat.KnockbackMultiplier)
                    {
                        string text1 = StatUtility.GetModificationString(modifyType, stat, value, true, false);
                        return text1;
                    }
                }
                float real1 = value;
                object obj6 = (object)(real1);
                string text2 = string.Format("{0:N1}", obj6);
                return text2;
            }
            RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
            double real2 = Math.Round((double)(value), 2, MidpointRounding.ToEven);
            string text3 = MyStringUtil.ShowOnlyDecimals((float)(real2));
            return string.Concat(text3, "s"); /* tail */
        }
        // RVA: 0x3D7FA0 VA: 0x1803D7FA0
        public static string ModifyStatName(string statName, EWeapon eWeapon)
        {
            return statName;
        }
        // RVA: 0x44DDD0 VA: 0x18044DDD0
        public static float GetRarityValue(float value, ERarity rarity, int decimals = 2)
        {
            float real1 = Rarity.GetMultiplier(rarity);
            RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
            double real2 = Math.Round((double)(real1 * value), decimals, MidpointRounding.ToEven);
            return (float)(real2);
        }
        // RVA: 0x44DE90 VA: 0x18044DE90
        public static EStatCategory GetStatCategory(EStat eStat)
        {
            int s = (int)eStat;
            if (s <= 8) return (EStatCategory)1;
            if (s == 13 || s == 14 || s == 44 || s > 46) return (EStatCategory)6;
            if (s <= 24 || s == 42 || s == 43 || s == 45) return (EStatCategory)0;
            if (s <= 28 || s == 46) return (EStatCategory)2;
            return (EStatCategory)3;
        }
    }
}
