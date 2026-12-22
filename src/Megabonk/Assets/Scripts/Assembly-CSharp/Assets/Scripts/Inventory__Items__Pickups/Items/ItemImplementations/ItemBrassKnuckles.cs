// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5614

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using System;
using System.Collections.Generic;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemBrassKnuckles : ItemBase
    {
        [global::System.NonSerialized] public float damagePerAmount; // 0x30
        [global::System.NonSerialized] public float flatValue; // 0x34
        [global::System.NonSerialized] public float radius; // 0x38
        [global::System.NonSerialized] public float baseRadius; // 0x3c
        [global::System.NonSerialized] public float radiusAddPerAmount; // 0x40
        // RVA: 0x43C2B0 VA: 0x18043C2B0 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            float real1 = (float)(this.amount) * this.radiusAddPerAmount + this.baseRadius;
            this.radius = real1;
            this.flatValue = (float)(this.amount) * this.damagePerAmount;
        }
        // RVA: 0x43C2E0 VA: 0x18043C2E0 Slot: 8
        public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
        {
            if (dc != null)
            {
                Enemy enemy1;
                object obj2;
                if (dc.enemy == null)
                {
                    enemy1 = dc.enemy;
                }
                else if (dc.enemy.enemyMovement == null)
                {
                    enemy1 = dc.enemy;
                    obj2 = dc.enemy.enemyMovement;
                }
                else
                {
                    float real1 = dc.enemy.enemyMovement.distanceToTarget;
                    if ((real1 > this.radius) == true)
                    {
                        return;
                    }
                    if (itemAttackModifier == null)
                    {
                        enemy1 = dc.enemy;
                        obj2 = dc.enemy.enemyMovement;
                    }
                    else
                    {
                        itemAttackModifier.hasModifications = true;
                        float real2 = this.flatValue + itemAttackModifier.__field_baseValue;
                        itemAttackModifier.__field_baseValue = real2;
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 11
        public override bool HasPreAttackProc()
        {
            return true;
        }
        // RVA: 0x43C330 VA: 0x18043C330
        public ItemBrassKnuckles(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.damagePerAmount = 0.25f;
            this.baseRadius = 8.0f;
            this.radiusAddPerAmount = 2.0f;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 4
        public override void Init()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        public override void Cleanup()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
        public override void Tick()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 9
        public override void ProcOnHitEffects(DamageContainer dc)
        {
        }
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 10
        public override bool HasOnHitEffectProc()
        {
            return false;
        }
        // RVA: 0x43C1D0 VA: 0x18043C1D0 Slot: 13
        public override Dictionary<string, object> GetLocalizationKeys()
        {
            Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
            float real1 = this.damagePerAmount * 100.0f;
            object obj4 = (object)(real1);
            string text1 = string.Format("+{0}%", obj4);
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            dictionary21.Add("value1", text1);
            return dictionary21;
        }
    }
}
