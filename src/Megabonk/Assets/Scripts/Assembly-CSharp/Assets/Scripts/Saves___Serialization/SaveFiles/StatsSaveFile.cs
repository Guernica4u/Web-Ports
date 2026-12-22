using System.IO;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSaves;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5480

using Actors.Enemies;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Saves___Serialization.SaveFiles
{

    [Serializable]
    public partial class StatsSaveFile
    {
        public Dictionary<string, MyStat> stats; // 0x10
        public Dictionary<EEnemy, EnemyLog> enemyLogs; // 0x18
        public Dictionary<ESpeedrunTime, float> times; // 0x20
        // RVA: 0x412B50 VA: 0x180412B50
        public void Init()
        {
            foreach (EMyStat s in Enum.GetValues(typeof(EMyStat)))
                if (!this.stats.ContainsKey(s.ToString())) this.stats.Add(s.ToString(), new MyStat(s.ToString(), 0f));
            foreach (ESpeedrunTime t in Enum.GetValues(typeof(ESpeedrunTime)))
                if (!this.times.ContainsKey(t)) this.times.Add(t, 0f);
        }
        // RVA: 0x413180 VA: 0x180413180
        public StatsSaveFile() : base()
        {
            Dictionary<string, MyStat> dictionary21 = new Dictionary<string, MyStat>();
            this.stats = dictionary21;
            Dictionary<EEnemy, EnemyLog> dictionary22 = new Dictionary<EEnemy, EnemyLog>();
            this.enemyLogs = dictionary22;
            Dictionary<ESpeedrunTime, float> dictionary23 = new Dictionary<ESpeedrunTime, float>();
            this.times = dictionary23;
        }
    }
}
