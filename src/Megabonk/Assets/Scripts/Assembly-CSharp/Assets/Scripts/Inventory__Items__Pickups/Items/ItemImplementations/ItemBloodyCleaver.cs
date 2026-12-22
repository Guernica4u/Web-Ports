using UnityEngine;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5608

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI.Localization;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemBloodyCleaver : ItemBase
    {
        [global::System.NonSerialized] public int bloodmarkStacksPerLifestealPerAmount = 1; // 0x30
        [global::System.NonSerialized] public int bloodmarkStacksPerLifesteal; // 0x34
        [global::System.NonSerialized] public float bloodmarkChancePerAmount; // 0x38
        [global::System.NonSerialized] public float totalBloodmarkChance; // 0x3c
        public static string damageSource; // static @0x0
        [global::System.NonSerialized] public DamageContainer dc; // 0x40
        [global::System.NonSerialized] public Dictionary<Enemy, int> lifestealProcTracker; // 0x48
        // RVA: 0x439DA0 VA: 0x180439DA0 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            int num1 = this.bloodmarkStacksPerLifestealPerAmount;
            int num2 = this.amount;
            this.bloodmarkStacksPerLifesteal = num1 * num2;
            this.totalBloodmarkChance = (float)(this.amount) * this.bloodmarkChancePerAmount;
        }
        // RVA: 0x439C50 VA: 0x180439C50 Slot: 4
        public override void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action<Enemy, int> action21 = PlayerHealth.A_LifestealProc;
            Action<Enemy, int> action22 = new Action<Enemy, int>(this.OnLifestealProc);
            Delegate delegate1 = Delegate.Combine(action21, action22);
            if (delegate1 != null)
            {
                Action<Enemy, int> action23 = delegate1 as Action<Enemy, int>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_LifestealProc = action23;
                Action<Enemy, int> action24 = delegate1 as Action<Enemy, int>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_LifestealProc = null;
            }
        }
        // RVA: 0x439950 VA: 0x180439950 Slot: 5
        public override void Cleanup()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action<Enemy, int> action21 = PlayerHealth.A_LifestealProc;
            Action<Enemy, int> action22 = new Action<Enemy, int>(this.OnLifestealProc);
            Delegate delegate1 = Delegate.Remove(action21, action22);
            if (delegate1 != null)
            {
                Action<Enemy, int> action23 = delegate1 as Action<Enemy, int>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_LifestealProc = action23;
                Action<Enemy, int> action24 = delegate1 as Action<Enemy, int>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_LifestealProc = null;
            }
        }
        // RVA: 0x439E80 VA: 0x180439E80 Slot: 9
        public override void ProcOnHitEffects(DamageContainer dc)
        {
            if (dc == null) throw new NullReferenceException();
            if (!ItemUtility.TryProc(dc.procCoefficient, this.totalBloodmarkChance)) return;
            int count;
            if (this.bloodmarkChancePerAmount > 0f) count = (int)Math.Floor(this.totalBloodmarkChance);
            else count = 0;
            if (ItemUtility.TryProc(dc.procCoefficient, this.totalBloodmarkChance - (float)count)) count++;
            if (count <= 0) return;
            for (int i = 0; i < count; i++)
            {
                dc.enemy.AddDebuff(EDebuff.Bloodmark, dc, 5f, 1);
            }
        }
        // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 10
        public override bool HasOnHitEffectProc()
        {
            return true;
        }
        // RVA: 0x439DC0 VA: 0x180439DC0
        public void OnLifestealProc(Enemy enemy, int lifestealAmount)
        {
            int num1 = 0;
            if (lifestealAmount <= 0)
            {
                return;
            }
            if (enemy != null)
            {
                if (enemy.IsDeadOrDyingNextFrame())
                {
                    return;
                }
                Dictionary<Enemy, int> dictionary21 = this.lifestealProcTracker;
                if (dictionary21 != null)
                {
                    int num2 = dictionary21.TryGetValue(enemy, out num1) ? num1 : 0;
                    Dictionary<Enemy, int> dictionary22 = this.lifestealProcTracker;
                    num1 = num2 + lifestealAmount;
                    if (dictionary22 != null)
                    {
                        dictionary22[enemy] = num2 + lifestealAmount;
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x439FA0 VA: 0x180439FA0 Slot: 7
        public override void Tick()
        {
            ItemBloodyCleaver itemBloodyCleaver1 = this;
            Dictionary<Enemy, int> dictionary21 = this.lifestealProcTracker;
            if (dictionary21 != null)
            {
                ItemBloodyCleaver itemBloodyCleaver2;
                Dictionary<Enemy, int>.Enumerator dictionary22 = dictionary21.GetEnumerator();
                Dictionary<Enemy, int>.Enumerator dictionary23 = dictionary22;
                ;
                long num1 = 0;
                object obj13 = null;
                try
                {
                    float real1 = 4.0f;
                    while (true)
                    {
                        if (!(dictionary23.MoveNext()))
                        {
                            break;
                        }
                        if (dictionary23.Current.Key == null)
                        {
                            throw new NullReferenceException();
                        }
                        int num2 = this.bloodmarkStacksPerLifesteal;
                        int num4 = dictionary23.Current.Value * num2;
                        dictionary23.Current.Key.AddDebuff(EDebuff.Bloodmark, this.dc, real1, num4);
                    }
                }
                catch (System.Exception __ex)
                {
                    ;
                    throw;
                    itemBloodyCleaver2 = itemBloodyCleaver1;
                }
                dictionary23.Dispose();
                itemBloodyCleaver2 = this;
                Dictionary<Enemy, int> dictionary24 = itemBloodyCleaver2.lifestealProcTracker;
                if (dictionary24 != null)
                {
                    dictionary24.Clear();
                    return;
                }
            }
            throw new NullReferenceException();
            L_18043a130:
            throw new NullReferenceException();
        }
        // RVA: 0x43A1D0 VA: 0x18043A1D0
        public ItemBloodyCleaver(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.bloodmarkChancePerAmount = 0.5f;
            string text1 = ItemBloodyCleaver.damageSource;
            DamageContainer damageContainer1 = new DamageContainer(0f, text1);
            this.dc = damageContainer1;
            Dictionary<Enemy, int> dictionary21 = new Dictionary<Enemy, int>();
            this.lifestealProcTracker = dictionary21;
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
        // RVA: 0x439AA0 VA: 0x180439AA0 Slot: 13
        public override Dictionary<string, object> GetLocalizationKeys()
        {
            Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
            string text1 = EnumUtility.EnumToReadable(EStat.Lifesteal);
            string text2 = text1 ?? "";
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            dictionary21.Add("stat1", text2);
            float real1 = this.bloodmarkChancePerAmount * 100.0f;
            object obj6 = (object)(real1);
            string text3 = string.Format("{0}%", obj6);
            dictionary21.Add("value1", text3);
            Type type1 = typeof(EDebuff);
            string text4 = (EDebuff.Bloodmark).ToString();
            string text5 = LocalizationUtility.GetLocalizedString("DamageSources", text4);
            string text6 = text5 ?? "";
            dictionary21.Add("bloodmark", text6);
            return dictionary21;
        }
        // RVA: 0x43A140 VA: 0x18043A140
        static ItemBloodyCleaver()
        {
            Type type1 = typeof(EDebuff);
            string text1 = (EDebuff.Bloodmark).ToString();
            ItemBloodyCleaver.damageSource = text1;
        }
    }
}
