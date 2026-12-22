// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4795

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Objects.Pooling;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Pool;

using static __SharedBodyStubs;

public partial class PickupEffect : MonoBehaviour
{
    [global::System.NonSerialized] public float time; // 0x20
    // RVA: 0x4DD4D0 VA: 0x1804DD4D0
    public void OnEnable()
    {
        if (GameManager.Instance != null)
        {
            goto L_1804dd5b7;
        }
        GameManager gameManager1 = GameManager.Instance;
        L_1804dd5b6:
        throw new NullReferenceException();
        L_1804dd5b7:
        MyPlayer myPlayer1 = GameManager.Instance.GetPlayer();
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (myPlayer1 != null)
        {
            Transform transform1 = this.transform;
            if (myPlayer1 == null)
            {
                throw new NullReferenceException();
            }
            Transform transform2 = myPlayer1.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            global::WebPort.Raw.SetParent(transform1, transform2);
        }
        this.Invoke("DisableSelf", this.time); return;
    }
    // RVA: 0x4DD3D0 VA: 0x1804DD3D0
    public void DisableSelf()
    {
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 != null)
        {
            if (!(gameObject1.activeInHierarchy))
            {
                return;
            }
            Transform transform1 = this.transform;
            if (transform1 != null)
            {
                global::WebPort.Raw.SetParent(transform1, null);
                GameObject gameObject2 = this.gameObject;
                if (gameObject2 != null)
                {
                    gameObject2.SetActive(false);
                    RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
                    PoolManager poolManager1 = PoolManager.Instance;
                    if (poolManager1 != null)
                    {
                        ObjectPool<GameObject> objectPool11 = poolManager1.pickupeffectPool;
                        GameObject gameObject3 = this.gameObject;
                        if (objectPool11 != null)
                        {
                            object obj9 = global::WebPort.Raw.Do(() => objectPool11.Release(gameObject3));
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4DD5C0 VA: 0x1804DD5C0
    public PickupEffect() : base()
    {
        this.time = 0.3f;
        {} return;
    }
}
