using System.Collections;
using System.Linq;
using Rewired;
using UnityEngine.EventSystems;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.UI;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Progression;
using Assets.Scripts._Data.ShopItems;
using Actors.Enemies;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5146

using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class UnlocksExtraInformation : MonoBehaviour
{
    public TextMeshProUGUI t_title; // 0x20
    public TextMeshProUGUI t_info; // 0x28
    public TextMeshProUGUI t_infoNumbers; // 0x30
    public LocalizedString titleStringWeapons; // 0x38
    public LocalizedString titleStringCharacters; // 0x40
    [global::System.NonSerialized] public PlayerInventory dummyInventory; // 0x48
    // RVA: 0x37BA80 VA: 0x18037BA80
    public void TrySetInfo(UnlockableBase unlockable)
    {
        this.gameObject.SetActive(true);
        if (unlockable != null)
        {
            this.t_infoNumbers.gameObject.SetActive(false);
            if (unlockable is WeaponData weapon) { this.SetInfoWeapon(weapon); return; }
            if (unlockable is CharacterData character) { this.SetCharacterInformation(character); return; }
        }
        this.gameObject.SetActive(false);
    }
    // RVA: 0x37B580 VA: 0x18037B580
    public void SetInfoWeapon(WeaponData weaponData)
    {
        unsafe
        {
            UnlocksExtraInformation unlocksExtraInformation1 = this;
            List<string>.Enumerator list11 = default;
            long num1 = 0;
            string text1 = string.Empty;
            List<string> list12 = new List<string>();
            string text2 = LocalizationUtility.GetStatName(EStat.AttackSpeed);
            if (list12 != null)
            {
                object obj10;
                object obj9 = null;
                global::WebPort.Raw.L(list12)._version += 1;
                if (global::WebPort.Raw.L(list12)._items == null)
                {
                    obj10 = global::WebPort.Raw.L(list12)._items;
                }
                else
                {
                    int num2 = global::WebPort.Raw.L(list12)._size;
                    long num3 = unchecked((long)(int)(num2));
                    if (unchecked((uint)(unchecked((int)(num3)))) < unchecked((uint)(global::WebPort.Raw.L(list12)._items.Length)))
                    {
                        global::WebPort.Raw.L(list12)._size = unchecked((int)(num3)) + 0x1;
                        if (unchecked((uint)(unchecked((int)(num3)))) >= unchecked((uint)(global::WebPort.Raw.L(list12)._items.Length)))
                        {
                            throw new IndexOutOfRangeException();
                        }
                        global::WebPort.Raw.L(list12)._items[num3] = text2;
                    }
                    else
                    {
                        list12.Add(text2);
                    }
                    if (weaponData != null)
                    {
                        object obj11;
                        if (weaponData.upgradeData == null)
                        {
                            obj11 = weaponData.upgradeData;
                        }
                        else
                        {
                            List<StatModifier> list13 = weaponData.upgradeData.upgradeModifiers;
                            if (list13 == null)
                            {
                                obj11 = weaponData.upgradeData;
                            }
                            else
                            {
                                UnlocksExtraInformation unlocksExtraInformation3;
                                List<StatModifier>.Enumerator list14 = list13.GetEnumerator();
                                List<StatModifier>.Enumerator list15 = list14;
                                ;
                                long num4 = 0;
                                object obj17 = null;
                                while (true)
                                {
                                    if (!(list15.MoveNext()))
                                    {
                                        break;
                                    }
                                    if (list15.Current == null)
                                    {
                                        throw new NullReferenceException();
                                    }
                                    string text3 = LocalizationUtility.GetStatName((EStat)(((int)list15.Current.stat)));
                                    global::WebPort.Raw.L(list12)._version += 1;
                                    if (global::WebPort.Raw.L(list12)._items == null)
                                    {
                                        throw new NullReferenceException();
                                    }
                                    int num5 = global::WebPort.Raw.L(list12)._size;
                                    long num6 = unchecked((long)(int)(num5));
                                    if (unchecked((uint)(unchecked((int)(num6)))) < unchecked((uint)(global::WebPort.Raw.L(list12)._items.Length)))
                                    {
                                        global::WebPort.Raw.L(list12)._size = unchecked((int)(num6)) + 0x1;
                                        if (unchecked((uint)(unchecked((int)(num6)))) >= unchecked((uint)(global::WebPort.Raw.L(list12)._items.Length)))
                                        {
                                            throw new IndexOutOfRangeException();
                                        }
                                        global::WebPort.Raw.L(list12)._items[num6] = text3;
                                    }
                                    else
                                    {
                                        list12.Add(text3);
                                    }
                                }
                                list15.Dispose();
                                List<string> list16 = list12;
                                RuntimeHelpers.RunClassConstructor(typeof(UnlocksExtraInformation.__c).TypeHandle);
                                Comparison<string> comparison11 = UnlocksExtraInformation.__c.__9__6_0;
                                Comparison<string> obj23;
                                if (comparison11 != null)
                                {
                                    obj23 = comparison11;
                                }
                                else
                                {
                                    RuntimeHelpers.RunClassConstructor(typeof(UnlocksExtraInformation.__c).TypeHandle);
                                    UnlocksExtraInformation.__c obj24 = UnlocksExtraInformation.__c.__9;
                                    Comparison<string> comparison12 = new Comparison<string>(obj24._SetInfoWeapon_b__6_0);
                                    UnlocksExtraInformation.__c.__9__6_0 = comparison12;
                                    obj23 = comparison12;
                                }
                                list16.Sort(obj23);
                                List<string>.Enumerator list17 = list16.GetEnumerator();
                                list11 = list17;
                                ;
                                num4 = 0;
                                ;
                                UnlocksExtraInformation unlocksExtraInformation2 = this;
                                string text4 = text1;
                                try
                                {
                                    while (true)
                                    {
                                        if (!(list11.MoveNext()))
                                        {
                                            break;
                                        }
                                        string text5 = string.Concat(text4, "- ", list11.Current, "\n");
                                        text4 = text5;
                                    }
                                }
                                catch (System.Exception __ex)
                                {
                                    ;
                                    throw;
                                    unlocksExtraInformation3 = unlocksExtraInformation1;
                                }
                                list11.Dispose();
                                unlocksExtraInformation3 = unlocksExtraInformation2;
                                if (unlocksExtraInformation3.titleStringWeapons == null)
                                {
                                    obj10 = unlocksExtraInformation3.titleStringWeapons;
                                }
                                else
                                {
                                    TextMeshProUGUI textMeshProUgui1 = unlocksExtraInformation3.t_title;
                                    string text6 = unlocksExtraInformation3.titleStringWeapons.GetLocalizedString();
                                    if (textMeshProUgui1 != null)
                                    {
                                        textMeshProUgui1.text = text6;
                                        if (unlocksExtraInformation3.t_info == null)
                                        {
                                            obj10 = unlocksExtraInformation3.t_info;
                                        }
                                        else
                                        {
                                            unlocksExtraInformation3.t_info.text = text4;
                                            return;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
            L_18037ba62:
            throw new IndexOutOfRangeException();
            L_18037ba68:
            throw new NullReferenceException();
            L_18037ba6d:
            throw new NullReferenceException();
        }
    }
    // RVA: 0x37AB40 VA: 0x18037AB40
    public void SetCharacterInformation(CharacterData characterData)
    {
        this.t_infoNumbers.gameObject.SetActive(true);
        this.t_info.text = string.Empty;
        this.t_infoNumbers.text = string.Empty;
        if (this.dummyInventory != null) { this.dummyInventory.Cleanup(); this.dummyInventory = null; }
        this.dummyInventory = new PlayerInventory(characterData, true);
        var stats = new List<EStat> { EStat.MaxHealth, EStat.MoveSpeedMultiplier, EStat.JumpHeight, EStat.PickupRange };
        var negative = new List<EStat>();
        foreach (StatModifier m in characterData.statModifiers)
        {
            if (ChallengesUi.IsNegativeModifier(m)) negative.Add(m.stat);
            if (!stats.Contains(m.stat)) stats.Add(m.stat);
        }
        stats.Remove(EStat.FallDamageReduction);
        foreach (EStat stat in stats)
        {
            float baseValue = PlayerStatsNew.GetBaseValue(stat), value = this.dummyInventory.playerStats.GetRawStat(stat);
            string number = StatsUi.FormatStat(stat, value) ?? "";
            StatModifier m = characterData.statModifiers.Find(x => x.stat == stat);
            if (value != baseValue && m != null)
            {
                string color = negative.Contains(stat) ? MyColorUtility.negativeColorString : MyColorUtility.positiveColorString;
                number += " <color=" + color + ">(" + StatUtility.EncapsulateNumber(StatUtility.GetModificationString(m.modifyType, m.stat, m.modification, false, true), color) + ")</color>";
            }
            this.t_title.text = this.titleStringCharacters.GetLocalizedString();
            this.t_info.text += Tooltip.GetTooltipString(stat, "#FFFFFF") + ": \n";
            this.t_infoNumbers.text += number + "\n";
        }
    }
    // RVA: 0x37AB00 VA: 0x18037AB00
    public void OnDestroy()
    {
        if (this.dummyInventory != null)
        {
            this.dummyInventory.Cleanup();
        }
        this.dummyInventory = null;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public UnlocksExtraInformation() : base()
    {
        {} return;
    }

    [Serializable]
    public sealed partial class __c
    {
        public static UnlocksExtraInformation.__c __9; // static @0x0
        public static Comparison<string> __9__6_0; // static @0x8
        // RVA: 0x379890 VA: 0x180379890
        static __c()
        {
            UnlocksExtraInformation.__c obj1 = new UnlocksExtraInformation.__c();
            UnlocksExtraInformation.__c.__9 = obj1;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public __c() : base()
        {
        }
        // RVA: 0x3796E0 VA: 0x1803796E0
        public int _SetInfoWeapon_b__6_0(string a, string b)
        {
            return string.Compare(a, b, StringComparison.Ordinal); /* tail */
        }
    }

    public sealed partial class __c__DisplayClass8_0
    {
        public EStat stat; // 0x10
        // RVA: 0x34A570 VA: 0x18034A570
        public __c__DisplayClass8_0() : base()
        {
        }
        // RVA: 0x34A550 VA: 0x18034A550
        public bool _SetCharacterInformation_b__0(StatModifier x)
        {
            if (x == null)
            {
                throw new NullReferenceException();
            }
            return unchecked((int)(x.stat)) == unchecked((int)(this.stat));
        }
    }
}
