// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5737

using Actors.Enemies;
using Assets.Scripts.Game.Spawning.New;
using System.Collections.Generic;

namespace Assets.Scripts.Game.Spawning.New.Summoners
{

    public partial class BossSummoner : BaseSummoner
    {
        // RVA: 0x46DF90 VA: 0x18046DF90
        public BossSummoner(int id, List<EEnemy> defaultEnemies) : base(id, defaultEnemies)
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 8
        public override void Init()
        {
        }
        // RVA: 0x384720 VA: 0x180384720 Slot: 9
        public override List<EEnemy> GetEnemies()
        {
            return null;
        }
        // RVA: 0x3522C0 VA: 0x1803522C0 Slot: 10
        public override float GetSummonInterval()
        {
            return 0f;
        }
        // RVA: 0x3522C0 VA: 0x1803522C0 Slot: 11
        public override float GetBaseCreditsPerSecond()
        {
            return 0f;
        }
        // RVA: 0x3522C0 VA: 0x1803522C0 Slot: 12
        public override float GetInitialCredits()
        {
            return 0f;
        }
        // RVA: 0x384720 VA: 0x180384720 Slot: 13
        public override int GetNumTargetEnemies()
        {
            return 0;
        }
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 14
        public override bool UseDirectionBias()
        {
            return false;
        }
        // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 15
        public override bool ForceSpawn()
        {
            return true;
        }
    }
}
