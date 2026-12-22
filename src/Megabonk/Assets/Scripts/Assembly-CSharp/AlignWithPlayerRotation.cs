// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4739

using Assets.Scripts.Actors.Player;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class AlignWithPlayerRotation : MonoBehaviour
{
    // RVA: 0x48AA00 VA: 0x18048AA00
    public void Update()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (myPlayer1 == null)
        {
            return;
        }
        MyPlayer myPlayer2 = MyPlayer.Instance;
        if (myPlayer2 != null)
        {
            if (myPlayer2.playerRenderer == null)
            {
                var obj7 = myPlayer2.playerRenderer;
            }
            else
            {
                Transform transform1 = myPlayer2.playerRenderer.transform;
                if (transform1 != null)
                {
                    Vector3 vector31 = transform1.up;
                    float real1 = vector31.z;
                    float real2 = vector31.x;
                    float real3 = vector31.y;
                    float real4 = vector31.x;
                    float real5 = vector31.y;
                    Transform transform2 = this.transform;
                    if (transform2 != null)
                    {
                        transform2.up = new Vector3 { x = real2, y = real3, z = real1 };
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public AlignWithPlayerRotation() : base()
    {
        {} return;
    }
}
