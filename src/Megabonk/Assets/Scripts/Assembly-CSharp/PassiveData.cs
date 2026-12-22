// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5200

using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using System;
using UnityEngine;
using UnityEngine.Localization;

public partial class PassiveData : ScriptableObject
{
    public LocalizedString localizedName; // 0x18
    public LocalizedString localizedDescription; // 0x20
    public EPassive ePassive; // 0x28
    public Texture icon; // 0x30
    [global::System.NonSerialized] public PassiveAbility dummyPassive; // 0x38
    // RVA: 0x381570 VA: 0x180381570
    public string GetName()
    {
        if (this.localizedName == null)
        {
            throw new NullReferenceException();
        }
        return this.localizedName.GetLocalizedString(); /* tail */
    }
    // RVA: 0x38D030 VA: 0x18038D030
    public string GetDescription()
    {
        if (this.dummyPassive == null)
        {
            throw new NullReferenceException();
        }
        string text1 = this.dummyPassive.GetDescription(this.localizedDescription);
        return text1;
    }
    // RVA: 0x38D060 VA: 0x18038D060
    public void Init()
    {
        if (this.dummyPassive != null)
        {
            return;
        }
        PassiveAbility passiveAbility1 = PassiveAbilityFactory.CreatePassiveAbility(this);
        this.dummyPassive = passiveAbility1;
    }
    // RVA: 0x3804B0 VA: 0x1803804B0
    public PassiveData() : base()
    {
    }
}
