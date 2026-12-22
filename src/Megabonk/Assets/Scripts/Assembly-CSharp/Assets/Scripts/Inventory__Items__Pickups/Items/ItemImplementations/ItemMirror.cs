using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Objects.Pooling;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5658

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utility;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemMirror : ItemBase
    {
        public static Action<bool> A_MirrorReady; // static @0x0
        public float cooldown; // 0x30
        [global::System.NonSerialized] public float minCooldown; // 0x34
        [global::System.NonSerialized] public float damageMultiplier; // 0x38
        [global::System.NonSerialized] public float damagePerAmount; // 0x3c
        [global::System.NonSerialized] public float lastReflectedTime; // 0x40
        [global::System.NonSerialized] public bool canReflect; // 0x44
        [global::System.NonSerialized] public string damageSource; // 0x48
        [global::System.NonSerialized] public DamageContainer reuseDc; // 0x50
        // RVA: 0x460D80 VA: 0x180460D80 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            unsafe
            {
                float real1 = 8.0f - (float)(this.amount);
                float real2 = this.minCooldown;
                float real3 = (float)(this.amount) * this.damagePerAmount + 1.0f;
                float real4 = (real1 > real2 ? real1 : real2);
                this.cooldown = real4;
                this.damageMultiplier = real3;
                Action<bool> action11 = ItemMirror.A_MirrorReady;
                if (action11 == null)
                {
                    return;
                }
                action11.Invoke(true);
                return;
            }
        }
        // RVA: 0x460BC0 VA: 0x180460BC0 Slot: 4
        public override void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action<DamageContainer, bool> action21 = PlayerHealth.A_CheckStopDamage;
            Action<DamageContainer, bool> action22 = new Action<DamageContainer, bool>(this.OnCheckStopDamage);
            Delegate delegate1 = Delegate.Combine(action21, action22);
            if (delegate1 != null)
            {
                Action<DamageContainer, bool> action23 = delegate1 as Action<DamageContainer, bool>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_CheckStopDamage = action23;
                Action<DamageContainer, bool> action24 = delegate1 as Action<DamageContainer, bool>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_CheckStopDamage = null;
            }
        }
        // RVA: 0x460A40 VA: 0x180460A40 Slot: 5
        public override void Cleanup()
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
                Action<DamageContainer, bool> action21 = PlayerHealth.A_CheckStopDamage;
                Action<DamageContainer, bool> action22 = new Action<DamageContainer, bool>(this.OnCheckStopDamage);
                Delegate delegate1 = Delegate.Remove(action21, action22);
                if (delegate1 != null)
                {
                    Action<DamageContainer, bool> action23 = delegate1 as Action<DamageContainer, bool>;
                    if (action23 == null)
                    {
                        throw new InvalidCastException();
                    }
                    PlayerHealth.A_CheckStopDamage = action23;
                    Action<DamageContainer, bool> action24 = delegate1 as Action<DamageContainer, bool>;
                    if (action24 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    PlayerHealth.A_CheckStopDamage = null;
                }
                Action<bool> action11 = ItemMirror.A_MirrorReady;
                if (action11 != null)
                {
                    action11.Invoke(false);
                }
                return;
            }
        }
        // RVA: 0x461760 VA: 0x180461760 Slot: 7
        public override void Tick()
        {
            unsafe
            {
                if (this.canReflect)
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real1 = MyTime.time;
                float real2 = this.lastReflectedTime + this.cooldown;
                if (((real1) > (real2)) == false)
                {
                    return;
                }
                this.canReflect = true;
                Action<bool> action11 = ItemMirror.A_MirrorReady;
                if (action11 == null)
                {
                    return;
                }
                action11.Invoke(true);
                return;
            }
        }
        // RVA: 0x460D10 VA: 0x180460D10
        public bool IsReady()
        {
            return this.canReflect;
        }
        // RVA: 0x460E10 VA: 0x180460E10
        public bool ReflectDamage(DamageContainer dc)
        {
            if (dc == null) return false;
            if (dc.enemy == null) return false;
            this.canReflect = false;
            float size = PlayerStats.GetStat(EStat.SizeMultiplier);
            Vector3 direction = (dc.enemy.GetFeetPosition() - MyPlayer.Instance.GetFeetPosition()).normalized;
            EffectManager.Instance.SpawnMirrorFx(MyPlayer.Instance.transform.position, direction, size * 5f);
            List<Collider> hits = RaycastUtility.ConeCastAll(MyPlayer.Instance.transform.position, direction, size * 10f, 60f);
            foreach (Collider collider in hits)
            {
                if (!EnemyManager.Instance.GetEnemy(collider, out Enemy enemy)) continue;
                this.reuseDc.Reuse(1f, this.damageSource);
                this.reuseDc.damage = this.damageMultiplier * dc.damage * PlayerStats.GetStat(EStat.DamageMultiplier);
                this.reuseDc.enemy = dc.enemy;
                this.reuseDc.direction = direction;
                this.reuseDc.knockback = PlayerStats.GetStat(EStat.KnockbackMultiplier) * 3f;
                enemy.DamageFromPlayerWeapon(this.reuseDc);
                EffectManager.Instance.EnemyHitEffect(collider.ClosestPoint(MyPlayer.Instance.transform.position), direction, enemy != null, this.damageSource, null, true);
            }
            EffectManager.Instance.PopupText("REFLECT", MyColorUtility.aegisColor, MyPlayer.Instance.transform.position, 22);
            this.lastReflectedTime = MyTime.time;
            StatModifier statModifier = new StatModifier();
            statModifier.stat = EStat.DamageReductionMultiplier;
            statModifier.modification = 1f;
            statModifier.modifyType = EStatModifyType.Flat;
            MyPlayer.Instance.inventory.statusEffects.AddNewEffect(new StatusEffect(EStatusEffect.Invulnerability, MyTime.time + 0.5f, new StatModifier[] { statModifier }), 0.5f);
            ItemMirror.A_MirrorReady?.Invoke(false);
            return true;
        }
        // RVA: 0x460D20 VA: 0x180460D20
        public void OnCheckStopDamage(DamageContainer dc, bool shieldDamage)
        {
            if (!(this.canReflect))
            {
                return;
            }
            if (!(this.ReflectDamage(dc)))
            {
                return;
            }
            if (dc == null)
            {
                throw new NullReferenceException();
            }
            if ((unchecked((sbyte)(unchecked((byte)(dc.flags)))) & 2) != 0)
            {
                float real1 = dc.damage * 0.25f;
                dc.damage = real1;
                return;
            }
            dc.damage = 0.0f;
        }
        // RVA: 0x461810 VA: 0x180461810
        public ItemMirror(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.cooldown = 8.0f;
            this.minCooldown = 4.0f;
            this.damageMultiplier = 1.0f;
            this.damagePerAmount = 0.25f;
            Type type1 = typeof(EItem);
            string text1 = (EItem.Mirror).ToString();
            this.damageSource = text1;
            Type type2 = typeof(EItem);
            string text2 = (EItem.Mirror).ToString();
            DamageContainer damageContainer1 = new DamageContainer(1.0f, text2);
            this.reuseDc = damageContainer1;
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
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 9
        public override void ProcOnHitEffects(DamageContainer dc)
        {
        }
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 10
        public override bool HasOnHitEffectProc()
        {
            return false;
        }
    }
}
