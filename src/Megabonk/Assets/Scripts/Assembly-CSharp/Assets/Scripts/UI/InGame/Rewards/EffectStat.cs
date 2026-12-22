using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesActives;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesActives.ImplementationsFuckYou;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5431

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI.InGame.Rewards.Effects;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.UI.InGame.Rewards
{

    [Serializable]
    public partial class EffectStat
    {
        public EEncounterEffect effectType; // 0x10
        public StatModifier statModifier; // 0x18
        public bool permanent = true; // 0x20
        public float duration; // 0x24
        public float value; // 0x28
        public bool isPositiveEffect = true; // 0x2c
        // RVA: 0x3DE030 VA: 0x1803DE030
        public string GetDescription()
        {
            string color = MyColorUtility.GetStatTextColor(this.isPositiveEffect);
            if (this.effectType == EEncounterEffect.StatChange)
            {
                if (this.permanent)
                {
                    string text = StatUtility.GetUpgradeDescriptionStat(this.statModifier, color);
                    return text ?? "";
                }
                return string.Format("{0} for {1} seconds", StatUtility.GetUpgradeDescriptionStat(this.statModifier, color), this.duration);
            }

            if (this.effectType == EEncounterEffect.EGold)
            {
                if (0f > this.value)
                {
                    string text = StatUtility.EncapsulateNumber(this.value, color);
                    return string.Concat("Lose ", text, " gold");
                }
                Dictionary<string, string> dictionary = new Dictionary<string, string>();
                dictionary.Add("gold_icon", "<size=110%><sprite name=gold></size>");
                float value = this.GetValue();
                dictionary.Add("gold_amount", value.ToString() ?? "");

                TableReference tableReference = "Game_Ui";
                StringTable table = LocalizationSettings.StringDatabase.GetTable(tableReference);
                if (table != null)
                {
                    StringTableEntry entry = table.GetEntry("SHRINE_GREEDY_GOLD");
                    if (entry != null)
                    {
                        string localized = entry.GetLocalizedString(new object[] { dictionary });
                        if (localized != null) return localized;
                    }
                }
                return string.Concat("Missing localization for ", "Game_Ui", ".", "SHRINE_GREEDY_GOLD");
            }

            if (this.effectType == EEncounterEffect.EHealth)
            {
                float percent = this.value * 100f;
                string percentText = StatUtility.EncapsulateNumber(string.Concat(percent.ToString(), "%"), color);
                if (0f > this.value) return string.Concat("Lose ", percentText, " HP of max HP");
                return string.Concat("Heal ", percentText, " HP of max HP");
            }

            if (this.effectType == EEncounterEffect.StatChangeBalanceShrine)
            {
                if (this.statModifier == null) throw new NullReferenceException();
                EStat stat = this.statModifier.stat;
                string statName = stat.ToString();
                string text = string.Concat(new string[]
                {
                    "<link=\"", statName, "\"><color=", "#ffe88a", ">", EnumUtility.EnumToReadable(stat), "</color></link>"
                });
                if (this.statModifier.modification >= 1f)
                    return string.Concat("Double ", text, " <color=green>(+2.0x)</color>");
                return string.Concat("Halve ", text, " <color=red>(-0.5x)</color>");
            }

            return "No description defined u oh";
        }
        // RVA: 0x3DEA60 VA: 0x1803DEA60
        public float GetValue()
        {
            if (this.effectType == EEncounterEffect.EGold)
                return Mathf.Max((float)MoneyUtility.GetChestPrice() * this.value);
            return this.value;
        }
        // RVA: 0x3DE9B0 VA: 0x1803DE9B0
        public string GetStatDescription(string color)
        {
            if (this.permanent)
            {
                string text1 = StatUtility.GetUpgradeDescriptionStat(this.statModifier, color);
                return ((text1 != null) ? text1 : "");
            }
            string text2 = StatUtility.GetUpgradeDescriptionStat(this.statModifier, color);
            float real1 = this.duration;
            object obj5 = (object)(real1);
            string text3 = string.Format("{0} for {1} seconds", text2, obj5);
            return text3;
        }
        // RVA: 0x3DE8A0 VA: 0x1803DE8A0
        public string GetShortDescription()
        {
            bool flag1 = this.isPositiveEffect;
            RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
            string text1 = MyColorUtility.GetStatTextColor(flag1);
            if (unchecked((int)(this.effectType)) == 0)
            {
                string text2 = StatUtility.GetModificationString(this.statModifier, true);
                string text3 = StatUtility.EncapsulateNumber(text2, text1);
                if (this.statModifier == null)
                {
                    throw new NullReferenceException();
                }
                string text4 = EnumUtility.EnumToReadable(this.statModifier.stat);
                return string.Concat(text3, " ", text4); /* tail */
            }
            int num1 = unchecked((int)(this.effectType)) - 1;
            if (num1 == 0)
            {
                return "";
            }
            if (num1 == 1)
            {
                return "";
            }
            return "No description defined u oh";
        }
        // RVA: 0x3DE7E0 VA: 0x1803DE7E0
        public string GetEffectNumber()
        {
            bool flag1 = this.isPositiveEffect;
            RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
            string text1 = MyColorUtility.GetStatTextColor(flag1);
            if (this.effectType == EEncounterEffect.StatChange)
            {
                string text2 = StatUtility.GetModificationString(this.statModifier, true);
                string text3 = StatUtility.EncapsulateNumber(text2, text1);
                return ((text3 != null) ? text3 : "");
            }
            return "";
        }
        // RVA: 0x3DE770 VA: 0x1803DE770
        public string GetEffectName()
        {
            if (this.effectType == EEncounterEffect.StatChange)
            {
                if (this.statModifier == null)
                {
                    throw new NullReferenceException();
                }
                string text1 = EnumUtility.EnumToReadable(this.statModifier.stat);
                return ((text1 != null) ? text1 : "");
            }
            return "";
        }
        // RVA: 0x3DDAD0 VA: 0x1803DDAD0
        public void ApplyEffect()
        {
            object obj9;
            if (unchecked((int)(this.effectType)) == 0)
            {
                var obj7 = this.effectType;
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 != null)
                {
                    if (myPlayer1.inventory == null)
                    {
                        obj9 = myPlayer1.inventory;
                    }
                    else
                    {
                        StatInventory statInventory1 = myPlayer1.inventory.statInventory;
                        if (statInventory1 == null)
                        {
                            obj9 = myPlayer1.inventory;
                        }
                        else
                        {
                            bool flag1 = this.permanent;
                            statInventory1.ChangeStat(this.statModifier, flag1, this.duration, true);
                            return;
                        }
                    }
                }
            }
            else
            {
                int num3 = unchecked((int)(this.effectType)) - 1;
                if (num3 == 0)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                    MyPlayer myPlayer2 = MyPlayer.Instance;
                    if (myPlayer2 != null)
                    {
                        PlayerInventory playerInventory1 = myPlayer2.inventory;
                        float real1 = this.GetValue();
                        if (playerInventory1 != null)
                        {
                            playerInventory1.ChangeGold((real1 >= -2147483648f && real1 < 2147483648f ? unchecked((int)real1) : int.MinValue));
                            return;
                        }
                    }
                }
                else if (num3 == 1)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                    MyPlayer myPlayer3 = MyPlayer.Instance;
                    if (myPlayer3 != null)
                    {
                        if (myPlayer3.inventory == null)
                        {
                            obj9 = myPlayer3.inventory;
                        }
                        else
                        {
                            PlayerHealth playerHealth1 = myPlayer3.inventory.playerHealth;
                            if (playerHealth1 == null)
                            {
                                obj9 = myPlayer3.inventory;
                            }
                            else
                            {
                                float real2 = (float)(playerHealth1.maxHp);
                                if ((this.value > 0f) == true)
                                {
                                    float real4;
                                    if (1 != 0)
                                    {
                                        PlayerInventory playerInventory2 = myPlayer3.inventory;
                                        float real3 = this.value;
                                        real4 = (global::WebPort.Raw.Abs(this.value)) * (float)(playerHealth1.maxHp);
                                    }
                                    else
                                    {
                                        float real5 = (global::WebPort.Raw.Abs(this.value)) * (float)(playerHealth1.maxHp);
                                        real4 = real5;
                                    }
                                    MyPlayer myPlayer4 = MyPlayer.Instance;
                                    if (myPlayer4 != null)
                                    {
                                        if (myPlayer4.inventory == null)
                                        {
                                            obj9 = myPlayer4.inventory;
                                        }
                                        else
                                        {
                                            PlayerHealth playerHealth2 = myPlayer4.inventory.playerHealth;
                                            if (playerHealth2 == null)
                                            {
                                                obj9 = myPlayer4.inventory;
                                            }
                                            else
                                            {
                                                int num4 = playerHealth2.Heal((float)((real4 >= -2147483648f && real4 < 2147483648f ? unchecked((int)real4) : int.MinValue)), true);
                                                return;
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    float real7;
                                    if (1 != 0)
                                    {
                                        PlayerInventory playerInventory3 = myPlayer3.inventory;
                                        float real6 = this.value;
                                        real7 = (global::WebPort.Raw.Abs(this.value)) * (float)(playerHealth1.maxHp);
                                    }
                                    else
                                    {
                                        float real8 = (global::WebPort.Raw.Abs(this.value)) * (float)(playerHealth1.maxHp);
                                        real7 = real8;
                                    }
                                    MyPlayer myPlayer5 = MyPlayer.Instance;
                                    if (myPlayer5 != null)
                                    {
                                        if (myPlayer5.inventory == null)
                                        {
                                            obj9 = myPlayer5.inventory;
                                        }
                                        else
                                        {
                                            PlayerHealth playerHealth3 = myPlayer5.inventory.playerHealth;
                                            if (playerHealth3 == null)
                                            {
                                                obj9 = myPlayer5.inventory;
                                            }
                                            else
                                            {
                                                Vector3 vector31 = Vector3.zero;
                                                float real9 = vector31.z;
                                                float real11 = Vector3.zero.x;
                                                float real12 = Vector3.zero.y;
                                                Vector3 vector32 = Vector3.zero;
                                                (playerHealth3).DamagePlayerExternal(real7, 0f, new Vector3 { x = real11, y = real12, z = real9 }, false, "Enemy", DcFlags.None, EDamageEffect.None, null);
                                                return;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                else if (num3 == 2)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                    MyPlayer myPlayer6 = MyPlayer.Instance;
                    if (myPlayer6 != null)
                    {
                        if (myPlayer6.inventory == null)
                        {
                            obj9 = myPlayer6.inventory;
                        }
                        else
                        {
                            StatInventory statInventory2 = myPlayer6.inventory.statInventory;
                            if (statInventory2 == null)
                            {
                                obj9 = myPlayer6.inventory;
                            }
                            else
                            {
                                bool flag2 = this.permanent;
                                statInventory2.ChangeStat(this.statModifier, flag2, this.duration, true);
                                return;
                            }
                        }
                    }
                }
                else
                {
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3DDFE0 VA: 0x1803DDFE0
        public string GetColor()
        {
            bool flag1 = this.isPositiveEffect;
            RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
            return MyColorUtility.GetStatTextColor(flag1); /* tail */
        }
        // RVA: 0x3DEB60 VA: 0x1803DEB60
        public void HealthEffect()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                object obj6;
                if (myPlayer1.inventory == null)
                {
                    obj6 = myPlayer1.inventory;
                }
                else
                {
                    PlayerHealth playerHealth1 = myPlayer1.inventory.playerHealth;
                    if (playerHealth1 == null)
                    {
                        obj6 = myPlayer1.inventory;
                    }
                    else
                    {
                        float real1 = (float)(playerHealth1.maxHp);
                        if ((this.value > 0f) == true)
                        {
                            float real3;
                            if (1 != 0)
                            {
                                PlayerInventory playerInventory1 = myPlayer1.inventory;
                                float real2 = this.value;
                                real3 = (global::WebPort.Raw.Abs(this.value)) * (float)(playerHealth1.maxHp);
                            }
                            else
                            {
                                float real4 = (global::WebPort.Raw.Abs(this.value)) * (float)(playerHealth1.maxHp);
                                real3 = real4;
                            }
                            MyPlayer myPlayer2 = MyPlayer.Instance;
                            if (myPlayer2 != null)
                            {
                                if (myPlayer2.inventory == null)
                                {
                                    obj6 = myPlayer2.inventory;
                                }
                                else
                                {
                                    PlayerHealth playerHealth2 = myPlayer2.inventory.playerHealth;
                                    if (playerHealth2 == null)
                                    {
                                        obj6 = myPlayer2.inventory;
                                    }
                                    else
                                    {
                                        playerHealth2.Heal((float)((real3 >= -2147483648f && real3 < 2147483648f ? unchecked((int)real3) : int.MinValue)), true); return;
                                    }
                                }
                            }
                        }
                        else
                        {
                            float real6;
                            if (1 != 0)
                            {
                                PlayerInventory playerInventory2 = myPlayer1.inventory;
                                float real5 = this.value;
                                real6 = (global::WebPort.Raw.Abs(this.value)) * (float)(playerHealth1.maxHp);
                            }
                            else
                            {
                                float real7 = (global::WebPort.Raw.Abs(this.value)) * (float)(playerHealth1.maxHp);
                                real6 = real7;
                            }
                            MyPlayer myPlayer3 = MyPlayer.Instance;
                            if (myPlayer3 != null)
                            {
                                if (myPlayer3.inventory == null)
                                {
                                    obj6 = myPlayer3.inventory;
                                }
                                else
                                {
                                    PlayerHealth playerHealth3 = myPlayer3.inventory.playerHealth;
                                    if (playerHealth3 == null)
                                    {
                                        obj6 = myPlayer3.inventory;
                                    }
                                    else
                                    {
                                        Vector3 vector31 = Vector3.zero;
                                        float real8 = vector31.z;
                                        float real10 = Vector3.zero.x;
                                        float real11 = Vector3.zero.y;
                                        Vector3 vector32 = Vector3.zero;
                                        (playerHealth3).DamagePlayerExternal(real6, 0f, new Vector3 { x = real10, y = real11, z = real8 }, false, "Enemy", DcFlags.None, EDamageEffect.None, null);
                                        return;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3DDDD0 VA: 0x1803DDDD0
        public bool CanApplyEffect(out string reason)
        {
            object obj7;
            object obj9;
            bool flag1;
            reason = "";
            if (this.effectType != EEncounterEffect.EGold)
            {
                if (this.effectType != EEncounterEffect.EHealth)
                {
                    obj7 = this.effectType;
                }
                else
                {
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
                    PlayerHealth playerHealth1 = myPlayer1.inventory.playerHealth;
                    if (playerHealth1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if ((0f > this.value) == false)
                    {
                        obj7 = myPlayer1.inventory;
                        float real1 = (float)(playerHealth1.maxHp);
                        float real2 = global::WebPort.Raw.Abs(this.value);
                    }
                    else
                    {
                        float real3 = (float)(playerHealth1.maxHp);
                        float real4 = global::WebPort.Raw.Abs(this.value);
                        reason = "Not enough HP";
                        MyPlayer myPlayer2 = MyPlayer.Instance;
                        if (myPlayer2 == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (myPlayer2.inventory == null)
                        {
                            throw new NullReferenceException();
                        }
                        PlayerHealth playerHealth2 = myPlayer2.inventory.playerHealth;
                        if (playerHealth2 == null)
                        {
                            throw new NullReferenceException();
                        }
                        float real5 = (float)(playerHealth2.hp);
                        flag1 = ((float)(playerHealth2.hp) > real3 * real4) == true;
                        return flag1;
                    }
                }
            }
            else
            {
                if (((0f) > (this.value)) == false)
                {
                    obj7 = this.effectType;
                }
                else
                {
                    reason = "Not enough gold";
                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                    MyPlayer myPlayer3 = MyPlayer.Instance;
                    if (myPlayer3 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (myPlayer3.inventory == null)
                    {
                        throw new NullReferenceException();
                    }
                    float real6 = myPlayer3.inventory.__field_gold;
                    float real7 = (-(this.value));
                    flag1 = (myPlayer3.inventory.__field_gold >= ((-(this.value)))) == true;
                    return flag1;
                }
            }
            flag1 = true;
            return flag1;
        }
        // RVA: 0x3DED50 VA: 0x1803DED50
        public EffectStat() : base()
        {
        }
    }
}
