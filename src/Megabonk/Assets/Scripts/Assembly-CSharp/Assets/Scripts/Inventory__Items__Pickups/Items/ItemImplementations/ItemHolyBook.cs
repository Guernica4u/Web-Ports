using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Objects.Pooling;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5648

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemHolyBook : ItemBase
    {
        public static Action<float> A_OnUse; // static @0x0
        [global::System.NonSerialized] public float maxHpPerAmount; // 0x30
        [global::System.NonSerialized] public float hpRegenPerAmount; // 0x34
        [global::System.NonSerialized] public float overhealPerAmount; // 0x38
        [global::System.NonSerialized] public float radius; // 0x3c
        [global::System.NonSerialized] public float radiusPerAmount; // 0x40
        [global::System.NonSerialized] public float healsThisTick; // 0x44
        [global::System.NonSerialized] public float nextDamageTime; // 0x48
        [global::System.NonSerialized] public float cooldown; // 0x4c
        [global::System.NonSerialized] public string damageSource; // 0x50
        [global::System.NonSerialized] public DamageContainer dc; // 0x58
        // RVA: 0x45D110 VA: 0x18045D110 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            StatModifier statModifier1 = new StatModifier();
            if (statModifier1 != null)
            {
                statModifier1.modifyType = EStatModifyType.Flat;
                statModifier1.stat = EStat.MaxHealth;
                float real1 = (float)(this.amount) * this.maxHpPerAmount;
                statModifier1.modification = real1;
                this.SetStat(statModifier1);
                StatModifier statModifier2 = new StatModifier();
                if (statModifier2 != null)
                {
                    statModifier2.modifyType = EStatModifyType.Flat;
                    statModifier2.stat = EStat.HealthRegen;
                    float real2 = (float)(this.amount) * this.hpRegenPerAmount;
                    statModifier2.modification = real2;
                    this.SetStat(statModifier2);
                    StatModifier statModifier3 = new StatModifier();
                    if (statModifier3 != null)
                    {
                        statModifier3.modifyType = EStatModifyType.Flat;
                        statModifier3.stat = EStat.Overheal;
                        float real3 = (float)(this.amount) * this.overhealPerAmount;
                        statModifier3.modification = real3;
                        this.SetStat(statModifier3);
                        float real4 = (float)(this.amount) * this.radiusPerAmount + 5.0f;
                        this.radius = real4;
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x45D790 VA: 0x18045D790
        public ItemHolyBook(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.maxHpPerAmount = 100.0f;
            this.hpRegenPerAmount = 50.0f;
            this.overhealPerAmount = 0.25f;
            this.radiusPerAmount = 1.0f;
            this.cooldown = 1.5f;
            Type type1 = typeof(EItem);
            string text1 = (EItem.HolyBook).ToString();
            this.damageSource = text1;
            Type type2 = typeof(EItem);
            string text2 = (EItem.HolyBook).ToString();
            DamageContainer damageContainer1 = new DamageContainer(0.5f, text2);
            this.dc = damageContainer1;
        }
        // RVA: 0x45CFB0 VA: 0x18045CFB0 Slot: 4
        public override void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action<PlayerHealth, float, bool> action31 = PlayerHealth.A_Heal;
            Action<PlayerHealth, float, bool> action32 = new Action<PlayerHealth, float, bool>(this.OnHeal);
            Delegate delegate1 = Delegate.Combine(action31, action32);
            if (delegate1 != null)
            {
                Action<PlayerHealth, float, bool> action33 = delegate1 as Action<PlayerHealth, float, bool>;
                if (action33 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_Heal = action33;
                Action<PlayerHealth, float, bool> action34 = delegate1 as Action<PlayerHealth, float, bool>;
                if (action34 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_Heal = null;
            }
        }
        // RVA: 0x45CCA0 VA: 0x18045CCA0 Slot: 5
        public override void Cleanup()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action<PlayerHealth, float, bool> action31 = PlayerHealth.A_Heal;
            Action<PlayerHealth, float, bool> action32 = new Action<PlayerHealth, float, bool>(this.OnHeal);
            Delegate delegate1 = Delegate.Remove(action31, action32);
            if (delegate1 != null)
            {
                Action<PlayerHealth, float, bool> action33 = delegate1 as Action<PlayerHealth, float, bool>;
                if (action33 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_Heal = action33;
                Action<PlayerHealth, float, bool> action34 = delegate1 as Action<PlayerHealth, float, bool>;
                if (action34 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_Heal = null;
            }
        }
        // RVA: 0x45D100 VA: 0x18045D100
        public void OnHeal(PlayerHealth ph, float hpHealed, bool isShield)
        {
            if (!(isShield))
            {
                float real1 = hpHealed + this.healsThisTick;
                this.healsThisTick = real1;
            }
        }
        // RVA: 0x45D250 VA: 0x18045D250 Slot: 7
        public override void Tick()
        {
            if (this.healsThisTick <= 0f) return;
            if (this.nextDamageTime > MyTime.time) return;
            this.nextDamageTime = MyTime.time + this.cooldown;
            float heals = this.healsThisTick;
            float radius = this.radius * PlayerStats.GetStat(EStat.SizeMultiplier);
            float damage = MyPlayer.Instance.baseDamage * 0.5f * heals;
            this.healsThisTick = 0f;
            Vector3 center = MyPlayer.Instance.transform.position;
            int num = EnemyTargeting.GetEnemiesInRadiusSafe(this, center, radius, out Collider[] colliders);
            for (int i = 0; i < num; i++)
            {
                if (!EnemyManager.Instance.GetEnemy(colliders[i], out Enemy enemy)) continue;
                this.dc = WeaponUtility.GetDamageContainer(this.dc, damage, 0.5f, this.damageSource, Vector3.zero, enemy);
                enemy.DamageFromPlayerOther(this.dc);
                if (i < 10)
                {
                    EffectManager.Instance.EnemyHitEffect(enemy.collider.ClosestPoint(MyPlayer.Instance.transform.position), Vector3.zero, true, this.damageSource, null, true);
                }
            }
            ItemHolyBook.A_OnUse?.Invoke(radius);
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
        // RVA: 0x45CDF0 VA: 0x18045CDF0 Slot: 13
        public override Dictionary<string, object> GetLocalizationKeys()
        {
            Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
            string text1 = EnumUtility.EnumToReadable(EStat.MaxHealth);
            string text2 = text1 ?? "";
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            dictionary21.Add("stat1", text2);
            string text3 = EnumUtility.EnumToReadable(EStat.HealthRegen);
            string text4 = text3 ?? "";
            dictionary21.Add("stat2", text4);
            float real1 = this.maxHpPerAmount;
            object obj8 = (object)(real1);
            string text5 = string.Format("{0}", obj8);
            dictionary21.Add("value1", text5);
            float real2 = this.hpRegenPerAmount;
            object obj10 = (object)(real2);
            string text6 = string.Format("{0}", obj10);
            dictionary21.Add("value2", text6);
            return dictionary21;
        }
    }
}
