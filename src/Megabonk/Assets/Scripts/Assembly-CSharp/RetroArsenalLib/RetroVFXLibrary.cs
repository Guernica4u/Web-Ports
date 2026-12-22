// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5800

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

using static __SharedBodyStubs;

namespace RetroArsenalLib
{

    public partial class RetroVFXLibrary : MonoBehaviour
    {
        public static RetroVFXLibrary GlobalAccess; // static @0x0
        public int TotalEffects; // 0x20
        public int CurrentParticleEffectIndex; // 0x24
        public int CurrentParticleEffectNum; // 0x28
        public Vector3[] ParticleEffectSpawnOffsets; // 0x30
        public float[] ParticleEffectLifetimes; // 0x38
        public GameObject[] ParticleEffectPrefabs; // 0x40
        [global::System.NonSerialized] public List<Transform> currentActivePEList; // 0x48
        [global::System.NonSerialized] public StringBuilder effectNameBuilder; // 0x50
        // RVA: 0x4BCA40 VA: 0x1804BCA40
        public void Awake()
        {
            RetroVFXLibrary.GlobalAccess = this;
            GameObject[] gameObjectArray1 = this.ParticleEffectPrefabs;
            if (gameObjectArray1 != null)
            {
                goto L_1804bcae4;
            }
            L_1804bcae3:
            throw new NullReferenceException();
            L_1804bcae4:
            int num1 = gameObjectArray1.Length;
            Vector3[] vector3Array1 = this.ParticleEffectSpawnOffsets;
            this.TotalEffects = num1;
            if (vector3Array1 == null)
            {
                throw new NullReferenceException();
            }
            if (this.ParticleEffectSpawnOffsets.Length != num1)
            {
                object obj3 = null;
            }
            else
            {
                GameObject[] gameObjectArray2 = this.ParticleEffectPrefabs;
                if (gameObjectArray2 == null)
                {
                    throw new NullReferenceException();
                }
                if (this.ParticleEffectPrefabs.Length != num1)
                {
                    object obj5 = null;
                }
            }
            this.UpdateEffectNameString(); return;
        }
        // RVA: 0x4BCCE0 VA: 0x1804BCCE0
        public string GetCurrentPENameString()
        {
            if (this.effectNameBuilder == null)
            {
                throw new NullReferenceException();
            }
            string text1 = this.effectNameBuilder.ToString();
            return text1;
        }
        // RVA: 0x4BCD40 VA: 0x1804BCD40
        public void PreviousParticleEffect()
        {
            this.DestroyLoopingParticleEffects();
            int num1 = this.CurrentParticleEffectIndex;
            int num2 = this.TotalEffects;
            int num3 = num2 + (num1 - 1);
            int num4 = this.TotalEffects;
            int num5 = checked((int)(unchecked((int)(num3)) / unchecked((int)(num4))));
            int num6 = unchecked((int)(num3) - num5 * (int)(num4));
            this.CurrentParticleEffectIndex = num6;
            this.UpdateEffectNameString(); return;
        }
        // RVA: 0x4BCD10 VA: 0x1804BCD10
        public void NextParticleEffect()
        {
            this.DestroyLoopingParticleEffects();
            int num1 = this.CurrentParticleEffectIndex;
            int num2 = this.TotalEffects;
            int num3 = checked((int)(unchecked((int)(num1 + 1)) / unchecked((int)(num2))));
            int num4 = unchecked((int)(num1 + 1) - num3 * (int)(num2));
            this.CurrentParticleEffectIndex = num4;
            this.UpdateEffectNameString(); return;
        }
        // RVA: 0x4BCAF0 VA: 0x1804BCAF0
        public void DestroyLoopingParticleEffects()
        {
            RetroVFXLibrary retroVfxLibrary1 = this;
            float[] floatArray1 = this.ParticleEffectLifetimes;
            if (floatArray1 != null)
            {
                int num1 = this.CurrentParticleEffectIndex;
                int num2 = this.ParticleEffectLifetimes.Length;
                if (unchecked((uint)(unchecked((int)(unchecked((long)(int)(num1)))))) >= unchecked((uint)(num2)))
                {
                    throw new IndexOutOfRangeException();
                }
                float real1 = floatArray1[unchecked((long)(int)(num1))];
                if (float.IsNaN(real1))
                {
                    return;
                }
                if (!(floatArray1[unchecked((long)(int)(num1))] == 0f || float.IsNaN(floatArray1[unchecked((long)(int)(num1))])))
                {
                    return;
                }
                List<Transform> list11 = this.currentActivePEList;
                if (list11 != null)
                {
                    RetroVFXLibrary retroVfxLibrary2;
                    List<Transform>.Enumerator list12 = list11.GetEnumerator();
                    List<Transform>.Enumerator list13 = list12;
                    ;
                    long num3 = 0;
                    object obj11 = null;
                    try
                    {
                        while (true)
                        {
                            if (!(list13.MoveNext()))
                            {
                                break;
                            }
                            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                            if (list13.Current != null)
                            {
                                if (list13.Current == null)
                                {
                                    throw new NullReferenceException();
                                }
                                GameObject gameObject1 = list13.Current.gameObject;
                                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                                UnityEngine.Object.Destroy(gameObject1);
                            }
                        }
                    }
                    catch (System.Exception __ex)
                    {
                        ;
                        throw;
                        retroVfxLibrary2 = retroVfxLibrary1;
                    }
                    list13.Dispose();
                    retroVfxLibrary2 = this;
                    List<Transform> list14 = retroVfxLibrary2.currentActivePEList;
                    if (list14 != null)
                    {
                        global::WebPort.Raw.L(list14)._version += 1;
                        int num4 = global::WebPort.Raw.L(list14)._size;
                        global::WebPort.Raw.L(list14)._size = 0;
                        if (num4 <= 0)
                        {
                            return;
                        }
                        Array.Clear(global::WebPort.Raw.L(list14)._items, 0, num4);
                        return;
                    }
                }
            }
            throw new NullReferenceException();
            L_1804bccd1:
            throw new NullReferenceException();
        }
        // RVA: 0x4BD040 VA: 0x1804BD040
        public void UpdateEffectNameString()
        {
            object obj3;
            if (this.effectNameBuilder == null)
            {
                obj3 = this.effectNameBuilder;
            }
            else
            {
                StringBuilder stringBuilder1 = this.effectNameBuilder.Clear();
                GameObject[] gameObjectArray1 = this.ParticleEffectPrefabs;
                if (gameObjectArray1 != null)
                {
                    int num1 = this.CurrentParticleEffectIndex;
                    if (unchecked((uint)(unchecked((int)(unchecked((long)(int)(num1)))))) >= unchecked((uint)(this.ParticleEffectPrefabs.Length)))
                    {
                        throw new IndexOutOfRangeException();
                    }
                    GameObject gameObject1 = gameObjectArray1[unchecked((long)(int)(num1))];
                    if (gameObject1 != null)
                    {
                        StringBuilder stringBuilder2 = this.effectNameBuilder;
                        string text1 = gameObject1.name;
                        if (stringBuilder2 != null)
                        {
                            StringBuilder stringBuilder3 = stringBuilder2.Append(text1);
                            if (this.effectNameBuilder == null)
                            {
                                obj3 = this.effectNameBuilder;
                            }
                            else
                            {
                                StringBuilder stringBuilder4 = this.effectNameBuilder.Append(" (");
                                if (this.effectNameBuilder == null)
                                {
                                    obj3 = this.effectNameBuilder;
                                }
                                else
                                {
                                    int num2 = this.CurrentParticleEffectIndex;
                                    StringBuilder stringBuilder5 = this.effectNameBuilder.Append(num2 + 1);
                                    if (this.effectNameBuilder == null)
                                    {
                                        obj3 = this.effectNameBuilder;
                                    }
                                    else
                                    {
                                        StringBuilder stringBuilder6 = this.effectNameBuilder.Append("/");
                                        if (this.effectNameBuilder == null)
                                        {
                                            obj3 = this.effectNameBuilder;
                                        }
                                        else
                                        {
                                            int num3 = this.TotalEffects;
                                            StringBuilder stringBuilder7 = this.effectNameBuilder.Append(num3);
                                            if (this.effectNameBuilder == null)
                                            {
                                                obj3 = this.effectNameBuilder;
                                            }
                                            else
                                            {
                                                this.effectNameBuilder.Append(")"); return;
                                            }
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
        // RVA: 0x4BCD70 VA: 0x1804BCD70
        public void SpawnParticleEffect(Vector3 positionInWorldToSpawn)
        {
            int num16;
            float real13;
            Vector3[] vector3Array1 = this.ParticleEffectSpawnOffsets;
            if (vector3Array1 != null)
            {
                goto L_1804bd034;
            }
            L_1804bd02d:
            throw new NullReferenceException();
            L_1804bd034:
            int num1 = this.CurrentParticleEffectIndex;
            long num2 = unchecked((long)(int)(num1));
            if (!(unchecked((uint)(unchecked((int)(num2)))) >= unchecked((uint)(this.ParticleEffectSpawnOffsets.Length))))
            {
                goto L_1804bd036;
            }
            L_1804bd033:
            throw new IndexOutOfRangeException();
            L_1804bd036:
            GameObject[] gameObjectArray1 = this.ParticleEffectPrefabs;
            if (gameObjectArray1 == null)
            {
                float real1 = positionInWorldToSpawn.x + vector3Array1[unchecked((long)(int)(num1))].x;
                float real2 = vector3Array1[unchecked((long)(int)(num1))].y + positionInWorldToSpawn.y;
                float real3 = vector3Array1[unchecked((long)(int)(num1))].z + positionInWorldToSpawn.z;
                throw new NullReferenceException();
            }
            int num3 = this.CurrentParticleEffectIndex;
            long num4 = unchecked((long)(int)(num3));
            if (unchecked((uint)(unchecked((int)(num4)))) >= unchecked((uint)(this.ParticleEffectPrefabs.Length)))
            {
                float real4 = positionInWorldToSpawn.x + vector3Array1[unchecked((long)(int)(num1))].x;
                float real5 = vector3Array1[unchecked((long)(int)(num1))].y + positionInWorldToSpawn.y;
                float real6 = vector3Array1[unchecked((long)(int)(num1))].z + positionInWorldToSpawn.z;
                throw new IndexOutOfRangeException();
            }
            GameObject gameObject1 = gameObjectArray1[num4];
            float real7 = positionInWorldToSpawn.x + vector3Array1[unchecked((long)(int)(num1))].x;
            float real8 = vector3Array1[unchecked((long)(int)(num1))].y + positionInWorldToSpawn.y;
            float real9 = vector3Array1[unchecked((long)(int)(num1))].z + positionInWorldToSpawn.z;
            Quaternion quaternion1 = Quaternion.identity;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, new Vector3 { x = real7, y = real8, z = real9 }, quaternion1);
            GameObject[] gameObjectArray2 = this.ParticleEffectPrefabs;
            if (gameObjectArray2 == null)
            {
                throw new NullReferenceException();
            }
            int num5 = this.CurrentParticleEffectIndex;
            long num6 = unchecked((long)(int)(num5));
            if (unchecked((uint)(unchecked((int)(num6)))) >= unchecked((uint)(this.ParticleEffectPrefabs.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            GameObject gameObject3 = gameObjectArray2[num6];
            if (gameObject3 == null)
            {
                throw new NullReferenceException();
            }
            string text1 = gameObject3.name;
            string text2 = string.Concat("PE_", text1);
            if (gameObject2 == null)
            {
                throw new NullReferenceException();
            }
            gameObject2.name = text2;
            float[] floatArray1 = this.ParticleEffectLifetimes;
            if (floatArray1 == null)
            {
                throw new NullReferenceException();
            }
            int num7 = this.CurrentParticleEffectIndex;
            int num8 = this.ParticleEffectLifetimes.Length;
            long num9 = unchecked((long)(int)(num7));
            if (unchecked((uint)(unchecked((int)(num9)))) >= unchecked((uint)(num8)))
            {
                throw new IndexOutOfRangeException();
            }
            float real11 = floatArray1[num9];
            if (!(float.IsNaN(real11)))
            {
                if (floatArray1[unchecked((long)(int)(num7))] == 0f || float.IsNaN(floatArray1[unchecked((long)(int)(num7))]))
                {
                    List<Transform> list11 = this.currentActivePEList;
                    Transform transform1 = gameObject2.transform;
                    if (list11 == null)
                    {
                        throw new NullReferenceException();
                    }
                    object obj27 = null;
                    global::WebPort.Raw.L(list11)._version += 1;
                    if (global::WebPort.Raw.L(list11)._items == null)
                    {
                        throw new NullReferenceException();
                    }
                    int num10 = global::WebPort.Raw.L(list11)._size;
                    long num11 = unchecked((long)(int)(num10));
                    if (unchecked((uint)(unchecked((int)(num11)))) < unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                    {
                        int num12 = unchecked((int)(unchecked((long)(int)(num10)))) + 0x1;
                        global::WebPort.Raw.L(list11)._size = unchecked((int)(num11)) + 0x1;
                        if (unchecked((uint)(unchecked((int)(num11)))) >= unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                        {
                            object obj29 = global::WebPort.Raw.L(list11)._items;
                            throw new IndexOutOfRangeException();
                        }
                        global::WebPort.Raw.L(list11)._items[num11] = transform1;
                    }
                    else
                    {
                        list11.Add(transform1);
                    }
                }
            }
            float[] floatArray2 = this.ParticleEffectLifetimes;
            if (floatArray2 == null)
            {
                throw new NullReferenceException();
            }
            int num13 = this.CurrentParticleEffectIndex;
            int num14 = this.ParticleEffectLifetimes.Length;
            long num15 = unchecked((long)(int)(num13));
            if (unchecked((uint)(unchecked((int)(num15)))) >= unchecked((uint)(num14)))
            {
                throw new IndexOutOfRangeException();
            }
            float real12 = floatArray2[num15];
            if (float.IsNaN(real12))
            {
                num16 = this.CurrentParticleEffectIndex;
                real13 = floatArray2[unchecked((long)(int)(num16))];
                UnityEngine.Object.Destroy(gameObject2, real13);
            }
            else if ((floatArray2[unchecked((long)(int)(num13))] == 0f || float.IsNaN(floatArray2[unchecked((long)(int)(num13))])))
            {
            }
            else
            {
                num16 = this.CurrentParticleEffectIndex;
                real13 = floatArray2[unchecked((long)(int)(num16))];
                UnityEngine.Object.Destroy(gameObject2, real13);
            }
        }
        // RVA: 0x4BD170 VA: 0x1804BD170
        public RetroVFXLibrary() : base()
        {
            List<Transform> list11 = new List<Transform>();
            this.currentActivePEList = list11;
            StringBuilder stringBuilder1 = new StringBuilder();
            this.effectNameBuilder = stringBuilder1;
            {} return;
        }
    }
}
