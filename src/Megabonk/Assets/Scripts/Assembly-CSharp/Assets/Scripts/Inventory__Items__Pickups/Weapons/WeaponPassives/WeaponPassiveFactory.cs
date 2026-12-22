using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesActives;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesActives.ImplementationsFuckYou;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI.InGame.Rewards.Effects;
using Assets.Scripts.Utility;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5561

using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using System;
using System.Runtime.CompilerServices;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives
{

    public partial class WeaponPassiveFactory
    {
        // RVA: 0x433D90 VA: 0x180433D90
        public static WeaponPassive GetWeaponPassive(WeaponBase weaponBase)
        {
            EWeapon eWeapon = weaponBase.weaponData.eWeapon;
            if (eWeapon == EWeapon.Dice) return new WeaponPassiveDice(weaponBase);
            if (eWeapon == EWeapon.BloodMagic) return new WeaponPassiveBloodMagic(weaponBase);
            return null;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public WeaponPassiveFactory() : base()
        {
        }
    }
}
