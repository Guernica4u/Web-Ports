// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4987

using Assets.Scripts.Saves___Serialization.Progression.Stats;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class GameOverDamageSourcesUi : MonoBehaviour
{
    public GameObject damageSourcePrefab; // 0x20
    public Transform damageSourceParent; // 0x28
    // RVA: 0x535E20 VA: 0x180535E20
    public void Start()
    {
        unsafe
        {
            RuntimeHelpers.RunClassConstructor(typeof(RunStats).TypeHandle);
            Dictionary<string, DamageSource> dictionary21 = RunStats.damageSources;
            if (dictionary21 != null)
            {
                Func<DamageSource, float> func22;
                Dictionary<string, DamageSource>.ValueCollection dictionary22 = dictionary21.Values;
                RuntimeHelpers.RunClassConstructor(typeof(GameOverDamageSourcesUi.__c).TypeHandle);
                Func<DamageSource, float> func21 = GameOverDamageSourcesUi.__c.__9__2_0;
                if (func21 != null)
                {
                    func22 = func21;
                }
                else
                {
                    RuntimeHelpers.RunClassConstructor(typeof(GameOverDamageSourcesUi.__c).TypeHandle);
                    GameOverDamageSourcesUi.__c obj5 = GameOverDamageSourcesUi.__c.__9;
                    Func<DamageSource, float> func23 = new Func<DamageSource, float>(obj5._Start_b__2_0);
                    GameOverDamageSourcesUi.__c.__9__2_0 = func23;
                    func22 = func23;
                }
                IOrderedEnumerable<DamageSource> orderedEnumerable11 = Enumerable.OrderByDescending<DamageSource, float>(dictionary22, func22);
                List<DamageSource> list11 = Enumerable.ToList<DamageSource>(orderedEnumerable11);
                if (list11 != null)
                {
                    List<DamageSource>.Enumerator list12 = list11.GetEnumerator();
                    List<DamageSource>.Enumerator list13 = list12;
                    ;
                    long num1 = 0;
                    object obj12 = null;
                    try
                    {
                        while (true)
                        {
                            if (!(list13.MoveNext()))
                            {
                                break;
                            }
                            if (list13.Current == null)
                            {
                                throw new NullReferenceException();
                            }
                            if (!((bool)(string.Equals(list13.Current.damageSource, "Unknown"))))
                            {
                                if (!((bool)(string.Equals(list13.Current.damageSource, "Unkown"))))
                                {
                                    if (!(string.IsNullOrEmpty(list13.Current.damageSource)))
                                    {
                                        Transform transform1 = this.damageSourceParent;
                                        GameObject gameObject1 = this.damageSourcePrefab;
                                        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                                        GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, transform1);
                                        if (gameObject2 == null)
                                        {
                                            throw new NullReferenceException();
                                        }
                                        gameObject2.SetActive(true);
                                        Transform transform2 = gameObject2.transform;
                                        if (transform2 == null)
                                        {
                                            throw new NullReferenceException();
                                        }
                                        global::WebPort.Raw.SetParent(transform2, this.damageSourceParent);
                                        DamageSourceEntry damageSourceEntry1 = gameObject2.GetComponent<DamageSourceEntry>();
                                        if (damageSourceEntry1 == null)
                                        {
                                            throw new NullReferenceException();
                                        }
                                        damageSourceEntry1.Set(list13.Current);
                                    }
                                }
                            }
                        }
                    }
                    catch (System.Exception __ex)
                    {
                        ;
                        throw;
                    }
                    list13.Dispose();
                    return;
                }
            }
            throw new NullReferenceException();
            L_180536179:
            throw new NullReferenceException();
            L_18053617f:
            throw new NullReferenceException();
            L_180536184:
            throw new NullReferenceException();
            L_180536189:
            throw new NullReferenceException();
        }
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public GameOverDamageSourcesUi() : base()
    {
        {} return;
    }

    [Serializable]
    public sealed partial class __c
    {
        public static GameOverDamageSourcesUi.__c __9; // static @0x0
        public static Func<DamageSource, float> __9__2_0; // static @0x8
        // RVA: 0x546930 VA: 0x180546930
        static __c()
        {
            GameOverDamageSourcesUi.__c obj1 = new GameOverDamageSourcesUi.__c();
            GameOverDamageSourcesUi.__c.__9 = obj1;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public __c() : base()
        {
        }
        // RVA: 0x546910 VA: 0x180546910
        public float _Start_b__2_0(DamageSource ds)
        {
            if (ds == null)
            {
                throw new NullReferenceException();
            }
            return ds.damage;
        }
    }
}
