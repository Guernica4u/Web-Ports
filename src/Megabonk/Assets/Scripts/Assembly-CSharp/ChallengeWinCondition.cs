// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5210

using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

public abstract partial class ChallengeWinCondition : ScriptableObject
{
    public LocalizedString localizedString; // 0x18
    [global::System.NonSerialized] public bool __field_completed; // 0x20
    public bool completed
    {
        // RVA: 0x381590 VA: 0x180381590
        get
        {
            return this.__field_completed;
        }
        // RVA: 0x3815A0 VA: 0x1803815A0
        set
        {
            this.__field_completed = value;
        }
    }
    public abstract void Init(ChallengeData challengeData);
    public abstract void Cleanup();
    // RVA: 0x381510 VA: 0x180381510
    public void ChallengeCompleted()
    {
        if (this.__field_completed)
        {
            return;
        }
        this.__field_completed = true;
        RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
        ChallengesTracker.CompleteChallenge(); return;
    }
    // RVA: 0x381570 VA: 0x180381570
    public string GetDescription()
    {
        if (this.localizedString == null)
        {
            throw new NullReferenceException();
        }
        return this.localizedString.GetLocalizedString(); /* tail */
    }
    // RVA: 0x3804B0 VA: 0x1803804B0
    public ChallengeWinCondition() : base()
    {
    }
}
