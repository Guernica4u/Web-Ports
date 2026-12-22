// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4887

using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class DisableAfterTime : MonoBehaviour
{
    public float disableDelay; // 0x20
    [global::System.NonSerialized] public float disableAtTime; // 0x24
    // RVA: 0x517450 VA: 0x180517450
    public void OnEnable()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        this.disableAtTime = MyTime.time + this.disableDelay;
    }
    // RVA: 0x5174B0 VA: 0x1805174B0
    public void Update()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real1 = MyTime.time;
        if (((real1) > (this.disableAtTime)) == false)
        {
            return;
        }
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        gameObject1.SetActive(false); return;
    }
    // RVA: 0x517540 VA: 0x180517540
    public DisableAfterTime() : base()
    {
        this.disableDelay = 1.5f;
        {} return;
    }
}
