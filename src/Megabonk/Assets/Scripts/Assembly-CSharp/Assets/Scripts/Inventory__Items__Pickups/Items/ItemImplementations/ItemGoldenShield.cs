// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5644

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemGoldenShield : ItemBase
    {
        [global::System.NonSerialized] public float chancePerAmount; // 0x30
        [global::System.NonSerialized] public float chance; // 0x34
        [global::System.NonSerialized] public int extraGoldFromOverload; // 0x38
        [global::System.NonSerialized] public int goldPerAmount; // 0x3c
        [global::System.NonSerialized] public int goldOnHit; // 0x40
        [global::System.NonSerialized] public float cooldown; // 0x44
        [global::System.NonSerialized] public float readyAtTime; // 0x48
        [global::System.NonSerialized] public float nextSelfDamageReadyTime; // 0x4c
        [global::System.NonSerialized] public float selfDamageCooldown; // 0x50
        // RVA: 0x45B670 VA: 0x18045B670 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            float real1 = (float)(this.amount) * this.chancePerAmount;
            this.chance = real1;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                if (myPlayer1.inventory == null)
                {
                    var obj2 = myPlayer1.inventory;
                }
                else
                {
                    int num1 = myPlayer1.inventory.GetCharacterLevel();
                    float real2 = (float)(num1) * 0.2f;
                    int num2 = this.goldPerAmount;
                    int num3 = this.amount;
                    int num4 = num2 + (((real2 >= -2147483648f && real2 < 2147483648f ? unchecked((int)real2) : int.MinValue) < 20) ? (real2 >= -2147483648f && real2 < 2147483648f ? unchecked((int)real2) : int.MinValue) : 20);
                    this.goldOnHit = num4 * num3;
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x45B720 VA: 0x18045B720
        public void OnPlayerTakeDamage(PlayerHealth playerHealth, DamageContainer dc, bool b)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if ((this.readyAtTime > MyTime.time) == true)
            {
                float real1 = this.readyAtTime;
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            if (dc != null)
            {
                goto L_18045b958;
            }
            L_18045b957:
            throw new NullReferenceException();
            L_18045b958:
            HashSet<string> hashSet11 = PlayerHealth.selfDamageSources;
            if (hashSet11 == null)
            {
                throw new NullReferenceException();
            }
            if (hashSet11.Contains(dc.damageSource))
            {
                goto L_18045b95a;
            }
            float real2 = 1.0f;
            L_18045b875:
            this.readyAtTime = MyTime.time + this.cooldown;
            int num1 = Mathf.RoundToInt((float)(this.goldOnHit) * real2);
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                throw new NullReferenceException();
            }
            Transform transform1 = myPlayer1.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector31 = transform1.position;
            float real3 = vector31.z;
            float real4 = vector31.y;
            float real5 = vector31.x;
            float real6 = vector31.x;
            float real7 = vector31.y;
            RuntimeHelpers.RunClassConstructor(typeof(MoneyUtility).TypeHandle);
            MoneyUtility.SpawnMoney(((num1 > 1) ? num1 : 1), new Vector3 { x = real6, y = real7, z = real3 });
            goto L_18045b95b;
            L_18045b95a:
            float real9 = this.nextSelfDamageReadyTime;
            if ((real9 > MyTime.time) != true)
            {
                float real10 = MyTime.time + this.selfDamageCooldown;
                this.nextSelfDamageReadyTime = real10;
                real2 = 0.1f;
                goto L_18045b875;
            }
            L_18045b95b:
            return;
        }
        // RVA: 0x35C8D0 VA: 0x18035C8D0
        public int GetGold()
        {
            return this.goldOnHit;
        }
        // RVA: 0x45B520 VA: 0x18045B520 Slot: 4
        public override void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action<PlayerHealth, DamageContainer, bool> action31 = PlayerHealth.A_TakeDamage;
            Action<PlayerHealth, DamageContainer, bool> action32 = new Action<PlayerHealth, DamageContainer, bool>(this.OnPlayerTakeDamage);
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
        // RVA: 0x45B3D0 VA: 0x18045B3D0 Slot: 5
        public override void Cleanup()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action<PlayerHealth, DamageContainer, bool> action31 = PlayerHealth.A_TakeDamage;
            Action<PlayerHealth, DamageContainer, bool> action32 = new Action<PlayerHealth, DamageContainer, bool>(this.OnPlayerTakeDamage);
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
        // RVA: 0x45B960 VA: 0x18045B960
        public ItemGoldenShield(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.chancePerAmount = 1.0f;
            this.goldPerAmount = 6;
            this.cooldown = 0.1f;
            this.selfDamageCooldown = 0.2f;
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
    }
}
