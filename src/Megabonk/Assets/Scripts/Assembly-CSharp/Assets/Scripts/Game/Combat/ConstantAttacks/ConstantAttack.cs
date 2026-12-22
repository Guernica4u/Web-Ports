using System.Collections;
using System.Collections.Generic;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5779

using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using System;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Game.Combat.ConstantAttacks
{

    public abstract partial class ConstantAttack : MonoBehaviour
    {
        public WeaponBase weaponBase; // 0x20
        // RVA: 0x4A6340 VA: 0x1804A6340
        public void Set(WeaponBase weaponBase)
        {
            this.weaponBase = weaponBase;
            this.Init();
        }
        // RVA: 0x4A5F00 VA: 0x1804A5F00
        public void Awake()
        {
            PlayerStatsNew.A_StatUpdate += this.OnStatUpdate;
            WeaponBase.A_WeaponStatUpdate += this.OnWeaponStatUpdate;
        }
        // RVA: 0x4A6120 VA: 0x1804A6120
        public void OnDestroy()
        {
            PlayerStatsNew.A_StatUpdate -= this.OnStatUpdate;
            WeaponBase.A_WeaponStatUpdate -= this.OnWeaponStatUpdate;
        }
        public abstract void Init();
        public abstract void OnWeaponStatUpdate(EStat stat, EWeapon weapon);
        public abstract void OnStatUpdate(EStat stat);
        public abstract float GetAuraRotationSpeed();
        // RVA: 0x383DA0 VA: 0x180383DA0 Slot: 8
        public virtual bool IsManualRotation()
        {
            return false;
        }
        // RVA: 0x3321F0 VA: 0x1803321F0
        public ConstantAttack() : base()
        {
            {} return;
        }
    }
}
