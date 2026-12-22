// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4662

using Assets.Scripts.Actors.Player;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class LookAtPlayer : MonoBehaviour
{
    [global::System.NonSerialized] public float zoom; // 0x20
    public Transform target; // 0x28
    // RVA: 0x356980 VA: 0x180356980
    public void Update()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (myPlayer1 == null)
        {
            return;
        }
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        transform1.LookAt(this.target);
    }
    // RVA: 0x356A40 VA: 0x180356A40
    public void Zoom()
    {
        this.zoom = 6.0f;
        Time.timeScale = 0.5f; return;
    }
    // RVA: 0x356A60 VA: 0x180356A60
    public LookAtPlayer() : base()
    {
        this.zoom = 20.0f;
        {} return;
    }
}
