using Assets.Scripts.Actors.Player;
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
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5612

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Objects.Pooling;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Pool;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemBorgor : ItemBase
    {
        public const int maxAmountAbsolute = 20;
        public const float maxSpawnDistance = 35.0f;
        [global::System.NonSerialized] public float baseChance; // 0x30
        [global::System.NonSerialized] public float chancePerAmount; // 0x34
        [global::System.NonSerialized] public float ratioHeal; // 0x38
        [global::System.NonSerialized] public int flatHealPerAmount; // 0x3c
        [global::System.NonSerialized] public int flatHeal; // 0x40
        [global::System.NonSerialized] public float chance; // 0x44
        // RVA: 0x43BF00 VA: 0x18043BF00 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            int num1 = this.amount;
            int num2 = this.flatHealPerAmount;
            int num3 = this.amount;
            this.flatHeal = num2 * num3 + 8;
            float real1 = (float)(num1 - 1) * this.chancePerAmount + this.baseChance;
            this.chance = real1;
        }
        // RVA: 0x43BCE0 VA: 0x18043BCE0
        public void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
        {
            if (MyRandom.random.NextDouble() > (double)this.chance) return;
            if (enemy == null) throw new NullReferenceException();
            if (enemy.enemyMovement == null) throw new NullReferenceException();
            if (35f <= enemy.enemyMovement.distanceToTarget) return;
            GameObject fx = PoolManager.Instance.borgorPool.Get();
            if (fx == null) return;
            fx.transform.position = enemy.transform.position;
            fx.SetActive(true);
            Borgar borgar = fx.GetComponent<Borgar>();
            if (borgar == null) return;
            borgar.Set(this.flatHeal, this.ratioHeal);
        }
        // RVA: 0x43BB90 VA: 0x18043BB90 Slot: 4
        public override void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy, DamageContainer> action21 = Enemy.A_EnemyDied;
            Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDied);
            Delegate delegate1 = Delegate.Combine(action21, action22);
            if (delegate1 != null)
            {
                Action<Enemy, DamageContainer> action23 = delegate1 as Action<Enemy, DamageContainer>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_EnemyDied = action23;
                Action<Enemy, DamageContainer> action24 = delegate1 as Action<Enemy, DamageContainer>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_EnemyDied = null;
            }
        }
        // RVA: 0x43B8C0 VA: 0x18043B8C0 Slot: 5
        public override void Cleanup()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy, DamageContainer> action21 = Enemy.A_EnemyDied;
            Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDied);
            Delegate delegate1 = Delegate.Remove(action21, action22);
            if (delegate1 != null)
            {
                Action<Enemy, DamageContainer> action23 = delegate1 as Action<Enemy, DamageContainer>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_EnemyDied = action23;
                Action<Enemy, DamageContainer> action24 = delegate1 as Action<Enemy, DamageContainer>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_EnemyDied = null;
            }
        }
        // RVA: 0x43BB80 VA: 0x18043BB80
        public static int GetMaxAmount()
        {
            return 20;
        }
        // RVA: 0x43BF30 VA: 0x18043BF30
        public ItemBorgor(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.baseChance = 0.02f;
            this.chancePerAmount = 0.01f;
            this.ratioHeal = 0.08f;
            this.flatHealPerAmount = 2;
            this.flatHeal = 10;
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
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 9
        public override void ProcOnHitEffects(DamageContainer dc)
        {
        }
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 10
        public override bool HasOnHitEffectProc()
        {
            return false;
        }
        // RVA: 0x43BA10 VA: 0x18043BA10 Slot: 14
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                float real1 = this.baseChance * 100.0f;
                object obj6 = (object)(real1);
                string text1 = string.Format("+{0}%", obj6);
                if (dictionary21 != null)
                {
                    dictionary21.Add("value1", text1);
                    object[] objectArray1 = new object[1];
                    if (objectArray1 != null)
                    {
                        var obj9 = dictionary21;
                        if (obj9 == null)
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
                            string text2 = localizedString.GetLocalizedString(objectArray1);
                            return text2;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
    }
}
