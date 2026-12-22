using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5646

using Assets.Scripts.Actors;
using Assets.Scripts.Inventory.Stats;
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

    public partial class ItemGrandmasSecretTonic : ItemBase
    {
        [global::System.NonSerialized] public float critChanceTotal; // 0x30
        [global::System.NonSerialized] public float baseRadius; // 0x34
        [global::System.NonSerialized] public float radiusPerAmount; // 0x38
        [global::System.NonSerialized] public float maxRadius; // 0x3c
        [global::System.NonSerialized] public float radius; // 0x40
        [global::System.NonSerialized] public float damageSpreadMultiplier; // 0x44
        [global::System.NonSerialized] public float procChance; // 0x48
        [global::System.NonSerialized] public DamageContainer procDc; // 0x50
        [global::System.NonSerialized] public string damageSource; // 0x58
        [global::System.NonSerialized] public Dictionary<Collider, float> numTimesEnemiesHit; // 0x60
        [global::System.NonSerialized] public float totalDamage; // 0x68
        [global::System.NonSerialized] public List<Collider> _tmpKeys; // 0x70
        [global::System.NonSerialized] public int maxProcsPerTick; // 0x78
        [global::System.NonSerialized] public int numProcsThisTick; // 0x7c
        // RVA: 0x45C5E0 VA: 0x18045C5E0 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            float real6;
            int num1 = this.amount;
            float real1 = this.radiusPerAmount;
            float real2 = this.baseRadius;
            float real3 = PlayerStats.GetStat(EStat.SizeMultiplier);
            float real4 = (float)(num1) * real1 + real2;
            float real5 = real3 * (real4);
            if ((1.0f > real5) == true)
            {
                this.radius = 1.0f;
            }
            else if (((real5) > (this.maxRadius)) == false)
            {
                this.radius = real5;
                real6 = this.maxRadius;
            }
            else
            {
                this.radius = this.maxRadius;
                real6 = this.maxRadius;
            }
        }
        // RVA: 0x45C890 VA: 0x18045C890
        public ItemGrandmasSecretTonic(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.critChanceTotal = 0.02f;
            this.baseRadius = 3.0f;
            this.radiusPerAmount = 1.0f;
            this.maxRadius = 8.0f;
            this.damageSpreadMultiplier = 0.5f;
            this.procChance = 0.5f;
            DamageContainer damageContainer1 = new DamageContainer(0f, "");
            this.procDc = damageContainer1;
            Type type1 = typeof(EItem);
            string text1 = (EItem.GrandmasSecretTonic).ToString();
            this.damageSource = text1;
            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
            int num3 = EnemyManager.maxNumEnemiesPooled;
            Dictionary<Collider, float> dictionary21 = new Dictionary<Collider, float>(num3);
            this.numTimesEnemiesHit = dictionary21;
            int num4 = EnemyManager.maxNumEnemiesPooled;
            List<Collider> list11 = new List<Collider>(num4);
            this._tmpKeys = list11;
            this.maxProcsPerTick = 100;
        }
        // RVA: 0x45BEC0 VA: 0x18045BEC0 Slot: 4
        public override void Init()
        {
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 == null)
            {
                throw new NullReferenceException();
            }
            statModifier1.modifyType = EStatModifyType.Flat;
            statModifier1.stat = EStat.CritChance;
            statModifier1.modification = this.critChanceTotal;
            this.SetStat(statModifier1); return;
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
        // RVA: 0x45C670 VA: 0x18045C670 Slot: 9
        public override void ProcOnHitEffects(DamageContainer dc)
        {
            unsafe
            {
                int num1 = this.maxProcsPerTick;
                UnityEngine.Collider[] num2 = default;
                float num3 = default;
                if (this.numProcsThisTick >= num1)
                {
                    return;
                }
                if (dc != null)
                {
                    if (!dc.crit)
                    {
                        return;
                    }
                    if (!(ItemUtility.TryProc(this.procChance, dc.procCoefficient)))
                    {
                        return;
                    }
                    this.numProcsThisTick += 1;
                    if (dc.enemy == null)
                    {
                        var obj5 = dc.enemy;
                    }
                    else
                    {
                        Vector3 vector31 = dc.enemy.GetCenterPosition();
                        float real1 = vector31.z;
                        float real2 = vector31.y;
                        float real3 = vector31.x;
                        float real4 = vector31.x;
                        float real5 = vector31.y;
                        float real6 = this.radius;
                        RuntimeHelpers.RunClassConstructor(typeof(EnemyTargeting).TypeHandle);
                        int num5 = EnemyTargeting.GetEnemiesInRadiusSafe(this, new Vector3 { x = real4, y = real5, z = real1 }, real6, out num2);
                        if (num5 <= 0)
                        {
                            return;
                        }
                        int num6 = 0;
                        while (num2 != null)
                        {
                            object obj12;
                            int num7 = num2.Length;
                            if (unchecked((uint)(num6)) >= unchecked((uint)(num7)))
                            {
                                throw new IndexOutOfRangeException();
                            }
                            if (this.numTimesEnemiesHit == null)
                            {
                                obj12 = this.numTimesEnemiesHit;
                                break;
                            }
                            if (!(this.numTimesEnemiesHit.TryGetValue(num2[num6], out num3)))
                            {
                                if (num2 == null)
                                {
                                    break;
                                }
                                int num8 = num2.Length;
                                if (unchecked((uint)(num6)) >= unchecked((uint)(num8)))
                                {
                                    throw new IndexOutOfRangeException();
                                }
                                if (this.numTimesEnemiesHit == null)
                                {
                                    obj12 = this.numTimesEnemiesHit;
                                    break;
                                }
                                this.numTimesEnemiesHit[num2[num6]] = 0f;
                            }
                            if (num2 == null)
                            {
                                break;
                            }
                            int num9 = num2.Length;
                            if (unchecked((uint)(num6)) >= unchecked((uint)(num9)))
                            {
                                throw new IndexOutOfRangeException();
                            }
                            if (this.numTimesEnemiesHit == null)
                            {
                                obj12 = this.numTimesEnemiesHit;
                                break;
                            }
                            this.numTimesEnemiesHit[num2[num6]] = num3 + dc.damage;
                            if (!(num6 + 1 < num5))
                            {
                                return;
                            }
                            num6 += 1;
                        }
                    }
                }
                throw new NullReferenceException();
                L_18045c872:
                throw new IndexOutOfRangeException();
            }
        }
        // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 10
        public override bool HasOnHitEffectProc()
        {
            return true;
        }
        // RVA: 0x45BF40 VA: 0x18045BF40 Slot: 12
        public override void LateFixedUpdate()
        {
            this.totalDamage = 0f;
            this._tmpKeys.Clear();
            foreach (Collider key in this.numTimesEnemiesHit.Keys)
            {
                this._tmpKeys.Add(key);
            }
            foreach (Collider collider in this._tmpKeys)
            {
                if (!EnemyManager.Instance.GetEnemy(collider, out Enemy enemy)) continue;
                if (enemy == null) continue;
                if (enemy.gameObject == null) continue;
                float hits = this.numTimesEnemiesHit[collider];
                this.procDc.Reuse(0f, this.damageSource);
                this.procDc.damage = hits * this.damageSpreadMultiplier;
                this.procDc.enemy = enemy;
                enemy.DamageFromPlayerOther(this.procDc);
                this.totalDamage = this.procDc.damage + this.totalDamage;
                GameObject fx = PoolManager.Instance.grandmaTonicPool.Get();
                if (fx != null)
                {
                    fx.transform.position = enemy.GetCenterPosition() + VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere) * 0.5f;
                    fx.SetActive(true);
                }
            }
            this.numTimesEnemiesHit.Clear();
        }
        // RVA: 0x45C880 VA: 0x18045C880 Slot: 7
        public override void Tick()
        {
            this.numProcsThisTick = 0;
        }
        // RVA: 0x45BD80 VA: 0x18045BD80 Slot: 13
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
            float real3 = this.damageSpreadMultiplier * 100.0f;
            object obj6 = (object)(real3);
            string text2 = string.Format("{0}%", obj6);
            dictionary21.Add("value2", text2);
            return dictionary21;
        }
    }
}
