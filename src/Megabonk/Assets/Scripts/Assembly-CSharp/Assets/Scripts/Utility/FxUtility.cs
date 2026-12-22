// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5404

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using static __SharedBodyStubs;

namespace Assets.Scripts.Utility
{

    public static partial class FxUtility
    {
        public static Dictionary<EWeapon, float> weaponCooldowns; // static @0x0
        public static Dictionary<EWeapon, float> muzzleCooldowns; // static @0x8
        // RVA: 0x3C1EF0 VA: 0x1803C1EF0
        public static void Init()
        {
            Action action1 = GameManager.A_RunStarted;
            Action action2 = new Action(FxUtility.OnRunStarted);
            Delegate delegate1 = Delegate.Combine(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_RunStarted = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_RunStarted = null;
            }
        }
        // RVA: 0x3C1DD0 VA: 0x1803C1DD0
        public static void Cleanup()
        {
            Action action1 = GameManager.A_RunStarted;
            Action action2 = new Action(FxUtility.OnRunStarted);
            Delegate delegate1 = Delegate.Remove(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_RunStarted = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_RunStarted = null;
            }
        }
        // RVA: 0x3C2010 VA: 0x1803C2010
        public static void OnRunStarted()
        {
            Dictionary<EWeapon, float> dictionary21 = new Dictionary<EWeapon, float>();
            RuntimeHelpers.RunClassConstructor(typeof(FxUtility).TypeHandle);
            FxUtility.weaponCooldowns = dictionary21;
            Dictionary<EWeapon, float> dictionary22 = new Dictionary<EWeapon, float>();
            FxUtility.muzzleCooldowns = dictionary22;
        }
        // RVA: 0x3C2100 VA: 0x1803C2100
        static FxUtility()
        {
            Dictionary<EWeapon, float> dictionary21 = new Dictionary<EWeapon, float>();
            FxUtility.weaponCooldowns = dictionary21;
            Dictionary<EWeapon, float> dictionary22 = new Dictionary<EWeapon, float>();
            FxUtility.muzzleCooldowns = dictionary22;
        }
    }
}
