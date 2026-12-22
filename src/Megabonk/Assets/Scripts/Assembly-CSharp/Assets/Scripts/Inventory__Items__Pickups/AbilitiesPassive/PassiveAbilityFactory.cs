using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine.Splines;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.MapGeneration;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Managers;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5697

using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive
{

    public static partial class PassiveAbilityFactory
    {
        // RVA: 0x476F20 VA: 0x180476F20
        public static PassiveAbility CreatePassiveAbility(PassiveData passive)
        {
            if (passive == null) return new PassiveAbilityMissing();
            switch (passive.ePassive)
            {
                case EPassive.Bullseye: return new PassiveAbilityBullseye { reuseDc = new DamageContainer(0f, EWeapon.Sniper.ToString()) };
                case EPassive.RngBlessing: return new PassiveAbilityRngBlessing();
                case EPassive.SpeedDemon: return new PassiveAbilitySpeedDemon();
                case EPassive.Reinforced: return new PassiveAbilityReinforced();
                case EPassive.Flowstate: return new PassiveAbilityFlowstate();
                case EPassive.CritHappens: return new PassiveAbilityCritHappens();
                case EPassive.Warrior: return new PassiveAbilityWarrior();
                case EPassive.Flex: return new PassiveAbilityFlex();
                case EPassive.WallClimb: return new PassiveAbilityWallClimb();
                case EPassive.Float: return new PassiveAbilityFloating();
                case EPassive.Enduring: return new PassiveAbilityEnduring();
                case EPassive.Plague: return new PassiveAbilityPlague();
                case EPassive.Quantum: return new PassiveAbilityQuantumXp();
                case EPassive.Shadowstep: return new PassiveAbilityShadowstep();
                case EPassive.Gamba: return new PassiveAbilityGamba();
                case EPassive.Vampire: return new PassiveAbilityVampire();
                case EPassive.Curse: return new PassiveAbilityCurse();
                case EPassive.Stonks: return new PassiveAbilityStonks();
                case EPassive.LockIn: return new PassiveAbilityLockIn();
                case EPassive.Zap: return new PassiveAbilityZooma();
                case EPassive.Hoarder: return new PassiveAbilityHoarder();
                default: return new PassiveAbilityMissing();
            }
        }
    }
}
