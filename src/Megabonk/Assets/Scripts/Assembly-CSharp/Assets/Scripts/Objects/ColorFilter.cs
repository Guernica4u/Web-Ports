// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5507

using System;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Objects
{

    public partial class ColorFilter : MonoBehaviour
    {
        public Color color; // 0x20
        public static Action<ColorFilter> A_FilterEnter; // static @0x0
        public static Action<ColorFilter> A_FilterExit; // static @0x8
        // RVA: 0x400880 VA: 0x180400880
        public void OnTriggerEnter(Collider c)
        {
            unsafe
            {
                if (c != null)
                {
                    GameObject gameObject1 = c.gameObject;
                    if (gameObject1 != null)
                    {
                        if (gameObject1.CompareTag("MainCamera"))
                        {
                            Action<ColorFilter> action11 = ColorFilter.A_FilterEnter;
                            if (action11 != null)
                            {
                                action11.Invoke(this);
                            }
                        }
                        return;
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x400920 VA: 0x180400920
        public void OnTriggerExit(Collider c)
        {
            unsafe
            {
                if (c != null)
                {
                    GameObject gameObject1 = c.gameObject;
                    if (gameObject1 != null)
                    {
                        if (gameObject1.CompareTag("MainCamera"))
                        {
                            Action<ColorFilter> action11 = ColorFilter.A_FilterExit;
                            if (action11 != null)
                            {
                                action11.Invoke(this);
                            }
                        }
                        return;
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x3321F0 VA: 0x1803321F0
        public ColorFilter() : base()
        {
            {} return;
        }
    }
}
