// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5775

using Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using System;
using System.Runtime.CompilerServices;

namespace Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations
{

    public partial class DebuffIce : EnemyDebuff
    {
        public static float slowMultiplier; // static @0x0
        public static int numFrozenEnemies; // static @0x4
        // RVA: 0x384720 VA: 0x180384720 Slot: 6
        public override int GetStacks()
        {
            return 0;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
        public override void MyTick()
        {
        }
        // RVA: 0x47D790 VA: 0x18047D790 Slot: 8
        public override EDebuff GetDebuffType()
        {
            return unchecked((EDebuff)(2));
        }
        // RVA: 0x4A8170 VA: 0x1804A8170 Slot: 10
        public override void OnAdded()
        {
            RuntimeHelpers.RunClassConstructor(typeof(DebuffIce).TypeHandle);
            DebuffIce.numFrozenEnemies += 1;
            if (this.enemy == null)
            {
                var obj1 = this.enemy;
            }
            else
            {
                EnemyMovementRb enemyMovementRb1 = this.enemy.enemyMovement;
                if (enemyMovementRb1 != null)
                {
                    enemyMovementRb1.FindNextPosition(); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4A81F0 VA: 0x1804A81F0 Slot: 9
        public override void OnRemove(bool fromDeath)
        {
            RuntimeHelpers.RunClassConstructor(typeof(DebuffIce).TypeHandle);
            DebuffIce.numFrozenEnemies -= 1;
            if (this.enemy == null)
            {
                var obj1 = this.enemy;
            }
            else
            {
                EnemyMovementRb enemyMovementRb1 = this.enemy.enemyMovement;
                if (enemyMovementRb1 != null)
                {
                    enemyMovementRb1.FindNextPosition(); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 12
        public override void OnResetState()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 11
        public override void OnRefresh()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        public override void AddStacks(int numStacks)
        {
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public DebuffIce() : base()
        {
        }
        // RVA: 0x4A8270 VA: 0x1804A8270
        static DebuffIce()
        {
            DebuffIce.slowMultiplier = 0.3f;
        }
    }
}
