// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5772

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using System;

using static __RawAddr;

namespace Assets.Scripts.Game.Combat.EnemyDebuffs
{

    public partial class DebuffEcho : EnemyDebuff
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
        // RVA: 0x4A6CE0 VA: 0x1804A6CE0 Slot: 8
        public override EDebuff GetDebuffType()
        {
            return unchecked((EDebuff)(16));
        }
        // RVA: 0x4A6CF0 VA: 0x1804A6CF0 Slot: 9
        public override void OnRemove(bool fromDeath)
        {
            unsafe
            {
                if (this.enemy == null)
                {
                    throw new NullReferenceException();
                }
                if ((0f >= this.enemy.echoDamage) == true)
                {
                    Enemy enemy1 = this.enemy;
                }
                else
                {
                    Type type1 = typeof(EDebuff);
                    Enemy enemy2 = this.enemy;
                    string text1 = (EDebuff.Echo).ToString();
                    DamageContainer damageContainer1 = (global::Assets.Scripts.Actors.DamageContainer)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::Assets.Scripts.Actors.DamageContainer));
                    damageContainer1.damageSource = text1;
                    damageContainer1.procCoefficient = 0.0f;
                    damageContainer1.direction.x = default;
                    damageContainer1.direction.y = default;
                    { damageContainer1.direction.z = default; damageContainer1.damage = default; }
                    damageContainer1.crit = false;
                    damageContainer1.knockback = 0.0f;
                    damageContainer1.enemy = null;
                    damageContainer1.damageEffect = EDamageEffect.None;
                    damageContainer1.element = EElement.Neutral;
                    damageContainer1.damageBlockedByArmor = 0;
                    damageContainer1.isExecute = false;
                    damageContainer1.canProcJoe = false;
                    damageContainer1.damage = enemy2.echoDamage;
                    damageContainer1.damageEffect = EDamageEffect.Echo;
                    damageContainer1.enemy = enemy2;
                    enemy2.DamageFromPlayerWeapon(damageContainer1);
                    enemy2.echoDamage = 0.0f;
                }
                return;
            }
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 12
        public override void OnResetState()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 10
        public override void OnAdded()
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
        public DebuffEcho() : base()
        {
        }
    }
}
