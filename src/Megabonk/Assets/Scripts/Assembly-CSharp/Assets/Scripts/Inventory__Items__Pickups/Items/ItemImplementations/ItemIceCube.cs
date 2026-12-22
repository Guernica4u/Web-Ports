using Assets.Scripts.Actors.Player;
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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5650

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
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

    public partial class ItemIceCube : ItemBase
    {
        public float procChancePerAmount; // 0x30
        [global::System.NonSerialized] public float procChance; // 0x34
        [global::System.NonSerialized] public float freezeChancePerAmount; // 0x38
        [global::System.NonSerialized] public float freezeChance; // 0x3c
        public float damageRatio; // 0x40
        public float damageRatioPerAmount; // 0x44
        [global::System.NonSerialized] public string damageSource; // 0x48
        [global::System.NonSerialized] public DamageContainer reuseDc; // 0x50
        public static Action A_FreezeEnemy; // static @0x0
        // RVA: 0x45E030 VA: 0x18045E030
        public ItemIceCube(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.procChancePerAmount = 0.2f;
            this.freezeChancePerAmount = 0.4f;
            this.damageRatio = 0.8f;
            this.damageRatioPerAmount = 0.4f;
            Type type1 = typeof(EItem);
            string text1 = (EItem.IceCube).ToString();
            this.damageSource = text1;
            Type type2 = typeof(EItem);
            string text2 = (EItem.IceCube).ToString();
            DamageContainer damageContainer1 = new DamageContainer(0f, text2);
            this.reuseDc = damageContainer1;
        }
        // RVA: 0x45DB60 VA: 0x18045DB60 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            float real1 = StatScaling.HyperbolicScaling((float)(this.amount) * this.procChancePerAmount, 1.0f, 0.5f);
            this.procChance = real1;
            float real2 = StatScaling.HyperbolicScaling((float)(this.amount) * this.freezeChancePerAmount, 1.0f, 0.6f);
            this.freezeChance = real2;
            float real3 = (float)(this.amount) * this.damageRatioPerAmount;
            this.damageRatio = real3;
        }
        // RVA: 0x45DBE0 VA: 0x18045DBE0 Slot: 9
        public override void ProcOnHitEffects(DamageContainer dc)
        {
            if (dc == null) throw new NullReferenceException();
            if (dc.element == EElement.Ice)
            {
                if (ItemUtility.TryProc(dc.procCoefficient, this.freezeChance))
                {
                    dc.enemy.AddDebuff(EDebuff.Freeze, dc, 3f, 1);
                    ItemIceCube.A_FreezeEnemy?.Invoke();
                }
            }
            if (!ItemUtility.TryProc(dc.procCoefficient, this.procChance)) return;
            GameObject fx = PoolManager.Instance.freezeFxPool.Get();
            if (fx != null)
            {
                fx.transform.position = dc.enemy.GetCenterPosition() + VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere) * 0.5f;
            }
            this.reuseDc.damage = this.damageRatio * dc.damage;
            this.reuseDc.enemy = dc.enemy;
            this.reuseDc.element = EElement.Ice;
            dc.enemy.DamageFromPlayerOther(this.reuseDc);
            DamageContainer reuseDc = this.reuseDc;
            if (!ItemUtility.TryProc(1f, this.freezeChance)) return;
            reuseDc.enemy.AddDebuff(EDebuff.Freeze, reuseDc, 3f, 1);
            ItemIceCube.A_FreezeEnemy?.Invoke();
        }
        // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 10
        public override bool HasOnHitEffectProc()
        {
            return true;
        }
        // RVA: 0x45DF60 VA: 0x18045DF60
        public void TryProcFreeze(DamageContainer dc, float overrideProcCoefficient = -1.0f)
        {
            unsafe
            {
                float real1;
                object obj5;
                if (float.IsNaN(overrideProcCoefficient))
                {
                    real1 = overrideProcCoefficient;
                    if (!(ItemUtility.TryProc(real1, this.freezeChance)))
                    {
                        return;
                    }
                    if (dc != null)
                    {
                        if (dc.enemy == null)
                        {
                            obj5 = dc.enemy;
                        }
                        else
                        {
                            dc.enemy.AddDebuff(EDebuff.Freeze, dc, 3.0f, 1);
                            Action action1 = ItemIceCube.A_FreezeEnemy;
                            if (action1 == null)
                            {
                                return;
                            }
                            action1.Invoke();
                            return;
                        }
                    }
                }
                else if (!(overrideProcCoefficient == -1.0f || float.IsNaN(overrideProcCoefficient)))
                {
                    real1 = overrideProcCoefficient;
                    if (!(ItemUtility.TryProc(real1, this.freezeChance)))
                    {
                        return;
                    }
                    if (dc != null)
                    {
                        if (dc.enemy == null)
                        {
                            obj5 = dc.enemy;
                        }
                        else
                        {
                            dc.enemy.AddDebuff(EDebuff.Freeze, dc, 3.0f, 1);
                            Action action2 = ItemIceCube.A_FreezeEnemy;
                            if (action2 == null)
                            {
                                return;
                            }
                            action2.Invoke();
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
                    if (!(ItemUtility.TryProc(real1, this.freezeChance)))
                    {
                        return;
                    }
                    if (dc != null)
                    {
                        if (dc.enemy == null)
                        {
                            obj5 = dc.enemy;
                        }
                        else
                        {
                            dc.enemy.AddDebuff(EDebuff.Freeze, dc, 3.0f, 1);
                            Action action3 = ItemIceCube.A_FreezeEnemy;
                            if (action3 == null)
                            {
                                return;
                            }
                            action3.Invoke();
                            return;
                        }
                    }
                }
                throw new NullReferenceException();
            }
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
        // RVA: 0x45DA80 VA: 0x18045DA80 Slot: 13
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
