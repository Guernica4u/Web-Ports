// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4847

using Coffee.UIExtensions;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class MenuParticles : MonoBehaviour
{
    public GameObject coinEffect; // 0x20
    public GameObject cointEffectParent; // 0x28
    public UIParticleAttractor coinAttractor; // 0x30
    public static MenuParticles Instance; // static @0x0
    // RVA: 0x50A8D0 VA: 0x18050A8D0
    public void Awake()
    {
        MenuParticles.Instance = this;
    }
    // RVA: 0x50A930 VA: 0x18050A930
    public void CoinEffect(Vector3 position)
    {
        MenuParticles.__c__DisplayClass5_0 obj7 = new MenuParticles.__c__DisplayClass5_0();
        if (obj7 != null)
        {
            object obj8;
            obj7.__4__this = this;
            if (this.cointEffectParent == null)
            {
                obj8 = this.cointEffectParent;
            }
            else
            {
                GameObject gameObject1 = this.coinEffect;
                Transform transform1 = this.cointEffectParent.transform;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, transform1);
                if (gameObject2 != null)
                {
                    Transform transform2 = gameObject2.transform;
                    if (transform2 != null)
                    {
                        float real1 = position.x;
                        float real2 = position.y;
                        transform2.position = new Vector3 { x = real1, y = real2, z = 0.0f };
                        Transform transform3 = gameObject2.transform;
                        if (transform3 != null)
                        {
                            Transform transform4 = transform3.GetChild(0);
                            if (transform4 != null)
                            {
                                ParticleSystem particleSystem1 = (((Component)transform4)).GetComponent<ParticleSystem>();
                                obj7.ps = particleSystem1;
                                if (this.coinAttractor == null)
                                {
                                    obj8 = this.coinAttractor;
                                }
                                else
                                {
                                    this.coinAttractor.AddParticleSystem(obj7.ps);
                                    DestroyObject destroyObject1 = gameObject2.GetComponent<DestroyObject>();
                                    if (destroyObject1 != null)
                                    {
                                        Action action1 = destroyObject1.OnDestroy;
                                        Action action2 = new Action(obj7._CoinEffect_b__0);
                                        Delegate delegate1 = Delegate.Combine(action1, action2);
                                        if (delegate1 != null)
                                        {
                                            Action action = delegate1 as Action;
                                            if (action == null)
                                            {
                                                throw new InvalidCastException();
                                            }
                                            destroyObject1.OnDestroy = action;
                                            Action action3 = delegate1 as Action;
                                            if (action3 == null)
                                            {
                                                throw new InvalidCastException();
                                            }
                                        }
                                        else
                                        {
                                            destroyObject1.OnDestroy = null;
                                        }
                                        return;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void OnCoinCollected()
    {
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public MenuParticles() : base()
    {
        {} return;
    }

    public sealed partial class __c__DisplayClass5_0
    {
        public MenuParticles __4__this; // 0x10
        public ParticleSystem ps; // 0x18
        // RVA: 0x34A570 VA: 0x18034A570
        public __c__DisplayClass5_0() : base()
        {
        }
        // RVA: 0x513F90 VA: 0x180513F90
        public void _CoinEffect_b__0()
        {
            if (this.__4__this != null)
            {
                UIParticleAttractor uiParticleAttractor1 = (this.__4__this).coinAttractor;
                if (uiParticleAttractor1 != null)
                {
                    uiParticleAttractor1.RemoveParticleSystem(this.ps); return;
                }
            }
            throw new NullReferenceException();
        }
    }
}
