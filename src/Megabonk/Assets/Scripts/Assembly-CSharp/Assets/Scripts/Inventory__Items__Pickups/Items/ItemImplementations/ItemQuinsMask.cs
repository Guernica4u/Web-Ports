using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5667

using Assets.Scripts.Actors;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Pool;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemQuinsMask : ItemBase
    {
        [global::System.NonSerialized] public float thornsPerAmount; // 0x30
        [global::System.NonSerialized] public float baseRadius; // 0x34
        [global::System.NonSerialized] public float radiusPerAmount; // 0x38
        [global::System.NonSerialized] public float maxRadius; // 0x3c
        [global::System.NonSerialized] public float radius; // 0x40
        [global::System.NonSerialized] public float damageSpreadMultiplier; // 0x44
        [global::System.NonSerialized] public float procChance; // 0x48
        [global::System.NonSerialized] public HashSet<string> damageSources; // 0x50
        [global::System.NonSerialized] public DamageContainer procDc; // 0x58
        public static string damageSource; // static @0x0
        [global::System.NonSerialized] public string aegisDamageSource; // 0x60
        [global::System.NonSerialized] public int maxProcsPerTick; // 0x68
        [global::System.NonSerialized] public int numProcsThisTick; // 0x6c
        // RVA: 0x4630B0 VA: 0x1804630B0 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            float real6;
            float real7;
            int num1 = this.amount;
            float real1 = this.radiusPerAmount;
            float real2 = this.baseRadius;
            float real3 = PlayerStats.GetStat(EStat.SizeMultiplier);
            float real4 = (float)(num1) * real1 + real2;
            float real5 = real3 * (real4);
            if ((1.0f > real5) == true)
            {
                real6 = 1.0f;
            }
            else if (((real5) > (this.maxRadius)) == false)
            {
                real6 = real5;
                real7 = this.maxRadius;
            }
            else
            {
                real6 = this.maxRadius;
                real7 = this.maxRadius;
            }
            this.radius = real6;
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 == null)
            {
                throw new NullReferenceException();
            }
            statModifier1.modifyType = EStatModifyType.Flat;
            statModifier1.stat = EStat.Thorns;
            float real8 = (float)(this.amount) * this.thornsPerAmount;
            statModifier1.modification = real8;
            this.SetStat(statModifier1); return;
        }
        // RVA: 0x4636A0 VA: 0x1804636A0
        public ItemQuinsMask(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.thornsPerAmount = 20.0f;
            this.baseRadius = 5.0f;
            this.radiusPerAmount = 1.0f;
            this.maxRadius = 10.0f;
            this.damageSpreadMultiplier = 0.5f;
            this.procChance = 0.5f;
            DamageContainer damageContainer1 = new DamageContainer(0f, "");
            this.procDc = damageContainer1;
            this.maxProcsPerTick = 100;
        }
        // RVA: 0x462EB0 VA: 0x180462EB0 Slot: 4
        public override void Init()
        {
            DataManager dataManager1 = DataManager.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(dataManager1 != null))
            {
                HashSet<string> hashSet11 = new HashSet<string>();
                RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
                if (hashSet11 != null)
                {
                    bool flag2 = hashSet11.Add(PlayerHealth.thornsDamageSource);
                    RuntimeHelpers.RunClassConstructor(typeof(ItemCactus).TypeHandle);
                    bool flag3 = hashSet11.Add(ItemCactus.damageSource);
                    bool flag4 = hashSet11.Add(this.aegisDamageSource);
                    RuntimeHelpers.RunClassConstructor(typeof(ItemElectricPlug).TypeHandle);
                    bool flag5 = hashSet11.Add(ItemElectricPlug.damageSource);
                    this.damageSources = hashSet11;
                    return;
                }
            }
            else if (DataManager.Instance == null)
            {
                DataManager dataManager2 = DataManager.Instance;
            }
            else
            {
                WeaponData weaponData1 = DataManager.Instance.GetWeapon(EWeapon.Aegis);
                if (weaponData1 != null)
                {
                    string text1 = weaponData1.__field_damageSourceName;
                    this.aegisDamageSource = text1;
                    HashSet<string> hashSet12 = new HashSet<string>();
                    RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
                    if (hashSet12 != null)
                    {
                        bool flag6 = hashSet12.Add(PlayerHealth.thornsDamageSource);
                        RuntimeHelpers.RunClassConstructor(typeof(ItemCactus).TypeHandle);
                        bool flag7 = hashSet12.Add(ItemCactus.damageSource);
                        bool flag8 = hashSet12.Add(this.aegisDamageSource);
                        RuntimeHelpers.RunClassConstructor(typeof(ItemElectricPlug).TypeHandle);
                        bool flag9 = hashSet12.Add(ItemElectricPlug.damageSource);
                        this.damageSources = hashSet12;
                        return;
                    }
                }
            }
            throw new NullReferenceException();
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
        // RVA: 0x4631A0 VA: 0x1804631A0 Slot: 9
        public override void ProcOnHitEffects(DamageContainer dc)
        {
            if (this.numProcsThisTick >= this.maxProcsPerTick) return;
            if (dc == null) throw new NullReferenceException();
            if (this.damageSources == null) throw new NullReferenceException();
            if (!this.damageSources.Contains(dc.damageSource)) return;
            if (!ItemUtility.TryProc(dc.procCoefficient, this.procChance)) return;
            this.numProcsThisTick++;
            Vector3 center = dc.enemy.GetCenterPosition();
            int num = EnemyTargeting.GetEnemiesInRadiusSafe(this, center, this.radius, out Collider[] colliders);
            for (int i = 0; i < num; i++)
            {
                if (!EnemyManager.Instance.GetEnemy(colliders[i], out Enemy enemy)) continue;
                if (enemy == null) continue;
                if (enemy.IsDead()) continue;
                this.procDc.Reuse(0f, ItemQuinsMask.damageSource);
                this.procDc.damage = this.damageSpreadMultiplier * dc.damage;
                this.procDc.enemy = enemy;
                enemy.DamageFromPlayerOther(this.procDc);
            }
            GameObject fx = PoolManager.Instance.quinMaskPool.Get();
            if (fx == null) return;
            fx.transform.position = dc.enemy.GetCenterPosition() + VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere) * 0.5f;
            fx.SetActive(true);
        }
        // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 10
        public override bool HasOnHitEffectProc()
        {
            return true;
        }
        // RVA: 0x43B790 VA: 0x18043B790 Slot: 7
        public override void Tick()
        {
            this.numProcsThisTick = 0;
        }
        // RVA: 0x462DD0 VA: 0x180462DD0 Slot: 13
        public override Dictionary<string, object> GetLocalizationKeys()
        {
            Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
            float real1 = this.procChance * 100.0f;
            object obj4 = (object)(real1);
            string text1 = string.Format("{0}%", obj4);
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            dictionary21.Add("value1", text1);
            return dictionary21;
        }
        // RVA: 0x463610 VA: 0x180463610
        static ItemQuinsMask()
        {
            Type type1 = typeof(EItem);
            string text1 = (EItem.QuinsMask).ToString();
            ItemQuinsMask.damageSource = text1;
        }
    }
}
