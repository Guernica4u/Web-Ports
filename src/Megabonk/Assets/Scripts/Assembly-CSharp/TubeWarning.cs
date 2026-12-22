// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4720

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Pool;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class TubeWarning : MonoBehaviour
{
    public ParticleSystem ps; // 0x20
    [global::System.NonSerialized] public float timer; // 0x28
    [global::System.NonSerialized] public float fixedTimer; // 0x2c
    [global::System.NonSerialized] public float warningTime; // 0x30
    [global::System.NonSerialized] public Action completeAction; // 0x38
    [global::System.NonSerialized] public bool done; // 0x40
    // RVA: 0x49FEE0 VA: 0x18049FEE0
    public void Set(float radius, float length, float time, Action completeAction)
    {
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 != null)
        {
            ParticleSystem particleSystem1;
            gameObject1.SetActive(true);
            if (this.ps == null)
            {
                particleSystem1 = this.ps;
            }
            else
            {
                this.ps.Stop();
                if (this.ps == null)
                {
                    particleSystem1 = this.ps;
                }
                else
                {
                    this.ps.time = 0f;
                    if (this.ps == null)
                    {
                        particleSystem1 = this.ps;
                    }
                    else
                    {
                        this.ps.Play();
                        if (this.ps == null)
                        {
                            particleSystem1 = this.ps;
                        }
                        else
                        {
                            this.ps.startLifetime = time;
                            if (this.ps == null)
                            {
                                particleSystem1 = this.ps;
                            }
                            else
                            {
                                Transform transform1 = this.ps.transform;
                                if (transform1 != null)
                                {
                                    transform1.localScale = new Vector3 { x = radius, y = radius, z = length };
                                    this.completeAction = completeAction;
                                    this.warningTime = time;
                                    this.timer = 0.0f;
                                    this.done = false;
                                    return;
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x49FFF0 VA: 0x18049FFF0
    public void Update()
    {
        unsafe
        {
            ParticleSystem particleSystem1 = this.ps;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if (particleSystem1 != null)
            {
                particleSystem1.Simulate(MyTime.deltaTime, true, false);
                if ((this.timer >= 1.0f) == true)
                {
                    float real1 = this.timer;
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 != null)
                {
                    object obj7;
                    if (myPlayer1.inventory == null)
                    {
                        obj7 = myPlayer1.inventory;
                    }
                    else
                    {
                        PlayerStatusEffects playerStatusEffects1 = myPlayer1.inventory.statusEffects;
                        if (playerStatusEffects1 == null)
                        {
                            obj7 = myPlayer1.inventory;
                        }
                        else
                        {
                            if (playerStatusEffects1.HasStatusEffect(EStatusEffect.TimeFreeze))
                            {
                                return;
                            }
                            float real2 = this.timer;
                            float real3 = MyTime.deltaTime / this.warningTime + real2;
                            float real4 = (0f > real3) == true ? 0f : ((real3) > (1.0f)) == false ? real3 : 1.0f;
                            this.timer = real4;
                            if ((real4 >= 1.0f) == false)
                            {
                                return;
                            }
                            if (this.completeAction != null)
                            {
                                this.completeAction.Invoke();
                            }
                            RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
                            PoolManager poolManager1 = PoolManager.Instance;
                            if (poolManager1 != null)
                            {
                                ObjectPool<GameObject> objectPool11 = poolManager1.warningTubePool;
                                GameObject gameObject1 = this.gameObject;
                                if (objectPool11 != null)
                                {
                                    object obj15 = global::WebPort.Raw.Do(() => objectPool11.Release(gameObject1));
                                    GameObject gameObject2 = this.gameObject;
                                    if (gameObject2 != null)
                                    {
                                        gameObject2.SetActive(false);
                                        return;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x49FE20 VA: 0x18049FE20
    public void ReleaseToPool()
    {
        RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
        PoolManager poolManager1 = PoolManager.Instance;
        if (poolManager1 != null)
        {
            ObjectPool<GameObject> objectPool11 = poolManager1.warningTubePool;
            GameObject gameObject1 = this.gameObject;
            if (objectPool11 != null)
            {
                object obj6 = global::WebPort.Raw.Do(() => objectPool11.Release(gameObject1));
                GameObject gameObject2 = this.gameObject;
                if (gameObject2 != null)
                {
                    gameObject2.SetActive(false); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public TubeWarning() : base()
    {
        {} return;
    }
}
