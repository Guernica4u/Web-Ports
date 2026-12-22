// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5436

using System;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.UI.InGame.FullMap
{

    public partial class FullMapUi : MonoBehaviour
    {
        public static Action<bool> A_Toggle; // static @0x0
        // RVA: 0x3E0D60 VA: 0x1803E0D60
        public void OnEnable()
        {
            unsafe
            {
                Action<bool> action11 = FullMapUi.A_Toggle;
                if (action11 == null)
                {
                    return;
                }
                action11.Invoke(true);
                return;
            }
        }
        // RVA: 0x3E0D10 VA: 0x1803E0D10
        public void OnDisable()
        {
            unsafe
            {
                Action<bool> action11 = FullMapUi.A_Toggle;
                if (action11 == null)
                {
                    return;
                }
                action11.Invoke(false);
                return;
            }
        }
        // RVA: 0x3321F0 VA: 0x1803321F0
        public FullMapUi() : base()
        {
            {} return;
        }
    }
}
