using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.Progression;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5212

using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

public partial class SkinData : UnlockableBase, IComparable<SkinData>
{
    public Texture icon; // 0x50
    public Material[] materials; // 0x58
    public ECharacter character; // 0x60
    public MyAchievement unlockRequirement; // 0x68
    public ESkinType skinType; // 0x70
    // RVA: 0x390400 VA: 0x180390400 Slot: 5
    public override string GetName()
    {
        LocalizedString localizedString1;
        if (this.localizedName == null)
        {
            localizedString1 = this.localizedName;
        }
        else
        {
            if (this.localizedName.IsEmpty)
            {
                return "[MISSING LOCALIZATION]";
            }
            if (this.localizedName == null)
            {
                localizedString1 = this.localizedName;
            }
            else
            {
                string text1 = this.localizedName.GetLocalizedString();
                string text2 = LocalizationUtility.GetCharacterName(this.character);
                return string.Concat(text1, " ", text2); /* tail */
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x390350 VA: 0x180390350 Slot: 6
    public override string GetDescription()
    {
        string text1 = this.GetName();
        return text1;
    }
    // RVA: 0x3904A0 VA: 0x1803904A0 Slot: 7
    public override int GetPrice() => (int)Math.Round((float)((int)this.skinType * 6) * 1.75f);
    // RVA: 0x390370 VA: 0x180390370 Slot: 8
    public override Texture GetIcon()
    {
        return this.icon;
    }
    // RVA: 0x3771D0 VA: 0x1803771D0 Slot: 9
    public override MyAchievement GetUnlockRequirement()
    {
        return this.unlockRequirement;
    }
    // RVA: 0x384720 VA: 0x180384720 Slot: 10
    public override UnlockableBase GetUnlockableRequirement()
    {
        return null;
    }
    // RVA: 0x390510 VA: 0x180390510 Slot: 11
    public override string GetUnlockableTypeDisplayString()
    {
        string text1 = LocalizationUtility.GetLocalizedString("Unlockables", "CHARACTER_COLOR", "Skin", true);
        return text1;
    }
    // RVA: 0x390380 VA: 0x180390380 Slot: 12
    public override string GetInternalName()
    {
        string text1 = this.name;
        ECharacter eCharacter1 = this.character;
        object obj5 = (object)(eCharacter1);
        string text2 = string.Format("{0}{1}", text1, obj5);
        return text2;
    }
    // RVA: 0x390270 VA: 0x180390270 Slot: 14
    public int CompareTo(SkinData other)
    {
        if (this == other) return 0;
        if (other == null) return 1;
        if (this.character != other.character) return this.character.CompareTo(other.character);
        return this.skinType.CompareTo(other.skinType);
    }
    // RVA: 0x388490 VA: 0x180388490
    public SkinData() : base()
    {
    }
}
