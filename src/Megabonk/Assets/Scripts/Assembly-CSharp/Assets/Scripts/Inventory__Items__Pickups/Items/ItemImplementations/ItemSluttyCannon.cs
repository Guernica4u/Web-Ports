using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5673

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Objects.Pooling;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Pool;

using static __SharedBodyStubs;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemSluttyCannon : ItemBase
    {
        [global::System.NonSerialized] public float procChance; // 0x30
        public float procChancePerAmount; // 0x34
        public float damageRatio; // 0x38
        public float damageRatioPerAmount; // 0x3c
        [global::System.NonSerialized] public string damageSource; // 0x40
        [global::System.NonSerialized] public Dictionary<GameObject, Rocket> rocketLookup; // 0x48
        [global::System.NonSerialized] public int maxProcsPerTick; // 0x50
        [global::System.NonSerialized] public int numProcsThisTick; // 0x54
        // RVA: 0x464680 VA: 0x180464680 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            float real1 = StatScaling.HyperbolicScaling((float)(this.amount) * this.procChancePerAmount, 1.0f, 0.5f);
            this.procChance = real1;
            if ((real1 > 0.6f) != false)
            {
                this.procChance = 0.6f;
            }
            float real2 = (float)(this.amount) * this.damageRatioPerAmount + 1.0f;
            this.damageRatio = real2;
        }
        // RVA: 0x4646F0 VA: 0x1804646F0 Slot: 9
        public override void ProcOnHitEffects(DamageContainer dc)
        {
            if (this.numProcsThisTick >= this.maxProcsPerTick) return;
            if (dc == null) throw new NullReferenceException();
            if (!ItemUtility.TryProc(dc.procCoefficient, this.procChance)) return;
            this.numProcsThisTick++;
            GameObject rocketObject = PoolManager.Instance.rocketPool.Get();
            if (rocketObject == null) return;
            if (!this.rocketLookup.ContainsKey(rocketObject))
            {
                Rocket rocket = rocketObject.GetComponent<Rocket>();
                this.rocketLookup.Add(rocketObject, rocket);
            }
            Rocket rocket2 = this.rocketLookup[rocketObject];
            Vector3 pos = MyPlayer.Instance.transform.position + Vector3.up;
            rocket2.Set(pos, this.damageRatio * dc.damage, 0f, null, true, this.damageSource);
        }
        // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 10
        public override bool HasOnHitEffectProc()
        {
            return true;
        }
        // RVA: 0x4649E0 VA: 0x1804649E0 Slot: 7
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
        // RVA: 0x4649F0 VA: 0x1804649F0
        public ItemSluttyCannon(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.procChancePerAmount = 0.2f;
            this.damageRatio = 1.0f;
            this.damageRatioPerAmount = 0.4f;
            Type type1 = typeof(EItem);
            string text1 = (EItem.SluttyCannon).ToString();
            this.damageSource = text1;
            Dictionary<GameObject, Rocket> dictionary21 = new Dictionary<GameObject, Rocket>(200);
            this.rocketLookup = dictionary21;
            this.maxProcsPerTick = 4;
        }
        // RVA: 0x4645A0 VA: 0x1804645A0 Slot: 13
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
