// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5684

using Assets.Scripts.Actors;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using System;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemWeebHeadset : ItemBase
    {
        public float charmChancePerAmount; // 0x30
        [global::System.NonSerialized] public float durationPerAmount; // 0x34
        [global::System.NonSerialized] public float charmDuration; // 0x38
        [global::System.NonSerialized] public float charmChance; // 0x3c
        [global::System.NonSerialized] public int maxProcsPerTick; // 0x40
        [global::System.NonSerialized] public int numProcsThisTick; // 0x44
        // RVA: 0x468D70 VA: 0x180468D70
        public ItemWeebHeadset(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.charmChancePerAmount = 0.02f;
            this.durationPerAmount = 1.5f;
            this.maxProcsPerTick = 100;
        }
        // RVA: 0x468C60 VA: 0x180468C60 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            this.charmDuration = (float)(this.amount) * this.durationPerAmount + 5.0f;
            float real1 = StatScaling.HyperbolicScaling((float)(this.amount) * this.charmChancePerAmount, 0.1f, 4.0f);
            this.charmChance = real1;
            if ((0.02f > real1) != false)
            {
                this.charmChance = 0.02f;
            }
        }
        // RVA: 0x468CD0 VA: 0x180468CD0 Slot: 9
        public override void ProcOnHitEffects(DamageContainer dc)
        {
            if (dc != null)
            {
                object obj3;
                if (dc.enemy == null)
                {
                    obj3 = dc.enemy;
                }
                else
                {
                    if (dc.enemy.IsDead())
                    {
                        return;
                    }
                    if (dc.enemy == null)
                    {
                        obj3 = dc.enemy;
                    }
                    else
                    {
                        if (dc.enemy.HasDebuff(EDebuff.Charm))
                        {
                            return;
                        }
                        int num1 = this.maxProcsPerTick;
                        if (this.numProcsThisTick >= num1)
                        {
                            return;
                        }
                        if (!(ItemUtility.TryProc(dc.procCoefficient, this.charmChance)))
                        {
                            return;
                        }
                        if (dc.enemy == null)
                        {
                            obj3 = dc.enemy;
                        }
                        else
                        {
                            dc.enemy.Charm(dc, this.charmDuration);
                            this.numProcsThisTick += 1;
                            return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 10
        public override bool HasOnHitEffectProc()
        {
            return true;
        }
        // RVA: 0x468D60 VA: 0x180468D60 Slot: 7
        public override void Tick()
        {
            this.numProcsThisTick = 0;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 4
        public override void Init()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        public override void Cleanup()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 8
        public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
        {
        }
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 11
        public override bool HasPreAttackProc()
        {
            return false;
        }
    }
}
