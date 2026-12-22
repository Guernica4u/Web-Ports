using System.Collections.Generic;
using Assets.Scripts.Actors.Enemies;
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
using Assets.Scripts.Objects.Pooling;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5645

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{

    public partial class ItemGoldenSneakers : ItemBase
    {
        [global::System.NonSerialized] public float goldPerMeter; // 0x30
        [global::System.NonSerialized] public float goldPerMeterBase; // 0x34
        [global::System.NonSerialized] public float checkInterval; // 0x38
        [global::System.NonSerialized] public float nextCheckTime; // 0x3c
        [global::System.NonSerialized] public Vector3 lastPos; // 0x40
        [global::System.NonSerialized] public float accumulatedGold; // 0x4c
        // RVA: 0x45BD60 VA: 0x18045BD60
        public ItemGoldenSneakers(ItemInventory itemInventoryRef) : base(itemInventoryRef)
        {
            this.goldPerMeterBase = 0.1f;
            this.checkInterval = 0.5f;
        }
        // RVA: 0x45B990 VA: 0x18045B990 Slot: 6
        public override void OnInitOrAmountChanged()
        {
            int num1 = this.amount;
            float real1 = this.goldPerMeterBase * 0.5f * (float)(num1 - 1) + this.goldPerMeterBase;
            this.goldPerMeter = real1;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                Transform transform1 = myPlayer1.transform;
                if (transform1 != null)
                {
                    Vector3 vector31 = transform1.position;
                    float real2 = vector31.x;
                    float real3 = vector31.x;
                    float real4 = vector31.y;
                    float real5 = vector31.y;
                    this.lastPos.x = real3;
                    this.lastPos.y = real5;
                    float real6 = vector31.z;
                    this.lastPos.z = real6;
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x45BA50 VA: 0x18045BA50 Slot: 7
        public override void Tick()
        {
            if (this.nextCheckTime > MyTime.time) return;
            this.nextCheckTime = MyTime.time + this.checkInterval;
            Vector3 pos = MyPlayer.Instance.transform.position;
            Vector3 delta = pos - this.lastPos;
            this.accumulatedGold += delta.magnitude * this.goldPerMeter;
            if (this.accumulatedGold >= 1f)
            {
                int gold = (int)Math.Floor(this.accumulatedGold);
                this.accumulatedGold -= (float)gold;
                MoneyUtility.SpawnMoney(gold, MyPlayer.Instance.transform.position);
            }
            this.lastPos = MyPlayer.Instance.transform.position;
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
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 4
        public override void Init()
        {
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
    }
}
