// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5649

using Assets.Scripts.Actors;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using System;
using System.Collections.Generic;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemIceCrystal : ItemBase
    {
        [global::System.NonSerialized] public float freezeTime; // 0x30
        public float procChancePerAmount; // 0x34
        [global::System.NonSerialized] public float procChance; // 0x38
        // RVA: 0x45DA70 VA: 0x18045DA70
        public ItemIceCrystal(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.procChancePerAmount = 0.075f;
        }
        // RVA: 0x45D980 VA: 0x18045D980 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            float real3;
            float real1 = StatScaling.HyperbolicScaling((float)(this.amount) * this.procChancePerAmount, 1.0f, 0.75f);
            this.procChance = real1;
            float real2 = (float)(this.amount) * 0.1f + 2.5f;
            if ((0f > real2) == true)
            {
                real3 = 0f;
            }
            else if ((real2 > 6.0f) == true)
            {
                real3 = 6.0f;
            }
            else
            {
                this.freezeTime = real2;
                return;
            }
            this.freezeTime = real3;
        }
        // RVA: 0x45DA00 VA: 0x18045DA00 Slot: 9
        public override void ProcOnHitEffects(DamageContainer dc)
        {
            if (dc != null)
            {
                if (!(ItemUtility.TryProc(dc.procCoefficient, this.procChance)))
                {
                    return;
                }
                if (dc.enemy == null)
                {
                    var obj3 = dc.enemy;
                }
                else
                {
                    dc.enemy.AddDebuff(EDebuff.Freeze, dc, this.freezeTime, 1);
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 10
        public override bool HasOnHitEffectProc()
        {
            return true;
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
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 8
        public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
        {
        }
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 11
        public override bool HasPreAttackProc()
        {
            return false;
        }
        // RVA: 0x45D8A0 VA: 0x18045D8A0 Slot: 13
        public override Dictionary<string, object> GetLocalizationKeys()
        {
            Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
            float real1 = this.procChancePerAmount * 100.0f;
            object obj4 = (object)(real1);
            string text1 = string.Format("{0}%", obj4);
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            dictionary21.Add("value1", text1);
            return dictionary21;
        }
    }
}
