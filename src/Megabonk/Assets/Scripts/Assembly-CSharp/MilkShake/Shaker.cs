using System.Linq;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Progression;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5362

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace MilkShake
{

    public partial class Shaker : MonoBehaviour
    {
        public static List<Shaker> GlobalShakers; // static @0x0
        public bool addToGlobalShakers; // 0x20
        [global::System.NonSerialized] public List<ShakeInstance> activeShakes; // 0x28
        // RVA: 0x3C7D20 VA: 0x1803C7D20
        public static ShakeInstance ShakeAll(IShakeParameters shakeData, Nullable<int> seed = default)
        {
            ShakeInstance shakeInstance1 = new ShakeInstance(shakeData, seed);
            RuntimeHelpers.RunClassConstructor(typeof(Shaker).TypeHandle);
            int num1 = 0;
            while (true)
            {
                List<Shaker> list11 = Shaker.GlobalShakers;
                if (list11 == null)
                {
                    break;
                }
                if (num1 >= global::WebPort.Raw.L(Shaker.GlobalShakers)._size)
                {
                    return shakeInstance1;
                }
                List<Shaker> list12 = Shaker.GlobalShakers;
                if (list12 == null)
                {
                    break;
                }
                Shaker shaker1 = list12[num1];
                if (shaker1 == null)
                {
                    break;
                }
                GameObject gameObject1 = shaker1.gameObject;
                if (gameObject1 == null)
                {
                    break;
                }
                if (!(gameObject1.activeInHierarchy))
                {
                    num1 += 1;
                }
                else
                {
                    List<Shaker> list13 = Shaker.GlobalShakers;
                    if (list13 == null)
                    {
                        break;
                    }
                    Shaker shaker2 = list13[num1];
                    if (shaker2 == null)
                    {
                        break;
                    }
                    shaker2.AddShake(shakeInstance1);
                    num1 += 1;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3C7B70 VA: 0x1803C7B70
        public static void ShakeAllSeparate(IShakeParameters shakeData, List<ShakeInstance> shakeInstances = default, Nullable<int> seed = default)
        {
            if (shakeInstances != null)
            {
                int num1 = global::WebPort.Raw.L(shakeInstances)._size;
                global::WebPort.Raw.L(shakeInstances)._version += 1;
                global::WebPort.Raw.L(shakeInstances)._size = 0;
                if (!(num1 <= 0))
                {
                    Array.Clear(global::WebPort.Raw.L(shakeInstances)._items, 0, num1);
                }
            }
            int num2 = 0;
            do
            {
                RuntimeHelpers.RunClassConstructor(typeof(Shaker).TypeHandle);
                List<Shaker> list11 = Shaker.GlobalShakers;
                if (list11 == null)
                {
                    break;
                }
                if (num2 >= global::WebPort.Raw.L(Shaker.GlobalShakers)._size)
                {
                    return;
                }
                List<Shaker> list12 = Shaker.GlobalShakers;
                if (list12 == null)
                {
                    break;
                }
                Shaker shaker1 = list12[num2];
                if (shaker1 == null)
                {
                    break;
                }
                GameObject gameObject1 = shaker1.gameObject;
                if (gameObject1 == null)
                {
                    break;
                }
                if (!(gameObject1.activeInHierarchy))
                {
                    num2 += 1;
                }
                else
                {
                    List<Shaker> list13 = Shaker.GlobalShakers;
                    if (list13 == null)
                    {
                        break;
                    }
                    Shaker shaker2 = list13[num2];
                    if (shaker2 == null)
                    {
                        break;
                    }
                    ShakeInstance shakeInstance1 = shaker2.Shake(shakeData, seed);
                    if (shakeInstances == null)
                    {
                        num2 += 1;
                    }
                    else if (shakeInstance1 == null)
                    {
                        num2 += 1;
                    }
                    else
                    {
                        object obj8 = (global::WebPort.Raw.Add(shakeInstances, shakeInstance1));
                        num2 += 1;
                    }
                }
            }
            while (true);
            throw new NullReferenceException();
        }
        // RVA: 0x3C7980 VA: 0x1803C7980
        public static void ShakeAllFromPoint(Vector3 point, float maxDistance, IShakeParameters shakeData, List<ShakeInstance> shakeInstances = default, Nullable<int> seed = default)
        {
            unsafe
            {
                if (shakeInstances != null)
                {
                    int num1 = global::WebPort.Raw.L(shakeInstances)._size;
                    global::WebPort.Raw.L(shakeInstances)._version += 1;
                    global::WebPort.Raw.L(shakeInstances)._size = 0;
                    if (!(num1 <= 0))
                    {
                        Array.Clear(global::WebPort.Raw.L(shakeInstances)._items, 0, num1);
                    }
                }
                Vector3 vector31 = point;
                int num2 = 0;
                while (true)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(Shaker).TypeHandle);
                    List<Shaker> list11 = Shaker.GlobalShakers;
                    if (list11 == null)
                    {
                        break;
                    }
                    if (num2 >= global::WebPort.Raw.L(Shaker.GlobalShakers)._size)
                    {
                        return;
                    }
                    RuntimeHelpers.RunClassConstructor(typeof(Shaker).TypeHandle);
                    List<Shaker> list12 = Shaker.GlobalShakers;
                    if (list12 == null)
                    {
                        break;
                    }
                    Shaker shaker1 = list12[num2];
                    if (shaker1 == null)
                    {
                        break;
                    }
                    GameObject gameObject1 = shaker1.gameObject;
                    if (gameObject1 == null)
                    {
                        break;
                    }
                    if (!(gameObject1.activeInHierarchy))
                    {
                        num2 += 1;
                    }
                    else
                    {
                        RuntimeHelpers.RunClassConstructor(typeof(Shaker).TypeHandle);
                        List<Shaker> list13 = Shaker.GlobalShakers;
                        if (list13 == null)
                        {
                            break;
                        }
                        Shaker shaker2 = list13[num2];
                        if (shaker2 == null)
                        {
                            break;
                        }
                        float real1 = vector31.z;
                        var obj10 = vector31.x;
                        float real2 = vector31.z;
                        float real3 = vector31.x;
                        float real4 = vector31.y;
                        float real5 = vector31.z;
                        float real6 = vector31.x;
                        float real7 = vector31.y;
                        ShakeInstance shakeInstance1 = shaker2.ShakeFromPoint(new Vector3 { x = real3, y = real4, z = real2 }, maxDistance, shakeData, seed);
                        if (shakeInstances == null)
                        {
                            num2 += 1;
                        }
                        else if (shakeInstance1 == null)
                        {
                            num2 += 1;
                        }
                        else
                        {
                            object obj13 = (global::WebPort.Raw.Add(shakeInstances, shakeInstance1));
                            num2 += 1;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x3C7610 VA: 0x1803C7610
        public static void AddShakeAll(ShakeInstance shakeInstance)
        {
            int num1 = 0;
            do
            {
                RuntimeHelpers.RunClassConstructor(typeof(Shaker).TypeHandle);
                List<Shaker> list11 = Shaker.GlobalShakers;
                if (list11 == null)
                {
                    break;
                }
                if (num1 >= global::WebPort.Raw.L(Shaker.GlobalShakers)._size)
                {
                    return;
                }
                List<Shaker> list12 = Shaker.GlobalShakers;
                if (list12 == null)
                {
                    break;
                }
                Shaker shaker1 = list12[num1];
                if (shaker1 == null)
                {
                    break;
                }
                GameObject gameObject1 = shaker1.gameObject;
                if (gameObject1 == null)
                {
                    break;
                }
                if (!(gameObject1.activeInHierarchy))
                {
                    num1 += 1;
                }
                else
                {
                    List<Shaker> list13 = Shaker.GlobalShakers;
                    if (list13 == null)
                    {
                        break;
                    }
                    Shaker shaker2 = list13[num1];
                    if (shaker2 == null)
                    {
                        break;
                    }
                    shaker2.AddShake(shakeInstance);
                    num1 += 1;
                }
            }
            while (true);
            throw new NullReferenceException();
        }
        // RVA: 0x3C7810 VA: 0x1803C7810
        public void Awake()
        {
            if (!this.addToGlobalShakers)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(Shaker).TypeHandle);
            List<Shaker> list11 = Shaker.GlobalShakers;
            if (list11 != null)
            {
                object obj2 = null;
                global::WebPort.Raw.L(list11)._version += 1;
                if (global::WebPort.Raw.L(list11)._items == null)
                {
                    object[] objectArray1 = global::WebPort.Raw.L(list11)._items;
                }
                else
                {
                    int num1 = global::WebPort.Raw.L(list11)._size;
                    long num2 = unchecked((long)(int)(num1));
                    if (unchecked((uint)(unchecked((int)(num2)))) < unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                    {
                        global::WebPort.Raw.L(list11)._size = unchecked((int)(num2)) + 0x1;
                        if (unchecked((uint)(unchecked((int)(num2)))) >= unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                        {
                            throw new IndexOutOfRangeException();
                        }
                        global::WebPort.Raw.L(list11)._items[num2] = this;
                        return;
                    }
                    list11.Add(this); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3C78F0 VA: 0x1803C78F0
        public void OnDestroy()
        {
            if (!this.addToGlobalShakers)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(Shaker).TypeHandle);
            List<Shaker> list11 = Shaker.GlobalShakers;
            if (list11 == null)
            {
                throw new NullReferenceException();
            }
            list11.Remove(this); return;
        }
        // RVA: 0x3C80F0 VA: 0x1803C80F0
        public void Update()
        {
            Vector3 pos = Vector3.zero;
            Vector3 rot = Vector3.zero;
            for (int i = 0; i < this.activeShakes.Count; i++)
            {
                ShakeInstance instance = this.activeShakes[i];
                if (instance.__field_State == ShakeState.Stopped && instance.RemoveWhenStopped)
                {
                    this.activeShakes.RemoveAt(i);
                    i--;
                    continue;
                }
                ShakeResult result = instance.UpdateShake(Time.deltaTime);
                pos += result.PositionShake;
                rot += result.RotationShake;
            }
            this.transform.localPosition = pos;
            this.transform.localEulerAngles = rot;
        }
        // RVA: 0x3C8080 VA: 0x1803C8080
        public ShakeInstance Shake(IShakeParameters shakeData, Nullable<int> seed = default)
        {
            ShakeInstance shakeInstance1 = new ShakeInstance(shakeData, seed);
            this.AddShake(shakeInstance1);
            return shakeInstance1;
        }
        // RVA: 0x3C7EE0 VA: 0x1803C7EE0
        public ShakeInstance ShakeFromPoint(Vector3 point, float maxDistance, IShakeParameters shakeData, Nullable<int> seed = default)
        {
            Transform transform1 = this.transform;
            if (transform1 != null)
            {
                float real4;
                float real5;
                ShakeInstance shakeInstance2;
                Vector3 vector31 = transform1.position;
                float real6;
                if (1 != 0)
                {
                    float real1 = vector31.z;
                    float real2 = vector31.y;
                    float real3 = vector31.x;
                    real4 = vector31.y - point.y;
                    real5 = vector31.x - point.x;
                    real6 = vector31.z - point.z;
                }
                else
                {
                    float real7 = vector31.z;
                    float real8 = vector31.y;
                    float real9 = vector31.x;
                    float real10 = vector31.y - point.y;
                    float real11 = vector31.x - point.x;
                    float real12 = vector31.z - point.z;
                    RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
                    real4 = real10;
                    real5 = real11;
                    real6 = real12;
                }
                double real13 = (double)(real4 * real4 + real5 * real5 + real6 * real6);
                double real14 = (0f > real13) == true ? Math.Sqrt(real13) : Math.Sqrt(real13);
                if ((maxDistance > (float)(real14)) == true)
                {
                    ShakeInstance shakeInstance1 = new ShakeInstance(shakeData, seed);
                    float real15 = (float)(real14) / maxDistance;
                    float real16 = (0f > real15) == true ? 0f : ((real15) > (1.0f)) == false ? real15 : 1.0f;
                    if (shakeInstance1 != null)
                    {
                        shakeInstance1.StrengthScale = 1.0f - real16;
                        shakeInstance1.RoughnessScale = 1.0f - real16;
                        this.AddShake(shakeInstance1);
                        shakeInstance2 = shakeInstance1;
                        return shakeInstance1;
                    }
                }
                else
                {
                    shakeInstance2 = null;
                    float real17 = (float)(real14);
                    return shakeInstance2;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3C7760 VA: 0x1803C7760
        public void AddShake(ShakeInstance shakeInstance)
        {
            if (this.activeShakes != null)
            {
                object obj3 = null;
                object[] objectArray1 = global::WebPort.Raw.L(this.activeShakes)._items;
                global::WebPort.Raw.L(this.activeShakes)._version += 1;
                if (objectArray1 != null)
                {
                    int num1 = global::WebPort.Raw.L(this.activeShakes)._size;
                    long num2 = unchecked((long)(int)(num1));
                    if (unchecked((uint)(unchecked((int)(num2)))) < unchecked((uint)(global::WebPort.Raw.L(this.activeShakes)._items.Length)))
                    {
                        global::WebPort.Raw.L(this.activeShakes)._size = unchecked((int)(num2)) + 0x1;
                        if (unchecked((uint)(unchecked((int)(num2)))) >= unchecked((uint)(global::WebPort.Raw.L(this.activeShakes)._items.Length)))
                        {
                            throw new IndexOutOfRangeException();
                        }
                        objectArray1[num2] = shakeInstance;
                        return;
                    }
                    this.activeShakes.Add(shakeInstance); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3C83F0 VA: 0x1803C83F0
        public Shaker() : base()
        {
            List<ShakeInstance> list11 = new List<ShakeInstance>();
            this.activeShakes = list11;
            {} return;
        }
        // RVA: 0x3C8360 VA: 0x1803C8360
        static Shaker()
        {
            List<Shaker> list11 = new List<Shaker>();
            Shaker.GlobalShakers = list11;
        }
    }
}
