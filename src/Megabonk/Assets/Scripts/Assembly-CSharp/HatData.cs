// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5196

using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data.Hats;
using System;
using System.Collections.Generic;
using UnityEngine;

public partial class HatData : UnlockableBase
{
    public EHat eHat; // 0x50
    public Texture icon; // 0x58
    public MyAchievement unlockRequirement; // 0x60
    public bool useCharacterAltMesh; // 0x68
    public Mesh mesh; // 0x70
    public Material material; // 0x78
    public List<HatOrientation> orientations; // 0x80
    // RVA: 0x381660 VA: 0x180381660 Slot: 8
    public override Texture GetIcon()
    {
        return this.icon;
    }
    // RVA: 0x388410 VA: 0x180388410 Slot: 9
    public override MyAchievement GetUnlockRequirement()
    {
        return this.unlockRequirement;
    }
    // RVA: 0x384720 VA: 0x180384720 Slot: 10
    public override UnlockableBase GetUnlockableRequirement()
    {
        return null;
    }
    // RVA: 0x388420 VA: 0x180388420 Slot: 11
    public override string GetUnlockableTypeDisplayString()
    {
        string text1 = LocalizationUtility.GetLocalizedString("Unlockables", "HAT", "Hat", true);
        return text1;
    }
    // RVA: 0x3883C0 VA: 0x1803883C0 Slot: 12
    public override string GetInternalName()
    {
        string text1 = this.name;
        return string.Concat(text1, "_hat"); /* tail */
    }
    // RVA: 0x388300 VA: 0x180388300 Slot: 13
    public override int CompareTo(UnlockableBase other)
    {
        int num3;
        if (other == null)
        {
            throw new NullReferenceException();
        }
        int num1 = other.sortingPriority;
        int num2 = this.sortingPriority.CompareTo(num1);
        if (num2 != 0)
        {
            num3 = num2;
        }
        else
        {
            int num4 = this.GetPrice();
            int num5 = num4;
            int num6 = other.GetPrice();
            int num7 = num5.CompareTo(num6);
            if (num7 != 0)
            {
                num3 = num7;
            }
            else
            {
                string text1 = this.GetName();
                string text2 = other.GetName();
                int num8 = string.Compare(text1, text2, StringComparison.Ordinal);
                num3 = num8;
            }
        }
        return num3;
    }
    // RVA: 0x388490 VA: 0x180388490
    public HatData() : base()
    {
    }
}
