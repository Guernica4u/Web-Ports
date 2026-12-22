using System.Linq;
using UnityEngine;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Game.Spawning.New.Summoners;
using Assets.Scripts.Game.Spawning.New.Timelines;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5739

using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Managers;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Game.Spawning.New.Summoners
{

    public partial class SpecialSkeletonSummoner : BaseSummoner
    {
        // RVA: 0x46DF90 VA: 0x18046DF90
        public SpecialSkeletonSummoner(int id, List<EEnemy> defaultEnemies) : base(id, defaultEnemies)
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 8
        public override void Init()
        {
        }
        // RVA: 0x485BA0 VA: 0x180485BA0 Slot: 9
        public override List<EEnemy> GetEnemies() => new List<EEnemy> { (EEnemy)1, (EEnemy)2 };
        // RVA: 0x485CE0 VA: 0x180485CE0 Slot: 6
        public override List<Enemy> SpendCredits(bool useWeights = true)
        {
        EnemyCard enemyCard1 = this.GetRandomCard(true);
        if (enemyCard1 == null)
        {
            object obj4 = null;
            return null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
        EnemyManager enemyManager1 = EnemyManager.Instance;
        if (enemyManager1 == null)
        {
            throw new NullReferenceException();
        }
        int num1 = this.id;
        Enemy enemy1 = enemyManager1.SpawnEnemy(enemyCard1.enemy, num1, true, EEnemyFlag.None, true);
        return null;
        }
        // RVA: 0x485CD0 VA: 0x180485CD0 Slot: 10
        public override float GetSummonInterval()
        {
        return 100.0f;
        }
        // RVA: 0x3522C0 VA: 0x1803522C0 Slot: 11
        public override float GetBaseCreditsPerSecond()
        {
        return 0f;
        }
        // RVA: 0x485CC0 VA: 0x180485CC0 Slot: 12
        public override float GetInitialCredits()
        {
        return 1000.0f;
        }
        // RVA: 0x383BD0 VA: 0x180383BD0 Slot: 13
        public override int GetNumTargetEnemies()
        {
        return 1;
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
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 7
        public override bool UseMultiplier()
        {
        return false;
        }
    }
}
