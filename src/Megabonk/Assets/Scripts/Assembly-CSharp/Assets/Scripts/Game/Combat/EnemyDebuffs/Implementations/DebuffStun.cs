// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5777

using Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using System;

namespace Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations
{

    public partial class DebuffStun : EnemyDebuff
    {
        // RVA: 0x384720 VA: 0x180384720 Slot: 6
        public override int GetStacks()
        {
            return 0;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
        public override void MyTick()
        {
        }
        // RVA: 0x47F330 VA: 0x18047F330 Slot: 8
        public override EDebuff GetDebuffType()
        {
            return unchecked((EDebuff)(8));
        }
        // RVA: 0x4A8670 VA: 0x1804A8670 Slot: 10
        public override void OnAdded()
        {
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
        // RVA: 0x4A8670 VA: 0x1804A8670 Slot: 9
        public override void OnRemove(bool fromDeath)
        {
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
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 11
        public override void OnRefresh()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 12
        public override void OnResetState()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        public override void AddStacks(int numStacks)
        {
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public DebuffStun() : base()
        {
        }
    }
}
