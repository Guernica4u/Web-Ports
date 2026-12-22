using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts._Data;
using Utility;
using Assets.Scripts._Data.Tomes;
using Assets.Scripts.UI.Mouse;
using System.IO;
using Newtonsoft.Json;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSaves;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5499

using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.MapGeneration.MapEvents;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Progression;
using Inventory__Items__Pickups.Xp_and_Levels;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Saves___Serialization.Progression.Stats
{

    public static partial class TrackStats
    {
        public static Action A_PotBroken; // static @0x0
        public static string minesWeaponDamageSource; // static @0x8
        public static string tornadoDamageSource; // static @0x10
        public static HashSet<EPickup> nonPowerupPickups; // static @0x18
        public static Dictionary<EMyStat, string> statStrings; // static @0x20
        // RVA: 0x414D90 VA: 0x180414D90
        public static void Init()
        {
            RuntimeHelpers.RunClassConstructor(typeof(RunStats).TypeHandle);
            RunStats.Init();
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy, DamageContainer> action21 = Enemy.A_EnemyDied;
            Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(TrackStats.OnEnemyDied);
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
            Action<Enemy, DamageContainer> action25 = Enemy.A_Damage;
            Action<Enemy, DamageContainer> action26 = new Action<Enemy, DamageContainer>(TrackStats.OnEnemyDamage);
            Delegate delegate2 = Delegate.Combine(action25, action26);
            if (delegate2 != null)
            {
                Action<Enemy, DamageContainer> action27 = delegate2 as Action<Enemy, DamageContainer>;
                if (action27 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_Damage = action27;
                Action<Enemy, DamageContainer> action28 = delegate2 as Action<Enemy, DamageContainer>;
                if (action28 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_Damage = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(PlayerInventory).TypeHandle);
            Action<PlayerInventory, int> action29 = PlayerInventory.A_GoldChange;
            Action<PlayerInventory, int> action210 = new Action<PlayerInventory, int>(TrackStats.OnGoldChange);
            Delegate delegate3 = Delegate.Combine(action29, action210);
            if (delegate3 != null)
            {
                Action<PlayerInventory, int> action211 = delegate3 as Action<PlayerInventory, int>;
                if (action211 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerInventory.A_GoldChange = action211;
                Action<PlayerInventory, int> action212 = delegate3 as Action<PlayerInventory, int>;
                if (action212 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerInventory.A_GoldChange = null;
            }
            Action<int> action11 = ProgressionSaveFile.A_SilverChanged;
            Action<int> action12 = new Action<int>(TrackStats.OnSilverChange);
            Delegate delegate4 = Delegate.Combine(action11, action12);
            if (delegate4 != null)
            {
                Action<int> action13 = delegate4 as Action<int>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                ProgressionSaveFile.A_SilverChanged = action13;
                Action<int> action14 = delegate4 as Action<int>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ProgressionSaveFile.A_SilverChanged = null;
            }
            Action action1 = ChestWindowUi.A_Close;
            Action action2 = new Action(TrackStats.OnChestOpened);
            Delegate delegate5 = Delegate.Combine(action1, action2);
            if (delegate5 != null)
            {
                Action action = delegate5 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                ChestWindowUi.A_Close = action;
                Action action3 = delegate5 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ChestWindowUi.A_Close = null;
            }
            Action<EItem> action15 = ItemInventory.A_ItemAdded;
            Action<EItem> action16 = new Action<EItem>(TrackStats.OnItemAdded);
            Delegate delegate6 = Delegate.Combine(action15, action16);
            if (delegate6 != null)
            {
                Action<EItem> action17 = delegate6 as Action<EItem>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                ItemInventory.A_ItemAdded = action17;
                Action<EItem> action18 = delegate6 as Action<EItem>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ItemInventory.A_ItemAdded = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            Action<MyAchievement> action19 = MyAchievements.A_Unlocked;
            Action<MyAchievement> action110 = new Action<MyAchievement>(TrackStats.OnAchievementUnlocked);
            Delegate delegate7 = Delegate.Combine(action19, action110);
            if (delegate7 != null)
            {
                Action<MyAchievement> action111 = delegate7 as Action<MyAchievement>;
                if (action111 == null)
                {
                    throw new InvalidCastException();
                }
                MyAchievements.A_Unlocked = action111;
                Action<MyAchievement> action112 = delegate7 as Action<MyAchievement>;
                if (action112 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyAchievements.A_Unlocked = null;
            }
            Action<UnlockableBase> action113 = ProgressionSaveFile.A_UnlockablePurchased;
            Action<UnlockableBase> action114 = new Action<UnlockableBase>(TrackStats.OnUnlockPurchased);
            Delegate delegate8 = Delegate.Combine(action113, action114);
            if (delegate8 != null)
            {
                Action<UnlockableBase> action115 = delegate8 as Action<UnlockableBase>;
                if (action115 == null)
                {
                    throw new InvalidCastException();
                }
                ProgressionSaveFile.A_UnlockablePurchased = action115;
                Action<UnlockableBase> action116 = delegate8 as Action<UnlockableBase>;
                if (action116 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ProgressionSaveFile.A_UnlockablePurchased = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(WeaponAttack).TypeHandle);
            Action<ProjectileBase> action117 = WeaponAttack.A_SpawnedProjectileSuccessfully;
            Action<ProjectileBase> action118 = new Action<ProjectileBase>(TrackStats.OnProjectileSpawned);
            Delegate delegate9 = Delegate.Combine(action117, action118);
            if (delegate9 != null)
            {
                Action<ProjectileBase> action119 = delegate9 as Action<ProjectileBase>;
                if (action119 == null)
                {
                    throw new InvalidCastException();
                }
                WeaponAttack.A_SpawnedProjectileSuccessfully = action119;
                Action<ProjectileBase> action120 = delegate9 as Action<ProjectileBase>;
                if (action120 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                WeaponAttack.A_SpawnedProjectileSuccessfully = null;
            }
            Action<BaseInteractable, bool> action213 = DetectInteractables.A_Interacted;
            Action<BaseInteractable, bool> action214 = new Action<BaseInteractable, bool>(TrackStats.OnInteracted);
            Delegate delegate10 = Delegate.Combine(action213, action214);
            if (delegate10 != null)
            {
                Action<BaseInteractable, bool> action215 = delegate10 as Action<BaseInteractable, bool>;
                if (action215 == null)
                {
                    throw new InvalidCastException();
                }
                DetectInteractables.A_Interacted = action215;
                Action<BaseInteractable, bool> action216 = delegate10 as Action<BaseInteractable, bool>;
                if (action216 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                DetectInteractables.A_Interacted = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(ChargeShrine).TypeHandle);
            Action<bool> action121 = ChargeShrine.A_Charged;
            Action<bool> action122 = new Action<bool>(TrackStats.OnShrineCharged);
            Delegate delegate11 = Delegate.Combine(action121, action122);
            if (delegate11 != null)
            {
                Action<bool> action123 = delegate11 as Action<bool>;
                if (action123 == null)
                {
                    throw new InvalidCastException();
                }
                ChargeShrine.A_Charged = action123;
                Action<bool> action124 = delegate11 as Action<bool>;
                if (action124 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ChargeShrine.A_Charged = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(InteractableShrineChallenge).TypeHandle);
            Action action4 = InteractableShrineChallenge.A_Completed;
            Action action5 = new Action(TrackStats.OnChallengeShrineCompleted);
            Delegate delegate12 = Delegate.Combine(action4, action5);
            if (delegate12 != null)
            {
                Action action6 = delegate12 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                InteractableShrineChallenge.A_Completed = action6;
                Action action7 = delegate12 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableShrineChallenge.A_Completed = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(InteractableChest).TypeHandle);
            Action action8 = InteractableChest.A_ChestBought;
            Action action9 = new Action(TrackStats.OnChestBought);
            Delegate delegate13 = Delegate.Combine(action8, action9);
            if (delegate13 != null)
            {
                Action action10 = delegate13 as Action;
                if (action10 == null)
                {
                    throw new InvalidCastException();
                }
                InteractableChest.A_ChestBought = action10;
                Action action20 = delegate13 as Action;
                if (action20 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableChest.A_ChestBought = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(InteractableShadyGuy).TypeHandle);
            Action<InteractableShadyGuy> action125 = InteractableShadyGuy.A_ShadyGuyDone;
            Action<InteractableShadyGuy> action126 = new Action<InteractableShadyGuy>(TrackStats.OnShadyGuyUsed);
            Delegate delegate14 = Delegate.Combine(action125, action126);
            if (delegate14 != null)
            {
                Action<InteractableShadyGuy> action127 = delegate14 as Action<InteractableShadyGuy>;
                if (action127 == null)
                {
                    throw new InvalidCastException();
                }
                InteractableShadyGuy.A_ShadyGuyDone = action127;
                Action<InteractableShadyGuy> action128 = delegate14 as Action<InteractableShadyGuy>;
                if (action128 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableShadyGuy.A_ShadyGuyDone = null;
            }
            Action action30 = ItemIceCube.A_FreezeEnemy;
            Action action31 = new Action(TrackStats.OnIcecubeFreezeEnemy);
            Delegate delegate15 = Delegate.Combine(action30, action31);
            if (delegate15 != null)
            {
                Action action32 = delegate15 as Action;
                if (action32 == null)
                {
                    throw new InvalidCastException();
                }
                ItemIceCube.A_FreezeEnemy = action32;
                Action action33 = delegate15 as Action;
                if (action33 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ItemIceCube.A_FreezeEnemy = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(PlayerXp).TypeHandle);
            Action<PlayerXp, int> action217 = PlayerXp.A_XpAdded;
            Action<PlayerXp, int> action218 = new Action<PlayerXp, int>(TrackStats.OnXpAdded);
            Delegate delegate16 = Delegate.Combine(action217, action218);
            if (delegate16 != null)
            {
                Action<PlayerXp, int> action219 = delegate16 as Action<PlayerXp, int>;
                if (action219 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerXp.A_XpAdded = action219;
                Action<PlayerXp, int> action220 = delegate16 as Action<PlayerXp, int>;
                if (action220 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerXp.A_XpAdded = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action<PlayerHealth, DamageContainer, bool> action34 = PlayerHealth.A_TakeDamage;
            Action<PlayerHealth, DamageContainer, bool> action35 = new Action<PlayerHealth, DamageContainer, bool>(TrackStats.OnPlayerTakeDamage);
            Delegate delegate17 = Delegate.Combine(action34, action35);
            if (delegate17 != null)
            {
                Action<PlayerHealth, DamageContainer, bool> action36 = delegate17 as Action<PlayerHealth, DamageContainer, bool>;
                if (action36 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_TakeDamage = action36;
                Action<PlayerHealth, DamageContainer, bool> action37 = delegate17 as Action<PlayerHealth, DamageContainer, bool>;
                if (action37 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_TakeDamage = null;
            }
            Action<Enemy> action129 = PlayerHealth.A_Evaded;
            Action<Enemy> action130 = new Action<Enemy>(TrackStats.OnEvade);
            Delegate delegate18 = Delegate.Combine(action129, action130);
            if (delegate18 != null)
            {
                Action<Enemy> action131 = delegate18 as Action<Enemy>;
                if (action131 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_Evaded = action131;
                Action<Enemy> action132 = delegate18 as Action<Enemy>;
                if (action132 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_Evaded = null;
            }
            Action<int> action133 = PlayerHealth.A_LifestealHealing;
            Action<int> action134 = new Action<int>(TrackStats.OnLifestealHealing);
            Delegate delegate19 = Delegate.Combine(action133, action134);
            if (delegate19 != null)
            {
                Action<int> action135 = delegate19 as Action<int>;
                if (action135 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_LifestealHealing = action135;
                Action<int> action136 = delegate19 as Action<int>;
                if (action136 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_LifestealHealing = null;
            }
            Action action38 = PlayerHealth.A_Died;
            Action action39 = new Action(TrackStats.OnDead);
            Delegate delegate20 = Delegate.Combine(action38, action39);
            if (delegate20 != null)
            {
                Action action40 = delegate20 as Action;
                if (action40 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_Died = action40;
                Action action41 = delegate20 as Action;
                if (action41 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_Died = null;
            }
            Action<Pickup> action137 = Pickup.A_PickupTriggered;
            Action<Pickup> action138 = new Action<Pickup>(TrackStats.OnPickup);
            Delegate delegate21 = Delegate.Combine(action137, action138);
            if (delegate21 != null)
            {
                Action<Pickup> action139 = delegate21 as Action<Pickup>;
                if (action139 == null)
                {
                    throw new InvalidCastException();
                }
                Pickup.A_PickupTriggered = action139;
                Action<Pickup> action140 = delegate21 as Action<Pickup>;
                if (action140 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Pickup.A_PickupTriggered = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(InteractableMicrowave).TypeHandle);
            Action action42 = InteractableMicrowave.A_Exploded;
            Action action43 = new Action(TrackStats.OnMicrowaveExploded);
            Delegate delegate22 = Delegate.Combine(action42, action43);
            if (delegate22 != null)
            {
                Action action44 = delegate22 as Action;
                if (action44 == null)
                {
                    throw new InvalidCastException();
                }
                InteractableMicrowave.A_Exploded = action44;
                Action action45 = delegate22 as Action;
                if (action45 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableMicrowave.A_Exploded = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(ItemKevin).TypeHandle);
            Action<int> action141 = ItemKevin.A_PunchedByKevin;
            Action<int> action142 = new Action<int>(TrackStats.OnPunchedByKevin);
            Delegate delegate23 = Delegate.Combine(action141, action142);
            if (delegate23 != null)
            {
                Action<int> action143 = delegate23 as Action<int>;
                if (action143 == null)
                {
                    throw new InvalidCastException();
                }
                ItemKevin.A_PunchedByKevin = action143;
                Action<int> action144 = delegate23 as Action<int>;
                if (action144 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ItemKevin.A_PunchedByKevin = null;
            }
        }
        // RVA: 0x413480 VA: 0x180413480
        public static void Cleanup()
        {
            RuntimeHelpers.RunClassConstructor(typeof(RunStats).TypeHandle);
            RunStats.Cleanup();
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy, DamageContainer> action21 = Enemy.A_EnemyDied;
            Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(TrackStats.OnEnemyDied);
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
            Action<Enemy, DamageContainer> action25 = Enemy.A_Damage;
            Action<Enemy, DamageContainer> action26 = new Action<Enemy, DamageContainer>(TrackStats.OnEnemyDamage);
            Delegate delegate2 = Delegate.Remove(action25, action26);
            if (delegate2 != null)
            {
                Action<Enemy, DamageContainer> action27 = delegate2 as Action<Enemy, DamageContainer>;
                if (action27 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_Damage = action27;
                Action<Enemy, DamageContainer> action28 = delegate2 as Action<Enemy, DamageContainer>;
                if (action28 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_Damage = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(PlayerInventory).TypeHandle);
            Action<PlayerInventory, int> action29 = PlayerInventory.A_GoldChange;
            Action<PlayerInventory, int> action210 = new Action<PlayerInventory, int>(TrackStats.OnGoldChange);
            Delegate delegate3 = Delegate.Remove(action29, action210);
            if (delegate3 != null)
            {
                Action<PlayerInventory, int> action211 = delegate3 as Action<PlayerInventory, int>;
                if (action211 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerInventory.A_GoldChange = action211;
                Action<PlayerInventory, int> action212 = delegate3 as Action<PlayerInventory, int>;
                if (action212 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerInventory.A_GoldChange = null;
            }
            Action<int> action11 = ProgressionSaveFile.A_SilverChanged;
            Action<int> action12 = new Action<int>(TrackStats.OnSilverChange);
            Delegate delegate4 = Delegate.Remove(action11, action12);
            if (delegate4 != null)
            {
                Action<int> action13 = delegate4 as Action<int>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                ProgressionSaveFile.A_SilverChanged = action13;
                Action<int> action14 = delegate4 as Action<int>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ProgressionSaveFile.A_SilverChanged = null;
            }
            Action action1 = ChestWindowUi.A_Close;
            Action action2 = new Action(TrackStats.OnChestOpened);
            Delegate delegate5 = Delegate.Remove(action1, action2);
            if (delegate5 != null)
            {
                Action action = delegate5 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                ChestWindowUi.A_Close = action;
                Action action3 = delegate5 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ChestWindowUi.A_Close = null;
            }
            Action<EItem> action15 = ItemInventory.A_ItemAdded;
            Action<EItem> action16 = new Action<EItem>(TrackStats.OnItemAdded);
            Delegate delegate6 = Delegate.Remove(action15, action16);
            if (delegate6 != null)
            {
                Action<EItem> action17 = delegate6 as Action<EItem>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                ItemInventory.A_ItemAdded = action17;
                Action<EItem> action18 = delegate6 as Action<EItem>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ItemInventory.A_ItemAdded = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            Action<MyAchievement> action19 = MyAchievements.A_Unlocked;
            Action<MyAchievement> action110 = new Action<MyAchievement>(TrackStats.OnAchievementUnlocked);
            Delegate delegate7 = Delegate.Remove(action19, action110);
            if (delegate7 != null)
            {
                Action<MyAchievement> action111 = delegate7 as Action<MyAchievement>;
                if (action111 == null)
                {
                    throw new InvalidCastException();
                }
                MyAchievements.A_Unlocked = action111;
                Action<MyAchievement> action112 = delegate7 as Action<MyAchievement>;
                if (action112 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyAchievements.A_Unlocked = null;
            }
            Action<UnlockableBase> action113 = ProgressionSaveFile.A_UnlockablePurchased;
            Action<UnlockableBase> action114 = new Action<UnlockableBase>(TrackStats.OnUnlockPurchased);
            Delegate delegate8 = Delegate.Remove(action113, action114);
            if (delegate8 != null)
            {
                Action<UnlockableBase> action115 = delegate8 as Action<UnlockableBase>;
                if (action115 == null)
                {
                    throw new InvalidCastException();
                }
                ProgressionSaveFile.A_UnlockablePurchased = action115;
                Action<UnlockableBase> action116 = delegate8 as Action<UnlockableBase>;
                if (action116 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ProgressionSaveFile.A_UnlockablePurchased = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(WeaponAttack).TypeHandle);
            Action<ProjectileBase> action117 = WeaponAttack.A_SpawnedProjectileSuccessfully;
            Action<ProjectileBase> action118 = new Action<ProjectileBase>(TrackStats.OnProjectileSpawned);
            Delegate delegate9 = Delegate.Remove(action117, action118);
            if (delegate9 != null)
            {
                Action<ProjectileBase> action119 = delegate9 as Action<ProjectileBase>;
                if (action119 == null)
                {
                    throw new InvalidCastException();
                }
                WeaponAttack.A_SpawnedProjectileSuccessfully = action119;
                Action<ProjectileBase> action120 = delegate9 as Action<ProjectileBase>;
                if (action120 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                WeaponAttack.A_SpawnedProjectileSuccessfully = null;
            }
            Action<BaseInteractable, bool> action213 = DetectInteractables.A_Interacted;
            Action<BaseInteractable, bool> action214 = new Action<BaseInteractable, bool>(TrackStats.OnInteracted);
            Delegate delegate10 = Delegate.Remove(action213, action214);
            if (delegate10 != null)
            {
                Action<BaseInteractable, bool> action215 = delegate10 as Action<BaseInteractable, bool>;
                if (action215 == null)
                {
                    throw new InvalidCastException();
                }
                DetectInteractables.A_Interacted = action215;
                Action<BaseInteractable, bool> action216 = delegate10 as Action<BaseInteractable, bool>;
                if (action216 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                DetectInteractables.A_Interacted = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(ChargeShrine).TypeHandle);
            Action<bool> action121 = ChargeShrine.A_Charged;
            Action<bool> action122 = new Action<bool>(TrackStats.OnShrineCharged);
            Delegate delegate11 = Delegate.Remove(action121, action122);
            if (delegate11 != null)
            {
                Action<bool> action123 = delegate11 as Action<bool>;
                if (action123 == null)
                {
                    throw new InvalidCastException();
                }
                ChargeShrine.A_Charged = action123;
                Action<bool> action124 = delegate11 as Action<bool>;
                if (action124 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ChargeShrine.A_Charged = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(InteractableShrineChallenge).TypeHandle);
            Action action4 = InteractableShrineChallenge.A_Completed;
            Action action5 = new Action(TrackStats.OnChallengeShrineCompleted);
            Delegate delegate12 = Delegate.Remove(action4, action5);
            if (delegate12 != null)
            {
                Action action6 = delegate12 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                InteractableShrineChallenge.A_Completed = action6;
                Action action7 = delegate12 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableShrineChallenge.A_Completed = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(InteractableChest).TypeHandle);
            Action action8 = InteractableChest.A_ChestBought;
            Action action9 = new Action(TrackStats.OnChestBought);
            Delegate delegate13 = Delegate.Remove(action8, action9);
            if (delegate13 != null)
            {
                Action action10 = delegate13 as Action;
                if (action10 == null)
                {
                    throw new InvalidCastException();
                }
                InteractableChest.A_ChestBought = action10;
                Action action20 = delegate13 as Action;
                if (action20 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableChest.A_ChestBought = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(InteractableShadyGuy).TypeHandle);
            Action<InteractableShadyGuy> action125 = InteractableShadyGuy.A_ShadyGuyDone;
            Action<InteractableShadyGuy> action126 = new Action<InteractableShadyGuy>(TrackStats.OnShadyGuyUsed);
            Delegate delegate14 = Delegate.Remove(action125, action126);
            if (delegate14 != null)
            {
                Action<InteractableShadyGuy> action127 = delegate14 as Action<InteractableShadyGuy>;
                if (action127 == null)
                {
                    throw new InvalidCastException();
                }
                InteractableShadyGuy.A_ShadyGuyDone = action127;
                Action<InteractableShadyGuy> action128 = delegate14 as Action<InteractableShadyGuy>;
                if (action128 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableShadyGuy.A_ShadyGuyDone = null;
            }
            Action action30 = ItemIceCube.A_FreezeEnemy;
            Action action31 = new Action(TrackStats.OnIcecubeFreezeEnemy);
            Delegate delegate15 = Delegate.Combine(action30, action31);
            if (delegate15 != null)
            {
                Action action32 = delegate15 as Action;
                if (action32 == null)
                {
                    throw new InvalidCastException();
                }
                ItemIceCube.A_FreezeEnemy = action32;
                Action action33 = delegate15 as Action;
                if (action33 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ItemIceCube.A_FreezeEnemy = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(PlayerXp).TypeHandle);
            Action<PlayerXp, int> action217 = PlayerXp.A_XpAdded;
            Action<PlayerXp, int> action218 = new Action<PlayerXp, int>(TrackStats.OnXpAdded);
            Delegate delegate16 = Delegate.Remove(action217, action218);
            if (delegate16 != null)
            {
                Action<PlayerXp, int> action219 = delegate16 as Action<PlayerXp, int>;
                if (action219 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerXp.A_XpAdded = action219;
                Action<PlayerXp, int> action220 = delegate16 as Action<PlayerXp, int>;
                if (action220 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerXp.A_XpAdded = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action<PlayerHealth, DamageContainer, bool> action34 = PlayerHealth.A_TakeDamage;
            Action<PlayerHealth, DamageContainer, bool> action35 = new Action<PlayerHealth, DamageContainer, bool>(TrackStats.OnPlayerTakeDamage);
            Delegate delegate17 = Delegate.Remove(action34, action35);
            if (delegate17 != null)
            {
                Action<PlayerHealth, DamageContainer, bool> action36 = delegate17 as Action<PlayerHealth, DamageContainer, bool>;
                if (action36 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_TakeDamage = action36;
                Action<PlayerHealth, DamageContainer, bool> action37 = delegate17 as Action<PlayerHealth, DamageContainer, bool>;
                if (action37 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_TakeDamage = null;
            }
            Action<Enemy> action129 = PlayerHealth.A_Evaded;
            Action<Enemy> action130 = new Action<Enemy>(TrackStats.OnEvade);
            Delegate delegate18 = Delegate.Remove(action129, action130);
            if (delegate18 != null)
            {
                Action<Enemy> action131 = delegate18 as Action<Enemy>;
                if (action131 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_Evaded = action131;
                Action<Enemy> action132 = delegate18 as Action<Enemy>;
                if (action132 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_Evaded = null;
            }
            Action<int> action133 = PlayerHealth.A_LifestealHealing;
            Action<int> action134 = new Action<int>(TrackStats.OnLifestealHealing);
            Delegate delegate19 = Delegate.Remove(action133, action134);
            if (delegate19 != null)
            {
                Action<int> action135 = delegate19 as Action<int>;
                if (action135 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_LifestealHealing = action135;
                Action<int> action136 = delegate19 as Action<int>;
                if (action136 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_LifestealHealing = null;
            }
            Action action38 = PlayerHealth.A_Died;
            Action action39 = new Action(TrackStats.OnDead);
            Delegate delegate20 = Delegate.Remove(action38, action39);
            if (delegate20 != null)
            {
                Action action40 = delegate20 as Action;
                if (action40 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_Died = action40;
                Action action41 = delegate20 as Action;
                if (action41 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_Died = null;
            }
            Action<Pickup> action137 = Pickup.A_PickupTriggered;
            Action<Pickup> action138 = new Action<Pickup>(TrackStats.OnPickup);
            Delegate delegate21 = Delegate.Remove(action137, action138);
            if (delegate21 != null)
            {
                Action<Pickup> action139 = delegate21 as Action<Pickup>;
                if (action139 == null)
                {
                    throw new InvalidCastException();
                }
                Pickup.A_PickupTriggered = action139;
                Action<Pickup> action140 = delegate21 as Action<Pickup>;
                if (action140 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Pickup.A_PickupTriggered = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(InteractableMicrowave).TypeHandle);
            Action action42 = InteractableMicrowave.A_Exploded;
            Action action43 = new Action(TrackStats.OnMicrowaveExploded);
            Delegate delegate22 = Delegate.Remove(action42, action43);
            if (delegate22 != null)
            {
                Action action44 = delegate22 as Action;
                if (action44 == null)
                {
                    throw new InvalidCastException();
                }
                InteractableMicrowave.A_Exploded = action44;
                Action action45 = delegate22 as Action;
                if (action45 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableMicrowave.A_Exploded = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(ItemKevin).TypeHandle);
            Action<int> action141 = ItemKevin.A_PunchedByKevin;
            Action<int> action142 = new Action<int>(TrackStats.OnPunchedByKevin);
            Delegate delegate23 = Delegate.Remove(action141, action142);
            if (delegate23 != null)
            {
                Action<int> action143 = delegate23 as Action<int>;
                if (action143 == null)
                {
                    throw new InvalidCastException();
                }
                ItemKevin.A_PunchedByKevin = action143;
                Action<int> action144 = delegate23 as Action<int>;
                if (action144 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ItemKevin.A_PunchedByKevin = null;
            }
        }
        // RVA: 0x413290 VA: 0x180413290
        public static void AddValue(EMyStat stat, int value)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
            RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
            string text1 = TrackStats.GetStatString(stat);
            MyStats.AddValue(text1, (float)(value));
            RuntimeHelpers.RunClassConstructor(typeof(RunStats).TypeHandle);
            string text2 = TrackStats.GetStatString(stat);
            RunStats.AddValue(text2, value); return;
        }
        // RVA: 0x4133F0 VA: 0x1804133F0
        public static void AddValue(string statKey, int value)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
            MyStats.AddValue(statKey, (float)(value));
            RuntimeHelpers.RunClassConstructor(typeof(RunStats).TypeHandle);
            RunStats.AddValue(statKey, value); return;
        }
        // RVA: 0x4175C0 VA: 0x1804175C0
        public static void OnGoldChange(PlayerInventory inv, int amount)
        {
            if (amount > 0)
            {
                RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
                TrackStats.AddValue(EMyStat.goldEarned, amount); return;
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
                TrackStats.AddValue(EMyStat.goldSpent, -amount); return;
            }
        }
        // RVA: 0x417DC0 VA: 0x180417DC0
        public static void OnSilverChange(int change)
        {
            if (change <= 0)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
            TrackStats.AddValue(EMyStat.silverEarned, change); return;
        }
        // RVA: 0x4169C0 VA: 0x1804169C0
        public static void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
        {
            object obj15;
            float num1 = 0;
            RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
            TrackStats.AddValue(EMyStat.kills, 1);
            if (enemy != null)
            {
                goto L_180417562;
            }
            L_180417561:
            throw new NullReferenceException();
            L_180417562:
            if (enemy.IsElite())
            {
                TrackStats.AddValue(EMyStat.eliteKills, 1);
            }
            if (enemy.IsBoss())
            {
                goto L_180417564;
            }
            L_180416b8a:
            if (enemy.IsStageBoss())
            {
                TrackStats.AddValue(EMyStat.bossKills, 1);
                RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                if (MapController.isFinalBossStage)
                {
                    TrackStats.AddValue(EMyStat.finalBossKills, 1);
                }
            }
            RuntimeHelpers.RunClassConstructor(typeof(StatTrackingUtility).TypeHandle);
            EnemyData enemyData1 = enemy.__field_enemyData;
            if (enemyData1 == null)
            {
                throw new NullReferenceException();
            }
            HashSet<EEnemy> hashSet11 = StatTrackingUtility.skeletonEnemies;
            if (hashSet11 == null)
            {
                throw new NullReferenceException();
            }
            if ((bool)(hashSet11.Contains(enemyData1.enemyName)))
            {
                TrackStats.AddValue(EMyStat.skeletonKills, 1);
            }
            EnemyData enemyData2 = enemy.__field_enemyData;
            if (enemyData2 == null)
            {
                throw new NullReferenceException();
            }
            HashSet<EEnemy> hashSet12 = StatTrackingUtility.goblinEnemies;
            if (hashSet12 == null)
            {
                throw new NullReferenceException();
            }
            if ((bool)(hashSet12.Contains(enemyData2.enemyName)))
            {
                TrackStats.AddValue(EMyStat.goblinKills, 1);
            }
            string text1 = StatTrackingUtility.GetKeyKillsEnemy(enemy);
            TrackStats.AddValue(text1, 1);
            if (deathSource != null)
            {
                goto L_180417566;
            }
            L_1804172b7:
            EnemyData enemyData3 = enemy.__field_enemyData;
            if (enemyData3 == null)
            {
                throw new NullReferenceException();
            }
            HashSet<EEnemy> hashSet13 = StatTrackingUtility.wispEnemies;
            if (hashSet13 == null)
            {
                throw new NullReferenceException();
            }
            if ((bool)(hashSet13.Contains(enemyData3.enemyName)))
            {
                goto L_180417568;
            }
            L_1804173ae:
            L_1804173be:
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer1.playerMovement == null)
            {
                throw new NullReferenceException();
            }
            if (((0.1f) > (myPlayer1.playerMovement.avgVelocity)) == false)
            {
                PlayerMovement playerMovement1 = myPlayer1.playerMovement;
            }
            else
            {
                TrackStats.AddValue(EMyStat.standingStillKills, 1);
            }
            MyPlayer myPlayer2 = MyPlayer.Instance;
            if (myPlayer2 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer2.playerMovement == null)
            {
                throw new NullReferenceException();
            }
            if (!(myPlayer2.playerMovement.__field_isTouchingTornado))
            {
                var obj18 = myPlayer2.playerMovement;
            }
            else
            {
                if (deathSource == null)
                {
                    throw new NullReferenceException();
                }
                string text2 = deathSource.damageSource;
                if (text2 == TrackStats.tornadoDamageSource)
                {
                    TrackStats.AddValue(EMyStat.killsInTornadoWithTornado, 1);
                }
            }
            MyPlayer myPlayer3 = MyPlayer.Instance;
            if (myPlayer3 == null)
            {
                throw new NullReferenceException();
            }
            ECharacter eCharacter1 = myPlayer3.character;
            string text3 = StatTrackingUtility.GetKeyKillsCharacter(eCharacter1);
            TrackStats.AddValue(text3, 1);
            return;
            goto L_180417569;
            L_180417568:
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer4 = MyPlayer.Instance;
            if (myPlayer4 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer4.inventory == null)
            {
                throw new NullReferenceException();
            }
            CharacterData characterData1 = myPlayer4.inventory.characterData;
            if (characterData1 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer4.inventory.characterData.eCharacter != ECharacter.Fox)
            {
                goto L_1804173ae;
            }
            TrackStats.AddValue(EMyStat.foxWispsKills, 1);
            goto L_1804173be;
            L_180417569:
            goto L_180417567;
            L_180417566:
            if (!(string.IsNullOrEmpty(deathSource.damageSource)))
            {
                int num2;
                char character1 = ((char)(0));
                Dictionary<string, string> dictionary21 = StatTrackingUtility.keysKillsSources;
                if (dictionary21 == null)
                {
                    throw new NullReferenceException();
                }
                if (!(dictionary21.ContainsKey(deathSource.damageSource)))
                {
                    goto L_18041756a;
                }
                L_180416f94:
                Dictionary<string, string> dictionary22 = StatTrackingUtility.keysKillsSources;
                if (dictionary22 == null)
                {
                    throw new NullReferenceException();
                }
                string text4 = dictionary22[deathSource.damageSource];
                TrackStats.AddValue(text4, 1);
                if (deathSource.element == EElement.Lightning)
                {
                    num2 = 25;
                    TrackStats.AddValue((EMyStat)(num2), 1);
                }
                else if (deathSource.element != EElement.Fire)
                {
                    EElement eElement1 = deathSource.element;
                }
                else
                {
                    num2 = 15;
                    TrackStats.AddValue((EMyStat)(num2), 1);
                }
                string text5 = deathSource.damageSource;
                RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
                if (text5 == PlayerHealth.thornsDamageSource)
                {
                    EnemyData enemyData4 = enemy.__field_enemyData;
                    if (enemyData4 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if ((enemy.__field_enemyData).enemyName == EEnemy.CactusShooter)
                    {
                        TrackStats.AddValue(EMyStat.cactusKillsWithThorns, 1);
                    }
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer5 = MyPlayer.Instance;
                if (myPlayer5 == null)
                {
                    throw new NullReferenceException();
                }
                if (myPlayer5.inventory == null)
                {
                    throw new NullReferenceException();
                }
                CharacterData characterData2 = myPlayer5.inventory.characterData;
                if (characterData2 == null)
                {
                    throw new NullReferenceException();
                }
                if (myPlayer5.inventory.characterData.eCharacter == ECharacter.Athena)
                {
                    string text6 = deathSource.damageSource;
                    RuntimeHelpers.RunClassConstructor(typeof(ItemQuinsMask).TypeHandle);
                    if (text6 == ItemQuinsMask.damageSource)
                    {
                        TrackStats.AddValue(EMyStat.quinsMaskKillsAsAthena, 1);
                    }
                }
                MyPlayer myPlayer6 = MyPlayer.Instance;
                if (myPlayer6 == null)
                {
                    throw new NullReferenceException();
                }
                if (myPlayer6.inventory == null)
                {
                    throw new NullReferenceException();
                }
                CharacterData characterData3 = myPlayer6.inventory.characterData;
                if (characterData3 == null)
                {
                    throw new NullReferenceException();
                }
                if (myPlayer6.inventory.characterData.eCharacter == ECharacter.Birdo)
                {
                    string text7 = deathSource.damageSource;
                    if (text7 == TrackStats.minesWeaponDamageSource)
                    {
                        TrackStats.AddValue(EMyStat.birdoFlyingMinesKills, 1);
                        Type type1 = typeof(EMyStat);
                        string text8 = (EMyStat.birdoFlyingMinesKills).ToString();
                        RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
                        float real1 = MyStats.GetStat(text8);
                        num1 = real1;
                        string text9 = num1.ToString();
                        string text10 = string.Concat("Flying birdo mines kills: ", text9);
                        object obj42 = null;
                    }
                }
                goto L_18041756b;
                L_18041756a:
                string text11 = deathSource.damageSource;
                if (text11 == null)
                {
                    throw new NullReferenceException();
                }
                Dictionary<string, string> dictionary23 = StatTrackingUtility.keysKillsSources;
                char character2 = text11[0];
                RuntimeHelpers.RunClassConstructor(typeof(char).TypeHandle);
                char character3 = char.ToLower(unchecked((char)(unchecked((ushort)(unchecked((ushort)(character2)))))));
                character1 = character3;
                string text12 = (string)((character1).ToString());
                string text13 = deathSource.damageSource;
                if (text13 == null)
                {
                    throw new NullReferenceException();
                }
                string text14 = text13.Substring(1);
                string text15 = string.Concat(text12, text14, "Kills");
                if (dictionary23 == null)
                {
                    throw new NullReferenceException();
                }
                dictionary23.Add(text11, text15);
                goto L_180416f94;
                L_18041756b: ;
            }
            goto L_1804172b7;
            L_180417567:
            goto L_180417565;
            L_180417564:
            if (enemy.IsStageBoss())
            {
                goto L_180416b8a;
            }
            TrackStats.AddValue(EMyStat.minibossKills, 1);
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer7 = MyPlayer.Instance;
            if (myPlayer7 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer7.inventory == null)
            {
                throw new NullReferenceException();
            }
            CharacterData characterData4 = myPlayer7.inventory.characterData;
            if (characterData4 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer7.inventory.characterData.eCharacter != ECharacter.Calcium)
            {
                goto L_180416b8a;
            }
            TrackStats.AddValue(EMyStat.minibossKillsCalcium, 1);
            goto L_180416b8a;
            L_180417565: ;
        }
        // RVA: 0x416950 VA: 0x180416950
        public static void OnEnemyDamage(Enemy enemy, DamageContainer dc)
        {
            if (dc == null)
            {
                throw new NullReferenceException();
            }
            if (!dc.crit)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
            TrackStats.AddValue(EMyStat.crits, 1); return;
        }
        // RVA: 0x4168B0 VA: 0x1804168B0
        public static void OnChestOpened()
        {
            RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
            TrackStats.AddValue(EMyStat.chestsOpened, 1); return;
        }
        // RVA: 0x4177F0 VA: 0x1804177F0
        public static void OnItemAdded(EItem eItem)
        {
            RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
            TrackStats.AddValue(EMyStat.itemsPickedUp, 1); return;
        }
        // RVA: 0x417F50 VA: 0x180417F50
        public static void OnXpAdded(PlayerXp playerXp, int amount)
        {
            RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
            TrackStats.AddValue(EMyStat.xpGained, amount); return;
        }
        // RVA: 0x416500 VA: 0x180416500
        public static void OnAchievementUnlocked(MyAchievement ach)
        {
            RunStats.achievements.Add(ach);
            MyStats.SetValueForce(EMyStat.questsCompleted.ToString(), SaveManager.__field_Instance.progression.achievements.Count);
            if (!(ach is ChallengeData)) return;
            MyAchievements.GetAchievementTypeProgress(EAchievementType.Challenges, out int done, out _, out _);
            MyStats.SetValueForce(EMyStat.challengesCompleted.ToString(), done);
        }
        // RVA: 0x417E20 VA: 0x180417E20
        public static void OnUnlockPurchased(UnlockableBase unlock)
        {
            Type type1 = typeof(EMyStat);
            string text1 = (EMyStat.unlocksPurchased).ToString();
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 != null)
            {
                object obj4;
                if (saveManager1.progression == null)
                {
                    obj4 = saveManager1.progression;
                }
                else
                {
                    HashSet<string> hashSet11 = saveManager1.progression.purchases;
                    if (hashSet11 == null)
                    {
                        obj4 = saveManager1.progression;
                    }
                    else
                    {
                        int num3 = hashSet11.Count;
                        RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
                        MyStats.SetValueForce(text1, (float)(num3));
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x417A80 VA: 0x180417A80
        public static void OnProjectileSpawned(ProjectileBase projectileBase)
        {
            RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
            TrackStats.AddValue(EMyStat.projectilesFired, 1); return;
        }
        // RVA: 0x417690 VA: 0x180417690
        public static void OnInteracted(BaseInteractable interactable, bool success)
        {
            if (interactable == null || !success) return;
            if (interactable is InteractablePot) { AddValue(EMyStat.potsBroken, 1); if (A_PotBroken != null) A_PotBroken(); }
            if (interactable is InteractableShrineMagnet) AddValue(EMyStat.shrineSucc, 1);
        }
        // RVA: 0x417C30 VA: 0x180417C30
        public static void OnShrineCharged(bool notInterrupted)
        {
            RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
            TrackStats.AddValue(EMyStat.shrineCharge, 1);
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            MapData mapData1 = MapController.__field_currentMap;
            if (mapData1 == null)
            {
                throw new NullReferenceException();
            }
            if ((MapController.__field_currentMap).eMap != EMap.Desert)
            {
                return;
            }
            if (!MapEventsDesert.isActiveStorm)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.stageTimer;
            float real2 = MapEventsDesert.currentStormStartedAtTime + 2.0f;
            if (((real1) >= (real2)) == false)
            {
                return;
            }
            TrackStats.AddValue(EMyStat.shrineChargeSandstorm, 1); return;
        }
        // RVA: 0x416810 VA: 0x180416810
        public static void OnChallengeShrineCompleted()
        {
            RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
            TrackStats.AddValue(EMyStat.shrineChallenge, 1); return;
        }
        // RVA: 0x416860 VA: 0x180416860
        public static void OnChestBought()
        {
            RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
            TrackStats.AddValue(EMyStat.chestsBought, 1); return;
        }
        // RVA: 0x417B20 VA: 0x180417B20
        public static void OnShadyGuyUsed(InteractableShadyGuy shadyGuy)
        {
            if (shadyGuy == null)
            {
                throw new NullReferenceException();
            }
            if (unchecked((int)(shadyGuy.rarity)) == 0)
            {
                RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
                TrackStats.AddValue(EMyStat.shadyGuysBlack, 1); return;
            }
            else
            {
                int num1 = unchecked((int)(shadyGuy.rarity)) - 1;
                if (num1 == 0)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
                    TrackStats.AddValue(EMyStat.shadyGuysBlue, 1); return;
                }
                else if (num1 == 1)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
                    TrackStats.AddValue(EMyStat.shadyGuysPink, 1); return;
                }
                else
                {
                    if (num1 != 2)
                    {
                        return;
                    }
                    RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
                    TrackStats.AddValue(EMyStat.shadyGuysGold, 1); return;
                }
            }
        }
        // RVA: 0x417990 VA: 0x180417990
        public static void OnPlayerTakeDamage(PlayerHealth ph, DamageContainer dc, bool brokeShield)
        {
            if (dc != null)
            {
                if (!(dc.damageBlockedByArmor <= 0))
                {
                    int num1 = dc.damageBlockedByArmor;
                    RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
                    TrackStats.AddValue(EMyStat.damageReductionArmor, num1);
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 != null)
                {
                    if (MyPlayer.Instance.character != ECharacter.SirOofie)
                    {
                        return;
                    }
                    if (dc.damageBlockedByArmor <= 0)
                    {
                        return;
                    }
                    int num2 = dc.damageBlockedByArmor;
                    RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
                    TrackStats.AddValue(EMyStat.damageReductionArmorAsKnight, num2); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x417570 VA: 0x180417570
        public static void OnEvade(Enemy attacker)
        {
            RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
            TrackStats.AddValue(EMyStat.evades, 1); return;
        }
        // RVA: 0x417840 VA: 0x180417840
        public static void OnLifestealHealing(int amount)
        {
            RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
            TrackStats.AddValue(EMyStat.lifestealHealing, amount); return;
        }
        // RVA: 0x416900 VA: 0x180416900
        public static void OnDead()
        {
            RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
            TrackStats.AddValue(EMyStat.runs, 1); return;
        }
        // RVA: 0x417640 VA: 0x180417640
        public static void OnIcecubeFreezeEnemy()
        {
            RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
            TrackStats.AddValue(EMyStat.icecubeFreezes, 1); return;
        }
        // RVA: 0x4178E0 VA: 0x1804178E0
        public static void OnPickup(Pickup pickup)
        {
            RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
            if (pickup != null)
            {
                HashSet<EPickup> hashSet11 = TrackStats.nonPowerupPickups;
                if (hashSet11 != null)
                {
                    if ((bool)(hashSet11.Contains(pickup.ePickup)))
                    {
                        return;
                    }
                    TrackStats.AddValue(EMyStat.powerupsUsed, 1); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x417890 VA: 0x180417890
        public static void OnMicrowaveExploded()
        {
            RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
            TrackStats.AddValue(EMyStat.microwavesExploded, 1); return;
        }
        // RVA: 0x417AD0 VA: 0x180417AD0
        public static void OnPunchedByKevin(int times)
        {
            RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
            TrackStats.AddValue(EMyStat.kevinPunches, times); return;
        }
        // RVA: 0x414C60 VA: 0x180414C60
        public static string GetStatString(EMyStat stat)
        {
            if (!TrackStats.statStrings.TryGetValue(stat, out string s)) TrackStats.statStrings.Add(stat, s = stat.ToString());
            return s;
        }
        // RVA: 0x414BF0 VA: 0x180414BF0
        public static string GetCharacterRunsString(ECharacter character)
        {
            Type type1 = typeof(ECharacter);
            string text1 = (character).ToString();
            string text2 = string.Concat("runsAs", text1);
            return text2;
        }
        // RVA: 0x417FA0 VA: 0x180417FA0
        static TrackStats()
        {
            Type type1 = typeof(EWeapon);
            string text1 = (EWeapon.Mine).ToString();
            TrackStats.minesWeaponDamageSource = text1;
            Type type2 = typeof(EWeapon);
            string text2 = (EWeapon.Tornado).ToString();
            TrackStats.tornadoDamageSource = text2;
            HashSet<EPickup> hashSet11 = new HashSet<EPickup>();
            if (hashSet11 == null)
            {
                throw new NullReferenceException();
            }
            var obj6 = (hashSet11.Add((global::Assets.Scripts.Inventory__Items__Pickups.Pickups.EPickup)(1)));
            var obj7 = (hashSet11.Add((global::Assets.Scripts.Inventory__Items__Pickups.Pickups.EPickup)(10)));
            var obj8 = (hashSet11.Add((global::Assets.Scripts.Inventory__Items__Pickups.Pickups.EPickup)(0)));
            TrackStats.nonPowerupPickups = hashSet11;
            Dictionary<EMyStat, string> dictionary21 = new Dictionary<EMyStat, string>();
            TrackStats.statStrings = dictionary21;
        }
    }
}
