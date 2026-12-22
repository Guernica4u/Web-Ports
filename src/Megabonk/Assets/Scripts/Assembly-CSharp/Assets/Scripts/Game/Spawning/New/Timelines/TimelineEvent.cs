// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5736

using Actors.Enemies;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Game.Spawning.New.Timelines
{

    [Serializable]
    public partial class TimelineEvent
    {
        public ETimelineEvent eTimelineEvent; // 0x10
        public List<EEnemy> enemies; // 0x18
        public float timeMinutes; // 0x20
        public float duration; // 0x24
        // RVA: 0x489C00 VA: 0x180489C00
        public float GetTimeSeconds()
        {
            int num1 = Mathf.RoundToInt(this.timeMinutes * 60.0f);
            return (float)(num1);
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public TimelineEvent() : base()
        {
        }
    }
}
