// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5213

using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Upgrades;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

public partial class TomeData : UnlockableBase, IUpgradable
{
    public ETome eTome; // 0x50
    public string description; // 0x58
    public StatModifier statModifier; // 0x60
    public Texture icon; // 0x68
    public UpgradeData upgradeData; // 0x70
    public MyAchievement AchievementRequirement; // 0x78
    // RVA: 0x391D40 VA: 0x180391D40 Slot: 15
    public string GetUpgradeDescription(int level, List<StatModifier> upgradeOffer, ERarity rarity)
    {
        int num1 = unchecked((int)(this.eTome)) - 23;
        if (num1 == 0)
        {
            RuntimeHelpers.RunClassConstructor(typeof(TomeUtility).TypeHandle);
            return TomeUtility.GetUpgradeDescription(this, rarity); /* tail */
        }
        if (num1 != 1)
        {
            if (num1 != 2)
            {
                if (num1 != 3)
                {
                    if (level <= 0)
                    {
                        return StatUtility.GetUpgradeDescriptionTomeModifier(this.statModifier, this, "#ffffff"); /* tail */
                    }
                    return StatUtility.GetUpgradeDescriptionTome(upgradeOffer, this); /* tail */
                }
            }
        }
        string text1 = this.GetDescription();
        return text1;
    }
    // RVA: 0x391AF0 VA: 0x180391AF0 Slot: 6
    public override string GetDescription()
    {
        object obj6;
        int num1 = unchecked((int)(this.eTome)) - 23;
        if (num1 == 0)
        {
            RuntimeHelpers.RunClassConstructor(typeof(TomeUtility).TypeHandle);
            return TomeUtility.GetUpgradeDescription(this, ERarity.New); /* tail */
        }
        if (num1 == 1)
        {
            LocalizedString localizedString1 = this.localizedDescription;
            if (localizedString1 != null)
            {
                return localizedString1.GetLocalizedString(); /* tail */
            }
        }
        else if (num1 == 2)
        {
            LocalizedString localizedString2 = this.localizedDescription;
            if (localizedString2 != null)
            {
                return localizedString2.GetLocalizedString(); /* tail */
            }
        }
        else if (num1 == 3)
        {
            LocalizedString localizedString3 = this.localizedDescription;
            if (localizedString3 != null)
            {
                return localizedString3.GetLocalizedString(); /* tail */
            }
        }
        else if (this.statModifier == null)
        {
            obj6 = this.statModifier;
        }
        else
        {
            string text1 = LocalizationUtility.GetStatName(this.statModifier.stat);
            if (this.statModifier == null)
            {
                obj6 = this.statModifier;
            }
            else
            {
                string text2 = LocalizationUtility.GetStatDesc(this.statModifier.stat);
                string text3 = string.Concat("+", text1, " - ", text2);
                return text3;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3771D0 VA: 0x1803771D0 Slot: 8
    public override Texture GetIcon()
    {
        return this.icon;
    }
    // RVA: 0x38B470 VA: 0x18038B470 Slot: 9
    public override MyAchievement GetUnlockRequirement()
    {
        return this.AchievementRequirement;
    }
    // RVA: 0x384720 VA: 0x180384720 Slot: 10
    public override UnlockableBase GetUnlockableRequirement()
    {
        return null;
    }
    // RVA: 0x391CD0 VA: 0x180391CD0 Slot: 11
    public override string GetUnlockableTypeDisplayString()
    {
        string text1 = LocalizationUtility.GetLocalizedString("Unlockables", "TOME_BOOK", "Tome", true);
        return text1;
    }
    // RVA: 0x391BF0 VA: 0x180391BF0 Slot: 12
    public override string GetInternalName()
    {
        Type type1 = typeof(ETome);
        ETome eTome1 = this.eTome;
        string text1 = (eTome1).ToString();
        return text1;
    }
    // RVA: 0x391C50 VA: 0x180391C50 Slot: 17
    public int GetLevel()
    {
        object obj1;
        if (GameManager.Instance == null)
        {
            obj1 = GameManager.Instance;
        }
        else
        {
            PlayerInventory playerInventory1 = GameManager.Instance.GetPlayerInventory();
            if (playerInventory1 != null)
            {
                if (playerInventory1.tomeInventory == null)
                {
                    obj1 = playerInventory1.tomeInventory;
                }
                else
                {
                    return playerInventory1.tomeInventory.GetTomeLevel(this.eTome); /* tail */
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x391CC0 VA: 0x180391CC0 Slot: 18
    public int GetMaxLevel()
    {
        return InventoryUtility.GetTomeMaxLevel(); /* tail */
    }
    // RVA: 0x391E20 VA: 0x180391E20 Slot: 19
    public List<StatModifier> GetUpgradeOffer(ERarity rarity)
    {
        if (this.eTome == ETome.Balance)
        {
            List<StatModifier> list11 = new List<StatModifier>();
            return list11;
        }
        if (unchecked((int)(rarity)) == 0)
        {
            List<StatModifier> list12 = new List<StatModifier>();
            if (list12 != null)
            {
                object obj7 = (global::WebPort.Raw.Add(list12, this.statModifier));
                return list12;
            }
        }
        else
        {
            object obj9;
            StatModifier statModifier1 = new StatModifier();
            if (this.statModifier == null)
            {
                obj9 = this.statModifier;
            }
            else if (statModifier1 == null)
            {
                obj9 = this.statModifier;
            }
            else
            {
                StatModifier statModifier2;
                EStat eStat1 = this.statModifier.stat;
                statModifier1.stat = eStat1;
                if (this.statModifier == null)
                {
                    statModifier2 = this.statModifier;
                }
                else
                {
                    float real1 = StatUtility.GetRarityValue(this.statModifier.modification, rarity, 2);
                    statModifier1.modification = real1;
                    if (this.statModifier == null)
                    {
                        statModifier2 = this.statModifier;
                    }
                    else
                    {
                        EStatModifyType eStatModifyType1 = this.statModifier.modifyType;
                        statModifier1.modifyType = eStatModifyType1;
                        List<StatModifier> list13 = new List<StatModifier>();
                        if (list13 != null)
                        {
                            object obj14 = (global::WebPort.Raw.Add(list13, statModifier1));
                            return list13;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x388490 VA: 0x180388490
    public TomeData() : base()
    {
    }
}
