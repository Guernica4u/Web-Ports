using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Menu.Shop.Leaderboards;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Steam.LeaderboardsNew;
using Steamworks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5467

using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Steam.LeaderboardsNew
{

    public static partial class Sus
    {
        // RVA: 0x3F1B40 VA: 0x1803F1B40
        public static bool Check()
        {
            string num1 = default;
            bool flag1 = Sus.CheckMods(out num1);
            return flag1;
        }
        // RVA: 0x3F13A0 VA: 0x1803F13A0
        public static bool CheckMods(out string reason) { reason = null; return false; }
    }
}
