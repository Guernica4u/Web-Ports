// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5776

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Menu.Shop;
using System;
using System.Runtime.CompilerServices;

using static __RawAddr;

namespace Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations
{

    public partial class DebuffPoison : EnemyDebuff
    {
        public static int numPoisonedEnemies; // static @0x0
        [global::System.NonSerialized] public int stacks; // 0x20
        public static string poisonDamageSource; // static @0x8
        // RVA: 0x4A82C0 VA: 0x1804A82C0
        public float GetDamageForHpBar()
        {
            int num1 = this.stacks;
            RuntimeHelpers.RunClassConstructor(typeof(DebuffPoison).TypeHandle);
            float real1 = PlayerStats.GetStat(EStat.DamageMultiplier);
            float real2 = PlayerStats.GetStat(EStat.PoisonDamageMultiplier);
            float real3 = (float)(num1);
            float real4 = real2 * ((float)(num1) * real1);
            return (float)(this.__field_ticksLeft) * (real3 > real4 ? real3 : real4);
        }
        // RVA: 0x4A83C0 VA: 0x1804A83C0 Slot: 7
        public override void MyTick()
        {
            unsafe
            {
                Enemy enemy1 = this.enemy;
                RuntimeHelpers.RunClassConstructor(typeof(DebuffPoison).TypeHandle);
                string text1 = DebuffPoison.poisonDamageSource;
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
                int num1 = this.stacks;
                float real1 = PlayerStats.GetStat(EStat.DamageMultiplier);
                float real2 = PlayerStats.GetStat(EStat.PoisonDamageMultiplier);
                float real3 = (float)(num1);
                float real4 = (float)(num1) * real1;
                float real5 = real2 * (real4);
                damageContainer1.damage = (real3 > real5 ? real3 : real5);
                Enemy enemy2 = this.enemy;
                damageContainer1.enemy = enemy2;
                damageContainer1.damageEffect = EDamageEffect.Poison;
                if (enemy1 == null)
                {
                    throw new NullReferenceException();
                }
                enemy1.DamageFromPlayerOther(damageContainer1); return;
            }
        }
        // RVA: 0x4A8370 VA: 0x1804A8370
        public static float GetPoisonDamagePerTick(int stacks)
        {
            float real1 = PlayerStats.GetStat(EStat.DamageMultiplier);
            float real2 = PlayerStats.GetStat(EStat.PoisonDamageMultiplier);
            return real2 * ((float)(stacks) * real1);
        }
        // RVA: 0x383BD0 VA: 0x180383BD0 Slot: 8
        public override EDebuff GetDebuffType()
        {
            return unchecked((EDebuff)(1));
        }
        // RVA: 0x4A8570 VA: 0x1804A8570 Slot: 9
        public override void OnRemove(bool fromDeath)
        {
            RuntimeHelpers.RunClassConstructor(typeof(DebuffPoison).TypeHandle);
            DebuffPoison.numPoisonedEnemies -= 1;
        }
        // RVA: 0x4A8510 VA: 0x1804A8510 Slot: 10
        public override void OnAdded()
        {
            RuntimeHelpers.RunClassConstructor(typeof(DebuffPoison).TypeHandle);
            DebuffPoison.numPoisonedEnemies += 1;
        }
        // RVA: 0x4A85D0 VA: 0x1804A85D0 Slot: 12
        public override void OnResetState()
        {
            this.stacks = 0;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 11
        public override void OnRefresh()
        {
        }
        // RVA: 0x4A82B0 VA: 0x1804A82B0 Slot: 5
        public override void AddStacks(int numStacks)
        {
            this.stacks = this.stacks + numStacks;
        }
        // RVA: 0x38CFE0 VA: 0x18038CFE0 Slot: 6
        public override int GetStacks()
        {
            return this.stacks;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public DebuffPoison() : base()
        {
        }
        // RVA: 0x4A85E0 VA: 0x1804A85E0
        static DebuffPoison()
        {
            Type type1 = typeof(EDebuff);
            string text1 = (EDebuff.Poison).ToString();
            DebuffPoison.poisonDamageSource = text1;
        }
    }
}
