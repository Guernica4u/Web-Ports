// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5463

using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Managers;
using Steamworks;
using System;
using System.Runtime.CompilerServices;

namespace Assets.Scripts.Steam
{

    public static partial class SteamTimelineManager
    {
        // RVA: 0x3EFCE0 VA: 0x1803EFCE0
        public static void Init()
        {
            Action action1 = GameManager.A_StageStarted;
            Action action2 = new Action(SteamTimelineManager.OnStageStarted);
            Delegate delegate1 = Delegate.Combine(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_StageStarted = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_StageStarted = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action action4 = PlayerHealth.A_Died;
            Action action5 = new Action(SteamTimelineManager.OnPlayerDied);
            Delegate delegate2 = Delegate.Combine(action4, action5);
            if (delegate2 != null)
            {
                Action action6 = delegate2 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_Died = action6;
                Action action7 = delegate2 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_Died = null;
            }
            Action action8 = InteractableBossSpawner.A_BossSpawned;
            Action action9 = new Action(SteamTimelineManager.OnBossSpawned);
            Delegate delegate3 = Delegate.Combine(action8, action9);
            if (delegate3 != null)
            {
                Action action10 = delegate3 as Action;
                if (action10 == null)
                {
                    throw new InvalidCastException();
                }
                InteractableBossSpawner.A_BossSpawned = action10;
                Action action11 = delegate3 as Action;
                if (action11 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableBossSpawner.A_BossSpawned = null;
            }
            Action action12 = SummonerController.A_MiniBoss;
            Action action13 = new Action(SteamTimelineManager.OnMiniBoss);
            Delegate delegate4 = Delegate.Combine(action12, action13);
            if (delegate4 != null)
            {
                Action action14 = delegate4 as Action;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
                SummonerController.A_MiniBoss = action14;
                Action action15 = delegate4 as Action;
                if (action15 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                SummonerController.A_MiniBoss = null;
            }
            Action action16 = SummonerController.A_SwarmStarted;
            Action action17 = new Action(SteamTimelineManager.OnSwarmStarted);
            Delegate delegate5 = Delegate.Combine(action16, action17);
            if (delegate5 != null)
            {
                Action action18 = delegate5 as Action;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
                SummonerController.A_SwarmStarted = action18;
                Action action19 = delegate5 as Action;
                if (action19 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                SummonerController.A_SwarmStarted = null;
            }
            Action action20 = SummonerController.A_FinalSwarmStarted;
            Action action21 = new Action(SteamTimelineManager.OnFinalSwarmStarted);
            Delegate delegate6 = Delegate.Combine(action20, action21);
            if (delegate6 != null)
            {
                Action action22 = delegate6 as Action;
                if (action22 == null)
                {
                    throw new InvalidCastException();
                }
                SummonerController.A_FinalSwarmStarted = action22;
                Action action23 = delegate6 as Action;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                SummonerController.A_FinalSwarmStarted = null;
            }
            Action action24 = MainMenu.A_MenuOpened;
            Action action25 = new Action(SteamTimelineManager.OnMainMenu);
            Delegate delegate7 = Delegate.Combine(action24, action25);
            if (delegate7 != null)
            {
                Action action26 = delegate7 as Action;
                if (action26 == null)
                {
                    throw new InvalidCastException();
                }
                MainMenu.A_MenuOpened = action26;
                Action action27 = delegate7 as Action;
                if (action27 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MainMenu.A_MenuOpened = null;
            }
            SteamTimeline.SetTimelineGameMode(ETimelineGameMode.k_ETimelineGameMode_Menus); return;
        }
        // RVA: 0x3F0400 VA: 0x1803F0400
        public static void OnDestroy()
        {
            Action action1 = GameManager.A_StageStarted;
            Action action2 = new Action(SteamTimelineManager.OnStageStarted);
            Delegate delegate1 = Delegate.Remove(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                GameManager.A_StageStarted = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GameManager.A_StageStarted = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action action4 = PlayerHealth.A_Died;
            Action action5 = new Action(SteamTimelineManager.OnPlayerDied);
            Delegate delegate2 = Delegate.Remove(action4, action5);
            if (delegate2 != null)
            {
                Action action6 = delegate2 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_Died = action6;
                Action action7 = delegate2 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_Died = null;
            }
            Action action8 = InteractableBossSpawner.A_BossSpawned;
            Action action9 = new Action(SteamTimelineManager.OnBossSpawned);
            Delegate delegate3 = Delegate.Remove(action8, action9);
            if (delegate3 != null)
            {
                Action action10 = delegate3 as Action;
                if (action10 == null)
                {
                    throw new InvalidCastException();
                }
                InteractableBossSpawner.A_BossSpawned = action10;
                Action action11 = delegate3 as Action;
                if (action11 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableBossSpawner.A_BossSpawned = null;
            }
            Action action12 = SummonerController.A_MiniBoss;
            Action action13 = new Action(SteamTimelineManager.OnMiniBoss);
            Delegate delegate4 = Delegate.Remove(action12, action13);
            if (delegate4 != null)
            {
                Action action14 = delegate4 as Action;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
                SummonerController.A_MiniBoss = action14;
                Action action15 = delegate4 as Action;
                if (action15 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                SummonerController.A_MiniBoss = null;
            }
            Action action16 = SummonerController.A_SwarmStarted;
            Action action17 = new Action(SteamTimelineManager.OnSwarmStarted);
            Delegate delegate5 = Delegate.Remove(action16, action17);
            if (delegate5 != null)
            {
                Action action18 = delegate5 as Action;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
                SummonerController.A_SwarmStarted = action18;
                Action action19 = delegate5 as Action;
                if (action19 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                SummonerController.A_SwarmStarted = null;
            }
            Action action20 = SummonerController.A_FinalSwarmStarted;
            Action action21 = new Action(SteamTimelineManager.OnFinalSwarmStarted);
            Delegate delegate6 = Delegate.Remove(action20, action21);
            if (delegate6 != null)
            {
                Action action22 = delegate6 as Action;
                if (action22 == null)
                {
                    throw new InvalidCastException();
                }
                SummonerController.A_FinalSwarmStarted = action22;
                Action action23 = delegate6 as Action;
                if (action23 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                SummonerController.A_FinalSwarmStarted = null;
            }
            Action action24 = MainMenu.A_MenuOpened;
            Action action25 = new Action(SteamTimelineManager.OnMainMenu);
            Delegate delegate7 = Delegate.Remove(action24, action25);
            if (delegate7 != null)
            {
                Action action26 = delegate7 as Action;
                if (action26 == null)
                {
                    throw new InvalidCastException();
                }
                MainMenu.A_MenuOpened = action26;
                Action action27 = delegate7 as Action;
                if (action27 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MainMenu.A_MenuOpened = null;
            }
        }
        // RVA: 0x3F0C30 VA: 0x1803F0C30
        public static void OnStageStarted()
        {
            float real1;
            float real2;
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            if (MapController.IsFirstStage())
            {
                SteamTimeline.SetTimelineGameMode(ETimelineGameMode.k_ETimelineGameMode_Playing);
                MapData mapData1 = MapController.__field_currentMap;
                if (mapData1 == null)
                {
                    throw new NullReferenceException();
                }
                string text1 = mapData1.GetName();
                string text2 = string.Concat("A new run has been started (", text1, ")");
                real1 = 0f;
                real2 = 0f;
                SteamTimeline.AddTimelineEvent("steam_bolt", "Run Started", text2, 0, real2, real1, ETimelineEventClipPriority.k_ETimelineEventClipPriority_Standard);
                return;
            }
            int num3 = MapController.index + 1;
            object obj8 = (object)(num3);
            string text3 = string.Format("Next Stage ({0})", obj8);
            int num4 = MapController.index + 1;
            object obj10 = (object)(num4);
            string text4 = string.Format("Teleported to next stage (Stage {0})", obj10);
            real1 = 0f;
            real2 = 0f;
            SteamTimeline.AddTimelineEvent("steam_flag", text3, text4, 0, real2, real1, ETimelineEventClipPriority.k_ETimelineEventClipPriority_Standard);
        }
        // RVA: 0x3F0BB0 VA: 0x1803F0BB0
        public static void OnPlayerDied()
        {
            float real1 = 0f;
            float real2 = 0f;
            SteamTimeline.AddTimelineEvent("steam_death", "Run Ended", "The run is over", 0, real2, real1, ETimelineEventClipPriority.k_ETimelineEventClipPriority_Standard);
        }
        // RVA: 0x3F0B20 VA: 0x1803F0B20
        public static void OnMainMenu()
        {
            SteamTimeline.SetTimelineGameMode(ETimelineGameMode.k_ETimelineGameMode_Menus); return;
        }
        // RVA: 0x3F0380 VA: 0x1803F0380
        public static void OnBossSpawned()
        {
            float real1 = 0f;
            float real2 = 0f;
            SteamTimeline.AddTimelineEvent("steam_attack", "Boss", "A boss has appeared", 0, real2, real1, ETimelineEventClipPriority.k_ETimelineEventClipPriority_Standard);
        }
        // RVA: 0x3F0B30 VA: 0x1803F0B30
        public static void OnMiniBoss()
        {
            float real1 = 0f;
            float real2 = 0f;
            SteamTimeline.AddTimelineEvent("steam_attack", "Mini Boss", "A miniboss has appeared", 0, real2, real1, ETimelineEventClipPriority.k_ETimelineEventClipPriority_Standard);
        }
        // RVA: 0x3F0EE0 VA: 0x1803F0EE0
        public static void OnSwarmStarted()
        {
            float real1 = 0f;
            float real2 = 0f;
            SteamTimeline.AddTimelineEvent("steam_caution", "Swarm", "A swarm has started", 0, real2, real1, ETimelineEventClipPriority.k_ETimelineEventClipPriority_Standard);
        }
        // RVA: 0x3F0AA0 VA: 0x1803F0AA0
        public static void OnFinalSwarmStarted()
        {
            float real1 = 0f;
            float real2 = 0f;
            SteamTimeline.AddTimelineEvent("steam_caution", "Final Swarm", "The final swarm has started", 0, real2, real1, ETimelineEventClipPriority.k_ETimelineEventClipPriority_Standard);
        }
    }
}
