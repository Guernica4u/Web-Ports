using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Steam.LeaderboardsNew;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4871

using System;
using UnityEngine;

using static __RawAddr;

public static partial class FalloffGenerator
{
    // RVA: 0x502AC0 VA: 0x180502AC0
    public static float[,] GenerateFalloffMap(int size)
    {
        float[,] map = new float[size, size];
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                float x = (float)i / (float)size * 2f - 1f;
                float y = (float)j / (float)size * 2f - 1f;
                float value = Mathf.Max(Mathf.Abs(x), Mathf.Abs(y));
                float a = Mathf.Pow(value, 3f);
                float b = Mathf.Pow(2.2f - value * 2.2f, 3f);
                map[i, j] = a / (a + b);
            }
        }
        return map;
    }
    // RVA: 0x502A60 VA: 0x180502A60
    public static float Evaluate(float value)
    {
        float real1 = Mathf.Pow(value, 3.0f);
        float real2 = Mathf.Pow(2.2f - value * 2.2f, 3.0f);
        return real1 / (real2 + real1);
    }
}
