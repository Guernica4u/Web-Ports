// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4850

using Assets.Scripts.Actors.Player;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class CryptDetectStart : MonoBehaviour
{
    // RVA: 0x4F8CC0 VA: 0x1804F8CC0
    public void OnTriggerEnter(Collider other)
    {
        if (other != null)
        {
            GameObject gameObject1 = other.gameObject;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                GameObject gameObject2 = myPlayer1.gameObject;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (gameObject1 != gameObject2)
                {
                    return;
                }
                GameManager gameManager1 = GameManager.Instance;
                if (gameManager1 == null)
                {
                    return;
                }
                if (GameManager.Instance == null)
                {
                    GameManager gameManager2 = GameManager.Instance;
                }
                else
                {
                    object obj8;
                    if (GameManager.Instance.__field_isDungeonTimerStarted)
                    {
                        obj8 = GameManager.Instance;
                        return;
                    }
                    GameManager.Instance.__field_isDungeonTimerStarted = true;
                    obj8 = GameManager.Instance;
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public CryptDetectStart() : base()
    {
        {} return;
    }
}
