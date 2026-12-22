using System.Linq;
using TMPro;
using UnityEngine.UI;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Mouse;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5504

using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Tools;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Hats;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Tomes;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utility;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Saves___Serialization.Progression.Achievements
{

    public static partial class AchievementTracker
    {
        public static float baseMovementSpeed; // static @0x0
        public static float noDamageTimer; // static @0x4
        public static bool hasTakenDamageThisRun; // static @0x8
        public static bool hasDealtDamageThisRun; // static @0x9
        public static int consecutiveIceCrystalCooks; // static @0xc
        public static int consecutiveMoldyCheeseCooks; // static @0x10
        public static int runChestsBought; // static @0x14
        public static bool hasSpawnedLuckTomeQuest; // static @0x18
        public static string a_tacticalGlasses; // static @0x20
        public static string a_bossBuster; // static @0x28
        public static string a_luckTome; // static @0x30
        public static string a_quinsMask; // static @0x38
        public static string a_roberto; // static @0x40
        public static string a_hatSheriff; // static @0x48
        public static string aegisDamageSource; // static @0x50
        public static int chargedShrines; // static @0x58
        public static int chargedShrinesNoInterruptions; // static @0x5c
        public static int totalChargeShrines; // static @0x60
        public static string a_hatPot; // static @0x68
        public static string a_kevin; // static @0x70
        public static int numBoomboxes; // static @0x78
        public static string a_hatTophat; // static @0x80
        public static string a_hatTophatLong; // static @0x88
        // RVA: 0x3F6180 VA: 0x1803F6180
        public static void Init()
        {
            Action action1 = GameManager.A_RunStarted;
            Action action2 = new Action(AchievementTracker.OnRunStarted);
            Delegate delegate1 = Delegate.Combine(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_RunStarted = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_RunStarted = null;
            }
            Action action4 = GameManager.A_StageStarted;
            Action action5 = new Action(AchievementTracker.OnStageStarted);
            Delegate delegate2 = Delegate.Combine(action4, action5);
            if (delegate2 != null)
            {
                Action action6 = delegate2 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_StageStarted = action6;
                Action action7 = delegate2 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_StageStarted = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            Action action8 = MyTime.A_Tick;
            Action action9 = new Action(AchievementTracker.OnTick);
            Delegate delegate3 = Delegate.Combine(action8, action9);
            if (delegate3 != null)
            {
                Action action10 = delegate3 as Action;
                if (action10 == null)
                {
                    throw new InvalidCastException();
                }
                MyTime.A_Tick = action10;
                Action action11 = delegate3 as Action;
                if (action11 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyTime.A_Tick = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy, DamageContainer> action21 = Enemy.A_EnemyDied;
            Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(AchievementTracker.OnEnemyDied);
            Delegate delegate4 = Delegate.Combine(action21, action22);
            if (delegate4 != null)
            {
                Action<Enemy, DamageContainer> action23 = delegate4 as Action<Enemy, DamageContainer>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_EnemyDied = action23;
                Action<Enemy, DamageContainer> action24 = delegate4 as Action<Enemy, DamageContainer>;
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
            Action<Enemy, DamageContainer> action26 = new Action<Enemy, DamageContainer>(AchievementTracker.OnEnemyDamaged);
            Delegate delegate5 = Delegate.Combine(action25, action26);
            if (delegate5 != null)
            {
                Action<Enemy, DamageContainer> action27 = delegate5 as Action<Enemy, DamageContainer>;
                if (action27 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_Damage = action27;
                Action<Enemy, DamageContainer> action28 = delegate5 as Action<Enemy, DamageContainer>;
                if (action28 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_Damage = null;
            }
            Action<bool> action12 = InteractableBossSpawner.A_BossDefeated;
            Action<bool> action13 = new Action<bool>(AchievementTracker.OnStageBossDefeated);
            Delegate delegate6 = Delegate.Combine(action12, action13);
            if (delegate6 != null)
            {
                Action<bool> action14 = delegate6 as Action<bool>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
                InteractableBossSpawner.A_BossDefeated = action14;
                Action<bool> action15 = delegate6 as Action<bool>;
                if (action15 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableBossSpawner.A_BossDefeated = null;
            }
            Action<int> action16 = InteractableBossSpawner.A_NumBossesDefeated;
            Action<int> action17 = new Action<int>(AchievementTracker.OnStageBossDefeatedNum);
            Delegate delegate7 = Delegate.Combine(action16, action17);
            if (delegate7 != null)
            {
                Action<int> action18 = delegate7 as Action<int>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
                InteractableBossSpawner.A_NumBossesDefeated = action18;
                Action<int> action19 = delegate7 as Action<int>;
                if (action19 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableBossSpawner.A_NumBossesDefeated = null;
            }
            Action<bool> action110 = FinalFightController.A_BossDefeated;
            Action<bool> action111 = new Action<bool>(AchievementTracker.OnStageBossDefeated);
            Delegate delegate8 = Delegate.Combine(action110, action111);
            if (delegate8 != null)
            {
                Action<bool> action112 = delegate8 as Action<bool>;
                if (action112 == null)
                {
                    throw new InvalidCastException();
                }
                FinalFightController.A_BossDefeated = action112;
                Action<bool> action113 = delegate8 as Action<bool>;
                if (action113 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                FinalFightController.A_BossDefeated = null;
            }
            Action<float> action114 = FinalFightController.A_BossDefeatedTime;
            Action<float> action115 = new Action<float>(AchievementTracker.OnStageBossDefeatedInTime);
            Delegate delegate9 = Delegate.Combine(action114, action115);
            if (delegate9 != null)
            {
                Action<float> action116 = delegate9 as Action<float>;
                if (action116 == null)
                {
                    throw new InvalidCastException();
                }
                FinalFightController.A_BossDefeatedTime = action116;
                Action<float> action117 = delegate9 as Action<float>;
                if (action117 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                FinalFightController.A_BossDefeatedTime = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(InteractableChest).TypeHandle);
            Action action20 = InteractableChest.A_ChestBought;
            Action action29 = new Action(AchievementTracker.OnChestBought);
            Delegate delegate10 = Delegate.Combine(action20, action29);
            if (delegate10 != null)
            {
                Action action30 = delegate10 as Action;
                if (action30 == null)
                {
                    throw new InvalidCastException();
                }
                InteractableChest.A_ChestBought = action30;
                Action action31 = delegate10 as Action;
                if (action31 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableChest.A_ChestBought = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(ChargeShrine).TypeHandle);
            Action<bool> action118 = ChargeShrine.A_Charged;
            Action<bool> action119 = new Action<bool>(AchievementTracker.OnShrineCharged);
            Delegate delegate11 = Delegate.Combine(action118, action119);
            if (delegate11 != null)
            {
                Action<bool> action120 = delegate11 as Action<bool>;
                if (action120 == null)
                {
                    throw new InvalidCastException();
                }
                ChargeShrine.A_Charged = action120;
                Action<bool> action121 = delegate11 as Action<bool>;
                if (action121 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ChargeShrine.A_Charged = null;
            }
            Action action32 = ChargeShrine.A_ChargeShrineSpawned;
            Action action33 = new Action(AchievementTracker.OnChargeShrineSpawned);
            Delegate delegate12 = Delegate.Combine(action32, action33);
            if (delegate12 != null)
            {
                Action action34 = delegate12 as Action;
                if (action34 == null)
                {
                    throw new InvalidCastException();
                }
                ChargeShrine.A_ChargeShrineSpawned = action34;
                Action action35 = delegate12 as Action;
                if (action35 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ChargeShrine.A_ChargeShrineSpawned = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(InteractableMicrowave).TypeHandle);
            Action<EItem> action122 = InteractableMicrowave.A_Used;
            Action<EItem> action123 = new Action<EItem>(AchievementTracker.OnMicrowaveUsed);
            Delegate delegate13 = Delegate.Combine(action122, action123);
            if (delegate13 != null)
            {
                Action<EItem> action124 = delegate13 as Action<EItem>;
                if (action124 == null)
                {
                    throw new InvalidCastException();
                }
                InteractableMicrowave.A_Used = action124;
                Action<EItem> action125 = delegate13 as Action<EItem>;
                if (action125 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableMicrowave.A_Used = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(GraveyardBossRoom).TypeHandle);
            Action action36 = GraveyardBossRoom.A_BossDied;
            Action action37 = new Action(AchievementTracker.OnGhostBossDied);
            Delegate delegate14 = Delegate.Combine(action36, action37);
            if (delegate14 != null)
            {
                Action action38 = delegate14 as Action;
                if (action38 == null)
                {
                    throw new InvalidCastException();
                }
                GraveyardBossRoom.A_BossDied = action38;
                Action action39 = delegate14 as Action;
                if (action39 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GraveyardBossRoom.A_BossDied = null;
            }
            Action<EStat> action126 = PlayerStatsNew.A_StatUpdate;
            Action<EStat> action127 = new Action<EStat>(AchievementTracker.OnStatUpdate);
            Delegate delegate15 = Delegate.Combine(action126, action127);
            if (delegate15 != null)
            {
                Action<EStat> action128 = delegate15 as Action<EStat>;
                if (action128 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerStatsNew.A_StatUpdate = action128;
                Action<EStat> action129 = delegate15 as Action<EStat>;
                if (action129 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerStatsNew.A_StatUpdate = null;
            }
            Action<WeaponBase> action130 = WeaponInventory.A_WeaponAdded;
            Action<WeaponBase> action131 = new Action<WeaponBase>(AchievementTracker.OnWeaponAddedOrUpgraded);
            Delegate delegate16 = Delegate.Combine(action130, action131);
            if (delegate16 != null)
            {
                Action<WeaponBase> action132 = delegate16 as Action<WeaponBase>;
                if (action132 == null)
                {
                    throw new InvalidCastException();
                }
                WeaponInventory.A_WeaponAdded = action132;
                Action<WeaponBase> action133 = delegate16 as Action<WeaponBase>;
                if (action133 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                WeaponInventory.A_WeaponAdded = null;
            }
            Action<ETome, EStat> action210 = TomeInventory.A_TomeUpgrade;
            Action<ETome, EStat> action211 = new Action<ETome, EStat>(AchievementTracker.OnTomeAddedOrUpgraded);
            Delegate delegate17 = Delegate.Combine(action210, action211);
            if (delegate17 != null)
            {
                Action<ETome, EStat> action212 = delegate17 as Action<ETome, EStat>;
                if (action212 == null)
                {
                    throw new InvalidCastException();
                }
                TomeInventory.A_TomeUpgrade = action212;
                Action<ETome, EStat> action213 = delegate17 as Action<ETome, EStat>;
                if (action213 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                TomeInventory.A_TomeUpgrade = null;
            }
            Action<Pickup> action134 = Pickup.A_PickupTriggered;
            Action<Pickup> action135 = new Action<Pickup>(AchievementTracker.OnPickupTriggered);
            Delegate delegate18 = Delegate.Combine(action134, action135);
            if (delegate18 != null)
            {
                Action<Pickup> action136 = delegate18 as Action<Pickup>;
                if (action136 == null)
                {
                    throw new InvalidCastException();
                }
                Pickup.A_PickupTriggered = action136;
                Action<Pickup> action137 = delegate18 as Action<Pickup>;
                if (action137 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Pickup.A_PickupTriggered = null;
            }
            Action<EItem> action138 = ItemInventory.A_ItemAdded;
            Action<EItem> action139 = new Action<EItem>(AchievementTracker.OnItemAdded);
            Delegate delegate19 = Delegate.Combine(action138, action139);
            if (delegate19 != null)
            {
                Action<EItem> action140 = delegate19 as Action<EItem>;
                if (action140 == null)
                {
                    throw new InvalidCastException();
                }
                ItemInventory.A_ItemAdded = action140;
                Action<EItem> action141 = delegate19 as Action<EItem>;
                if (action141 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ItemInventory.A_ItemAdded = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(PlayerXp).TypeHandle);
            Action<int> action142 = PlayerXp.A_LevelUp;
            Action<int> action143 = new Action<int>(AchievementTracker.OnLevelUp);
            Delegate delegate20 = Delegate.Combine(action142, action143);
            if (delegate20 != null)
            {
                Action<int> action144 = delegate20 as Action<int>;
                if (action144 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerXp.A_LevelUp = action144;
                Action<int> action145 = delegate20 as Action<int>;
                if (action145 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerXp.A_LevelUp = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            Action<PlayerInventory> action146 = MyPlayer.A_PlayerInventoryInitialized;
            Action<PlayerInventory> action147 = new Action<PlayerInventory>(AchievementTracker.OnPLayerInventoryInited);
            Delegate delegate21 = Delegate.Combine(action146, action147);
            if (delegate21 != null)
            {
                Action<PlayerInventory> action148 = delegate21 as Action<PlayerInventory>;
                if (action148 == null)
                {
                    throw new InvalidCastException();
                }
                MyPlayer.A_PlayerInventoryInitialized = action148;
                Action<PlayerInventory> action149 = delegate21 as Action<PlayerInventory>;
                if (action149 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyPlayer.A_PlayerInventoryInitialized = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action<PlayerHealth, DamageContainer, bool> action310 = PlayerHealth.A_TakeDamage;
            Action<PlayerHealth, DamageContainer, bool> action311 = new Action<PlayerHealth, DamageContainer, bool>(AchievementTracker.OnDamageTaken);
            Delegate delegate22 = Delegate.Combine(action310, action311);
            if (delegate22 != null)
            {
                Action<PlayerHealth, DamageContainer, bool> action312 = delegate22 as Action<PlayerHealth, DamageContainer, bool>;
                if (action312 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_TakeDamage = action312;
                Action<PlayerHealth, DamageContainer, bool> action313 = delegate22 as Action<PlayerHealth, DamageContainer, bool>;
                if (action313 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_TakeDamage = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            Action<MyAchievement> action150 = MyAchievements.A_Unlocked;
            Action<MyAchievement> action151 = new Action<MyAchievement>(AchievementTracker.OnUnlock);
            Delegate delegate23 = Delegate.Combine(action150, action151);
            if (delegate23 != null)
            {
                Action<MyAchievement> action152 = delegate23 as Action<MyAchievement>;
                if (action152 == null)
                {
                    throw new InvalidCastException();
                }
                MyAchievements.A_Unlocked = action152;
                Action<MyAchievement> action153 = delegate23 as Action<MyAchievement>;
                if (action153 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyAchievements.A_Unlocked = null;
            }
            Action<UnlockableBase> action154 = UnlocksFooter.A_Purchased;
            Action<UnlockableBase> action155 = new Action<UnlockableBase>(AchievementTracker.OnPurchased);
            Delegate delegate24 = Delegate.Combine(action154, action155);
            if (delegate24 != null)
            {
                Action<UnlockableBase> action156 = delegate24 as Action<UnlockableBase>;
                if (action156 == null)
                {
                    throw new InvalidCastException();
                }
                UnlocksFooter.A_Purchased = action156;
                Action<UnlockableBase> action157 = delegate24 as Action<UnlockableBase>;
                if (action157 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                UnlocksFooter.A_Purchased = null;
            }
            Action action40 = SummonerController.A_FinalSwarmStarted;
            Action action41 = new Action(AchievementTracker.OnFinalSwarmStart);
            Delegate delegate25 = Delegate.Combine(action40, action41);
            if (delegate25 != null)
            {
                Action action42 = delegate25 as Action;
                if (action42 == null)
                {
                    throw new InvalidCastException();
                }
                SummonerController.A_FinalSwarmStarted = action42;
                Action action43 = delegate25 as Action;
                if (action43 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                SummonerController.A_FinalSwarmStarted = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
            Action action44 = TrackStats.A_PotBroken;
            Action action45 = new Action(AchievementTracker.OnPotBroken);
            Delegate delegate26 = Delegate.Combine(action44, action45);
            if (delegate26 != null)
            {
                Action action46 = delegate26 as Action;
                if (action46 == null)
                {
                    throw new InvalidCastException();
                }
                TrackStats.A_PotBroken = action46;
                Action action47 = delegate26 as Action;
                if (action47 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                TrackStats.A_PotBroken = null;
            }
            Action<BaseInteractable, bool> action214 = DetectInteractables.A_Interacted;
            Action<BaseInteractable, bool> action215 = new Action<BaseInteractable, bool>(AchievementTracker.OnInteracted);
            Delegate delegate27 = Delegate.Combine(action214, action215);
            if (delegate27 != null)
            {
                Action<BaseInteractable, bool> action216 = delegate27 as Action<BaseInteractable, bool>;
                if (action216 == null)
                {
                    throw new InvalidCastException();
                }
                DetectInteractables.A_Interacted = action216;
                Action<BaseInteractable, bool> action217 = delegate27 as Action<BaseInteractable, bool>;
                if (action217 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                DetectInteractables.A_Interacted = null;
            }
            Action<float> action158 = InteractableCryptLeave.A_FirstDungeonCompleted;
            Action<float> action159 = new Action<float>(AchievementTracker.OnCryptSpeedrun);
            Delegate delegate28 = Delegate.Combine(action158, action159);
            if (delegate28 != null)
            {
                Action<float> action160 = delegate28 as Action<float>;
                if (action160 == null)
                {
                    throw new InvalidCastException();
                }
                InteractableCryptLeave.A_FirstDungeonCompleted = action160;
                Action<float> action161 = delegate28 as Action<float>;
                if (action161 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableCryptLeave.A_FirstDungeonCompleted = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(InteractablesStatus).TypeHandle);
            Action<string> action162 = InteractablesStatus.A_InteractableUsed;
            Action<string> action163 = new Action<string>(AchievementTracker.OnInteractableUsedDebug);
            Delegate delegate29 = Delegate.Combine(action162, action163);
            if (delegate29 != null)
            {
                Action<string> action164 = delegate29 as Action<string>;
                if (action164 == null)
                {
                    throw new InvalidCastException();
                }
                InteractablesStatus.A_InteractableUsed = action164;
                Action<string> action165 = delegate29 as Action<string>;
                if (action165 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractablesStatus.A_InteractableUsed = null;
            }
            Action action48 = MainMenu.A_MenuOpened;
            Action action49 = new Action(AchievementTracker.OnMainMenuOpened);
            Delegate delegate30 = Delegate.Combine(action48, action49);
            if (delegate30 != null)
            {
                Action action50 = delegate30 as Action;
                if (action50 == null)
                {
                    throw new InvalidCastException();
                }
                MainMenu.A_MenuOpened = action50;
                Action action51 = delegate30 as Action;
                if (action51 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MainMenu.A_MenuOpened = null;
            }
            Action action52 = LateFixedUpdate.A_LateUpdate;
            Action action53 = new Action(AchievementTracker.OnLateFixedUpdate);
            Delegate delegate31 = Delegate.Combine(action52, action53);
            if (delegate31 != null)
            {
                Action action54 = delegate31 as Action;
                if (action54 == null)
                {
                    throw new InvalidCastException();
                }
                LateFixedUpdate.A_LateUpdate = action54;
                Action action55 = delegate31 as Action;
                if (action55 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                LateFixedUpdate.A_LateUpdate = null;
            }
        }
        // RVA: 0x3F43C0 VA: 0x1803F43C0
        public static void Cleanup()
        {
            Action action1 = GameManager.A_RunStarted;
            Action action2 = new Action(AchievementTracker.OnRunStarted);
            Delegate delegate1 = Delegate.Remove(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_RunStarted = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_RunStarted = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            Action action4 = MyTime.A_Tick;
            Action action5 = new Action(AchievementTracker.OnTick);
            Delegate delegate2 = Delegate.Remove(action4, action5);
            if (delegate2 != null)
            {
                Action action6 = delegate2 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                MyTime.A_Tick = action6;
                Action action7 = delegate2 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyTime.A_Tick = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy, DamageContainer> action21 = Enemy.A_EnemyDied;
            Action<Enemy, DamageContainer> action22 = new Action<Enemy, DamageContainer>(AchievementTracker.OnEnemyDied);
            Delegate delegate3 = Delegate.Remove(action21, action22);
            if (delegate3 != null)
            {
                Action<Enemy, DamageContainer> action23 = delegate3 as Action<Enemy, DamageContainer>;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_EnemyDied = action23;
                Action<Enemy, DamageContainer> action24 = delegate3 as Action<Enemy, DamageContainer>;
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
            Action<Enemy, DamageContainer> action26 = new Action<Enemy, DamageContainer>(AchievementTracker.OnEnemyDamaged);
            Delegate delegate4 = Delegate.Remove(action25, action26);
            if (delegate4 != null)
            {
                Action<Enemy, DamageContainer> action27 = delegate4 as Action<Enemy, DamageContainer>;
                if (action27 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_Damage = action27;
                Action<Enemy, DamageContainer> action28 = delegate4 as Action<Enemy, DamageContainer>;
                if (action28 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_Damage = null;
            }
            Action<bool> action11 = InteractableBossSpawner.A_BossDefeated;
            Action<bool> action12 = new Action<bool>(AchievementTracker.OnStageBossDefeated);
            Delegate delegate5 = Delegate.Remove(action11, action12);
            if (delegate5 != null)
            {
                Action<bool> action13 = delegate5 as Action<bool>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                InteractableBossSpawner.A_BossDefeated = action13;
                Action<bool> action14 = delegate5 as Action<bool>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableBossSpawner.A_BossDefeated = null;
            }
            Action<int> action15 = InteractableBossSpawner.A_NumBossesDefeated;
            Action<int> action16 = new Action<int>(AchievementTracker.OnStageBossDefeatedNum);
            Delegate delegate6 = Delegate.Remove(action15, action16);
            if (delegate6 != null)
            {
                Action<int> action17 = delegate6 as Action<int>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                InteractableBossSpawner.A_NumBossesDefeated = action17;
                Action<int> action18 = delegate6 as Action<int>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableBossSpawner.A_NumBossesDefeated = null;
            }
            Action<bool> action19 = FinalFightController.A_BossDefeated;
            Action<bool> action110 = new Action<bool>(AchievementTracker.OnStageBossDefeated);
            Delegate delegate7 = Delegate.Remove(action19, action110);
            if (delegate7 != null)
            {
                Action<bool> action111 = delegate7 as Action<bool>;
                if (action111 == null)
                {
                    throw new InvalidCastException();
                }
                FinalFightController.A_BossDefeated = action111;
                Action<bool> action112 = delegate7 as Action<bool>;
                if (action112 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                FinalFightController.A_BossDefeated = null;
            }
            Action<float> action113 = FinalFightController.A_BossDefeatedTime;
            Action<float> action114 = new Action<float>(AchievementTracker.OnStageBossDefeatedInTime);
            Delegate delegate8 = Delegate.Remove(action113, action114);
            if (delegate8 != null)
            {
                Action<float> action115 = delegate8 as Action<float>;
                if (action115 == null)
                {
                    throw new InvalidCastException();
                }
                FinalFightController.A_BossDefeatedTime = action115;
                Action<float> action116 = delegate8 as Action<float>;
                if (action116 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                FinalFightController.A_BossDefeatedTime = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(InteractableChest).TypeHandle);
            Action action8 = InteractableChest.A_ChestBought;
            Action action9 = new Action(AchievementTracker.OnChestBought);
            Delegate delegate9 = Delegate.Remove(action8, action9);
            if (delegate9 != null)
            {
                Action action10 = delegate9 as Action;
                if (action10 == null)
                {
                    throw new InvalidCastException();
                }
                InteractableChest.A_ChestBought = action10;
                Action action20 = delegate9 as Action;
                if (action20 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableChest.A_ChestBought = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(ChargeShrine).TypeHandle);
            Action<bool> action117 = ChargeShrine.A_Charged;
            Action<bool> action118 = new Action<bool>(AchievementTracker.OnShrineCharged);
            Delegate delegate10 = Delegate.Remove(action117, action118);
            if (delegate10 != null)
            {
                Action<bool> action119 = delegate10 as Action<bool>;
                if (action119 == null)
                {
                    throw new InvalidCastException();
                }
                ChargeShrine.A_Charged = action119;
                Action<bool> action120 = delegate10 as Action<bool>;
                if (action120 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ChargeShrine.A_Charged = null;
            }
            Action action29 = ChargeShrine.A_ChargeShrineSpawned;
            Action action30 = new Action(AchievementTracker.OnChargeShrineSpawned);
            Delegate delegate11 = Delegate.Remove(action29, action30);
            if (delegate11 != null)
            {
                Action action31 = delegate11 as Action;
                if (action31 == null)
                {
                    throw new InvalidCastException();
                }
                ChargeShrine.A_ChargeShrineSpawned = action31;
                Action action32 = delegate11 as Action;
                if (action32 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ChargeShrine.A_ChargeShrineSpawned = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(InteractableMicrowave).TypeHandle);
            Action<EItem> action121 = InteractableMicrowave.A_Used;
            Action<EItem> action122 = new Action<EItem>(AchievementTracker.OnMicrowaveUsed);
            Delegate delegate12 = Delegate.Remove(action121, action122);
            if (delegate12 != null)
            {
                Action<EItem> action123 = delegate12 as Action<EItem>;
                if (action123 == null)
                {
                    throw new InvalidCastException();
                }
                InteractableMicrowave.A_Used = action123;
                Action<EItem> action124 = delegate12 as Action<EItem>;
                if (action124 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableMicrowave.A_Used = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(GraveyardBossRoom).TypeHandle);
            Action action33 = GraveyardBossRoom.A_BossDied;
            Action action34 = new Action(AchievementTracker.OnGhostBossDied);
            Delegate delegate13 = Delegate.Remove(action33, action34);
            if (delegate13 != null)
            {
                Action action35 = delegate13 as Action;
                if (action35 == null)
                {
                    throw new InvalidCastException();
                }
                GraveyardBossRoom.A_BossDied = action35;
                Action action36 = delegate13 as Action;
                if (action36 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GraveyardBossRoom.A_BossDied = null;
            }
            Action<EStat> action125 = PlayerStatsNew.A_StatUpdate;
            Action<EStat> action126 = new Action<EStat>(AchievementTracker.OnStatUpdate);
            Delegate delegate14 = Delegate.Remove(action125, action126);
            if (delegate14 != null)
            {
                Action<EStat> action127 = delegate14 as Action<EStat>;
                if (action127 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerStatsNew.A_StatUpdate = action127;
                Action<EStat> action128 = delegate14 as Action<EStat>;
                if (action128 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerStatsNew.A_StatUpdate = null;
            }
            Action<WeaponBase> action129 = WeaponInventory.A_WeaponAdded;
            Action<WeaponBase> action130 = new Action<WeaponBase>(AchievementTracker.OnWeaponAddedOrUpgraded);
            Delegate delegate15 = Delegate.Remove(action129, action130);
            if (delegate15 != null)
            {
                Action<WeaponBase> action131 = delegate15 as Action<WeaponBase>;
                if (action131 == null)
                {
                    throw new InvalidCastException();
                }
                WeaponInventory.A_WeaponAdded = action131;
                Action<WeaponBase> action132 = delegate15 as Action<WeaponBase>;
                if (action132 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                WeaponInventory.A_WeaponAdded = null;
            }
            Action<ETome, EStat> action210 = TomeInventory.A_TomeUpgrade;
            Action<ETome, EStat> action211 = new Action<ETome, EStat>(AchievementTracker.OnTomeAddedOrUpgraded);
            Delegate delegate16 = Delegate.Remove(action210, action211);
            if (delegate16 != null)
            {
                Action<ETome, EStat> action212 = delegate16 as Action<ETome, EStat>;
                if (action212 == null)
                {
                    throw new InvalidCastException();
                }
                TomeInventory.A_TomeUpgrade = action212;
                Action<ETome, EStat> action213 = delegate16 as Action<ETome, EStat>;
                if (action213 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                TomeInventory.A_TomeUpgrade = null;
            }
            Action<Pickup> action133 = Pickup.A_PickupTriggered;
            Action<Pickup> action134 = new Action<Pickup>(AchievementTracker.OnPickupTriggered);
            Delegate delegate17 = Delegate.Remove(action133, action134);
            if (delegate17 != null)
            {
                Action<Pickup> action135 = delegate17 as Action<Pickup>;
                if (action135 == null)
                {
                    throw new InvalidCastException();
                }
                Pickup.A_PickupTriggered = action135;
                Action<Pickup> action136 = delegate17 as Action<Pickup>;
                if (action136 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Pickup.A_PickupTriggered = null;
            }
            Action<EItem> action137 = ItemInventory.A_ItemAdded;
            Action<EItem> action138 = new Action<EItem>(AchievementTracker.OnItemAdded);
            Delegate delegate18 = Delegate.Remove(action137, action138);
            if (delegate18 != null)
            {
                Action<EItem> action139 = delegate18 as Action<EItem>;
                if (action139 == null)
                {
                    throw new InvalidCastException();
                }
                ItemInventory.A_ItemAdded = action139;
                Action<EItem> action140 = delegate18 as Action<EItem>;
                if (action140 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ItemInventory.A_ItemAdded = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action<PlayerHealth, DamageContainer, bool> action37 = PlayerHealth.A_TakeDamage;
            Action<PlayerHealth, DamageContainer, bool> action38 = new Action<PlayerHealth, DamageContainer, bool>(AchievementTracker.OnDamageTaken);
            Delegate delegate19 = Delegate.Remove(action37, action38);
            if (delegate19 != null)
            {
                Action<PlayerHealth, DamageContainer, bool> action39 = delegate19 as Action<PlayerHealth, DamageContainer, bool>;
                if (action39 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_TakeDamage = action39;
                Action<PlayerHealth, DamageContainer, bool> action310 = delegate19 as Action<PlayerHealth, DamageContainer, bool>;
                if (action310 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_TakeDamage = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(PlayerXp).TypeHandle);
            Action<int> action141 = PlayerXp.A_LevelUp;
            Action<int> action142 = new Action<int>(AchievementTracker.OnLevelUp);
            Delegate delegate20 = Delegate.Remove(action141, action142);
            if (delegate20 != null)
            {
                Action<int> action143 = delegate20 as Action<int>;
                if (action143 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerXp.A_LevelUp = action143;
                Action<int> action144 = delegate20 as Action<int>;
                if (action144 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerXp.A_LevelUp = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            Action<PlayerInventory> action145 = MyPlayer.A_PlayerInventoryInitialized;
            Action<PlayerInventory> action146 = new Action<PlayerInventory>(AchievementTracker.OnPLayerInventoryInited);
            Delegate delegate21 = Delegate.Remove(action145, action146);
            if (delegate21 != null)
            {
                Action<PlayerInventory> action147 = delegate21 as Action<PlayerInventory>;
                if (action147 == null)
                {
                    throw new InvalidCastException();
                }
                MyPlayer.A_PlayerInventoryInitialized = action147;
                Action<PlayerInventory> action148 = delegate21 as Action<PlayerInventory>;
                if (action148 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyPlayer.A_PlayerInventoryInitialized = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            Action<MyAchievement> action149 = MyAchievements.A_Unlocked;
            Action<MyAchievement> action150 = new Action<MyAchievement>(AchievementTracker.OnUnlock);
            Delegate delegate22 = Delegate.Remove(action149, action150);
            if (delegate22 != null)
            {
                Action<MyAchievement> action151 = delegate22 as Action<MyAchievement>;
                if (action151 == null)
                {
                    throw new InvalidCastException();
                }
                MyAchievements.A_Unlocked = action151;
                Action<MyAchievement> action152 = delegate22 as Action<MyAchievement>;
                if (action152 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MyAchievements.A_Unlocked = null;
            }
            Action<UnlockableBase> action153 = UnlocksFooter.A_Purchased;
            Action<UnlockableBase> action154 = new Action<UnlockableBase>(AchievementTracker.OnPurchased);
            Delegate delegate23 = Delegate.Remove(action153, action154);
            if (delegate23 != null)
            {
                Action<UnlockableBase> action155 = delegate23 as Action<UnlockableBase>;
                if (action155 == null)
                {
                    throw new InvalidCastException();
                }
                UnlocksFooter.A_Purchased = action155;
                Action<UnlockableBase> action156 = delegate23 as Action<UnlockableBase>;
                if (action156 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                UnlocksFooter.A_Purchased = null;
            }
            Action action40 = SummonerController.A_FinalSwarmStarted;
            Action action41 = new Action(AchievementTracker.OnFinalSwarmStart);
            Delegate delegate24 = Delegate.Remove(action40, action41);
            if (delegate24 != null)
            {
                Action action42 = delegate24 as Action;
                if (action42 == null)
                {
                    throw new InvalidCastException();
                }
                SummonerController.A_FinalSwarmStarted = action42;
                Action action43 = delegate24 as Action;
                if (action43 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                SummonerController.A_FinalSwarmStarted = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(TrackStats).TypeHandle);
            Action action44 = TrackStats.A_PotBroken;
            Action action45 = new Action(AchievementTracker.OnPotBroken);
            Delegate delegate25 = Delegate.Remove(action44, action45);
            if (delegate25 != null)
            {
                Action action46 = delegate25 as Action;
                if (action46 == null)
                {
                    throw new InvalidCastException();
                }
                TrackStats.A_PotBroken = action46;
                Action action47 = delegate25 as Action;
                if (action47 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                TrackStats.A_PotBroken = null;
            }
            Action<BaseInteractable, bool> action214 = DetectInteractables.A_Interacted;
            Action<BaseInteractable, bool> action215 = new Action<BaseInteractable, bool>(AchievementTracker.OnInteracted);
            Delegate delegate26 = Delegate.Remove(action214, action215);
            if (delegate26 != null)
            {
                Action<BaseInteractable, bool> action216 = delegate26 as Action<BaseInteractable, bool>;
                if (action216 == null)
                {
                    throw new InvalidCastException();
                }
                DetectInteractables.A_Interacted = action216;
                Action<BaseInteractable, bool> action217 = delegate26 as Action<BaseInteractable, bool>;
                if (action217 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                DetectInteractables.A_Interacted = null;
            }
            Action<float> action157 = InteractableCryptLeave.A_FirstDungeonCompleted;
            Action<float> action158 = new Action<float>(AchievementTracker.OnCryptSpeedrun);
            Delegate delegate27 = Delegate.Remove(action157, action158);
            if (delegate27 != null)
            {
                Action<float> action159 = delegate27 as Action<float>;
                if (action159 == null)
                {
                    throw new InvalidCastException();
                }
                InteractableCryptLeave.A_FirstDungeonCompleted = action159;
                Action<float> action160 = delegate27 as Action<float>;
                if (action160 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableCryptLeave.A_FirstDungeonCompleted = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(InteractablesStatus).TypeHandle);
            Action<string> action161 = InteractablesStatus.A_InteractableUsed;
            Action<string> action162 = new Action<string>(AchievementTracker.OnInteractableUsedDebug);
            Delegate delegate28 = Delegate.Remove(action161, action162);
            if (delegate28 != null)
            {
                Action<string> action163 = delegate28 as Action<string>;
                if (action163 == null)
                {
                    throw new InvalidCastException();
                }
                InteractablesStatus.A_InteractableUsed = action163;
                Action<string> action164 = delegate28 as Action<string>;
                if (action164 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractablesStatus.A_InteractableUsed = null;
            }
            Action action48 = MainMenu.A_MenuOpened;
            Action action49 = new Action(AchievementTracker.OnMainMenuOpened);
            Delegate delegate29 = Delegate.Remove(action48, action49);
            if (delegate29 != null)
            {
                Action action50 = delegate29 as Action;
                if (action50 == null)
                {
                    throw new InvalidCastException();
                }
                MainMenu.A_MenuOpened = action50;
                Action action51 = delegate29 as Action;
                if (action51 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MainMenu.A_MenuOpened = null;
            }
            Action action52 = LateFixedUpdate.A_LateUpdate;
            Action action53 = new Action(AchievementTracker.OnLateFixedUpdate);
            Delegate delegate30 = Delegate.Remove(action52, action53);
            if (delegate30 != null)
            {
                Action action54 = delegate30 as Action;
                if (action54 == null)
                {
                    throw new InvalidCastException();
                }
                LateFixedUpdate.A_LateUpdate = action54;
                Action action55 = delegate30 as Action;
                if (action55 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                LateFixedUpdate.A_LateUpdate = null;
            }
        }
        // RVA: 0x3321E0 VA: 0x1803321E0
        public static void OnFinalSwarmStart()
        {
        }
        // RVA: 0x3FA5E0 VA: 0x1803FA5E0
        public static void OnRunStarted()
        {
            RuntimeHelpers.RunClassConstructor(typeof(AchievementTracker).TypeHandle);
            AchievementTracker.runChestsBought = 0;
            AchievementTracker.hasTakenDamageThisRun = false;
            AchievementTracker.hasDealtDamageThisRun = false;
            AchievementTracker.hasSpawnedLuckTomeQuest = false;
            AchievementTracker.chargedShrines = 0;
            AchievementTracker.chargedShrinesNoInterruptions = 0;
            AchievementTracker.totalChargeShrines = 0;
        }
        // RVA: 0x3FBE20 VA: 0x1803FBE20
        public static void OnStageStarted()
        {
            RuntimeHelpers.RunClassConstructor(typeof(AchievementTracker).TypeHandle);
            AchievementTracker.numBoomboxes = 0;
            AchievementTracker.consecutiveIceCrystalCooks = 0;
            AchievementTracker.consecutiveMoldyCheeseCooks = 0;
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            if (MyAchievements.IsAchievementDone("a_desert"))
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            MapData mapData1 = MapController.__field_currentMap;
            if (mapData1 != null)
            {
                if ((MapController.__field_currentMap).eMap != EMap.Forest)
                {
                    return;
                }
                if (MapController.index != 1)
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 != null)
                {
                    if (MyPlayer.Instance.character != ECharacter.Cl4nk)
                    {
                        return;
                    }
                    MyAchievements.TryUnlock("a_desert"); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3FA1E0 VA: 0x1803FA1E0
        public static void OnPLayerInventoryInited(PlayerInventory inv)
        {
            if (inv != null)
            {
                if (inv.playerStats == null)
                {
                    var obj1 = inv.playerStats;
                }
                else
                {
                    float real1 = inv.playerStats.GetStat(EStat.MoveSpeedMultiplier);
                    RuntimeHelpers.RunClassConstructor(typeof(AchievementTracker).TypeHandle);
                    AchievementTracker.baseMovementSpeed = real1;
                    AchievementTracker.noDamageTimer = 0.0f;
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3FC010 VA: 0x1803FC010
        public static void OnStatUpdate(EStat stat)
        {
            if (!(PlayerStats.HasStats()))
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            if (!(MyAchievements.IsAchievementDone("a_chonkplate")))
            {
                if (unchecked((int)(stat)) == 0)
                {
                    object obj2;
                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                    MyPlayer myPlayer1 = MyPlayer.Instance;
                    if (myPlayer1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (myPlayer1.inventory == null)
                    {
                        throw new NullReferenceException();
                    }
                    PlayerHealth playerHealth1 = myPlayer1.inventory.playerHealth;
                    if (playerHealth1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    int num1 = playerHealth1.maxHp;
                    int num2 = MyAchievements.GetAchievementTargetValue("a_chonkplate");
                    if (!(num1 < num2))
                    {
                        bool flag3 = MyAchievements.TryUnlock("a_chonkplate");
                    }
                }
            }
            if (MyAchievements.IsAchievementDone("a_skuleg"))
            {
                return;
            }
            if (stat != EStat.Difficulty)
            {
                return;
            }
            float real1 = PlayerStats.GetStat(stat);
            int num3 = MyAchievements.GetAchievementTargetValue("a_skuleg");
            if ((real1 * 100.0f >= (float)(num3)) == false)
            {
                float real2 = (float)(num3);
                return;
            }
            MyAchievements.TryUnlock("a_skuleg"); return;
        }
        // RVA: 0x3FC1F0 VA: 0x1803FC1F0
        public static void OnTick()
        {
            GameManager gameManager1 = GameManager.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (gameManager1 == null)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            if (!(MyAchievements.IsAchievementDone("a_aura")))
            {
                if (GameManager.Instance == null)
                {
                    throw new NullReferenceException();
                }
                if (!GameManager.Instance.isPlaying)
                {
                    var obj6 = GameManager.Instance;
                }
                else
                {
                    RuntimeHelpers.RunClassConstructor(typeof(AchievementTracker).TypeHandle);
                    float real1 = AchievementTracker.noDamageTimer;
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    float real2 = real1 + MyTime.fixedDeltaTime;
                    AchievementTracker.noDamageTimer = real2;
                    float real3 = AchievementTracker.noDamageTimer;
                    if (((real3) > (120.0f)) != false)
                    {
                        float real4 = real1 + MyTime.fixedDeltaTime;
                        bool flag3 = MyAchievements.TryUnlock("a_aura");
                    }
                }
            }
            if (!(MyAchievements.IsAchievementDone("a_ghost")))
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real5 = MyTime.finalSwarmTimer;
                int num1 = MyAchievements.GetAchievementTargetValue("a_ghost");
                if ((real5 >= (float)(num1)) == false)
                {
                    float real6 = (float)(num1);
                }
                else
                {
                    bool flag5 = MyAchievements.TryUnlock("a_ghost");
                }
            }
            if (!(MyAchievements.IsAchievementDone("a_bob")))
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real7 = MyTime.finalSwarmTimer;
                int num2 = MyAchievements.GetAchievementTargetValue("a_bob");
                float real8 = (float)(num2 * 60);
                if ((real7 >= real8) != false)
                {
                    bool flag7 = MyAchievements.TryUnlock("a_bob");
                }
            }
            if (!(MyAchievements.IsAchievementDone("a_soulHarvester")))
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real9 = MyTime.finalSwarmTimer;
                int num3 = MyAchievements.GetAchievementTargetValue("a_soulHarvester");
                float real10 = (float)(num3 * 60);
                if ((real9 >= real10) != false)
                {
                    bool flag9 = MyAchievements.TryUnlock("a_soulHarvester");
                }
            }
            if (MyAchievements.IsAchievementDone("a_kills5000"))
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(RunStats).TypeHandle);
            int num4 = RunStats.GetStat(EMyStat.kills);
            if (num4 <= 5000)
            {
                return;
            }
            bool flag11 = MyAchievements.TryUnlock("a_kills5000");
        }
        // RVA: 0x3F82C0 VA: 0x1803F82C0
        public static void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
        {
            float real3;
            object obj43;
            RuntimeHelpers.RunClassConstructor(typeof(AchievementTracker).TypeHandle);
            string text1 = AchievementTracker.a_tacticalGlasses;
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            if (!(MyAchievements.IsAchievementDone(text1)))
            {
                goto L_1803f89f6;
            }
            L_1803f84c1:
            string text2 = AchievementTracker.a_bossBuster;
            if (!(MyAchievements.IsAchievementDone(text2)))
            {
                goto L_1803f89f8;
            }
            L_1803f85f2:
            string text3 = AchievementTracker.a_luckTome;
            if (!(MyAchievements.IsAchievementDone(text3)))
            {
                goto L_1803f89fa;
            }
            L_1803f88b0:
            string text4 = AchievementTracker.a_quinsMask;
            if (!(MyAchievements.IsAchievementDone(text4)))
            {
                goto L_1803f89fc;
            }
            L_1803f89f5:
            string text5 = AchievementTracker.a_roberto;
            if (MyAchievements.IsAchievementDone(text5))
            {
                string text6 = AchievementTracker.a_hatSheriff;
                if (MyAchievements.IsAchievementDone(text6))
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 != null)
                {
                    if (MyPlayer.Instance.character != ECharacter.Cl4nk)
                    {
                        return;
                    }
                    if (enemy != null)
                    {
                        if (!(enemy.IsBoss()))
                        {
                            return;
                        }
                        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                        float real1 = enemy.teleportTime + enemy.__field_spawnedAtTime;
                        float real2 = MyTime.time - (real1);
                        real3 = real2;
                        string text7 = real3.ToString();
                        string text8 = enemy.teleportTime.ToString();
                        string text9 = string.Concat("killed in time: ", text7, "; teleportTime: ", text8);
                        object obj19 = null;
                        string text10 = AchievementTracker.a_hatSheriff;
                        int num2 = MyAchievements.GetAchievementTargetValue(text10);
                        if (((float)(num2) >= real3) == false)
                        {
                            float real4 = (float)(num2);
                            return;
                        }
                        string text11 = AchievementTracker.a_hatSheriff;
                        bool flag8 = MyAchievements.TryUnlock(text11);
                        return;
                    }
                }
            }
            else if (enemy == null)
            {
            }
            else
            {
                EnemyData enemyData1 = enemy.__field_enemyData;
                if (enemyData1 != null)
                {
                    if ((enemy.__field_enemyData).enemyName != EEnemy.GhostInvincible)
                    {
                        string text12 = AchievementTracker.a_hatSheriff;
                        if (MyAchievements.IsAchievementDone(text12))
                        {
                            return;
                        }
                        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                        MyPlayer myPlayer2 = MyPlayer.Instance;
                        if (myPlayer2 != null)
                        {
                            if (MyPlayer.Instance.character != ECharacter.Cl4nk)
                            {
                                return;
                            }
                            if (enemy != null)
                            {
                                if (!(enemy.IsBoss()))
                                {
                                    return;
                                }
                                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                                float real5 = enemy.teleportTime + enemy.__field_spawnedAtTime;
                                float real6 = MyTime.time - (real5);
                                real3 = real6;
                                string text13 = real3.ToString();
                                string text14 = enemy.teleportTime.ToString();
                                string text15 = string.Concat("killed in time: ", text13, "; teleportTime: ", text14);
                                object obj28 = null;
                                string text16 = AchievementTracker.a_hatSheriff;
                                int num3 = MyAchievements.GetAchievementTargetValue(text16);
                                if (((float)(num3) >= real3) == false)
                                {
                                    float real7 = (float)(num3);
                                    return;
                                }
                                string text17 = AchievementTracker.a_hatSheriff;
                                bool flag11 = MyAchievements.TryUnlock(text17);
                                return;
                            }
                        }
                    }
                    else
                    {
                        string text18 = AchievementTracker.a_roberto;
                        bool flag12 = MyAchievements.TryUnlock(text18);
                        string text19 = AchievementTracker.a_hatSheriff;
                        if (MyAchievements.IsAchievementDone(text19))
                        {
                            return;
                        }
                        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                        MyPlayer myPlayer3 = MyPlayer.Instance;
                        if (myPlayer3 != null)
                        {
                            if (MyPlayer.Instance.character != ECharacter.Cl4nk)
                            {
                                return;
                            }
                            if (enemy != null)
                            {
                                if (!(enemy.IsBoss()))
                                {
                                    return;
                                }
                                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                                float real8 = enemy.teleportTime + enemy.__field_spawnedAtTime;
                                float real9 = MyTime.time - (real8);
                                real3 = real9;
                                string text20 = real3.ToString();
                                string text21 = enemy.teleportTime.ToString();
                                string text22 = string.Concat("killed in time: ", text20, "; teleportTime: ", text21);
                                object obj37 = null;
                                string text23 = AchievementTracker.a_hatSheriff;
                                int num4 = MyAchievements.GetAchievementTargetValue(text23);
                                if (((float)(num4) >= real3) == false)
                                {
                                    float real10 = (float)(num4);
                                    return;
                                }
                                string text24 = AchievementTracker.a_hatSheriff;
                                bool flag15 = MyAchievements.TryUnlock(text24);
                                return;
                            }
                        }
                    }
                }
            }
            goto L_1803f89fd;
            L_1803f89fc:
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer4 = MyPlayer.Instance;
            if (myPlayer4 != null)
            {
                if (MyPlayer.Instance.character != ECharacter.Athena)
                {
                    goto L_1803f89f5;
                }
                if (enemy != null)
                {
                    if (!(enemy.IsStageBoss()))
                    {
                        goto L_1803f89f5;
                    }
                    if (deathSource != null)
                    {
                        string text25 = deathSource.damageSource;
                        if (text25 != AchievementTracker.aegisDamageSource)
                        {
                            goto L_1803f89f5;
                        }
                        string text26 = AchievementTracker.a_quinsMask;
                        bool flag18 = MyAchievements.TryUnlock(text26);
                        goto L_1803f89f5;
                    }
                }
            }
            L_1803f89fd:
            goto L_1803f89fb;
            L_1803f89fa:
            if (AchievementTracker.hasSpawnedLuckTomeQuest)
            {
                goto L_1803f88b0;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyRandom).TypeHandle);
            if (MyRandom.random == null)
            {
                obj43 = MyRandom.random;
            }
            else
            {
                double real11 = MyRandom.random.NextDouble();
                string text27 = AchievementTracker.a_luckTome;
                if (DataManager.Instance == null)
                {
                    obj43 = DataManager.Instance;
                }
                else
                {
                    MyAchievement myAchievement1 = DataManager.Instance.GetAchievement(text27);
                    if (myAchievement1 != null)
                    {
                        float real12 = myAchievement1.targetValueFloat * 0.01f;
                        if (((real12) >= ((float)(real11))) == false)
                        {
                            float real13 = (float)(real11);
                            goto L_1803f88b0;
                        }
                        AchievementTracker.hasSpawnedLuckTomeQuest = true;
                        RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
                        if (enemy != null)
                        {
                            EffectManager effectManager1 = EffectManager.Instance;
                            Vector3 vector31 = enemy.GetCenterPosition();
                            float real14 = vector31.z;
                            float real15 = vector31.y;
                            float real16 = vector31.x;
                            float real17 = vector31.x;
                            float real18 = vector31.y;
                            RuntimeHelpers.RunClassConstructor(typeof(RaycastUtility).TypeHandle);
                            Vector3 vector32 = RaycastUtility.RayToGround(new Vector3 { x = real17, y = real18, z = real14 }, 9999.0f);
                            float real21 = Vector3.up.x + Vector3.up.x + vector32.x;
                            float real22 = Vector3.up.y + Vector3.up.y + vector32.y;
                            float real23 = Vector3.up.z + Vector3.up.z + vector32.z;
                            if (effectManager1 == null)
                            {
                                float real24 = vector32.z;
                                float real25 = vector32.y;
                                float real26 = vector32.x;
                                var obj53 = vector32.x;
                                float real27 = vector32.y;
                            }
                            else
                            {
                                float real29 = vector32.z;
                                float real30 = vector32.y;
                                float real31 = vector32.x;
                                float real32 = Vector3.up.x + Vector3.up.x + vector32.x;
                                float real33 = Vector3.up.x + Vector3.up.x + vector32.x;
                                float real34 = Vector3.up.x + Vector3.up.y;
                                float real35 = Vector3.up.x + Vector3.up.z;
                                effectManager1.TrySpawnLuckQuest(new Vector3 { x = real32, y = real22, z = real23 });
                                goto L_1803f88b0;
                            }
                        }
                    }
                }
            }
            L_1803f89fb:
            goto L_1803f89f9;
            L_1803f89f8:
            if (enemy != null)
            {
                if (!(enemy.IsStageBoss()))
                {
                    goto L_1803f85f2;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real36 = MyTime.time;
                float real37 = enemy.__field_spawnedAtTime;
                string text28 = AchievementTracker.a_bossBuster;
                int num5 = MyAchievements.GetAchievementTargetValue(text28);
                if (((float)(num5) >= real36 - real37) == false)
                {
                    float real38 = (float)(num5);
                    goto L_1803f85f2;
                }
                string text29 = AchievementTracker.a_bossBuster;
                bool flag20 = MyAchievements.TryUnlock(text29);
                goto L_1803f85f2;
            }
            L_1803f89f9:
            throw new NullReferenceException();
            L_1803f89f6:
            if (enemy != null)
            {
                if (!(enemy.IsBoss()))
                {
                    goto L_1803f84c1;
                }
                if (enemy.IsStageBoss())
                {
                    goto L_1803f84c1;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real39 = MyTime.time;
                float real40 = enemy.__field_spawnedAtTime;
                string text30 = AchievementTracker.a_tacticalGlasses;
                int num6 = MyAchievements.GetAchievementTargetValue(text30);
                if (((float)(num6) >= real39 - real40) == false)
                {
                    float real41 = (float)(num6);
                }
                else
                {
                    string text31 = AchievementTracker.a_tacticalGlasses;
                    bool flag23 = MyAchievements.TryUnlock(text31);
                }
                goto L_1803f84c1;
            }
            L_1803f89f7:
            throw new NullReferenceException();
        }
        // RVA: 0x3FAC80 VA: 0x1803FAC80
        public static void OnStageBossDefeated(bool isOpeningPortal)
        {
            unsafe
            {
                object obj11;
                object obj22;
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 != null)
                {
                    goto L_1803fbe1b;
                }
                L_1803fbe1a:
                throw new NullReferenceException();
                L_1803fbe1b:
                ECharacter eCharacter1 = myPlayer1.character;
                RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
                if (!(MyAchievements.IsAchievementDone("a_cursedTome")))
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    float real1 = MyTime.runTimer;
                    if (DataManager.Instance == null)
                    {
                        throw new NullReferenceException();
                    }
                    MyAchievement myAchievement1 = DataManager.Instance.GetAchievement("a_cursedTome");
                    if (myAchievement1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    int num1 = myAchievement1.targetValue;
                    float real2 = (float)(num1 * 60);
                    if ((real2 >= real1) != false)
                    {
                        bool flag2 = MyAchievements.TryUnlock("a_cursedTome");
                    }
                }
                RuntimeHelpers.RunClassConstructor(typeof(AchievementGenerator).TypeHandle);
                string text1 = AchievementGenerator.GetSkinAchievementName(eCharacter1, ESkinType.Speedrun);
                if (!(MyAchievements.IsAchievementDone(text1)))
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    float real3 = MyTime.runTimer;
                    int num2 = AchievementGenerator.GetSkinAchValue(ESkinType.Speedrun);
                    float real4 = (float)(num2) * 60.0f;
                    if ((real4 >= real3) != false)
                    {
                        string text2 = AchievementGenerator.GetSkinAchievementName(eCharacter1, ESkinType.Speedrun);
                        bool flag4 = MyAchievements.TryUnlock(text2);
                    }
                }
                string text3 = AchievementGenerator.GetSkinAchievementName(eCharacter1, ESkinType.FinalBoss);
                if (!(MyAchievements.IsAchievementDone(text3)))
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                    if (MapController.isFinalBossStage)
                    {
                        string text4 = AchievementGenerator.GetSkinAchievementName(eCharacter1, ESkinType.FinalBoss);
                        bool flag6 = MyAchievements.TryUnlock(text4);
                    }
                }
                if (!(MyAchievements.IsAchievementDone("a_clank")))
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                    MapData mapData1 = MapController.__field_currentMap;
                    if (mapData1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if ((MapController.__field_currentMap).eMap == EMap.Forest)
                    {
                        if (MapController.index == 0)
                        {
                            bool flag8 = MyAchievements.TryUnlock("a_clank");
                        }
                    }
                }
                if (!(MyAchievements.IsAchievementDone("a_robinette")))
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                    MapData mapData2 = MapController.__field_currentMap;
                    if (mapData2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if ((MapController.__field_currentMap).eMap == EMap.Forest)
                    {
                        if (MapController.index == 1)
                        {
                            bool flag10 = MyAchievements.TryUnlock("a_robinette");
                        }
                    }
                }
                if (!(MyAchievements.IsAchievementDone("a_chadwell")))
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                    MapData mapData3 = MapController.__field_currentMap;
                    if (mapData3 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if ((MapController.__field_currentMap).eMap == EMap.Forest)
                    {
                        if (MapController.index == 2)
                        {
                            bool flag12 = MyAchievements.TryUnlock("a_chadwell");
                        }
                    }
                }
                if (!(MyAchievements.IsAchievementDone("a_ninja")))
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                    MapData mapData4 = MapController.__field_currentMap;
                    if (mapData4 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if ((MapController.__field_currentMap).eMap == EMap.Desert)
                    {
                        if (MapController.index == 0)
                        {
                            bool flag14 = MyAchievements.TryUnlock("a_ninja");
                        }
                    }
                }
                if (!(MyAchievements.IsAchievementDone("a_vlad")))
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                    MapData mapData5 = MapController.__field_currentMap;
                    if (mapData5 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if ((MapController.__field_currentMap).eMap == EMap.Desert)
                    {
                        if (MapController.index == 1)
                        {
                            bool flag16 = MyAchievements.TryUnlock("a_vlad");
                        }
                    }
                }
                if (!(MyAchievements.IsAchievementDone("a_holyBook")))
                {
                    RuntimeHelpers.RunClassConstructor(typeof(AchievementTracker).TypeHandle);
                    if (!(AchievementTracker.hasTakenDamageThisRun))
                    {
                        bool flag18 = MyAchievements.TryUnlock("a_holyBook");
                    }
                }
                if (!(MyAchievements.IsAchievementDone("a_speedBoi")))
                {
                    if (GameManager.Instance == null)
                    {
                        throw new NullReferenceException();
                    }
                    int num3 = GameManager.Instance.bossCurses;
                    if (DataManager.Instance == null)
                    {
                        throw new NullReferenceException();
                    }
                    MyAchievement myAchievement2 = DataManager.Instance.GetAchievement("a_speedBoi");
                    if (myAchievement2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (!(num3 < myAchievement2.targetValue))
                    {
                        bool flag20 = MyAchievements.TryUnlock("a_speedBoi");
                    }
                }
                if (!(MyAchievements.IsAchievementDone("a_gamerGoggles")))
                {
                    MyPlayer myPlayer2 = MyPlayer.Instance;
                    if (myPlayer2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (myPlayer2.inventory == null)
                    {
                        throw new NullReferenceException();
                    }
                    PlayerHealth playerHealth1 = myPlayer2.inventory.playerHealth;
                    if (playerHealth1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    float real5 = playerHealth1.GetHpRatio();
                    if (DataManager.Instance == null)
                    {
                        throw new NullReferenceException();
                    }
                    MyAchievement myAchievement3 = DataManager.Instance.GetAchievement("a_gamerGoggles");
                    if (myAchievement3 == null)
                    {
                        throw new NullReferenceException();
                    }
                    float real6 = (float)(myAchievement3.targetValue) / 100.0f;
                    if ((real6 >= real5) != false)
                    {
                        bool flag22 = MyAchievements.TryUnlock("a_gamerGoggles");
                    }
                }
                if (!(MyAchievements.IsAchievementDone("a_spaceNoodle")))
                {
                    if (eCharacter1 == ECharacter.TonyMcZoom)
                    {
                        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                        MapData mapData6 = MapController.__field_currentMap;
                        if (mapData6 == null)
                        {
                            throw new NullReferenceException();
                        }
                        if ((MapController.__field_currentMap).eMap == EMap.Desert)
                        {
                            MapData mapData7;
                            if (1 != 0)
                            {
                                mapData7 = mapData6;
                            }
                            int num4 = (int)(global::Assets.Scripts.Managers.MapController.index);
                            if (num4 == 1)
                            {
                                bool flag24 = MyAchievements.TryUnlock("a_spaceNoodle");
                            }
                        }
                    }
                }
                if (!(MyAchievements.IsAchievementDone("a_heroSword")))
                {
                    RuntimeHelpers.RunClassConstructor(typeof(RunStats).TypeHandle);
                    int num5 = RunStats.GetStat(EMyStat.powerupsUsed);
                    if (!(num5 > 0))
                    {
                        MyPlayer myPlayer3 = MyPlayer.Instance;
                        if (myPlayer3 == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (myPlayer3.inventory == null)
                        {
                            throw new NullReferenceException();
                        }
                        ItemInventory itemInventory1 = myPlayer3.inventory.itemInventory;
                        if (itemInventory1 == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (itemInventory1.items == null)
                        {
                            throw new NullReferenceException();
                        }
                        int num6 = (int)(itemInventory1.items.Count);
                        if (!(num6 > 0))
                        {
                            RuntimeHelpers.RunClassConstructor(typeof(AchievementTracker).TypeHandle);
                            if (!(AchievementTracker.chargedShrines > 0))
                            {
                                bool flag26 = MyAchievements.TryUnlock("a_heroSword");
                            }
                        }
                    }
                }
                if (!(MyAchievements.IsAchievementDone("a_hatCheese")))
                {
                    RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                    if (MapController.isFinalBossStage)
                    {
                        MyPlayer myPlayer4 = MyPlayer.Instance;
                        if (myPlayer4 == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (MyPlayer.Instance.character == ECharacter.Amog)
                        {
                            MyPlayer myPlayer5 = MyPlayer.Instance;
                            if (myPlayer5 == null)
                            {
                                throw new NullReferenceException();
                            }
                            if (myPlayer5.inventory == null)
                            {
                                throw new NullReferenceException();
                            }
                            ItemInventory itemInventory2 = myPlayer5.inventory.itemInventory;
                            if (itemInventory2 == null)
                            {
                                throw new NullReferenceException();
                            }
                            int num7 = itemInventory2.GetAmount(EItem.MoldyCheese);
                            MyPlayer myPlayer6 = MyPlayer.Instance;
                            if (myPlayer6 == null)
                            {
                                throw new NullReferenceException();
                            }
                            if (myPlayer6.inventory == null)
                            {
                                throw new NullReferenceException();
                            }
                            ItemInventory itemInventory3 = myPlayer6.inventory.itemInventory;
                            if (itemInventory3 == null)
                            {
                                throw new NullReferenceException();
                            }
                            int num8 = itemInventory3.GetAmount(EItem.Snek);
                            if (!(num7 < 8))
                            {
                                if (!(num8 < 1))
                                {
                                    bool flag28 = MyAchievements.TryUnlock("a_hatCheese");
                                }
                            }
                        }
                    }
                }
                if (MyAchievements.IsAchievementDone("a_hatMedieval"))
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                if (!MapController.isFinalBossStage)
                {
                    return;
                }
                MyPlayer myPlayer7 = MyPlayer.Instance;
                if (myPlayer7 == null)
                {
                    throw new NullReferenceException();
                }
                if (MyPlayer.Instance.character != ECharacter.SirOofie)
                {
                    return;
                }
                var obj37 = (global::Assets.Scripts.Managers.MapController.__field_currentMap);
                if (obj37 == null)
                {
                    throw new NullReferenceException();
                }
                int num9 = ((int)obj37.eMap);
                if (num9 != 1)
                {
                    return;
                }
                MyPlayer myPlayer8 = MyPlayer.Instance;
                if (myPlayer8 == null)
                {
                    throw new NullReferenceException();
                }
                if (myPlayer8.inventory == null)
                {
                    throw new NullReferenceException();
                }
                WeaponInventory weaponInventory1 = myPlayer8.inventory.weaponInventory;
                if (weaponInventory1 == null)
                {
                    throw new NullReferenceException();
                }
                int num10 = weaponInventory1.GetWeaponLevel(EWeapon.HeroSword);
                if (num10 <= 0)
                {
                    return;
                }
                MyPlayer myPlayer9 = MyPlayer.Instance;
                if (myPlayer9 == null)
                {
                    throw new NullReferenceException();
                }
                if (myPlayer9.inventory == null)
                {
                    throw new NullReferenceException();
                }
                WeaponInventory weaponInventory2 = myPlayer9.inventory.weaponInventory;
                if (weaponInventory2 == null)
                {
                    throw new NullReferenceException();
                }
                int num11 = weaponInventory2.GetWeaponLevel(EWeapon.CorruptSword);
                if (num11 <= 0)
                {
                    return;
                }
                MyPlayer myPlayer10 = MyPlayer.Instance;
                if (myPlayer10 == null)
                {
                    throw new NullReferenceException();
                }
                if (myPlayer10.inventory == null)
                {
                    throw new NullReferenceException();
                }
                WeaponInventory weaponInventory3 = myPlayer10.inventory.weaponInventory;
                if (weaponInventory3 == null)
                {
                    throw new NullReferenceException();
                }
                int num12 = weaponInventory3.GetWeaponLevel(EWeapon.Scythe);
                if (num12 <= 0)
                {
                    return;
                }
                bool flag30 = MyAchievements.TryUnlock("a_hatMedieval");
                return;
            }
        }
        // RVA: 0x3FA8B0 VA: 0x1803FA8B0
        public static void OnStageBossDefeatedInTime(float time)
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
                if (MyAchievements.IsAchievementDone("a_skin_megachadKevin"))
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                if (!MapController.isFinalBossStage)
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 != null)
                {
                    goto L_1803faadc;
                }
                L_1803faadb:
                throw new NullReferenceException();
                L_1803faadc:
                if (MyPlayer.Instance.character == ECharacter.Megachad)
                {
                    var obj6 = (global::Assets.Scripts.Managers.MapController.__field_currentMap);
                    if (obj6 == null)
                    {
                        throw new NullReferenceException();
                    }
                    int num1 = ((int)obj6.eMap);
                    if (num1 != 1)
                    {
                        return;
                    }
                    MyPlayer myPlayer2 = MyPlayer.Instance;
                    if (myPlayer2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (myPlayer2.playerRenderer == null)
                    {
                        throw new NullReferenceException();
                    }
                    HatData hatData1 = myPlayer2.playerRenderer.currentHat;
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    if (!(hatData1 != null))
                    {
                        return;
                    }
                    if (hatData1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (hatData1.eHat != EHat.Kevin)
                    {
                        return;
                    }
                    int num2 = MyAchievements.GetAchievementTargetValue("a_skin_megachadKevin");
                    if (((float)(num2) >= time) == false)
                    {
                        float real1 = (float)(num2);
                    }
                    else
                    {
                        bool flag3 = MyAchievements.TryUnlock("a_skin_megachadKevin");
                        return;
                    }
                }
                return;
            }
        }
        // RVA: 0x3FAAF0 VA: 0x1803FAAF0
        public static void OnStageBossDefeatedNum(int numBosses)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            if (MyAchievements.IsAchievementDone("a_hatHeadset"))
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                if (MyPlayer.Instance.character != ECharacter.Ninja)
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                MapData mapData1 = MapController.__field_currentMap;
                if (mapData1 != null)
                {
                    MapData mapData2;
                    if ((MapController.__field_currentMap).eMap != EMap.Desert)
                    {
                        return;
                    }
                    if (1 != 0)
                    {
                        mapData2 = mapData1;
                    }
                    var obj4 = (global::Assets.Scripts.Managers.MapController.index);
                    if (obj4 != null)
                    {
                        return;
                    }
                    int num1 = MyAchievements.GetAchievementTargetValue("a_hatHeadset");
                    int num2 = numBosses - 0x1;
                    if (num2 < num1)
                    {
                        return;
                    }
                    MyAchievements.TryUnlock("a_hatHeadset"); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3F8200 VA: 0x1803F8200
        public static void OnDamageTaken(PlayerHealth ph, DamageContainer dc, bool brokeShield)
        {
            RuntimeHelpers.RunClassConstructor(typeof(AchievementTracker).TypeHandle);
            AchievementTracker.noDamageTimer = 0.0f;
            AchievementTracker.hasTakenDamageThisRun = true;
        }
        // RVA: 0x3F8270 VA: 0x1803F8270
        public static void OnEnemyDamaged(Enemy arg1, DamageContainer arg2)
        {
            RuntimeHelpers.RunClassConstructor(typeof(AchievementTracker).TypeHandle);
            AchievementTracker.hasDealtDamageThisRun = true;
        }
        // RVA: 0x3F9C20 VA: 0x1803F9C20
        public static void OnLevelUp(int level)
        {
            object obj3;
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            if (!(MyAchievements.IsAchievementDone("a_armorTome")))
            {
                goto L_1803f9d7d;
            }
            L_1803f9d7c:
            if (MyAchievements.IsAchievementDone("a_bloodyCleaver"))
            {
                if (MyAchievements.IsAchievementDone("a_demonicSoul"))
                {
                    return;
                }
                if (DataManager.Instance == null)
                {
                    obj3 = DataManager.Instance;
                }
                else
                {
                    MyAchievement myAchievement1 = DataManager.Instance.GetAchievement("a_demonicSoul");
                    if (myAchievement1 != null)
                    {
                        if (level < myAchievement1.targetValue)
                        {
                            return;
                        }
                        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                        MyPlayer myPlayer1 = MyPlayer.Instance;
                        if (myPlayer1 != null)
                        {
                            if (MyPlayer.Instance.character != ECharacter.Calcium)
                            {
                                return;
                            }
                            bool flag4 = MyAchievements.TryUnlock("a_demonicSoul");
                            return;
                        }
                    }
                }
            }
            else if (DataManager.Instance == null)
            {
                obj3 = DataManager.Instance;
            }
            else
            {
                MyAchievement myAchievement2 = DataManager.Instance.GetAchievement("a_bloodyCleaver");
                if (myAchievement2 != null)
                {
                    if (level < myAchievement2.targetValue)
                    {
                        if (MyAchievements.IsAchievementDone("a_demonicSoul"))
                        {
                            return;
                        }
                        if (DataManager.Instance == null)
                        {
                            obj3 = DataManager.Instance;
                        }
                        else
                        {
                            MyAchievement myAchievement3 = DataManager.Instance.GetAchievement("a_demonicSoul");
                            if (myAchievement3 != null)
                            {
                                if (level < myAchievement3.targetValue)
                                {
                                    return;
                                }
                                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                                MyPlayer myPlayer2 = MyPlayer.Instance;
                                if (myPlayer2 != null)
                                {
                                    if (MyPlayer.Instance.character != ECharacter.Calcium)
                                    {
                                        return;
                                    }
                                    bool flag6 = MyAchievements.TryUnlock("a_demonicSoul");
                                    return;
                                }
                            }
                        }
                    }
                    else
                    {
                        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                        MyPlayer myPlayer3 = MyPlayer.Instance;
                        if (myPlayer3 != null)
                        {
                            if (MyPlayer.Instance.character != ECharacter.Vlad)
                            {
                                if (MyAchievements.IsAchievementDone("a_demonicSoul"))
                                {
                                    return;
                                }
                                if (DataManager.Instance == null)
                                {
                                    obj3 = DataManager.Instance;
                                }
                                else
                                {
                                    MyAchievement myAchievement4 = DataManager.Instance.GetAchievement("a_demonicSoul");
                                    if (myAchievement4 != null)
                                    {
                                        if (level < myAchievement4.targetValue)
                                        {
                                            return;
                                        }
                                        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                                        MyPlayer myPlayer4 = MyPlayer.Instance;
                                        if (myPlayer4 != null)
                                        {
                                            if (MyPlayer.Instance.character != ECharacter.Calcium)
                                            {
                                                return;
                                            }
                                            bool flag8 = MyAchievements.TryUnlock("a_demonicSoul");
                                            return;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                bool flag9 = MyAchievements.TryUnlock("a_bloodyCleaver");
                                if (MyAchievements.IsAchievementDone("a_demonicSoul"))
                                {
                                    return;
                                }
                                if (DataManager.Instance == null)
                                {
                                    obj3 = DataManager.Instance;
                                }
                                else
                                {
                                    MyAchievement myAchievement5 = DataManager.Instance.GetAchievement("a_demonicSoul");
                                    if (myAchievement5 != null)
                                    {
                                        if (level < myAchievement5.targetValue)
                                        {
                                            return;
                                        }
                                        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                                        MyPlayer myPlayer5 = MyPlayer.Instance;
                                        if (myPlayer5 != null)
                                        {
                                            if (MyPlayer.Instance.character != ECharacter.Calcium)
                                            {
                                                return;
                                            }
                                            bool flag11 = MyAchievements.TryUnlock("a_demonicSoul");
                                            return;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
            L_1803f9d7d:
            if (DataManager.Instance == null)
            {
                obj3 = DataManager.Instance;
            }
            else
            {
                MyAchievement myAchievement6 = DataManager.Instance.GetAchievement("a_armorTome");
                if (myAchievement6 != null)
                {
                    if (level < myAchievement6.targetValue)
                    {
                        goto L_1803f9d7c;
                    }
                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                    MyPlayer myPlayer6 = MyPlayer.Instance;
                    if (myPlayer6 != null)
                    {
                        if (MyPlayer.Instance.character != ECharacter.SirOofie)
                        {
                            goto L_1803f9d7c;
                        }
                        bool flag12 = MyAchievements.TryUnlock("a_armorTome");
                        goto L_1803f9d7c;
                    }
                }
            }
            L_1803f9d7e:
            throw new NullReferenceException();
        }
        // RVA: 0x3321E0 VA: 0x1803321E0
        public static void OnChestBought()
        {
        }
        // RVA: 0x3FA6A0 VA: 0x1803FA6A0
        public static void OnShrineCharged(bool noChargeInterruption)
        {
            RuntimeHelpers.RunClassConstructor(typeof(AchievementTracker).TypeHandle);
            AchievementTracker.chargedShrines += 1;
            if (noChargeInterruption)
            {
                AchievementTracker.chargedShrinesNoInterruptions += 1;
            }
            int num3 = AchievementTracker.totalChargeShrines;
            if (!(AchievementTracker.chargedShrines < num3))
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
                if (!(MyAchievements.IsAchievementDone("a_suckyMagnet")))
                {
                    bool flag2 = MyAchievements.TryUnlock("a_suckyMagnet");
                }
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            if (MyAchievements.IsAchievementDone("a_chaosTome"))
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            if (MapController.index < 2)
            {
                return;
            }
            int num4 = AchievementTracker.totalChargeShrines;
            if (AchievementTracker.chargedShrinesNoInterruptions < num4)
            {
                return;
            }
            MyAchievements.TryUnlock("a_chaosTome"); return;
        }
        // RVA: 0x3F8020 VA: 0x1803F8020
        public static void OnChargeShrineSpawned()
        {
            RuntimeHelpers.RunClassConstructor(typeof(AchievementTracker).TypeHandle);
            AchievementTracker.totalChargeShrines += 1;
        }
        // RVA: 0x3F9FA0 VA: 0x1803F9FA0
        public static void OnMicrowaveUsed(EItem eItem)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            if (!(MyAchievements.IsAchievementDone("a_noelle")))
            {
                if (eItem == EItem.IceCrystal)
                {
                    RuntimeHelpers.RunClassConstructor(typeof(AchievementTracker).TypeHandle);
                    AchievementTracker.consecutiveIceCrystalCooks += 1;
                    int num2 = AchievementTracker.consecutiveIceCrystalCooks;
                    int num3 = MyAchievements.GetAchievementTargetValue("a_noelle");
                    if (!(num2 < num3))
                    {
                        bool flag2 = MyAchievements.TryUnlock("a_noelle");
                    }
                }
                else
                {
                    RuntimeHelpers.RunClassConstructor(typeof(AchievementTracker).TypeHandle);
                    AchievementTracker.consecutiveIceCrystalCooks = 0;
                }
            }
            if (MyAchievements.IsAchievementDone("a_poisonGloves"))
            {
                return;
            }
            if (eItem == EItem.MoldyCheese)
            {
                RuntimeHelpers.RunClassConstructor(typeof(AchievementTracker).TypeHandle);
                AchievementTracker.consecutiveMoldyCheeseCooks += 1;
                int num5 = AchievementTracker.consecutiveMoldyCheeseCooks;
                int num6 = MyAchievements.GetAchievementTargetValue("a_poisonGloves");
                if (num5 < num6)
                {
                    return;
                }
                MyAchievements.TryUnlock("a_poisonGloves"); return;
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(AchievementTracker).TypeHandle);
                AchievementTracker.consecutiveMoldyCheeseCooks = 0;
                return;
            }
        }
        // RVA: 0x3F8CB0 VA: 0x1803F8CB0
        public static void OnGhostBossDied()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            if (!(MyAchievements.IsAchievementDone("a_scythe")))
            {
                bool flag2 = MyAchievements.TryUnlock("a_scythe");
            }
            if (MyAchievements.IsAchievementDone("a_hatSunglasses"))
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                throw new NullReferenceException();
            }
            if (MyPlayer.Instance.character != ECharacter.Calcium)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real1 = MyTime.stageTimer;
            int num1 = MyAchievements.GetAchievementTargetValue("a_hatSunglasses");
            if (((float)(num1) >= real1) == false)
            {
                float real2 = (float)(num1);
                return;
            }
            MyAchievements.TryUnlock("a_hatSunglasses"); return;
        }
        // RVA: 0x3FD6A0 VA: 0x1803FD6A0
        public static void OnWeaponAddedOrUpgraded(WeaponBase weapon)
        {
            object obj5;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (myPlayer1 == null)
            {
                return;
            }
            MyPlayer myPlayer2 = MyPlayer.Instance;
            if (myPlayer2 != null)
            {
                goto L_1803fdaf5;
            }
            L_1803fdaf4:
            throw new NullReferenceException();
            L_1803fdaf5:
            if (MyPlayer.Instance.inventory == null)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            if (!(MyAchievements.IsAchievementDone("a_durationTome")))
            {
                if (weapon == null)
                {
                    throw new NullReferenceException();
                }
                if (weapon.weaponData == null)
                {
                    throw new NullReferenceException();
                }
                if (weapon.weaponData.eWeapon != EWeapon.Axe)
                {
                    var obj6 = weapon.weaponData;
                }
                else
                {
                    int num1 = weapon.level;
                    int num2 = MyAchievements.GetAchievementTargetValue("a_durationTome");
                    if (!(num1 < num2))
                    {
                        bool flag3 = MyAchievements.TryUnlock("a_durationTome");
                    }
                }
            }
            if (!(MyAchievements.IsAchievementDone("a_wirelessDaggers")))
            {
                if (weapon == null)
                {
                    throw new NullReferenceException();
                }
                if (weapon.weaponData == null)
                {
                    throw new NullReferenceException();
                }
                if (weapon.weaponData.eWeapon != EWeapon.LightningStaff)
                {
                    var obj7 = weapon.weaponData;
                }
                else
                {
                    int num3 = weapon.level;
                    int num4 = MyAchievements.GetAchievementTargetValue("a_wirelessDaggers");
                    if (!(num3 < num4))
                    {
                        bool flag5 = MyAchievements.TryUnlock("a_wirelessDaggers");
                    }
                }
            }
            MyPlayer myPlayer3 = MyPlayer.Instance;
            if (myPlayer3 == null)
            {
                throw new NullReferenceException();
            }
            ECharacter eCharacter1 = myPlayer3.character;
            if (!(MyAchievements.IsAchievementDone("a_wizardsHat")))
            {
                if (eCharacter1 == ECharacter.Vlad)
                {
                    if (weapon == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (!(weapon.level <= 40))
                    {
                        bool flag7 = MyAchievements.TryUnlock("a_wizardsHat");
                    }
                }
            }
            if (MyAchievements.IsAchievementDone("a_hatMagic"))
            {
                return;
            }
            if (unchecked((int)(eCharacter1)) != 0)
            {
                return;
            }
            int num5 = MyAchievements.GetAchievementTargetValue("a_hatMagic");
            MyPlayer myPlayer4 = MyPlayer.Instance;
            if (myPlayer4 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer4.inventory == null)
            {
                throw new NullReferenceException();
            }
            WeaponInventory weaponInventory1 = myPlayer4.inventory.weaponInventory;
            if (weaponInventory1 == null)
            {
                throw new NullReferenceException();
            }
            int num6 = weaponInventory1.GetWeaponLevel(EWeapon.FireStaff);
            if (num6 < num5)
            {
                return;
            }
            MyPlayer myPlayer5 = MyPlayer.Instance;
            if (myPlayer5 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer5.inventory == null)
            {
                throw new NullReferenceException();
            }
            WeaponInventory weaponInventory2 = myPlayer5.inventory.weaponInventory;
            if (weaponInventory2 == null)
            {
                throw new NullReferenceException();
            }
            int num7 = weaponInventory2.GetWeaponLevel(EWeapon.LightningStaff);
            if (num7 < num5)
            {
                return;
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
            WeaponInventory weaponInventory3 = myPlayer6.inventory.weaponInventory;
            if (weaponInventory3 == null)
            {
                throw new NullReferenceException();
            }
            int num8 = weaponInventory3.GetWeaponLevel(EWeapon.BloodMagic);
            if (num8 < num5)
            {
                return;
            }
            bool flag9 = MyAchievements.TryUnlock("a_hatMagic");
        }
        // RVA: 0x3FC650 VA: 0x1803FC650
        public static void OnTomeAddedOrUpgraded(ETome eTome, EStat stat)
        {
            object obj6;
            float real1;
            float real2;
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            if (!(MyAchievements.IsAchievementDone("a_turboSocks")))
            {
                goto L_1803fd481;
            }
            L_1803fc832:
            if (!(MyAchievements.IsAchievementDone("a_battery")))
            {
                goto L_1803fd483;
            }
            L_1803fc912:
            if (!(MyAchievements.IsAchievementDone("a_leechingCrystal")))
            {
                goto L_1803fd485;
            }
            L_1803fc9f2:
            if (!(MyAchievements.IsAchievementDone("a_echoShard")))
            {
                goto L_1803fd487;
            }
            L_1803fcad2:
            if (!(MyAchievements.IsAchievementDone("a_turboSkates")))
            {
                goto L_1803fd489;
            }
            L_1803fcc75:
            if (!(MyAchievements.IsAchievementDone("a_shatteredKnowledge")))
            {
                goto L_1803fd48b;
            }
            L_1803fcd55:
            if (!(MyAchievements.IsAchievementDone("a_sniperRifle")))
            {
                goto L_1803fd48d;
            }
            L_1803fce35:
            if (!(MyAchievements.IsAchievementDone("a_bloodMagic")))
            {
                goto L_1803fd48f;
            }
            L_1803fcf15:
            if (!(MyAchievements.IsAchievementDone("a_blackHole")))
            {
                goto L_1803fd491;
            }
            L_1803fcff5:
            if (!(MyAchievements.IsAchievementDone("a_dice")))
            {
                goto L_1803fd493;
            }
            L_1803fd0d5:
            if (!(MyAchievements.IsAchievementDone("a_corruptedSword")))
            {
                goto L_1803fd495;
            }
            L_1803fd1ed:
            if (!(MyAchievements.IsAchievementDone("a_megachad")))
            {
                goto L_1803fd497;
            }
            L_1803fd2c8:
            if (!(MyAchievements.IsAchievementDone("a_athena")))
            {
                goto L_1803fd499;
            }
            L_1803fd3a8:
            if (!(MyAchievements.IsAchievementDone("a_cursedGloves")))
            {
                goto L_1803fd49b;
            }
            return;
            L_1803fd49b:
            if (eTome == ETome.Cursed)
            {
                goto L_1803fd49d;
            }
            return;
            L_1803fd49d:
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                goto L_1803fd49f;
            }
            L_1803fd480:
            throw new NullReferenceException();
            L_1803fd49f:
            if (myPlayer1.inventory == null)
            {
                throw new NullReferenceException();
            }
            TomeInventory tomeInventory1 = myPlayer1.inventory.tomeInventory;
            if (tomeInventory1 == null)
            {
                throw new NullReferenceException();
            }
            int num1 = tomeInventory1.GetTomeLevel(ETome.Cursed);
            if (!(MyAchievements.CheckAchievementValue("a_cursedGloves", num1)))
            {
                return;
            }
            bool flag16 = MyAchievements.TryUnlock("a_cursedGloves");
            return;
            goto L_1803fd49a;
            L_1803fd499:
            if (eTome != ETome.Thorns)
            {
                goto L_1803fd3a8;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer2 = MyPlayer.Instance;
            if (myPlayer2 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer2.inventory == null)
            {
                throw new NullReferenceException();
            }
            TomeInventory tomeInventory2 = myPlayer2.inventory.tomeInventory;
            if (tomeInventory2 == null)
            {
                throw new NullReferenceException();
            }
            int num2 = tomeInventory2.GetTomeLevel(ETome.Thorns);
            if (!(MyAchievements.CheckAchievementValue("a_athena", num2)))
            {
                goto L_1803fd3a8;
            }
            bool flag18 = MyAchievements.TryUnlock("a_athena");
            goto L_1803fd3a8;
            L_1803fd49a:
            goto L_1803fd498;
            L_1803fd497:
            if (unchecked((int)(eTome)) != 0)
            {
                goto L_1803fd2c8;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer3 = MyPlayer.Instance;
            if (myPlayer3 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer3.inventory == null)
            {
                throw new NullReferenceException();
            }
            TomeInventory tomeInventory3 = myPlayer3.inventory.tomeInventory;
            if (tomeInventory3 == null)
            {
                throw new NullReferenceException();
            }
            int num3 = tomeInventory3.GetTomeLevel(ETome.Damage);
            if (!(MyAchievements.CheckAchievementValue("a_megachad", num3)))
            {
                goto L_1803fd2c8;
            }
            bool flag20 = MyAchievements.TryUnlock("a_megachad");
            goto L_1803fd2c8;
            L_1803fd498:
            goto L_1803fd496;
            L_1803fd495:
            if (eTome != ETome.Cursed)
            {
                goto L_1803fd1ed;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if (((600.0f) >= (MyTime.runTimer)) == false)
            {
                goto L_1803fd1ed;
            }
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
            TomeInventory tomeInventory4 = myPlayer4.inventory.tomeInventory;
            if (tomeInventory4 == null)
            {
                throw new NullReferenceException();
            }
            int num4 = tomeInventory4.GetTomeLevel(ETome.Cursed);
            if (!(MyAchievements.CheckAchievementValue("a_corruptedSword", num4)))
            {
                goto L_1803fd1ed;
            }
            bool flag22 = MyAchievements.TryUnlock("a_corruptedSword");
            goto L_1803fd1ed;
            L_1803fd496:
            goto L_1803fd494;
            L_1803fd493:
            if (eTome != ETome.Luck)
            {
                goto L_1803fd0d5;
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
            TomeInventory tomeInventory5 = myPlayer5.inventory.tomeInventory;
            if (tomeInventory5 == null)
            {
                throw new NullReferenceException();
            }
            int num5 = tomeInventory5.GetTomeLevel(ETome.Luck);
            if (!(MyAchievements.CheckAchievementValue("a_dice", num5)))
            {
                goto L_1803fd0d5;
            }
            bool flag24 = MyAchievements.TryUnlock("a_dice");
            goto L_1803fd0d5;
            L_1803fd494:
            goto L_1803fd492;
            L_1803fd491:
            if (eTome != ETome.Knockback)
            {
                goto L_1803fcff5;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer6 = MyPlayer.Instance;
            if (myPlayer6 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer6.inventory == null)
            {
                throw new NullReferenceException();
            }
            TomeInventory tomeInventory6 = myPlayer6.inventory.tomeInventory;
            if (tomeInventory6 == null)
            {
                throw new NullReferenceException();
            }
            int num6 = tomeInventory6.GetTomeLevel(ETome.Knockback);
            if (!(MyAchievements.CheckAchievementValue("a_blackHole", num6)))
            {
                goto L_1803fcff5;
            }
            bool flag26 = MyAchievements.TryUnlock("a_blackHole");
            goto L_1803fcff5;
            L_1803fd492:
            goto L_1803fd490;
            L_1803fd48f:
            if (eTome != ETome.Blood)
            {
                goto L_1803fcf15;
            }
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
            TomeInventory tomeInventory7 = myPlayer7.inventory.tomeInventory;
            if (tomeInventory7 == null)
            {
                throw new NullReferenceException();
            }
            int num7 = tomeInventory7.GetTomeLevel(ETome.Blood);
            if (!(MyAchievements.CheckAchievementValue("a_bloodMagic", num7)))
            {
                goto L_1803fcf15;
            }
            bool flag28 = MyAchievements.TryUnlock("a_bloodMagic");
            goto L_1803fcf15;
            L_1803fd490:
            goto L_1803fd48e;
            L_1803fd48d:
            if (eTome != ETome.Precision)
            {
                goto L_1803fce35;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer8 = MyPlayer.Instance;
            if (myPlayer8 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer8.inventory == null)
            {
                throw new NullReferenceException();
            }
            TomeInventory tomeInventory8 = myPlayer8.inventory.tomeInventory;
            if (tomeInventory8 == null)
            {
                throw new NullReferenceException();
            }
            int num8 = tomeInventory8.GetTomeLevel(ETome.Precision);
            if (!(MyAchievements.CheckAchievementValue("a_sniperRifle", num8)))
            {
                goto L_1803fce35;
            }
            bool flag30 = MyAchievements.TryUnlock("a_sniperRifle");
            goto L_1803fce35;
            L_1803fd48e:
            goto L_1803fd48c;
            L_1803fd48b:
            if (eTome != ETome.Attraction)
            {
                goto L_1803fcd55;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer9 = MyPlayer.Instance;
            if (myPlayer9 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer9.inventory == null)
            {
                throw new NullReferenceException();
            }
            TomeInventory tomeInventory9 = myPlayer9.inventory.tomeInventory;
            if (tomeInventory9 == null)
            {
                throw new NullReferenceException();
            }
            int num9 = tomeInventory9.GetTomeLevel(ETome.Attraction);
            if (!(MyAchievements.CheckAchievementValue("a_shatteredKnowledge", num9)))
            {
                goto L_1803fcd55;
            }
            bool flag32 = MyAchievements.TryUnlock("a_shatteredKnowledge");
            goto L_1803fcd55;
            L_1803fd48c:
            goto L_1803fd48a;
            L_1803fd489:
            if (eTome != ETome.Agility)
            {
                if (eTome != ETome.Cooldown)
                {
                    goto L_1803fcc75;
                }
            }
            if (DataManager.Instance == null)
            {
                throw new NullReferenceException();
            }
            MyAchievement myAchievement1 = DataManager.Instance.GetAchievement("a_turboSkates");
            if (myAchievement1 == null)
            {
                throw new NullReferenceException();
            }
            int num10 = myAchievement1.targetValue;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer10 = MyPlayer.Instance;
            if (myPlayer10 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer10.inventory == null)
            {
                throw new NullReferenceException();
            }
            TomeInventory tomeInventory10 = myPlayer10.inventory.tomeInventory;
            if (tomeInventory10 == null)
            {
                throw new NullReferenceException();
            }
            int num11 = tomeInventory10.GetTomeLevel(ETome.Agility);
            if (((float)(num11) >= (float)(num10)) == false)
            {
                real1 = (float)(num11);
                real2 = (float)(num10);
            }
            else
            {
                float real3;
                MyPlayer myPlayer11 = MyPlayer.Instance;
                if (myPlayer11 == null)
                {
                    real3 = (float)(num10);
                    throw new NullReferenceException();
                }
                if (myPlayer11.inventory == null)
                {
                    obj6 = myPlayer11.inventory;
                    real3 = (float)(num10);
                    throw new NullReferenceException();
                }
                TomeInventory tomeInventory11 = myPlayer11.inventory.tomeInventory;
                if (tomeInventory11 == null)
                {
                    obj6 = myPlayer11.inventory;
                    real3 = (float)(num10);
                    throw new NullReferenceException();
                }
                int num12 = tomeInventory11.GetTomeLevel(ETome.Cooldown);
                if (((float)(num12) >= (float)(num10)) == false)
                {
                    real1 = (float)(num12);
                    real2 = (float)(num10);
                }
                else
                {
                    bool flag33 = MyAchievements.TryUnlock("a_turboSkates");
                    real2 = (float)(num10);
                }
            }
            goto L_1803fcc75;
            L_1803fd48a:
            goto L_1803fd488;
            L_1803fd487:
            if (eTome != ETome.Xp)
            {
                goto L_1803fcad2;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer12 = MyPlayer.Instance;
            if (myPlayer12 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer12.inventory == null)
            {
                throw new NullReferenceException();
            }
            TomeInventory tomeInventory12 = myPlayer12.inventory.tomeInventory;
            if (tomeInventory12 == null)
            {
                throw new NullReferenceException();
            }
            int num13 = tomeInventory12.GetTomeLevel(ETome.Xp);
            if (!(MyAchievements.CheckAchievementValue("a_echoShard", num13)))
            {
                goto L_1803fcad2;
            }
            bool flag35 = MyAchievements.TryUnlock("a_echoShard");
            goto L_1803fcad2;
            L_1803fd488:
            goto L_1803fd486;
            L_1803fd485:
            if (eTome != ETome.Regeneration)
            {
                goto L_1803fc9f2;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer13 = MyPlayer.Instance;
            if (myPlayer13 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer13.inventory == null)
            {
                throw new NullReferenceException();
            }
            TomeInventory tomeInventory13 = myPlayer13.inventory.tomeInventory;
            if (tomeInventory13 == null)
            {
                throw new NullReferenceException();
            }
            int num14 = tomeInventory13.GetTomeLevel(ETome.Regeneration);
            if (!(MyAchievements.CheckAchievementValue("a_leechingCrystal", num14)))
            {
                goto L_1803fc9f2;
            }
            bool flag37 = MyAchievements.TryUnlock("a_leechingCrystal");
            goto L_1803fc9f2;
            L_1803fd486:
            goto L_1803fd484;
            L_1803fd483:
            if (eTome != ETome.Cooldown)
            {
                goto L_1803fc912;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer14 = MyPlayer.Instance;
            if (myPlayer14 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer14.inventory == null)
            {
                throw new NullReferenceException();
            }
            TomeInventory tomeInventory14 = myPlayer14.inventory.tomeInventory;
            if (tomeInventory14 == null)
            {
                throw new NullReferenceException();
            }
            int num15 = tomeInventory14.GetTomeLevel(ETome.Cooldown);
            if (!(MyAchievements.CheckAchievementValue("a_battery", num15)))
            {
                goto L_1803fc912;
            }
            bool flag39 = MyAchievements.TryUnlock("a_battery");
            goto L_1803fc912;
            L_1803fd484:
            goto L_1803fd482;
            L_1803fd481:
            if (eTome != ETome.Agility)
            {
                goto L_1803fc832;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer15 = MyPlayer.Instance;
            if (myPlayer15 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer15.inventory == null)
            {
                throw new NullReferenceException();
            }
            TomeInventory tomeInventory15 = myPlayer15.inventory.tomeInventory;
            if (tomeInventory15 == null)
            {
                throw new NullReferenceException();
            }
            int num16 = tomeInventory15.GetTomeLevel(ETome.Agility);
            if (!(MyAchievements.CheckAchievementValue("a_turboSocks", num16)))
            {
                goto L_1803fc832;
            }
            bool flag41 = MyAchievements.TryUnlock("a_turboSocks");
            goto L_1803fc832;
            L_1803fd482: ;
        }
        // RVA: 0x3F9530 VA: 0x1803F9530
        public static void OnItemAdded(EItem item)
        {
            object obj8;
            RuntimeHelpers.RunClassConstructor(typeof(AchievementTracker).TypeHandle);
            string text1 = AchievementTracker.a_kevin;
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            if (MyAchievements.IsAchievementDone(text1))
            {
                string text2 = AchievementTracker.a_hatPot;
                if (MyAchievements.IsAchievementDone(text2))
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 != null)
                {
                    if (((item == EItem.Pot ? 1 : 0) & (MyPlayer.Instance.character == ECharacter.Roberto ? 1 : 0)) == 0)
                    {
                        var obj6 = (item == EItem.Pot ? 1 : 0);
                        bool flag3 = MyPlayer.Instance.character == ECharacter.Roberto;
                        return;
                    }
                    if (1 != 0)
                    {
                        bool flag4 = item == EItem.Pot;
                        bool flag5 = MyPlayer.Instance.character == ECharacter.Roberto;
                    }
                    MyPlayer myPlayer2 = MyPlayer.Instance;
                    if (myPlayer2 != null)
                    {
                        if (myPlayer2.inventory == null)
                        {
                            obj8 = myPlayer2.inventory;
                        }
                        else
                        {
                            ItemInventory itemInventory1 = myPlayer2.inventory.itemInventory;
                            if (itemInventory1 == null)
                            {
                                obj8 = myPlayer2.inventory;
                            }
                            else
                            {
                                int num1 = itemInventory1.GetAmount(EItem.Pot);
                                string text3 = AchievementTracker.a_hatPot;
                                int num2 = MyAchievements.GetAchievementTargetValue(text3);
                                if (num1 < num2)
                                {
                                    return;
                                }
                                string text4 = AchievementTracker.a_hatPot;
                                bool flag6 = MyAchievements.TryUnlock(text4);
                                return;
                            }
                        }
                    }
                }
            }
            else if (item != EItem.LeechingCrystal)
            {
                string text5 = AchievementTracker.a_hatPot;
                if (MyAchievements.IsAchievementDone(text5))
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer3 = MyPlayer.Instance;
                if (myPlayer3 != null)
                {
                    if (((item == EItem.Pot ? 1 : 0) & (MyPlayer.Instance.character == ECharacter.Roberto ? 1 : 0)) == 0)
                    {
                        var obj14 = (item == EItem.Pot ? 1 : 0);
                        bool flag8 = MyPlayer.Instance.character == ECharacter.Roberto;
                        return;
                    }
                    if (1 != 0)
                    {
                        bool flag9 = item == EItem.Pot;
                        bool flag10 = MyPlayer.Instance.character == ECharacter.Roberto;
                    }
                    MyPlayer myPlayer4 = MyPlayer.Instance;
                    if (myPlayer4 != null)
                    {
                        if (myPlayer4.inventory == null)
                        {
                            obj8 = myPlayer4.inventory;
                        }
                        else
                        {
                            ItemInventory itemInventory2 = myPlayer4.inventory.itemInventory;
                            if (itemInventory2 == null)
                            {
                                obj8 = myPlayer4.inventory;
                            }
                            else
                            {
                                int num3 = itemInventory2.GetAmount(EItem.Pot);
                                string text6 = AchievementTracker.a_hatPot;
                                int num4 = MyAchievements.GetAchievementTargetValue(text6);
                                if (num3 < num4)
                                {
                                    return;
                                }
                                string text7 = AchievementTracker.a_hatPot;
                                bool flag11 = MyAchievements.TryUnlock(text7);
                                return;
                            }
                        }
                    }
                }
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer5 = MyPlayer.Instance;
                if (myPlayer5 != null)
                {
                    if (myPlayer5.inventory == null)
                    {
                        obj8 = myPlayer5.inventory;
                    }
                    else
                    {
                        ItemInventory itemInventory3 = myPlayer5.inventory.itemInventory;
                        if (itemInventory3 == null)
                        {
                            obj8 = myPlayer5.inventory;
                        }
                        else
                        {
                            int num5 = itemInventory3.GetAmount(EItem.LeechingCrystal);
                            string text8 = AchievementTracker.a_kevin;
                            int num6 = MyAchievements.GetAchievementTargetValue(text8);
                            if (num5 < num6)
                            {
                                string text9 = AchievementTracker.a_hatPot;
                                if (MyAchievements.IsAchievementDone(text9))
                                {
                                    return;
                                }
                                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                                MyPlayer myPlayer6 = MyPlayer.Instance;
                                if (myPlayer6 != null)
                                {
                                    if (((item == EItem.Pot ? 1 : 0) & (MyPlayer.Instance.character == ECharacter.Roberto ? 1 : 0)) == 0)
                                    {
                                        var obj26 = (item == EItem.Pot ? 1 : 0);
                                        bool flag13 = MyPlayer.Instance.character == ECharacter.Roberto;
                                        return;
                                    }
                                    if (1 != 0)
                                    {
                                        bool flag14 = item == EItem.Pot;
                                        bool flag15 = MyPlayer.Instance.character == ECharacter.Roberto;
                                    }
                                    MyPlayer myPlayer7 = MyPlayer.Instance;
                                    if (myPlayer7 != null)
                                    {
                                        if (myPlayer7.inventory == null)
                                        {
                                            obj8 = myPlayer7.inventory;
                                        }
                                        else
                                        {
                                            ItemInventory itemInventory4 = myPlayer7.inventory.itemInventory;
                                            if (itemInventory4 == null)
                                            {
                                                obj8 = myPlayer7.inventory;
                                            }
                                            else
                                            {
                                                int num7 = itemInventory4.GetAmount(EItem.Pot);
                                                string text10 = AchievementTracker.a_hatPot;
                                                int num8 = MyAchievements.GetAchievementTargetValue(text10);
                                                if (num7 < num8)
                                                {
                                                    return;
                                                }
                                                string text11 = AchievementTracker.a_hatPot;
                                                bool flag16 = MyAchievements.TryUnlock(text11);
                                                return;
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                string text12 = AchievementTracker.a_kevin;
                                bool flag17 = MyAchievements.TryUnlock(text12);
                                string text13 = AchievementTracker.a_hatPot;
                                if (MyAchievements.IsAchievementDone(text13))
                                {
                                    return;
                                }
                                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                                MyPlayer myPlayer8 = MyPlayer.Instance;
                                if (myPlayer8 != null)
                                {
                                    if (((item == EItem.Pot ? 1 : 0) & (MyPlayer.Instance.character == ECharacter.Roberto ? 1 : 0)) == 0)
                                    {
                                        var obj34 = (item == EItem.Pot ? 1 : 0);
                                        bool flag19 = MyPlayer.Instance.character == ECharacter.Roberto;
                                        return;
                                    }
                                    if (1 != 0)
                                    {
                                        bool flag20 = item == EItem.Pot;
                                        bool flag21 = MyPlayer.Instance.character == ECharacter.Roberto;
                                    }
                                    MyPlayer myPlayer9 = MyPlayer.Instance;
                                    if (myPlayer9 != null)
                                    {
                                        if (myPlayer9.inventory == null)
                                        {
                                            obj8 = myPlayer9.inventory;
                                        }
                                        else
                                        {
                                            ItemInventory itemInventory5 = myPlayer9.inventory.itemInventory;
                                            if (itemInventory5 == null)
                                            {
                                                obj8 = myPlayer9.inventory;
                                            }
                                            else
                                            {
                                                int num9 = itemInventory5.GetAmount(EItem.Pot);
                                                string text14 = AchievementTracker.a_hatPot;
                                                int num10 = MyAchievements.GetAchievementTargetValue(text14);
                                                if (num9 < num10)
                                                {
                                                    return;
                                                }
                                                string text15 = AchievementTracker.a_hatPot;
                                                bool flag22 = MyAchievements.TryUnlock(text15);
                                                return;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3321E0 VA: 0x1803321E0
        public static void OnPickupTriggered(Pickup pickup)
        {
        }
        // RVA: 0x3FA280 VA: 0x1803FA280
        public static void OnPotBroken()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            if (MyAchievements.IsAchievementDone("a_xpTome"))
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(RunStats).TypeHandle);
            int num1 = RunStats.GetStat(nameof(EMyStat.potsBroken));
            if (DataManager.Instance == null)
            {
                DataManager dataManager1 = DataManager.Instance;
            }
            else
            {
                MyAchievement myAchievement1 = DataManager.Instance.GetAchievement("a_xpTome");
                if (myAchievement1 != null)
                {
                    if (num1 < myAchievement1.targetValue)
                    {
                        return;
                    }
                    bool flag2 = MyAchievements.TryUnlock("a_xpTome");
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3F8EB0 VA: 0x1803F8EB0
        public static void OnInteracted(BaseInteractable interactable, bool success)
        {
            if (interactable == null || !success) return;
            if (interactable is InteractableTumbleWeed)
            {
                Vector3 pos = interactable.transform.position;
                if (!MyAchievements.IsAchievementDone("a_katana") && MapController.index == 0 && Roll("a_katana"))
                    EffectManager.Instance.TrySpawnKatanaQuest(RaycastUtility.RayToGround(pos, 9999f) + Vector3.up * 2f);
                if (!MyAchievements.IsAchievementDone("a_shotgun") && MapController.index == 1 && Roll("a_shotgun"))
                    EffectManager.Instance.TrySpawnShotgunQuest(RaycastUtility.RayToGround(pos, 9999f) + Vector3.up * 2f);
            }
            if (interactable is InteractableBoombox && !MyAchievements.IsAchievementDone("a_boombox"))
            {
                numBoomboxes++;
                if (numBoomboxes >= DataManager.Instance.GetAchievement("a_boombox").targetValue) MyAchievements.TryUnlock("a_boombox");
            }
        }
        // RVA: 0x3F8080 VA: 0x1803F8080
        public static void OnCryptSpeedrun(float cryptTime)
        {
            RuntimeHelpers.RunClassConstructor(typeof(RsgController).TypeHandle);
            if (!RsgController.isCurrentMapRandomSeed)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                ECharacter eCharacter1 = myPlayer1.character;
                RuntimeHelpers.RunClassConstructor(typeof(AchievementGenerator).TypeHandle);
                string text1 = AchievementGenerator.GetSkinAchievementName(eCharacter1, ESkinType.Crypt);
                RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
                if (MyAchievements.IsAchievementDone(text1))
                {
                    return;
                }
                if (DataManager.Instance == null)
                {
                    var obj8 = DataManager.Instance;
                }
                else
                {
                    MyAchievement myAchievement1 = DataManager.Instance.GetAchievement(text1);
                    if (myAchievement1 != null)
                    {
                        float real1 = (float)(myAchievement1.targetValue);
                        if ((real1 >= cryptTime) == false)
                        {
                            return;
                        }
                        bool flag2 = MyAchievements.TryUnlock(text1);
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3F8E50 VA: 0x1803F8E50
        public static void OnInteractableUsedDebug(string debugName)
        {
            RuntimeHelpers.RunClassConstructor(typeof(AchievementTracker).TypeHandle);
            AchievementTracker.CheckPotUnlock(debugName);
            AchievementTracker.CheckPumpkinUnlock(debugName); return;
        }
        // RVA: 0x3F9F60 VA: 0x1803F9F60
        public static void OnMainMenuOpened()
        {
            RuntimeHelpers.RunClassConstructor(typeof(AchievementTracker).TypeHandle);
            AchievementTracker.CheckCrownAchievement(); return;
        }
        // RVA: 0x3F3E40 VA: 0x1803F3E40
        public static void CheckPotUnlock(string debugName)
        {
            InteractablesStatus.InteractableStatusContainer num1 = default;
            InteractablesStatus.InteractableStatusContainer num2 = default;
            if (GameManager.Instance == null)
            {
                var obj3 = GameManager.Instance;
            }
            else
            {
                GameManager gameManager1;
                if (!(GameManager.Instance.__field_isCrypt))
                {
                    gameManager1 = GameManager.Instance;
                    return;
                }
                if (GameManager.Instance.__field_cryptIndex != 0)
                {
                    gameManager1 = GameManager.Instance;
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(RsgController).TypeHandle);
                if (!RsgController.isCurrentMapRandomSeed)
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
                HashSet<string> hashSet11 = ChallengesTracker.modifierNames;
                if (hashSet11 != null)
                {
                    if (hashSet11.Contains("no_items"))
                    {
                        return;
                    }
                    RuntimeHelpers.RunClassConstructor(typeof(InteractableChest).TypeHandle);
                    if (debugName != InteractableChest.debugNameCrypt)
                    {
                        RuntimeHelpers.RunClassConstructor(typeof(InteractablePot).TypeHandle);
                        if (debugName != InteractablePot.debugNameCrypt)
                        {
                            return;
                        }
                    }
                    RuntimeHelpers.RunClassConstructor(typeof(InteractablesStatus).TypeHandle);
                    Dictionary<string, InteractablesStatus.InteractableStatusContainer> dictionary21 = InteractablesStatus.interactablesByName;
                    if (dictionary21 != null)
                    {
                        if (!(dictionary21.TryGetValue(InteractableChest.debugNameCrypt, out num1)))
                        {
                            return;
                        }
                        Dictionary<string, InteractablesStatus.InteractableStatusContainer> dictionary22 = InteractablesStatus.interactablesByName;
                        RuntimeHelpers.RunClassConstructor(typeof(InteractablePot).TypeHandle);
                        if (dictionary22 != null)
                        {
                            if (!(dictionary22.TryGetValue(InteractablePot.debugNameCrypt, out num2)))
                            {
                                return;
                            }
                            if (num1 != null)
                            {
                                if (!(num1.IsDone()))
                                {
                                    return;
                                }
                                if (num2 != null)
                                {
                                    if (!(num2.IsDone()))
                                    {
                                        return;
                                    }
                                    RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
                                    bool flag8 = MyAchievements.TryUnlock("a_potSteel");
                                    return;
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3F4190 VA: 0x1803F4190
        public static void CheckPumpkinUnlock(string debugName)
        {
            InteractablesStatus.InteractableStatusContainer num1 = default;
            InteractablesStatus.InteractableStatusContainer num2 = default;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                if (MyPlayer.Instance.character != ECharacter.Roberto)
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(InteractablePot).TypeHandle);
                if (debugName != InteractablePot.debugGraveyardName)
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(InteractablesStatus).TypeHandle);
                Dictionary<string, InteractablesStatus.InteractableStatusContainer> dictionary21 = InteractablesStatus.interactablesByName;
                if (dictionary21 != null)
                {
                    if (!(dictionary21.TryGetValue(InteractablePot.debugGraveyardName, out num1)))
                    {
                        return;
                    }
                    Dictionary<string, InteractablesStatus.InteractableStatusContainer> dictionary22 = InteractablesStatus.interactablesByName;
                    if (dictionary22 != null)
                    {
                        if (!(dictionary22.TryGetValue(InteractablePot.debugGraveyardName, out num2)))
                        {
                            return;
                        }
                        if (num1 != null)
                        {
                            if (!(num1.IsDone()))
                            {
                                return;
                            }
                            if (num2 != null)
                            {
                                if (!(num2.IsDone()))
                                {
                                    return;
                                }
                                RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
                                bool flag6 = MyAchievements.TryUnlock("a_pumpkin");
                                return;
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3FD490 VA: 0x1803FD490
        public static void OnUnlock(MyAchievement achUnlocked)
        {
            if (MyAchievements.IsAchievementDone("a_allQuests")) return;
            foreach (MyAchievement a in DataManager.Instance.unsortedAchievements)
                if (!MyAchievements.IsAchievementDone(a.internalName) && a.internalName != "a_allQuests") return;
            MyAchievements.TryUnlock("a_allQuests");
        }
        // RVA: 0x3FA3C0 VA: 0x1803FA3C0
        public static void OnPurchased(UnlockableBase unlockable)
        {
            if (MyAchievements.IsAchievementDone("a_unlockEverything")) return;
            foreach (UnlockableBase u in DataManager.Instance.GetAllPurchasable()) if (u != null && u.isEnabled && !MyAchievements.IsPurchased(u)) return;
            MyAchievements.TryUnlock("a_unlockEverything");
        }
        // RVA: 0x3F3B30 VA: 0x1803F3B30
        public static void CheckCrownAchievement()
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
                if (MyAchievements.IsAchievementDone("a_hatCrown"))
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(Type).TypeHandle);
                Type type1 = Type.GetTypeFromHandle(typeof(ECharacter).TypeHandle);
                RuntimeHelpers.RunClassConstructor(typeof(Enum).TypeHandle);
                Array array1 = Enum.GetValues(type1);
                if (array1 == null)
                {
                    throw new NullReferenceException();
                }
                byte num2 = 1;
                IEnumerator enumerator1 = array1.GetEnumerator();
                IEnumerator enumerator2 = enumerator1;
                long num3 = 0;
                object obj5 = null;
                IEnumerator enumerator3 = enumerator1;
                try
                {
                    while (enumerator3 != null)
                    {
                        if (!(enumerator3.MoveNext()))
                        {
                            goto L_1803f3d9b;
                        }
                        if (enumerator3 == null)
                        {
                            throw new NullReferenceException();
                        }
                        object obj8 = enumerator3.Current;
                        if (obj8 == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (!(obj8 is ECharacter))
                        {
                            throw new InvalidCastException();
                        }
                        ECharacter obj9 = (ECharacter)obj8;
                        int num4 = ((int)obj9);
                        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                        SaveManager saveManager1 = SaveManager.__field_Instance;
                        if (saveManager1 == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (saveManager1.progression == null)
                        {
                            throw new NullReferenceException();
                        }
                        CharacterProgression characterProgression1 = saveManager1.progression.GetCharacterProgression((ECharacter)(num4));
                        if (characterProgression1 == null)
                        {
                            throw new NullReferenceException();
                        }
                        int num5 = characterProgression1.xp;
                        RuntimeHelpers.RunClassConstructor(typeof(XpUtility).TypeHandle);
                        int num6 = XpUtility.XpToLevel(num5);
                        if (!(num6 + 1 >= 100))
                        {
                            goto L_1803f3d8a;
                        }
                    }
                    throw new NullReferenceException();
                }
                catch (System.Exception __ex)
                {
                    (enumerator2 as System.IDisposable)?.Dispose();
                    throw;
                    if (unchecked((sbyte)(num2)) != 0)
                    {
                    }
                }
                L_1803f3d8a:
                (enumerator2 as System.IDisposable)?.Dispose();
                return;
                L_1803f3d9b:
                IDisposable disposable = enumerator3 as IDisposable;
                disposable?.Dispose();
                RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
                bool flag3 = MyAchievements.TryUnlock("a_hatCrown");
                return;
                L_1803f3e11:
                throw new NullReferenceException();
                L_1803f3e17:
                throw new NullReferenceException();
                L_1803f3e1c:
                throw new NullReferenceException();
                L_1803f3e21:
                throw new InvalidCastException();
                L_1803f3e29:
                throw new NullReferenceException();
                L_1803f3e2e:
                throw new NullReferenceException();
            }
        }
        // RVA: 0x3F9860 VA: 0x1803F9860
        public static void OnLateFixedUpdate()
        {
            GameManager gameManager1 = GameManager.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (gameManager1 == null)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            MapData mapData1 = MapController.__field_currentMap;
            if (mapData1 == null)
            {
                return;
            }
            MapData mapData2 = MapController.__field_currentMap;
            if (mapData2 == null)
            {
                throw new NullReferenceException();
            }
            if ((MapController.__field_currentMap).eMap != EMap.Forest)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(AchievementTracker).TypeHandle);
            string text1 = AchievementTracker.a_hatTophat;
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            if (!(MyAchievements.IsAchievementDone(text1)))
            {
                RuntimeHelpers.RunClassConstructor(typeof(RunStats).TypeHandle);
                int num1 = RunStats.GetStat(EMyStat.kills);
                string text2 = AchievementTracker.a_hatTophat;
                int num2 = MyAchievements.GetAchievementTargetValue(text2);
                if (!(num1 < num2))
                {
                    string text3 = AchievementTracker.a_hatTophat;
                    bool flag4 = MyAchievements.TryUnlock(text3);
                }
            }
            string text4 = AchievementTracker.a_hatTophatLong;
            if (!(MyAchievements.IsAchievementDone(text4)))
            {
                RuntimeHelpers.RunClassConstructor(typeof(RunStats).TypeHandle);
                int num3 = RunStats.GetStat(EMyStat.kills);
                string text5 = AchievementTracker.a_hatTophatLong;
                int num4 = MyAchievements.GetAchievementTargetValue(text5);
                if (!(num3 < num4))
                {
                    string text6 = AchievementTracker.a_hatTophatLong;
                    bool flag6 = MyAchievements.TryUnlock(text6);
                }
            }
        }
        // RVA: 0x3FDB00 VA: 0x1803FDB00
        static AchievementTracker()
        {
            AchievementTracker.hasSpawnedLuckTomeQuest = false;
            AchievementTracker.a_tacticalGlasses = "a_tacticalGlasses";
            AchievementTracker.a_bossBuster = "a_bossBuster";
            AchievementTracker.a_luckTome = "a_luckTome";
            AchievementTracker.a_quinsMask = "a_quinsMask";
            AchievementTracker.a_roberto = "a_roberto";
            AchievementTracker.a_hatSheriff = "a_hatSheriff";
            Type type1 = typeof(EWeapon);
            string text1 = (EWeapon.Aegis).ToString();
            AchievementTracker.aegisDamageSource = text1;
            AchievementTracker.a_hatPot = "a_hatPot";
            AchievementTracker.a_kevin = "a_kevin";
            AchievementTracker.a_hatTophat = "a_hatTophat";
            AchievementTracker.a_hatTophatLong = "a_hatTophatLong";
        }
    }
}
