// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5726

using Actors.Enemies;
using System;
using System.Collections.Generic;

namespace Assets.Scripts.Game.Spawning
{

    [Serializable]
    public partial class EnemyWave
    {
        public EWaveType eWaveType; // 0x10
        public List<EEnemy> enemies; // 0x18
        public List<EnemyData> enemyDatas; // 0x20
        public int waveTime = 60; // 0x28
        public int minNumEnemies = 50; // 0x2c
        public float spawnInterval; // 0x30
        // RVA: 0x471CF0 VA: 0x180471CF0 Slot: 3
        public override string ToString()
        {
            EWaveType eWaveType1 = this.eWaveType;
            object obj2 = (object)(eWaveType1);
            int num1 = this.waveTime;
            object obj3 = (object)(num1);
            int num3 = this.minNumEnemies;
            object obj4 = (object)(num3);
            string text1 = string.Format("{0} | waveTime: {1} | minNumEnemies: {2}", obj2, obj3, obj4);
            return text1;
        }
        // RVA: 0x471CE0 VA: 0x180471CE0
        public float EnemiesPerSecond()
        {
            return (float)(this.minNumEnemies) / this.spawnInterval;
        }
        // RVA: 0x471DA0 VA: 0x180471DA0
        public EnemyWave() : base()
        {
            this.spawnInterval = 5.0f;
        }
    }
}
