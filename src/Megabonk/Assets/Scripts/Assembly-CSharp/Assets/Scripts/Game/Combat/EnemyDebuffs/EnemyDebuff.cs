using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5771

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Menu.Shop;
using System;
using System.Runtime.CompilerServices;

using static __SharedBodyStubs;

namespace Assets.Scripts.Game.Combat.EnemyDebuffs
{

    public abstract partial class EnemyDebuff
    {
        [global::System.NonSerialized] public int __field_ticksLeft; // 0x10
        [global::System.NonSerialized] public Enemy enemy; // 0x18
        public int ticksLeft
        {
            // RVA: 0x363740 VA: 0x180363740
            get
            {
                return this.__field_ticksLeft;
            }
            // RVA: 0x39F380 VA: 0x18039F380
            set
            {
                this.__field_ticksLeft = value;
            }
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public EnemyDebuff() : base()
        {
        }
        // RVA: 0x4A9D80 VA: 0x1804A9D80
        public void Set(Enemy enemy, DamageContainer dc, float duration, int stacks = 1)
        {
            this.__field_ticksLeft = 0;
            this.enemy = enemy;
            this.AddStacks(stacks);
            int num1 = this.GetTicks(duration);
            if (!(num1 <= this.__field_ticksLeft))
            {
                int num2 = this.GetTicks(duration);
                this.__field_ticksLeft = num2;
            }
            this.OnRefresh();
            this.OnAdded();
        }
        // RVA: 0x4A9E20 VA: 0x1804A9E20 Slot: 4
        public virtual void Tick()
        {
            this.MyTick();
            this.__field_ticksLeft = this.__field_ticksLeft - 1;
        }
        // RVA: 0x428DA0 VA: 0x180428DA0
        public bool IsDone()
        {
            return this.__field_ticksLeft <= 0;
        }
        // RVA: 0x4A9CF0 VA: 0x1804A9CF0
        public void Refresh(float duration, int stacks)
        {
            this.AddStacks(stacks);
            int num1 = this.GetTicks(duration);
            if (!(num1 <= this.__field_ticksLeft))
            {
                int num2 = this.GetTicks(duration);
                this.__field_ticksLeft = num2;
            }
            this.OnRefresh();
        }
        // RVA: 0x4A9B80 VA: 0x1804A9B80
        public int GetTicks(float duration)
        {
            int ticksPerSecond = DebuffUtility.debuffTicksPerSecond;
            float durationMultiplier = PlayerStats.GetStat(EStat.DurationMultiplier);
            return (int)Math.Round((double)(durationMultiplier * ((float)ticksPerSecond * duration)));
        }
        // RVA: 0x4A9CD0 VA: 0x1804A9CD0
        public void RefreshTimeout(float duration)
        {
            int num1 = this.GetTicks(duration);
            this.__field_ticksLeft = num1;
        }
        // RVA: 0x4A9D60 VA: 0x1804A9D60
        public void ResetState()
        {
            this.__field_ticksLeft = 0;
            this.OnResetState();
        }
        public abstract void AddStacks(int numStacks);
        public abstract int GetStacks();
        public abstract void MyTick();
        public abstract EDebuff GetDebuffType();
        public abstract void OnRemove(bool fromDeath);
        public abstract void OnAdded();
        public abstract void OnRefresh();
        public abstract void OnResetState();
    }
}
