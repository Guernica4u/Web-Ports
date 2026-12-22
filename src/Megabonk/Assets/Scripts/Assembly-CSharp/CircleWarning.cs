// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4719

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class CircleWarning : MonoBehaviour
{
    public float warningTime; // 0x20
    public Transform filler; // 0x28
    [global::System.NonSerialized] public float defaultProjectorSize; // 0x30
    [global::System.NonSerialized] public float timer; // 0x34
    [global::System.NonSerialized] public Action finishAction; // 0x38
    [global::System.NonSerialized] public Vector3 desiredScale; // 0x40
    // RVA: 0x48B960 VA: 0x18048B960
    public void Set(float radius, float warningTime, Action finishAction)
    {
        this.finishAction = finishAction;
        float real1 = (radius + radius) * Vector3.one.y;
        this.desiredScale.x = ((radius + radius) * Vector3.one).x;
        this.desiredScale.y = real1;
        float real2 = (radius + radius) * Vector3.one.z;
        this.desiredScale.z = real2;
        if (this.filler == null)
        {
            Transform transform1 = this.filler;
        }
        else
        {
            Transform transform2 = this.filler.transform;
            if (transform2 != null)
            {
                Vector3 vector31 = Vector3.zero;
                float real3 = vector31.z;
                float real4 = Vector3.zero.x;
                float real5 = Vector3.zero.y;
                Vector3 vector32 = Vector3.zero;
                transform2.localScale = new Vector3 { x = real4, y = real5, z = real3 };
                this.warningTime = warningTime;
                this.timer = 0.0f;
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x48BA70 VA: 0x18048BA70
    public void Update()
    {
        unsafe
        {
            object obj12;
            if ((this.timer >= 1.0f) == true)
            {
                float real1 = this.timer;
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                goto L_18048bce0;
            }
            L_18048bcdf:
            throw new NullReferenceException();
            L_18048bce0:
            if (myPlayer1.inventory == null)
            {
                throw new NullReferenceException();
            }
            PlayerStatusEffects playerStatusEffects1 = myPlayer1.inventory.statusEffects;
            if (playerStatusEffects1 == null)
            {
                throw new NullReferenceException();
            }
            if (!(playerStatusEffects1.HasStatusEffect(EStatusEffect.TimeFreeze)))
            {
                float real2 = this.timer;
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real3 = MyTime.deltaTime / this.warningTime + real2;
                float real4 = (0f > real3) == true ? 0f : ((real3) > (1.0f)) == false ? real3 : 1.0f;
                this.timer = real4;
                if (this.filler == null)
                {
                    throw new NullReferenceException();
                }
                Transform transform1 = this.filler.transform;
                float real5 = this.desiredScale.x;
                float real6 = this.desiredScale.y;
                float real7 = this.desiredScale.z;
                float real8 = Easing.OutQuad(this.timer);
                if (transform1 == null)
                {
                    throw new NullReferenceException();
                }
                transform1.localScale = new Vector3 { x = real5 * real8, y = real6 * real8, z = real7 * real8 };
                if (((this.timer) >= (1.0f)) == false)
                {
                    float real12 = this.timer;
                }
                else
                {
                    if (this.finishAction == null)
                    {
                        float real13 = this.timer;
                    }
                    else
                    {
                        this.finishAction.Invoke();
                    }
                    RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
                    PoolManager poolManager1 = PoolManager.Instance;
                    if (poolManager1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    ObjectPool<GameObject> objectPool11 = poolManager1.warningSpherePool;
                    GameObject gameObject1 = this.gameObject;
                    if (objectPool11 == null)
                    {
                        throw new NullReferenceException();
                    }
                    object obj20 = global::WebPort.Raw.Do(() => objectPool11.Release(gameObject1));
                    GameObject gameObject2 = this.gameObject;
                    if (gameObject2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    gameObject2.SetActive(false);
                }
            }
            return;
        }
    }
    // RVA: 0x48B8A0 VA: 0x18048B8A0
    public void ReleaseToPool()
    {
        RuntimeHelpers.RunClassConstructor(typeof(PoolManager).TypeHandle);
        PoolManager poolManager1 = PoolManager.Instance;
        if (poolManager1 != null)
        {
            ObjectPool<GameObject> objectPool11 = poolManager1.warningSpherePool;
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
    // RVA: 0x48BCF0 VA: 0x18048BCF0
    public CircleWarning() : base()
    {
        this.warningTime = 2.0f;
        this.defaultProjectorSize = 0.52f;
        {} return;
    }
}
