using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5628

using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using System;
using System.Collections.Generic;
using UnityEngine;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemEagleClaw : ItemBase
    {
        public float procChancePerAmount; // 0x30
        [global::System.NonSerialized] public float procChance; // 0x34
        public float damageAddition; // 0x38
        public float damageAdditionPerAmount; // 0x3c
        [global::System.NonSerialized] public float knockupForce; // 0x40
        // RVA: 0x455350 VA: 0x180455350 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            float real1 = StatScaling.HyperbolicScaling((float)(this.amount) * this.procChancePerAmount, 1.0f, 0.5f);
            this.procChance = real1;
            float real2 = (float)(this.amount) * this.damageAdditionPerAmount;
            this.damageAddition = real2;
        }
        // RVA: 0x4553A0 VA: 0x1804553A0 Slot: 8
        public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
        {
            if (dc == null) throw new NullReferenceException();
            if (dc.enemy != null && dc.enemy.enemyMovement != null && dc.enemy.enemyMovement.__field_grounded) return;
            if (itemAttackModifier == null) throw new NullReferenceException();
            itemAttackModifier.AddAdditive(this.damageAddition);
        }
        // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 11
        public override bool HasPreAttackProc()
        {
            return true;
        }
        // RVA: 0x455470 VA: 0x180455470 Slot: 9
        public override void ProcOnHitEffects(DamageContainer dc)
        {
            unsafe
            {
                if (dc != null)
                {
                    Enemy enemy1;
                    if (dc.enemy == null)
                    {
                        enemy1 = dc.enemy;
                    }
                    else if (dc.enemy.enemyMovement == null)
                    {
                        enemy1 = dc.enemy;
                        var obj10 = dc.enemy.enemyMovement;
                    }
                    else
                    {
                        if (!(dc.enemy.enemyMovement.__field_grounded))
                        {
                            var obj11 = dc.enemy;
                            EnemyMovementRb enemyMovementRb1 = obj11.enemyMovement;
                            return;
                        }
                        if (!(ItemUtility.TryProc(dc.procCoefficient, this.procChance)))
                        {
                            return;
                        }
                        if (dc.enemy == null)
                        {
                            enemy1 = dc.enemy;
                        }
                        else
                        {
                            EnemyMovementRb enemyMovementRb2 = dc.enemy.enemyMovement;
                            float real1 = this.knockupForce;
                            float real2 = PlayerStats.GetStat(EStat.KnockbackMultiplier);
                            if (enemyMovementRb2 != null)
                            {
                                enemyMovementRb2.KnockUp(real1 * real2);
                                if (dc.enemy == null)
                                {
                                    enemy1 = dc.enemy;
                                }
                                else
                                {
                                    float real3 = dc.direction.z;
                                    EnemyMovementRb enemyMovementRb3 = dc.enemy.enemyMovement;
                                    float real4 = this.knockupForce;
                                    float real5 = dc.direction.x;
                                    float real6 = dc.direction.y;
                                    float real7 = PlayerStats.GetStat(EStat.KnockbackMultiplier);
                                    if (enemyMovementRb3 == null)
                                    {
                                        var obj15 = dc.direction.x;
                                    }
                                    else
                                    {
                                        var obj16 = dc.direction.x;
                                        enemyMovementRb3.Knockback(new Vector3 { x = real5, y = real6, z = real3 }, real4 * real7);
                                        var obj17 = dc.direction.x;
                                        return;
                                    }
                                }
                            }
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 10
        public override bool HasOnHitEffectProc()
        {
            return true;
        }
        // RVA: 0x455580 VA: 0x180455580
        public ItemEagleClaw(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.procChancePerAmount = 0.08f;
            this.damageAddition = 0.66f;
            this.damageAdditionPerAmount = 0.66f;
            this.knockupForce = 3.5f;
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
        // RVA: 0x4551C0 VA: 0x1804551C0 Slot: 13
        public override Dictionary<string, object> GetLocalizationKeys()
        {
            Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
            string text1 = EnumUtility.EnumToReadable(EStat.DamageMultiplier);
            string text2 = text1 ?? "";
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            dictionary21.Add("stat1", text2);
            float real1 = this.damageAdditionPerAmount * 100.0f;
            object obj6 = (object)(real1);
            string text3 = string.Format("{0}%", obj6);
            dictionary21.Add("value1", text3);
            float real3 = this.procChancePerAmount * 100.0f;
            object obj8 = (object)(real3);
            string text4 = string.Format("{0}%", obj8);
            dictionary21.Add("value2", text4);
            return dictionary21;
        }
    }
}
