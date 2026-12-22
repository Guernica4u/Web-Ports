using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5653

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemKevin : ItemBase
    {
        [global::System.NonSerialized] public float damageChancePerAmount; // 0x30
        [global::System.NonSerialized] public float damageChance; // 0x34
        [global::System.NonSerialized] public int numHits; // 0x38
        public static string damageSource; // static @0x0
        public static Action<int> A_PunchedByKevin; // static @0x8
        // RVA: 0x43C0D0 VA: 0x18043C0D0 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            float real1 = (float)(this.amount) * this.damageChancePerAmount;
            this.damageChance = real1;
        }
        // RVA: 0x45F7B0 VA: 0x18045F7B0 Slot: 4
        public override void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy, DamageContainer> action21 = Enemy.A_Damage;
            Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDamaged);
            Delegate delegate1 = Delegate.Combine(action21, action22);
            if (delegate1 != null)
            {
                Action<Enemy, DamageContainer> action23 = delegate1 as Action<Enemy, DamageContainer>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_Damage = action23;
                Action<Enemy, DamageContainer> action24 = delegate1 as Action<Enemy, DamageContainer>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_Damage = null;
            }
        }
        // RVA: 0x45F4F0 VA: 0x18045F4F0 Slot: 5
        public override void Cleanup()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy, DamageContainer> action21 = Enemy.A_Damage;
            Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(this.OnEnemyDamaged);
            Delegate delegate1 = Delegate.Remove(action21, action22);
            if (delegate1 != null)
            {
                Action<Enemy, DamageContainer> action23 = delegate1 as Action<Enemy, DamageContainer>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_Damage = action23;
                Action<Enemy, DamageContainer> action24 = delegate1 as Action<Enemy, DamageContainer>;
                if (action24 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_Damage = null;
            }
        }
        // RVA: 0x45F900 VA: 0x18045F900
        public void OnEnemyDamaged(Enemy enemy, DamageContainer dc)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                object obj2;
                if (myPlayer1.inventory == null)
                {
                    obj2 = myPlayer1.inventory;
                }
                else
                {
                    PlayerHealth playerHealth1 = myPlayer1.inventory.playerHealth;
                    if (playerHealth1 == null)
                    {
                        obj2 = myPlayer1.inventory;
                    }
                    else
                    {
                        if ((1.0f >= (float)(playerHealth1.hp)) != true)
                        {
                            this.numHits += 1;
                        }
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x45F120 VA: 0x18045F120
        public void CheckSelfDamage()
        {
            PlayerHealth playerHealth = MyPlayer.Instance.inventory.playerHealth;
            if (1f >= (float)playerHealth.hp) return;
            bool punched = this.numHits > 0;
            int damage = 0;
            if (punched)
            {
                for (int i = 0; i < this.numHits; i++)
                {
                    float num = this.damageChance;
                    int whole = (int)Math.Floor(num);
                    if (num - (float)whole > MyRandom.random.NextDouble()) whole++;
                    damage += whole;
                }
            }
            this.numHits = 0;
            int hp = MyPlayer.Instance.inventory.playerHealth.hp;
            int maxDamage = hp - damage > 1 ? damage : hp - 1;
            if ((float)maxDamage >= 1f)
            {
                MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal((float)maxDamage, 0f, Vector3.up, true, ItemKevin.damageSource, (DcFlags)5);
            }
            ItemKevin.A_PunchedByKevin?.Invoke(punched ? 1 : 0);
        }
        // RVA: 0x45F990 VA: 0x18045F990 Slot: 7
        public override void Tick()
        {
            this.CheckSelfDamage(); return;
        }
        // RVA: 0x45FA30 VA: 0x18045FA30
        public ItemKevin(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.damageChancePerAmount = 0.25f;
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
        // RVA: 0x45F640 VA: 0x18045F640 Slot: 14
        public override string GetDescription(LocalizedString localizedString)
        {
            unsafe
            {
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                float real1 = this.damageChancePerAmount * 100.0f;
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
        // RVA: 0x45F9A0 VA: 0x18045F9A0
        static ItemKevin()
        {
            Type type1 = typeof(EItem);
            string text1 = (EItem.Kevin).ToString();
            ItemKevin.damageSource = text1;
        }
    }
}
