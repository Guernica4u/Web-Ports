// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5735

using Actors.Enemies;
using Assets.Scripts.Managers;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Assets.Scripts.Game.Spawning.New.Timelines
{

    [Serializable]
    public partial class StageTimeline
    {
        public float stageTime; // 0x10
        public float checkNewEnemyInterval; // 0x14
        public List<EEnemy> startEnemies; // 0x18
        public List<TimelineEvent> events; // 0x20
        public EnemyData boss; // 0x28
        public List<EEnemy> minibosses; // 0x30
        // RVA: 0x486C80 VA: 0x180486C80
        public float GetStageTime()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            if (MapController.isFinalBossStage)
            {
                return 600.0f;
            }
            return this.stageTime;
        }
        // RVA: 0x486D20 VA: 0x180486D20
        public void Sort()
        {
            List<TimelineEvent> list11 = this.events;
            RuntimeHelpers.RunClassConstructor(typeof(StageTimeline.__c).TypeHandle);
            Comparison<TimelineEvent> comparison11 = StageTimeline.__c.__9__7_0;
            Comparison<TimelineEvent> obj5;
            if (comparison11 != null)
            {
                obj5 = comparison11;
            }
            else
            {
                StageTimeline.__c obj8 = StageTimeline.__c.__9;
                Comparison<TimelineEvent> comparison12 = new Comparison<TimelineEvent>(obj8._Sort_b__7_0);
                StageTimeline.__c.__9__7_0 = comparison12;
                obj5 = comparison12;
            }
            if (list11 == null)
            {
                throw new NullReferenceException();
            }
            list11.Sort(obj5); return;
        }
        // RVA: 0x486E40 VA: 0x180486E40
        public StageTimeline() : base()
        {
            this.stageTime = 600.0f;
            this.checkNewEnemyInterval = 60.0f;
        }

        [Serializable]
        public sealed partial class __c
        {
            public static StageTimeline.__c __9; // static @0x0
            public static Comparison<TimelineEvent> __9__7_0; // static @0x8
            // RVA: 0x48A3E0 VA: 0x18048A3E0
            static __c()
            {
                StageTimeline.__c obj1 = new StageTimeline.__c();
                StageTimeline.__c.__9 = obj1;
            }
            // RVA: 0x34A570 VA: 0x18034A570
            public __c() : base()
            {
            }
            // RVA: 0x48A200 VA: 0x18048A200
            public int _Sort_b__7_0(TimelineEvent x, TimelineEvent y)
            {
                if (x != null)
                {
                    if (y != null)
                    {
                        return x.timeMinutes.CompareTo(y.timeMinutes); /* tail */
                    }
                }
                throw new NullReferenceException();
            }
        }
    }
}
