using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Menu.Shop.Leaderboards;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Steam.LeaderboardsNew;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5461

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using Steamworks;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Steam
{

    public static partial class SteamRichPresenceManager
    {
        public const string LEVEL_KEY = "lvl";
        public const string CHARACTER_KEY = "character";
        public const string MAP_KEY = "map";
        public const string TIME_KEY = "time";
        public const string MENU_STATUS_KEY = "menu_string";
        public const string DISPLAY_KEY = "steam_display";
        public const string TOKEN_MENU = "#Status_AtMainMenu";
        public const string TOKEN_INGAME = "#Status_InGame";
        public static float previousSecond; // static @0x0
        public static int lastSetLevel; // static @0x4
        public static int lastSetStage; // static @0x8
        // RVA: 0x3ED850 VA: 0x1803ED850
        public static void Init()
        {
            Action action1 = GameManager.A_RunStarted;
            Action action2 = new Action(SteamRichPresenceManager.UpdateDisplayInGame);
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
            Action action4 = MainMenu.A_MenuOpened;
            Action action5 = new Action(SteamRichPresenceManager.MainMenuOpened);
            Delegate delegate2 = Delegate.Combine(action4, action5);
            if (delegate2 != null)
            {
                Action action6 = delegate2 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                MainMenu.A_MenuOpened = action6;
                Action action7 = delegate2 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MainMenu.A_MenuOpened = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(SteamManager).TypeHandle);
            Action action8 = SteamManager.A_UpdateComponents;
            Action action9 = new Action(SteamRichPresenceManager.Update);
            Delegate delegate3 = Delegate.Combine(action8, action9);
            if (delegate3 != null)
            {
                Action action10 = delegate3 as Action;
                if (action10 == null)
                {
                    throw new InvalidCastException();
                }
                SteamManager.A_UpdateComponents = action10;
                Action action11 = delegate3 as Action;
                if (action11 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                SteamManager.A_UpdateComponents = null;
            }
        }
        // RVA: 0x3EDB60 VA: 0x1803EDB60
        public static void MainMenuOpened()
        {
            SteamRichPresenceManager.SetKeyValue("steam_display", "#Status_AtMainMenu");
            string text1 = SteamRichPresenceManager.GetRandomMenuStatus();
            SteamRichPresenceManager.SetKeyValue("menu_string", text1); return;
        }
        // RVA: 0x3EE090 VA: 0x1803EE090
        public static void UpdateDisplayInGame() { }
        // RVA: 0x3ED330 VA: 0x1803ED330
        public static string GetPlayerLevel()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                return "0";
            }
            if (MyPlayer.Instance.inventory == null)
            {
                return "0";
            }
            MyPlayer myPlayer2 = MyPlayer.Instance;
            if (myPlayer2 != null)
            {
                if (myPlayer2.inventory == null)
                {
                    var obj3 = myPlayer2.inventory;
                }
                else
                {
                    int num1 = myPlayer2.inventory.GetCharacterLevel();
                    int num2 = num1;
                    string text1 = num2.ToString();
                    return text1;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3EE330 VA: 0x1803EE330
        public static void Update()
        {
            GameManager gameManager1 = GameManager.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (gameManager1 == null)
            {
                return;
            }
            float real1 = Time.time;
            float real2 = real1 - SteamRichPresenceManager.previousSecond;
            if (((real2) >= (1.0f)) == false)
            {
                return;
            }
            GameManager gameManager2 = GameManager.Instance;
            if (gameManager2 != null)
            {
                string text1 = SteamRichPresenceManager.GetTime();
                SteamRichPresenceManager.SetKeyValue("time", text1);
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (!(myPlayer1 == null))
            {
                goto L_1803ee687;
            }
            L_1803ee5dc:
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            int num1 = MapController.index;
            if (num1 != SteamRichPresenceManager.lastSetStage)
            {
                SteamRichPresenceManager.lastSetStage = num1;
                string text2 = SteamRichPresenceManager.GetMapString();
                string text3 = string.Concat("🏃", text2);
                SteamRichPresenceManager.SetKeyValue("map", text3);
            }
            float real3 = Time.time;
            SteamRichPresenceManager.previousSecond = real3;
            return;
            L_1803ee687:
            MyPlayer myPlayer2 = MyPlayer.Instance;
            if (myPlayer2 != null)
            {
                goto L_1803ee689;
            }
            L_1803ee686:
            throw new NullReferenceException();
            L_1803ee689:
            if (MyPlayer.Instance.inventory != null)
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
                int num2 = myPlayer3.inventory.GetCharacterLevel();
                if (num2 != SteamRichPresenceManager.lastSetLevel)
                {
                    SteamRichPresenceManager.lastSetLevel = num2;
                    string text4 = SteamRichPresenceManager.GetPlayerLevel();
                    SteamRichPresenceManager.SetKeyValue("lvl", text4);
                    goto L_1803ee5dc;
                }
            }
            goto L_1803ee5dc;
        }
        // RVA: 0x3EE290 VA: 0x1803EE290
        public static void UpdateTimer()
        {
            GameManager gameManager1 = GameManager.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(gameManager1 != null))
            {
                return;
            }
            string text1 = SteamRichPresenceManager.GetTime();
            SteamRichPresenceManager.SetKeyValue("time", text1); return;
        }
        // RVA: 0x3ECDB0 VA: 0x1803ECDB0
        public static void CheckUpdateLevel()
        {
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
                if (MyPlayer.Instance.inventory == null)
                {
                    return;
                }
                MyPlayer myPlayer3 = MyPlayer.Instance;
                if (myPlayer3 != null)
                {
                    if (myPlayer3.inventory == null)
                    {
                        var obj4 = myPlayer3.inventory;
                    }
                    else
                    {
                        int num1 = myPlayer3.inventory.GetCharacterLevel();
                        if (num1 == SteamRichPresenceManager.lastSetLevel)
                        {
                            return;
                        }
                        SteamRichPresenceManager.lastSetLevel = num1;
                        string text1 = SteamRichPresenceManager.GetPlayerLevel();
                        SteamRichPresenceManager.SetKeyValue("lvl", text1); return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3ECF00 VA: 0x1803ECF00
        public static void CheckUpdateStage()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            int num1 = MapController.index;
            if (num1 == SteamRichPresenceManager.lastSetStage)
            {
                return;
            }
            SteamRichPresenceManager.lastSetStage = num1;
            string text1 = SteamRichPresenceManager.GetMapString();
            string text2 = string.Concat("🏃", text1);
            SteamRichPresenceManager.SetKeyValue("map", text2); return;
        }
        // RVA: 0x3EE010 VA: 0x1803EE010
        public static void SetKeyValue(string key, string value)
        {
            if (!(SteamFriends.SetRichPresence(key, value)))
            {
                string text1 = string.Concat("Failed to set rich presence. key ", key, ", value ", value);
            }
        }
        // RVA: 0x3ECFF0 VA: 0x1803ECFF0
        public static string GetCharacter() => "";
        // RVA: 0x3ED100 VA: 0x1803ED100
        public static ECharacter GetEnumCharacter()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                if (MyPlayer.Instance.inventory != null)
                {
                    MyPlayer myPlayer2 = MyPlayer.Instance;
                    if (myPlayer2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    return myPlayer2.character;
                }
            }
            RuntimeHelpers.RunClassConstructor(typeof(CharacterMenu).TypeHandle);
            return CharacterMenu.selectedCharacter;
        }
        // RVA: 0x3ED1D0 VA: 0x1803ED1D0
        public static string GetMapString()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            MapData mapData1 = MapController.__field_currentMap;
            if (mapData1 == null)
            {
                throw new NullReferenceException();
            }
            Type type1 = typeof(EMap);
            EMap eMap1 = mapData1.eMap;
            string text1 = (eMap1).ToString();
            string text2 = EnumUtility.EnumToReadable(text1);
            int num2 = MapController.index + 1;
            object obj8 = (object)(num2);
            string text3 = string.Format("{0} {1}", text2, obj8);
            return text3;
        }
        // RVA: 0x3ED6F0 VA: 0x1803ED6F0
        public static string GetTime() => "";
        // RVA: 0x3ED400 VA: 0x1803ED400
        public static string GetRandomMenuStatus()
        {
            string[] textArray1 = new string[15];
            if (textArray1 == null)
            {
                throw new NullReferenceException();
            }
            if (!(unchecked((uint)(textArray1.Length)) <= 0))
            {
                textArray1[0x0] = "im bonking";
                if (!(unchecked((uint)(textArray1.Length)) <= 1))
                {
                    textArray1[0x1] = "help";
                    if (!(unchecked((uint)(textArray1.Length)) <= 2))
                    {
                        textArray1[0x2] = "one more run";
                        if (!(unchecked((uint)(textArray1.Length)) <= 3))
                        {
                            textArray1[0x3] = "im cooking";
                            if (!(unchecked((uint)(textArray1.Length)) <= 4))
                            {
                                textArray1[0x4] = "doing menu things";
                                if (!(unchecked((uint)(textArray1.Length)) <= 5))
                                {
                                    textArray1[0x5] = "thinking...";
                                    if (!(unchecked((uint)(textArray1.Length)) <= 6))
                                    {
                                        textArray1[0x6] = "honk honk";
                                        if (!(unchecked((uint)(textArray1.Length)) <= 7))
                                        {
                                            textArray1[0x7] = "oh no";
                                            if (!(unchecked((uint)(textArray1.Length)) <= 8))
                                            {
                                                textArray1[0x8] = "oh yes";
                                                if (!(unchecked((uint)(textArray1.Length)) <= 9))
                                                {
                                                    textArray1[0x9] = "a cry for help";
                                                    if (!(unchecked((uint)(textArray1.Length)) <= 10))
                                                    {
                                                        textArray1[0xa] = "brb";
                                                        if (!(unchecked((uint)(textArray1.Length)) <= 11))
                                                        {
                                                            textArray1[0xb] = "trust the process";
                                                            if (!(unchecked((uint)(textArray1.Length)) <= 12))
                                                            {
                                                                textArray1[0xc] = "hmmm";
                                                                if (!(unchecked((uint)(textArray1.Length)) <= 13))
                                                                {
                                                                    textArray1[0xd] = "this is the run";
                                                                    if (!(unchecked((uint)(textArray1.Length)) <= 14))
                                                                    {
                                                                        textArray1[0xe] = "let me cook";
                                                                        int num1 = textArray1.Length;
                                                                        int num2 = UnityEngine.Random.Range(0, num1) /* shared icall */;
                                                                        if (!(unchecked((uint)(num2)) >= unchecked((uint)(textArray1.Length))))
                                                                        {
                                                                            string text1 = textArray1[unchecked((long)(int)(num2))];
                                                                            return text1;
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            throw new IndexOutOfRangeException();
        }
        // RVA: 0x3EDF30 VA: 0x1803EDF30
        public static void Refresh()
        {
            GameManager gameManager1 = GameManager.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            bool flag1 = (gameManager1 != null);
            if (flag1)
            {
                SteamRichPresenceManager.UpdateDisplayInGame(); return;
            }
            else
            {
                if (true == flag1)
                {

                }
                SteamRichPresenceManager.SetKeyValue("steam_display", "#Status_AtMainMenu");
                string text1 = SteamRichPresenceManager.GetRandomMenuStatus();
                SteamRichPresenceManager.SetKeyValue("menu_string", text1); return;
            }
        }
        // RVA: 0x3EDBD0 VA: 0x1803EDBD0
        public static void OnDestroy()
        {
            Action action1 = GameManager.A_RunStarted;
            Action action2 = new Action(SteamRichPresenceManager.UpdateDisplayInGame);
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
            Action action4 = MainMenu.A_MenuOpened;
            Action action5 = new Action(SteamRichPresenceManager.MainMenuOpened);
            Delegate delegate2 = Delegate.Remove(action4, action5);
            if (delegate2 != null)
            {
                Action action6 = delegate2 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                MainMenu.A_MenuOpened = action6;
                Action action7 = delegate2 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                MainMenu.A_MenuOpened = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(SteamManager).TypeHandle);
            Action action8 = SteamManager.A_UpdateComponents;
            Action action9 = new Action(SteamRichPresenceManager.Update);
            Delegate delegate3 = Delegate.Remove(action8, action9);
            if (delegate3 != null)
            {
                Action action10 = delegate3 as Action;
                if (action10 == null)
                {
                    throw new InvalidCastException();
                }
                SteamManager.A_UpdateComponents = action10;
                Action action11 = delegate3 as Action;
                if (action11 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                SteamManager.A_UpdateComponents = null;
            }
            if (SteamManager.initialized)
            {
                SteamFriends.ClearRichPresence();
            }
        }
    }
}
