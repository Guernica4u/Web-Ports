using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Player.Movement;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Inventory__Items__Pickups.Xp_and_Levels;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5372

using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Menu.Shop;
using Inventory__Items__Pickups;
using System;
using System.Runtime.CompilerServices;

using static __RawAddr;

namespace Inventory__Items__Pickups.Xp_and_Levels
{

    public partial class PlayerXp
    {
        public int xp; // 0x10
        public int level; // 0x14
        public static float maxXpMultiplier; // static @0x0
        public static Action<int> A_LevelUp; // static @0x8
        public static Action<PlayerXp, int> A_XpAdded; // static @0x10
        [global::System.NonSerialized] public float leftOverXp; // 0x18
        // RVA: 0x3C5440 VA: 0x1803C5440
        public void AddXp(int amount)
        {
            float gained = amount * Mathf.Clamp(PlayerStats.GetStat(EStat.XpIncreaseMultiplier), 0f, PlayerXp.maxXpMultiplier);
            int whole = Mathf.FloorToInt(gained);
            this.leftOverXp += gained - whole;
            int extra = Mathf.FloorToInt(this.leftOverXp);
            if (extra > 0) { this.leftOverXp -= extra; whole += extra; }
            this.xp += whole;
            PlayerXp.A_XpAdded?.Invoke(this, whole);
            int reached = XpUtility.XpToLevel(this.xp);
            if (reached <= this.level) return;
            this.level = reached;
            PlayerXp.A_LevelUp?.Invoke(this.level);
        }
        // RVA: 0x3C5640 VA: 0x1803C5640
        public int GetXpInt() { return Mathf.FloorToInt(this.xp); }
        // RVA: 0x34A570 VA: 0x18034A570
        public PlayerXp() : base()
        {
        }
        // RVA: 0x3C56A0 VA: 0x1803C56A0
        static PlayerXp()
        {
            PlayerXp.maxXpMultiplier = 10.0f;
        }
    }
}
