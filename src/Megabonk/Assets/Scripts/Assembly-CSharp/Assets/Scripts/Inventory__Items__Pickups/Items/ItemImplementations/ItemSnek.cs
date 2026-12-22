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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5674

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Objects.Pooling;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Pool;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemSnek : ItemBase
    {
        [global::System.NonSerialized] public float poisonChancePerAmount; // 0x30
        [global::System.NonSerialized] public float poisonBurstChancePerAmount; // 0x34
        [global::System.NonSerialized] public float poisonChanceTotal; // 0x38
        [global::System.NonSerialized] public float poisonBurstChanceTotal; // 0x3c
        public float damageRatio; // 0x40
        public float damageRatioPerAmount; // 0x44
        [global::System.NonSerialized] public int procsSinceLastTick; // 0x48
        [global::System.NonSerialized] public HashSet<Enemy> queuedExplosionEnemies; // 0x50
        [global::System.NonSerialized] public string damageSource; // 0x58
        [global::System.NonSerialized] public DamageContainer reuseDc; // 0x60
        // RVA: 0x464CB0 VA: 0x180464CB0 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            this.poisonChanceTotal = (float)(this.amount) * this.poisonChancePerAmount;
            this.poisonBurstChanceTotal = (float)(this.amount) * this.poisonBurstChancePerAmount;
            float real1 = (float)(this.amount) * this.damageRatioPerAmount + 0.5f;
            this.damageRatio = real1;
        }
        // RVA: 0x464CF0 VA: 0x180464CF0 Slot: 9
        public override void ProcOnHitEffects(DamageContainer dc)
        {
            if (this.poisonChanceTotal <= 0f) return;
            int count;
            if (this.poisonChancePerAmount > 0f) count = (int)Math.Floor(this.poisonChanceTotal);
            else count = 0;
            if (this.poisonChanceTotal - (float)count > 0f)
            {
                if (dc == null) throw new NullReferenceException();
                if (ItemUtility.TryProc(dc.procCoefficient, this.poisonChanceTotal - (float)count)) count++;
            }
            if (count <= 0) return;
            if (dc == null) throw new NullReferenceException();
            if (dc.enemy == null) throw new NullReferenceException();
            dc.enemy.AddDebuff(EDebuff.Poison, dc, 5f, count);
            if (!ItemUtility.TryProc(dc.procCoefficient, this.poisonBurstChanceTotal)) return;
            this.reuseDc.Reuse(0f, this.damageSource);
            this.reuseDc.damage = this.damageRatio * dc.damage;
            this.reuseDc.enemy = dc.enemy;
            dc.enemy.DamageFromPlayerOther(this.reuseDc);
            if (this.queuedExplosionEnemies == null) throw new NullReferenceException();
            this.queuedExplosionEnemies.Add(dc.enemy);
            GameObject fx = PoolManager.Instance.snekPool.Get();
            if (fx == null) return;
            fx.transform.position = dc.enemy.collider.transform.TransformPoint(MyPlayer.Instance.transform.position);
            Vector3 fxPos = fx.transform.position;
            Vector3 dir = VectorExtensions.XZVector(MyPlayer.Instance.transform.position - dc.enemy.transform.position).normalized;
            fx.transform.position = fxPos + Vector3.up * 3f + dir * 0.75f;
            fx.SetActive(true);
        }
        // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 10
        public override bool HasOnHitEffectProc()
        {
            return true;
        }
        // RVA: 0x465620 VA: 0x180465620
        public ItemSnek(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.poisonChancePerAmount = 4.0f;
            this.poisonBurstChancePerAmount = 0.05f;
            this.damageRatio = 0.4f;
            this.damageRatioPerAmount = 0.4f;
            HashSet<Enemy> hashSet11 = new HashSet<Enemy>();
            this.queuedExplosionEnemies = hashSet11;
            Type type1 = typeof(EItem);
            string text1 = (EItem.Snek).ToString();
            this.damageSource = text1;
            Type type2 = typeof(EItem);
            string text2 = (EItem.Snek).ToString();
            DamageContainer damageContainer1 = new DamageContainer(0f, text2);
            this.reuseDc = damageContainer1;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 4
        public override void Init()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        public override void Cleanup()
        {
        }
        // RVA: 0x465280 VA: 0x180465280 Slot: 7
        public override void Tick()
        {
            if (this.queuedExplosionEnemies == null) throw new NullReferenceException();
            if (this.queuedExplosionEnemies.Count <= 0) return;
            foreach (Enemy enemy in this.queuedExplosionEnemies)
            {
                if (enemy == null) continue;
                if (enemy.IsDeadOrDyingNextFrame()) continue;
                if (!enemy.HasDebuff(EDebuff.Poison)) continue;
                int stacks = enemy.debuffs[EDebuff.Poison].GetStacks();
                if (enemy.debuffsToAdd.ContainsKey(EDebuff.Poison))
                {
                    AddDebuffContainer container = enemy.debuffsToAdd[EDebuff.Poison];
                    stacks += container.stacks;
                    enemy.debuffsToAdd.Remove(EDebuff.Poison);
                }
                float damagePerTick = DebuffPoison.GetPoisonDamagePerTick(stacks);
                int ticksLeft = enemy.debuffs[EDebuff.Poison].__field_ticksLeft;
                enemy.RemoveDebuff(EDebuff.Poison, false);
                this.reuseDc.Reuse(0f, this.damageSource);
                this.reuseDc.damage = (float)ticksLeft * damagePerTick;
                this.reuseDc.damageEffect = EDamageEffect.Poison;
                enemy.DamageFromPlayerOther(this.reuseDc);
            }
            this.queuedExplosionEnemies.Clear();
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
        // RVA: 0x464AE0 VA: 0x180464AE0 Slot: 14
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                float real1 = this.poisonChancePerAmount;
                object obj6 = (object)(real1);
                string text1 = string.Format("+{0}", obj6);
                if (dictionary21 != null)
                {
                    dictionary21.Add("value1", text1);
                    float real3 = this.poisonBurstChancePerAmount * 100.0f;
                    object obj8 = (object)(real3);
                    string text2 = string.Format("{0}%", obj8);
                    dictionary21.Add("value2", text2);
                    object[] objectArray1 = new object[1];
                    if (objectArray1 != null)
                    {
                        var obj11 = dictionary21;
                        if (obj11 == null)
                        {
                            throw new System.ArrayTypeMismatchException();
                        }
                        if (unchecked((uint)(objectArray1.Length)) <= 0)
                        {
                            throw new IndexOutOfRangeException();
                        }
                        objectArray1[0x0] = dictionary21;
                        if (localizedString != null)
                        {
                            string text3 = localizedString.GetLocalizedString(objectArray1);
                            return text3;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
    }
}
