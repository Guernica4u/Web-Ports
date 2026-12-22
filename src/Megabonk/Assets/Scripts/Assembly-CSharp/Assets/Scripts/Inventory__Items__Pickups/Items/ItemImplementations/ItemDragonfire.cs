using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5627

using Assets.Scripts.Actors;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Pool;
using Utility;

using static __SharedBodyStubs;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemDragonfire : ItemBase
    {
        public float procChancePerAmount; // 0x30
        [global::System.NonSerialized] public float procChance; // 0x34
        [global::System.NonSerialized] public float burnChancePerAmount; // 0x38
        [global::System.NonSerialized] public float burnChance; // 0x3c
        [global::System.NonSerialized] public string damageSource; // 0x40
        // RVA: 0x454C20 VA: 0x180454C20 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            float real1 = StatScaling.HyperbolicScaling((float)(this.amount) * this.procChancePerAmount, 1.0f, 0.5f);
            this.procChance = real1;
            float real2 = StatScaling.HyperbolicScaling((float)(this.amount) * this.burnChancePerAmount, 1.0f, 0.5f);
            this.burnChance = real2;
        }
        // RVA: 0x454C90 VA: 0x180454C90 Slot: 9
        public override void ProcOnHitEffects(DamageContainer dc)
        {
            if (dc == null) throw new NullReferenceException();
            if (dc.element == EElement.Fire)
            {
                if (ItemUtility.TryProc(dc.procCoefficient, this.burnChance))
                {
                    dc.enemy.AddDebuff(EDebuff.Burn, dc, 3f, 1);
                }
            }
            if (!ItemUtility.TryProc(dc.procCoefficient, this.procChance)) return;
            GameObject fx = PoolManager.Instance.firefieldPool.Get();
            if (fx == null) return;
            fx.transform.position = RaycastUtility.RayToGround(dc.enemy.GetCenterPosition(), 9999f);
            float radius = Mathf.Clamp(PlayerStats.GetStat(EStat.SizeMultiplier) * 6f, 1f, 12f);
            float duration = Mathf.Clamp(PlayerStats.GetStat(EStat.DurationMultiplier) + PlayerStats.GetStat(EStat.DurationMultiplier), 1f, 3f);
            Firefield firefield = fx.GetComponent<Firefield>();
            Vector3 pos = dc.enemy.GetCenterPosition() + VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere) * 0.5f;
            Vector3 feet = dc.enemy.GetFeetPosition();
            firefield.Set(pos, feet, radius, duration, dc.damage, null, this.damageSource);
        }
        // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 10
        public override bool HasOnHitEffectProc()
        {
            return true;
        }
        // RVA: 0x4550B0 VA: 0x1804550B0
        public void TryProcBurn(DamageContainer dc, float overrideProcCoefficient = -1.0f)
        {
            float real1;
            object obj1;
            if (float.IsNaN(overrideProcCoefficient))
            {
                real1 = overrideProcCoefficient;
                if (!(ItemUtility.TryProc(real1, this.burnChance)))
                {
                    return;
                }
                if (dc != null)
                {
                    if (dc.enemy == null)
                    {
                        obj1 = dc.enemy;
                    }
                    else
                    {
                        dc.enemy.AddDebuff(EDebuff.Burn, dc, 3.0f, 1);
                        return;
                    }
                }
            }
            else if (!(overrideProcCoefficient == -1.0f || float.IsNaN(overrideProcCoefficient)))
            {
                real1 = overrideProcCoefficient;
                if (!(ItemUtility.TryProc(real1, this.burnChance)))
                {
                    return;
                }
                if (dc != null)
                {
                    if (dc.enemy == null)
                    {
                        obj1 = dc.enemy;
                    }
                    else
                    {
                        dc.enemy.AddDebuff(EDebuff.Burn, dc, 3.0f, 1);
                        return;
                    }
                }
            }
            else if (dc == null)
            {
            }
            else
            {
                real1 = dc.procCoefficient;
                if (!(ItemUtility.TryProc(real1, this.burnChance)))
                {
                    return;
                }
                if (dc != null)
                {
                    if (dc.enemy == null)
                    {
                        obj1 = dc.enemy;
                    }
                    else
                    {
                        dc.enemy.AddDebuff(EDebuff.Burn, dc, 3.0f, 1);
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x455130 VA: 0x180455130
        public ItemDragonfire(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.procChancePerAmount = 0.15f;
            this.burnChancePerAmount = 0.15f;
            Type type1 = typeof(EItem);
            string text1 = (EItem.Dragonfire).ToString();
            this.damageSource = text1;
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
        // RVA: 0x454B40 VA: 0x180454B40 Slot: 13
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
