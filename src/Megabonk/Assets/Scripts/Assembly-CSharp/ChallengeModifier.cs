// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5202

using Assets.Scripts.Inventory__Items__Pickups.Stats;
using UnityEngine;

public abstract partial class ChallengeModifier : ScriptableObject
{
    public string internalName; // 0x18
    public StatModifier[] statModifiers; // 0x20
    public abstract void Init(ChallengeData challengeData);
    public abstract void Cleanup();
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 6
    public virtual void Tick()
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
    public virtual void OnStatsApplied()
    {
    }
    // RVA: 0x3804B0 VA: 0x1803804B0
    public ChallengeModifier() : base()
    {
    }
}
