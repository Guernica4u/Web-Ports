// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4886

using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class DestroyObject : MonoBehaviour
{
    public float time; // 0x20
    public Action OnDestroy; // 0x28
    // RVA: 0x517400 VA: 0x180517400
    public void Start()
    {
        this.Invoke("DestroySelf", this.time); return;
    }
    // RVA: 0x517390 VA: 0x180517390
    public void DestroySelf()
    {
        unsafe
        {
            if (this.OnDestroy == null)
            {
                Action action1 = this.OnDestroy;
            }
            else
            {
                this.OnDestroy.Invoke();
            }
            GameObject gameObject1 = this.gameObject;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            UnityEngine.Object.Destroy(gameObject1); return;
        }
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public DestroyObject() : base()
    {
        {} return;
    }
}
