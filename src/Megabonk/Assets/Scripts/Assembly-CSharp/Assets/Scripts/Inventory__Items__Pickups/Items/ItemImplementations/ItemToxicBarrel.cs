using System.Collections.Generic;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Objects.Pooling;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5681

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemToxicBarrel : ItemBase
    {
        public static Action<float> A_OnUse; // static @0x0
        [global::System.NonSerialized] public float radius; // 0x30
        [global::System.NonSerialized] public float radiusPerAmount; // 0x34
        [global::System.NonSerialized] public int poisonStacksPerAmount; // 0x38
        [global::System.NonSerialized] public int poisonStacks; // 0x3c
        [global::System.NonSerialized] public float cooldown; // 0x40
        [global::System.NonSerialized] public float readyAtTime; // 0x44
        [global::System.NonSerialized] public float poisonDuration; // 0x48
        [global::System.NonSerialized] public string damageSource; // 0x50
        [global::System.NonSerialized] public DamageContainer dc; // 0x58
        // RVA: 0x468540 VA: 0x180468540 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            int num1 = this.poisonStacksPerAmount;
            int num2 = this.amount;
            this.poisonStacks = num1 * num2;
            float real1 = (float)(this.amount) * this.radiusPerAmount + 7.0f;
            this.radius = real1;
        }
        // RVA: 0x4683F0 VA: 0x1804683F0 Slot: 4
        public override void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action<PlayerHealth, DamageContainer, bool> action31 = PlayerHealth.A_TakeDamage;
            Action<PlayerHealth, DamageContainer, bool> action32 = new Action<PlayerHealth, DamageContainer, bool>(this.OnTakeDamage);
            Delegate delegate1 = Delegate.Combine(action31, action32);
            if (delegate1 != null)
            {
                Action<PlayerHealth, DamageContainer, bool> action33 = delegate1 as Action<PlayerHealth, DamageContainer, bool>;
                if (action33 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_TakeDamage = action33;
                Action<PlayerHealth, DamageContainer, bool> action34 = delegate1 as Action<PlayerHealth, DamageContainer, bool>;
                if (action34 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_TakeDamage = null;
            }
        }
        // RVA: 0x4682A0 VA: 0x1804682A0 Slot: 5
        public override void Cleanup()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action<PlayerHealth, DamageContainer, bool> action31 = PlayerHealth.A_TakeDamage;
            Action<PlayerHealth, DamageContainer, bool> action32 = new Action<PlayerHealth, DamageContainer, bool>(this.OnTakeDamage);
            Delegate delegate1 = Delegate.Remove(action31, action32);
            if (delegate1 != null)
            {
                Action<PlayerHealth, DamageContainer, bool> action33 = delegate1 as Action<PlayerHealth, DamageContainer, bool>;
                if (action33 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_TakeDamage = action33;
                Action<PlayerHealth, DamageContainer, bool> action34 = delegate1 as Action<PlayerHealth, DamageContainer, bool>;
                if (action34 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_TakeDamage = null;
            }
        }
        // RVA: 0x468570 VA: 0x180468570
        public void OnTakeDamage(PlayerHealth ph, DamageContainer dc, bool shieldDamage)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if ((this.readyAtTime > MyTime.time) == true)
            {
                return;
            }
            float real1 = MyTime.time + this.cooldown;
            this.readyAtTime = real1;
            this.Activate(); return;
        }
        // RVA: 0x468080 VA: 0x180468080
        public void Activate()
        {
            float radius = this.radius * PlayerStats.GetStat(EStat.SizeMultiplier);
            Vector3 center = MyPlayer.Instance.transform.position;
            int num = EnemyTargeting.GetEnemiesInRadiusSafe(this, center, radius, out Collider[] colliders);
            for (int i = 0; i < num; i++)
            {
                if (!EnemyManager.Instance.GetEnemy(colliders[i], out Enemy enemy)) continue;
                if (enemy == null) throw new NullReferenceException();
                enemy.AddDebuff(EDebuff.Poison, null, this.poisonDuration, this.poisonStacks);
            }
            ItemToxicBarrel.A_OnUse?.Invoke(radius);
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
        public override void Tick()
        {
        }
        // RVA: 0x468610 VA: 0x180468610
        public ItemToxicBarrel(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.radiusPerAmount = 1.0f;
            this.poisonStacksPerAmount = 5;
            this.cooldown = 0.25f;
            this.poisonDuration = 5.0f;
            Type type1 = typeof(EItem);
            string text1 = (EItem.ToxicBarrel).ToString();
            this.damageSource = text1;
            Type type2 = typeof(EItem);
            string text2 = (EItem.ToxicBarrel).ToString();
            DamageContainer damageContainer1 = new DamageContainer(0.5f, text2);
            this.dc = damageContainer1;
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
