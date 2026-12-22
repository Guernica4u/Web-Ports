using System.IO;
using System.Reflection;
using TMPro;
using UnityEngine.TextCore;
using UnityEngine.UI;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5276

using Rewired;
using Rewired.Utils.Libraries.TinyJson;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Rewired.Data
{

    public partial class UserDataStore_PlayerPrefs : UserDataStore
    {
        public const string thisScriptName = "UserDataStore_PlayerPrefs";
        public const string logPrefix = "Rewired: ";
        public const string playerPrefsKeySuffix_controllerAssignments = "ControllerAssignments";
        public const int controllerMapPPKeyVersion_original = 0;
        public const int controllerMapPPKeyVersion_includeDuplicateJoystickIndex = 1;
        public const int controllerMapPPKeyVersion_supportDisconnectedControllers = 2;
        public const int controllerMapPPKeyVersion_includeFormatVersion = 2;
        public const int controllerMapPPKeyVersion = 2;
        public const int controllerElementByRoleMapPPKeyVersion = 0;
        public bool isEnabled = true; // 0x20
        public bool loadDataOnStart = true; // 0x21
        public bool loadJoystickAssignments = true; // 0x22
        public bool loadKeyboardAssignments = true; // 0x23
        public bool loadMouseAssignments = true; // 0x24
        public UserDataStore_PlayerPrefs.ActionMappingSaveMode _actionMappingSaveMode; // 0x28
        public string playerPrefsKeyPrefix; // 0x30
        [global::System.NonSerialized] public bool allowImpreciseJoystickAssignmentMatching; // 0x38
        [global::System.NonSerialized] public bool deferredJoystickAssignmentLoadPending; // 0x39
        [global::System.NonSerialized] public bool wasJoystickEverDetected; // 0x3a
        [global::System.NonSerialized] public List<int> __allActionIds; // 0x40
        [global::System.NonSerialized] public string __allActionIdsString; // 0x48
        [global::System.NonSerialized] public StringBuilder _sb; // 0x50
        [global::System.NonSerialized] public Dictionary<string, UserDataStore_PlayerPrefs.ControllerElementByRoleMap> _tempElementByRoleMaps; // 0x58
        [global::System.NonSerialized] public Dictionary<string, bool> _tempElementByRoleMapsEnabled; // 0x60
        public bool IsEnabled
        {
            // RVA: 0x381590 VA: 0x180381590
            get
            {
                return this.isEnabled;
            }
            // RVA: 0x3815A0 VA: 0x1803815A0
            set
            {
                this.isEnabled = value;
            }
        }
        public bool LoadDataOnStart
        {
            // RVA: 0x39D700 VA: 0x18039D700
            get
            {
                return this.loadDataOnStart;
            }
            // RVA: 0x39D750 VA: 0x18039D750
            set
            {
                this.loadDataOnStart = value;
            }
        }
        public bool LoadJoystickAssignments
        {
            // RVA: 0x39D710 VA: 0x18039D710
            get
            {
                return this.loadJoystickAssignments;
            }
            // RVA: 0x39D760 VA: 0x18039D760
            set
            {
                this.loadJoystickAssignments = value;
            }
        }
        public bool LoadKeyboardAssignments
        {
            // RVA: 0x39D720 VA: 0x18039D720
            get
            {
                return this.loadKeyboardAssignments;
            }
            // RVA: 0x39D770 VA: 0x18039D770
            set
            {
                this.loadKeyboardAssignments = value;
            }
        }
        public bool LoadMouseAssignments
        {
            // RVA: 0x39D730 VA: 0x18039D730
            get
            {
                return this.loadMouseAssignments;
            }
            // RVA: 0x39D780 VA: 0x18039D780
            set
            {
                this.loadMouseAssignments = value;
            }
        }
        public UserDataStore_PlayerPrefs.ActionMappingSaveMode actionMappingSaveMode
        {
            // RVA: 0x39D2F0 VA: 0x18039D2F0
            get
            {
                return this._actionMappingSaveMode;
            }
            // RVA: 0x39D740 VA: 0x18039D740
            set
            {
                this._actionMappingSaveMode = value;
            }
        }
        public string PlayerPrefsKeyPrefix
        {
            // RVA: 0x3A0E60 VA: 0x1803A0E60
            get
            {
                return this.playerPrefsKeyPrefix;
            }
            // RVA: 0x3A5070 VA: 0x1803A5070
            set
            {
                this.playerPrefsKeyPrefix = value;
            }
        }
        public string playerPrefsKey_controllerAssignments
        {
            // RVA: 0x3B9D50 VA: 0x1803B9D50
            get
            {
                return string.Format("{0}_{1}", this.playerPrefsKeyPrefix, "ControllerAssignments"); /* tail */
            }
        }
        public bool loadControllerAssignments
        {
            // RVA: 0x39D6E0 VA: 0x18039D6E0
            get
            {
                if (this.loadKeyboardAssignments)
                {
                    return true;
                }
                if (this.loadMouseAssignments)
                {
                    return true;
                }
                return this.loadJoystickAssignments;
            }
        }
        public List<int> allActionIds
        {
            // RVA: 0x3B9AD0 VA: 0x1803B9AD0
            get
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_PlayerPrefs.get_allActionIds"); return default; }
        }
        public string allActionIdsString
        {
            // RVA: 0x3B9970 VA: 0x1803B9970
            get
            {
                if (string.IsNullOrEmpty(this.__allActionIdsString))
                {
                    goto L_1803b9abc;
                }
                return this.__allActionIdsString;
                L_1803b9abc:
                StringBuilder stringBuilder1 = new StringBuilder();
                List<int> list11 = this.allActionIds;
                if (list11 != null)
                {
                    goto L_1803b9abe;
                }
                L_1803b9abb:
                throw new NullReferenceException();
                L_1803b9abe:
                int num1 = 0;
                StringBuilder stringBuilder2 = stringBuilder1;
                List<int> list12 = list11;
                while (true)
                {
                    StringBuilder stringBuilder3;
                    if (num1 >= global::WebPort.Raw.L(list12)._size)
                    {
                        goto L_1803b9a70;
                    }
                    if (num1 <= 0)
                    {
                        int num2 = list12[num1];
                        if (stringBuilder2 == null)
                        {
                            break;
                        }
                        stringBuilder3 = stringBuilder2.Append(num2);
                        num1 += 1;
                    }
                    else
                    {
                        if (stringBuilder2 == null)
                        {
                            break;
                        }
                        StringBuilder stringBuilder4 = stringBuilder2.Append(",");
                        int num4 = list12[num1];
                        stringBuilder3 = stringBuilder2.Append(num4);
                        num1 += 1;
                    }
                }
                throw new NullReferenceException();
                L_1803b9a70:
                if (stringBuilder2 == null)
                {
                    throw new NullReferenceException();
                }
                string text1 = stringBuilder2.ToString();
                this.__allActionIdsString = text1;
                return this.__allActionIdsString;
            }
        }
        // RVA: 0x3B95A0 VA: 0x1803B95A0 Slot: 21
        public override void Save()
        {
            if (!this.isEnabled)
            {
                RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                Debug.LogWarning("Rewired: UserDataStore_PlayerPrefs is disabled and will not save any data.", this); return;
            }
            else
            {
                this.SaveAll(); return;
            }
        }
        // RVA: 0x3B7DF0 VA: 0x1803B7DF0 Slot: 22
        public override void SaveControllerData(int playerId, ControllerType controllerType, int controllerId)
        {
            if (!this.isEnabled)
            {
                RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                Debug.LogWarning("Rewired: UserDataStore_PlayerPrefs is disabled and will not save any data.", this); return;
            }
            else
            {
                this.SaveControllerMaps(playerId, controllerType, controllerId);
                if (controllerType == ControllerType.Joystick)
                {
                    this.SaveJoystickCalibrationData(controllerId);
                }
                PlayerPrefs.Save();
                PlayerPrefs.Save(); return;
            }
        }
        // RVA: 0x3B7EB0 VA: 0x1803B7EB0 Slot: 23
        public override void SaveControllerData(ControllerType controllerType, int controllerId)
        {
            if (!this.isEnabled)
            {
                RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                Debug.LogWarning("Rewired: UserDataStore_PlayerPrefs is disabled and will not save any data.", this); return;
            }
            else
            {
                if (controllerType == ControllerType.Joystick)
                {
                    this.SaveJoystickCalibrationData(controllerId);
                }
                PlayerPrefs.Save(); return;
            }
        }
        // RVA: 0x3B94B0 VA: 0x1803B94B0 Slot: 24
        public override void SavePlayerData(int playerId)
        {
            if (!this.isEnabled)
            {
                RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                Debug.LogWarning("Rewired: UserDataStore_PlayerPrefs is disabled and will not save any data.", this); return;
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                ReInput.PlayerHelper playerHelper1 = ReInput.players;
                if (playerHelper1 == null)
                {
                    throw new NullReferenceException();
                }
                Player player1 = playerHelper1.GetPlayer(playerId);
                this.SavePlayerDataNow(player1);
                PlayerPrefs.Save();
                this.OnControllerMapsSaved(player1); return;
            }
        }
        // RVA: 0x3B8D60 VA: 0x1803B8D60 Slot: 25
        public override void SaveInputBehavior(int playerId, int behaviorId)
        {
            if (!this.isEnabled)
            {
                RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                Debug.LogWarning("Rewired: UserDataStore_PlayerPrefs is disabled and will not save any data.", this); return;
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                ReInput.PlayerHelper playerHelper1 = ReInput.players;
                if (playerHelper1 != null)
                {
                    Player player1 = playerHelper1.GetPlayer(playerId);
                    if (player1 == null)
                    {
                        return;
                    }
                    ReInput.MappingHelper mappingHelper1 = ReInput.mapping;
                    if (mappingHelper1 != null)
                    {
                        InputBehavior inputBehavior1 = mappingHelper1.GetInputBehavior(playerId, behaviorId);
                        if (inputBehavior1 == null)
                        {
                            return;
                        }
                        int num1 = inputBehavior1.id;
                        string text1 = this.GetInputBehaviorPlayerPrefsKey(player1, num1);
                        string text2 = inputBehavior1.ToXmlString();
                        PlayerPrefs.SetString(text1, text2);
                        PlayerPrefs.Save();
                        return;
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x3B6E60 VA: 0x1803B6E60 Slot: 16
        public override void Load()
        {
            if (!this.isEnabled)
            {
                RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                Debug.LogWarning("Rewired: UserDataStore_PlayerPrefs is disabled and will not load any data.", this); return;
            }
            else
            {
                this.LoadAll(); return;
            }
        }
        // RVA: 0x3B3BE0 VA: 0x1803B3BE0 Slot: 17
        public override void LoadControllerData(int playerId, ControllerType controllerType, int controllerId)
        {
            if (!this.isEnabled)
            {
                RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                Debug.LogWarning("Rewired: UserDataStore_PlayerPrefs is disabled and will not load any data.", this);
                return;
            }
            int num2 = this.LoadControllerMaps(playerId, controllerType, controllerId);
            this.RefreshLayoutManager(playerId);
            if (controllerType != ControllerType.Joystick)
            {
                return;
            }
            this.LoadJoystickCalibrationData(controllerId); return;
        }
        // RVA: 0x3B3B40 VA: 0x1803B3B40 Slot: 18
        public override void LoadControllerData(ControllerType controllerType, int controllerId)
        {
            if (!this.isEnabled)
            {
                RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                Debug.LogWarning("Rewired: UserDataStore_PlayerPrefs is disabled and will not load any data.", this);
                return;
            }
            if (controllerType != ControllerType.Joystick)
            {
                return;
            }
            this.LoadJoystickCalibrationData(controllerId); return;
        }
        // RVA: 0x3B6D80 VA: 0x1803B6D80 Slot: 19
        public override void LoadPlayerData(int playerId)
        {
            if (!this.isEnabled)
            {
                RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                Debug.LogWarning("Rewired: UserDataStore_PlayerPrefs is disabled and will not load any data.", this); return;
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                ReInput.PlayerHelper playerHelper1 = ReInput.players;
                if (playerHelper1 == null)
                {
                    throw new NullReferenceException();
                }
                Player player1 = playerHelper1.GetPlayer(playerId);
                this.LoadPlayerDataNow(player1); return;
            }
        }
        // RVA: 0x3B5010 VA: 0x1803B5010 Slot: 20
        public override void LoadInputBehavior(int playerId, int behaviorId)
        {
            if (!this.isEnabled)
            {
                RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                Debug.LogWarning("Rewired: UserDataStore_PlayerPrefs is disabled and will not load any data.", this); return;
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                ReInput.PlayerHelper playerHelper1 = ReInput.players;
                if (playerHelper1 != null)
                {
                    Player player1 = playerHelper1.GetPlayer(playerId);
                    if (player1 == null)
                    {
                        return;
                    }
                    ReInput.MappingHelper mappingHelper1 = ReInput.mapping;
                    if (mappingHelper1 != null)
                    {
                        InputBehavior inputBehavior1 = mappingHelper1.GetInputBehavior(playerId, behaviorId);
                        if (inputBehavior1 == null)
                        {
                            return;
                        }
                        int num1 = inputBehavior1.id;
                        string text1 = this.GetInputBehaviorPlayerPrefsKey(player1, num1);
                        bool flag1 = PlayerPrefs.HasKey(text1);
                        string obj12;
                        if (!flag1)
                        {
                            obj12 = string.Empty;
                        }
                        else
                        {
                            string text2 = PlayerPrefs.GetString(text1);
                            obj12 = text2;
                        }
                        if (obj12 == null)
                        {
                            return;
                        }
                        if (obj12 == string.Empty)
                        {
                            return;
                        }
                        bool flag3 = inputBehavior1.ImportXmlString(obj12);
                        return;
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x3B7200 VA: 0x1803B7200 Slot: 28
        protected override void OnInitialize()
        {
            if (!this.loadDataOnStart)
            {
                return;
            }
            this.Load();
            if (!(this.loadKeyboardAssignments))
            {
                if (!(this.loadMouseAssignments))
                {
                    if (!this.loadJoystickAssignments)
                    {
                        return;
                    }
                }
            }
            RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
            ReInput.ControllerHelper controllerHelper1 = ReInput.controllers;
            if (controllerHelper1 == null)
            {
                throw new NullReferenceException();
            }
            int num1 = controllerHelper1.joystickCount;
            if (num1 <= 0)
            {
                return;
            }
            this.wasJoystickEverDetected = true;
            this.SaveControllerAssignments(); return;
        }
        // RVA: 0x3B6EE0 VA: 0x1803B6EE0 Slot: 29
        protected override void OnControllerConnected(ControllerStatusChangedEventArgs args)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_PlayerPrefs.OnControllerConnected(ControllerStatusChangedEventArgs)"); }
        // RVA: 0x3B71D0 VA: 0x1803B71D0 Slot: 32
        protected override void OnControllerPreDisconnect(ControllerStatusChangedEventArgs args)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_PlayerPrefs.OnControllerPreDisconnect(ControllerStatusChangedEventArgs)"); }
        // RVA: 0x3B6FC0 VA: 0x1803B6FC0 Slot: 30
        protected override void OnControllerDisconnected(ControllerStatusChangedEventArgs args)
        {
            if (!this.isEnabled)
            {
                return;
            }
            if (!(this.loadKeyboardAssignments))
            {
                if (!(this.loadMouseAssignments))
                {
                    if (!this.loadJoystickAssignments)
                    {
                        return;
                    }
                }
            }
            this.SaveControllerAssignments(); return;
        }
        // RVA: 0x3B8720 VA: 0x1803B8720 Slot: 26
        public override void SaveControllerMap(int playerId, ControllerMap controllerMap)
        {
            if (controllerMap == null)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
            ReInput.PlayerHelper playerHelper1 = ReInput.players;
            if (playerHelper1 == null)
            {
                throw new NullReferenceException();
            }
            Player player1 = playerHelper1.GetPlayer(playerId);
            if (player1 == null)
            {
                return;
            }
            this.SaveControllerMap(player1, controllerMap);
        }
        // RVA: 0x3B3E10 VA: 0x1803B3E10 Slot: 27
        public override ControllerMap LoadControllerMap(int playerId, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_PlayerPrefs.LoadControllerMap(int,ControllerIdentifier,int,int)"); return default; }
        // RVA: 0x3B3720 VA: 0x1803B3720
        public int LoadAll()
        {
            if (!ReInput.isReady) return 0;
            int num = this.loadKeyboardAssignments || this.loadMouseAssignments || this.loadJoystickAssignments
                ? (this.LoadControllerAssignmentsNow() ? 1 : 0)
                : 0;
            IList<Player> allPlayers = ReInput.players.AllPlayers;
            for (int i = 0; i < allPlayers.Count; i++)
            {
                num += this.LoadPlayerDataNow(allPlayers[i]);
            }
            return this.LoadAllJoystickCalibrationData() + num;
        }
        // RVA: 0x3B6D00 VA: 0x1803B6D00
        public int LoadPlayerDataNow(int playerId)
        {
            RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
            ReInput.PlayerHelper playerHelper1 = ReInput.players;
            if (playerHelper1 == null)
            {
                throw new NullReferenceException();
            }
            Player player1 = playerHelper1.GetPlayer(playerId);
            return this.LoadPlayerDataNow(player1); /* tail */
        }
        // RVA: 0x3B6A60 VA: 0x1803B6A60
        public int LoadPlayerDataNow(Player player)
        {
            if (player == null)
            {
                return 0;
            }
            int num = this.LoadInputBehaviors(player.id);
            int num2 = this.LoadControllerMaps(player.id, ControllerType.Keyboard, 0);
            int num3 = this.LoadControllerMaps(player.id, ControllerType.Mouse, 0);
            int num4 = num3 + num2 + num;
            foreach (Joystick joystick in player.controllers.Joysticks)
            {
                num4 += this.LoadControllerMaps(player.id, ControllerType.Joystick, joystick.id);
            }
            this.RefreshLayoutManager(player.id);
            return num4;
        }
        // RVA: 0x3B34E0 VA: 0x1803B34E0
        public int LoadAllJoystickCalibrationData()
        {
            int num = 0;
            IList<Joystick> joysticks = ReInput.controllers.Joysticks;
            for (int i = 0; i < joysticks.Count; i++)
            {
                Joystick joystick = joysticks[i];
                if (joystick != null)
                {
                    string key = this.GetJoystickCalibrationMapPlayerPrefsKey(joystick);
                    string xml = PlayerPrefs.HasKey(key) ? PlayerPrefs.GetString(key) : string.Empty;
                    if (joystick.ImportCalibrationMapFromXmlString(xml))
                    {
                        num++;
                    }
                }
            }
            return num;
        }
        // RVA: 0x3B6420 VA: 0x1803B6420
        public int LoadJoystickCalibrationData(Joystick joystick)
        {
            if (joystick == null)
            {
                return 0;
            }
            string text1 = this.GetJoystickCalibrationMapPlayerPrefsKey(joystick);
            bool flag1 = PlayerPrefs.HasKey(text1);
            string obj4;
            if (!flag1)
            {
                obj4 = string.Empty;
            }
            else
            {
                string text2 = PlayerPrefs.GetString(text1);
                obj4 = text2;
            }
            if (!(joystick.ImportCalibrationMapFromXmlString(obj4)))
            {
                return 0;
            }
            return 1;
        }
        // RVA: 0x3B6340 VA: 0x1803B6340
        public int LoadJoystickCalibrationData(int joystickId)
        {
            RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
            ReInput.ControllerHelper controllerHelper1 = ReInput.controllers;
            if (controllerHelper1 == null)
            {
                throw new NullReferenceException();
            }
            Joystick joystick1 = controllerHelper1.GetJoystick(joystickId);
            if (joystick1 == null)
            {
                return 0;
            }
            string text1 = this.GetJoystickCalibrationMapPlayerPrefsKey(joystick1);
            bool flag1 = PlayerPrefs.HasKey(text1);
            string obj6;
            if (!flag1)
            {
                obj6 = string.Empty;
            }
            else
            {
                string text2 = PlayerPrefs.GetString(text1);
                obj6 = text2;
            }
            bool flag2 = joystick1.ImportCalibrationMapFromXmlString(obj6);
            return (flag2 ? 1 : 0);
        }
        // RVA: 0x3B64A0 VA: 0x1803B64A0
        public int LoadJoystickData(int joystickId)
        {
            int num = 0;
            IList<Player> allPlayers = ReInput.players.AllPlayers;
            for (int i = 0; i < allPlayers.Count; i++)
            {
                Player player = allPlayers[i];
                if (player.controllers.ContainsController(ControllerType.Joystick, joystickId))
                {
                    num += this.LoadControllerMaps(player.id, ControllerType.Joystick, joystickId);
                    this.RefreshLayoutManager(player.id);
                }
            }
            return this.LoadJoystickCalibrationData(joystickId) + num;
        }
        // RVA: 0x3B3AC0 VA: 0x1803B3AC0
        public int LoadControllerDataNow(int playerId, ControllerType controllerType, int controllerId)
        {
            int num2 = this.LoadControllerMaps(playerId, controllerType, controllerId);
            this.RefreshLayoutManager(playerId);
            int num3;
            if (controllerType != ControllerType.Joystick)
            {
                num3 = 0;
            }
            else
            {
                int num4 = this.LoadJoystickCalibrationData(controllerId);
                num3 = num4;
            }
            return num3 + num2;
        }
        // RVA: 0x3B3B20 VA: 0x1803B3B20
        public int LoadControllerDataNow(ControllerType controllerType, int controllerId)
        {
            if (controllerType != ControllerType.Joystick)
            {
                return 0;
            }
            return this.LoadJoystickCalibrationData(controllerId); /* tail */
        }
        // RVA: 0x3B4180 VA: 0x1803B4180
        public int LoadControllerMaps(int playerId, ControllerType controllerType, int controllerId)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_PlayerPrefs.LoadControllerMaps(int,ControllerType,int)"); return default; }
        // RVA: 0x3B3ED0 VA: 0x1803B3ED0
        public ControllerMap LoadControllerMap(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_PlayerPrefs.LoadControllerMap(Player,ControllerIdentifier,int,int)"); return default; }
        // RVA: 0x3B3CA0 VA: 0x1803B3CA0
        public bool LoadControllerElementMapByRole(Player player, Controller controller, string role, int mapCategoryId, int layoutId, Dictionary<string, UserDataStore_PlayerPrefs.ControllerElementByRoleMap> elementByRoleMaps)
        {
            if (string.IsNullOrEmpty(role))
            {
                return false;
            }
            string key = this.GetControllerElementByRoleMapPlayerPrefsKey(player, role, mapCategoryId, layoutId, 0);
            if (!PlayerPrefs.HasKey(key))
            {
                return false;
            }
            string json = PlayerPrefs.GetString(key);
            if (string.IsNullOrEmpty(json))
            {
                return false;
            }
            UserDataStore_PlayerPrefs.ControllerElementByRoleMap map = JsonParser.FromJson<UserDataStore_PlayerPrefs.ControllerElementByRoleMap>(json);
            if (map == null)
            {
                return false;
            }
            map.role = role;
            if (elementByRoleMaps == null)
            {
                throw new NullReferenceException();
            }
            elementByRoleMaps[role] = map;
            return true;
        }
        // RVA: 0x3B51C0 VA: 0x1803B51C0
        public int LoadInputBehaviors(int playerId)
        {
            Player player = ReInput.players.GetPlayer(playerId);
            if (player == null)
            {
                return 0;
            }
            IList<InputBehavior> inputBehaviors = ReInput.mapping.GetInputBehaviors(player.id);
            int num = 0;
            for (int i = 0; i < inputBehaviors.Count; i++)
            {
                InputBehavior inputBehavior = inputBehaviors[i];
                if (inputBehavior == null)
                {
                    continue;
                }
                string key = this.GetInputBehaviorPlayerPrefsKey(player, inputBehavior.id);
                string xml = PlayerPrefs.HasKey(key) ? PlayerPrefs.GetString(key) : string.Empty;
                if (!string.IsNullOrEmpty(xml) && inputBehavior.ImportXmlString(xml))
                {
                    num++;
                }
            }
            return num;
        }
        // RVA: 0x3B4E00 VA: 0x1803B4E00
        public int LoadInputBehaviorNow(int playerId, int behaviorId)
        {
            Player player = ReInput.players.GetPlayer(playerId);
            if (player != null)
            {
                InputBehavior inputBehavior = ReInput.mapping.GetInputBehavior(playerId, behaviorId);
                if (inputBehavior != null)
                {
                    string key = this.GetInputBehaviorPlayerPrefsKey(player, inputBehavior.id);
                    string xml = PlayerPrefs.HasKey(key) ? PlayerPrefs.GetString(key) : string.Empty;
                    if (string.IsNullOrEmpty(xml))
                    {
                        return 0;
                    }
                    return inputBehavior.ImportXmlString(xml) ? 1 : 0;
                }
            }
            return 0;
        }
        // RVA: 0x3B4F60 VA: 0x1803B4F60
        public int LoadInputBehaviorNow(Player player, InputBehavior inputBehavior)
        {
            if (player == null)
            {
                return 0;
            }
            if (inputBehavior == null)
            {
                return 0;
            }
            int num1 = inputBehavior.id;
            string text1 = this.GetInputBehaviorPlayerPrefsKey(player, num1);
            bool flag1 = PlayerPrefs.HasKey(text1);
            string obj4;
            if (!flag1)
            {
                obj4 = string.Empty;
            }
            else
            {
                string text2 = PlayerPrefs.GetString(text1);
                obj4 = text2;
            }
            if (obj4 == null)
            {
                return 0;
            }
            if (obj4 == string.Empty)
            {
                return 0;
            }
            if (!(inputBehavior.ImportXmlString(obj4)))
            {
                return 0;
            }
            return 1;
        }
        // RVA: 0x3B3A50 VA: 0x1803B3A50
        public bool LoadControllerAssignmentsNow()
        {
            UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo data = this.LoadControllerAssignmentData();
            if (data == null)
            {
                return false;
            }
            if (this.loadKeyboardAssignments || this.loadMouseAssignments)
            {
                this.LoadKeyboardAndMouseAssignmentsNow(data);
            }
            if (this.loadJoystickAssignments)
            {
                this.LoadJoystickAssignmentsNow(data);
            }
            return true;
        }
        // RVA: 0x3B66F0 VA: 0x1803B66F0
        public bool LoadKeyboardAndMouseAssignmentsNow(UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo data)
        {
            if (data == null)
            {
                data = this.LoadControllerAssignmentData();
                if (data == null)
                {
                    return false;
                }
            }
            foreach (Player player in ReInput.players.AllPlayers)
            {
                if (data.ContainsPlayer(player.id))
                {
                    UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.PlayerInfo playerInfo = data.players[data.IndexOfPlayer(player.id)];
                    if (this.loadKeyboardAssignments)
                    {
                        player.controllers.hasKeyboard = playerInfo.hasKeyboard;
                    }
                    if (this.loadMouseAssignments)
                    {
                        player.controllers.hasMouse = playerInfo.hasMouse;
                    }
                }
            }
            return true;
        }
        // RVA: 0x3B5500 VA: 0x1803B5500
        public bool LoadJoystickAssignmentsNow(UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo data)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_PlayerPrefs.LoadJoystickAssignmentsNow(UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo)"); return default; }
        // RVA: 0x3B3910 VA: 0x1803B3910
        public UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo LoadControllerAssignmentData()
        {
            UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo controllerAssignmentSaveInfo1;
            try
            {
                string text1 = string.Format("{0}_{1}", this.playerPrefsKeyPrefix, "ControllerAssignments");
                if (!(PlayerPrefs.HasKey(text1)))
                {
                    controllerAssignmentSaveInfo1 = null;
                }
                else
                {
                    string text2 = string.Format("{0}_{1}", this.playerPrefsKeyPrefix, "ControllerAssignments");
                    string text3 = PlayerPrefs.GetString(text2);
                    if (string.IsNullOrEmpty(text3))
                    {
                        controllerAssignmentSaveInfo1 = null;
                    }
                    else
                    {
                        RuntimeHelpers.RunClassConstructor(typeof(JsonParser).TypeHandle);
                        UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo controllerAssignmentSaveInfo2 = JsonParser.FromJson<UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo>(text3);
                        if (controllerAssignmentSaveInfo2 == null)
                        {
                            controllerAssignmentSaveInfo1 = null;
                        }
                        else if (controllerAssignmentSaveInfo2.players == null)
                        {
                            controllerAssignmentSaveInfo1 = null;
                        }
                        else if (controllerAssignmentSaveInfo2.players.Length == 0)
                        {
                            var obj6 = controllerAssignmentSaveInfo2.players;
                            controllerAssignmentSaveInfo1 = null;
                        }
                        else
                        {
                            var obj7 = controllerAssignmentSaveInfo2.players;
                            controllerAssignmentSaveInfo1 = controllerAssignmentSaveInfo2;
                        }
                    }
                }
            }
            catch (System.Exception __ex)
            {
                controllerAssignmentSaveInfo1 = null;
            }
            return controllerAssignmentSaveInfo1;
        }
        // RVA: 0x3B5490 VA: 0x1803B5490
        public IEnumerator LoadJoystickAssignmentsDeferred()
        {
            UserDataStore_PlayerPrefs._LoadJoystickAssignmentsDeferred_d__88 obj3 = (global::Rewired.Data.UserDataStore_PlayerPrefs._LoadJoystickAssignmentsDeferred_d__88)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::Rewired.Data.UserDataStore_PlayerPrefs._LoadJoystickAssignmentsDeferred_d__88));
            obj3.__1__state = 0;
            obj3.__4__this = this;
            return obj3;
        }
        // RVA: 0x3B7520 VA: 0x1803B7520
        public void SaveAll()
        {
            IList<Player> allPlayers = ReInput.players.AllPlayers;
            for (int i = 0; i < allPlayers.Count; i++)
            {
                this.SavePlayerDataNow(allPlayers[i]);
            }
            this.SaveAllJoystickCalibrationData();
            if (this.loadKeyboardAssignments || this.loadMouseAssignments || this.loadJoystickAssignments)
            {
                this.SaveControllerAssignments();
            }
            PlayerPrefs.Save();
            for (int j = 0; j < allPlayers.Count; j++)
            {
                this.OnControllerMapsSaved(allPlayers[j]);
            }
        }
        // RVA: 0x3B9420 VA: 0x1803B9420
        public void SavePlayerDataNow(int playerId)
        {
            RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
            ReInput.PlayerHelper playerHelper1 = ReInput.players;
            if (playerHelper1 == null)
            {
                throw new NullReferenceException();
            }
            Player player1 = playerHelper1.GetPlayer(playerId);
            this.SavePlayerDataNow(player1);
            PlayerPrefs.Save();
            this.OnControllerMapsSaved(player1); return;
        }
        // RVA: 0x3B9300 VA: 0x1803B9300
        public void SavePlayerDataNow(Player player)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_PlayerPrefs.SavePlayerDataNow(Player)"); }
        // RVA: 0x3B7330 VA: 0x1803B7330
        public void SaveAllJoystickCalibrationData()
        {
            IList<Joystick> joysticks = ReInput.controllers.Joysticks;
            for (int i = 0; i < joysticks.Count; i++)
            {
                Joystick joystick = joysticks[i];
                if (joystick == null)
                {
                    continue;
                }
                JoystickCalibrationMapSaveData saveData = joystick.GetCalibrationMapSaveData();
                string key = this.GetJoystickCalibrationMapPlayerPrefsKey(joystick);
                if (saveData == null)
                {
                    throw new NullReferenceException();
                }
                CalibrationMap map = saveData.map;
                if (map == null)
                {
                    throw new NullReferenceException();
                }
                PlayerPrefs.SetString(key, map.ToXmlString());
            }
        }
        // RVA: 0x3B8F90 VA: 0x1803B8F90
        public void SaveJoystickCalibrationData(int joystickId)
        {
            Joystick joystick = ReInput.controllers.GetJoystick(joystickId);
            if (joystick == null)
            {
                return;
            }
            JoystickCalibrationMapSaveData saveData = joystick.GetCalibrationMapSaveData();
            string key = this.GetJoystickCalibrationMapPlayerPrefsKey(joystick);
            if (saveData != null && saveData.map != null)
            {
                PlayerPrefs.SetString(key, saveData.map.ToXmlString());
                return;
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3B9050 VA: 0x1803B9050
        public void SaveJoystickCalibrationData(Joystick joystick)
        {
            if (joystick == null)
            {
                return;
            }
            JoystickCalibrationMapSaveData saveData = joystick.GetCalibrationMapSaveData();
            string key = this.GetJoystickCalibrationMapPlayerPrefsKey(joystick);
            if (saveData != null && saveData.map != null)
            {
                PlayerPrefs.SetString(key, saveData.map.ToXmlString());
                return;
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3B90D0 VA: 0x1803B90D0
        public void SaveJoystickData(int joystickId)
        {
            IList<Player> allPlayers = ReInput.players.AllPlayers;
            for (int i = 0; i < allPlayers.Count; i++)
            {
                Player player = allPlayers[i];
                if (player.controllers.ContainsController(ControllerType.Joystick, joystickId))
                {
                    this.SaveControllerMaps(player.id, ControllerType.Joystick, joystickId);
                }
            }
            this.SaveJoystickCalibrationData(joystickId);
        }
        // RVA: 0x3B7D60 VA: 0x1803B7D60
        public void SaveControllerDataNow(int playerId, ControllerType controllerType, int controllerId)
        {
            this.SaveControllerMaps(playerId, controllerType, controllerId);
            if (controllerType == ControllerType.Joystick)
            {
                this.SaveJoystickCalibrationData(controllerId);
            }
            PlayerPrefs.Save();
            PlayerPrefs.Save(); return;
        }
        // RVA: 0x3B7DC0 VA: 0x1803B7DC0
        public void SaveControllerDataNow(ControllerType controllerType, int controllerId)
        {
            if (controllerType == ControllerType.Joystick)
            {
                this.SaveJoystickCalibrationData(controllerId);
            }
            PlayerPrefs.Save(); return;
        }
        // RVA: 0x3B8A40 VA: 0x1803B8A40
        public void SaveControllerMaps(Player player, PlayerSaveData playerSaveData)
        {
            IEnumerable<ControllerMapSaveData> enumerable11 = playerSaveData.AllControllerMapSaveData;
            List<ControllerMapSaveData> list11 = new List<ControllerMapSaveData>(enumerable11);
            if (this._actionMappingSaveMode == UserDataStore_PlayerPrefs.ActionMappingSaveMode.ByControllerElementRole)
            {
                goto L_1803b8c08;
            }
            if (list11 != null)
            {
                goto L_1803b8c0a;
            }
            L_1803b8c07:
            throw new NullReferenceException();
            L_1803b8c0a:
            int num1 = 0;
            L_1803b8b41:
            while (!(num1 >= global::WebPort.Raw.L(list11)._size))
            {
                ControllerMapSaveData controllerMapSaveData1 = list11[num1];
                if (controllerMapSaveData1 == null)
                {
                    throw new NullReferenceException();
                }
                ControllerMap controllerMap1 = controllerMapSaveData1.map;
                UserDataStore_PlayerPrefs.ActionMappingSaveMode actionMappingSaveMode1 = this._actionMappingSaveMode;
                if (unchecked((int)(actionMappingSaveMode1)) != 0)
                {
                    if (actionMappingSaveMode1 != UserDataStore_PlayerPrefs.ActionMappingSaveMode.ByControllerElementRole)
                    {
                        goto L_1803b8bce;
                    }
                    if (controllerMap1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    Controller controller1 = controllerMap1.controller;
                    this.SaveControllerMapByControllerElementRole(player, controller1, controllerMap1);
                    num1 += 1;
                }
                else
                {
                    this.SaveControllerMapByController(player, controllerMap1);
                    num1 += 1;
                }
            }
            return;
            goto L_1803b8c09;
            L_1803b8c08:
            Comparison<ControllerMapSaveData> comparison11 = new Comparison<ControllerMapSaveData>(UserDataStore_PlayerPrefs.SortOldestToNewest);
            if (list11 == null)
            {
                throw new NullReferenceException();
            }
            list11.Sort(comparison11);
            num1 = 0;
            goto L_1803b8b41;
            L_1803b8c09:
            L_1803b8bce:
            NotImplementedException notImplementedException1 = new NotImplementedException();
            throw notImplementedException1;
        }
        // RVA: 0x3B87C0 VA: 0x1803B87C0
        public void SaveControllerMaps(int playerId, ControllerType controllerType, int controllerId)
        {
            RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
            ReInput.PlayerHelper playerHelper1 = ReInput.players;
            if (playerHelper1 != null)
            {
                goto L_1803b8a2e;
            }
            L_1803b8a2d:
            throw new NullReferenceException();
            L_1803b8a2e:
            Player player1 = playerHelper1.GetPlayer(playerId);
            if (player1 != null)
            {
                object obj9;
                object obj10;
                if (player1.controllers == null)
                {
                    throw new NullReferenceException();
                }
                if (!(player1.controllers.ContainsController(controllerType, controllerId)))
                {
                    return;
                }
                if (player1.controllers == null)
                {
                    throw new NullReferenceException();
                }
                if (player1.controllers.maps == null)
                {
                    throw new NullReferenceException();
                }
                ControllerMapSaveData[] controllerMapSaveDataArray1 = player1.controllers.maps.GetMapSaveData(controllerType, controllerId, true);
                if (controllerMapSaveDataArray1 == null)
                {
                    return;
                }
                if (this._actionMappingSaveMode == UserDataStore_PlayerPrefs.ActionMappingSaveMode.ByControllerElementRole)
                {
                    List<ControllerMapSaveData> list11 = new List<ControllerMapSaveData>(controllerMapSaveDataArray1);
                    Comparison<ControllerMapSaveData> comparison11 = new Comparison<ControllerMapSaveData>(UserDataStore_PlayerPrefs.SortOldestToNewest);
                    if (list11 == null)
                    {
                        throw new NullReferenceException();
                    }
                    list11.Sort(comparison11);
                    list11.CopyTo(controllerMapSaveDataArray1);
                }
                Player player2 = player1;
                int num2 = 0;
                ControllerMapSaveData[] controllerMapSaveDataArray2 = controllerMapSaveDataArray1;
                while (!(num2 >= controllerMapSaveDataArray2.Length))
                {
                    if (unchecked((uint)(num2)) >= unchecked((uint)(controllerMapSaveDataArray2.Length)))
                    {
                        throw new IndexOutOfRangeException();
                    }
                    long num3 = unchecked((long)(int)(num2));
                    ControllerMapSaveData controllerMapSaveData1 = controllerMapSaveDataArray2[num3];
                    if (controllerMapSaveData1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    ControllerMap controllerMap1 = controllerMapSaveData1.map;
                    UserDataStore_PlayerPrefs.ActionMappingSaveMode actionMappingSaveMode1 = this._actionMappingSaveMode;
                    if (unchecked((int)(actionMappingSaveMode1)) != 0)
                    {
                        if (actionMappingSaveMode1 != UserDataStore_PlayerPrefs.ActionMappingSaveMode.ByControllerElementRole)
                        {
                            goto L_1803b89ee;
                        }
                        if (controllerMap1 == null)
                        {
                            throw new NullReferenceException();
                        }
                        Controller controller1 = controllerMap1.controller;
                        this.SaveControllerMapByControllerElementRole(player2, controller1, controllerMap1);
                        num2 += 1;
                    }
                    else
                    {
                        this.SaveControllerMapByController(player2, controllerMap1);
                        num2 += 1;
                    }
                }
            }
            return;
            L_1803b89ee:
            NotImplementedException notImplementedException1 = new NotImplementedException();
            throw notImplementedException1;
            L_1803b8a27:
            throw new IndexOutOfRangeException();
        }
        // RVA: 0x3B8660 VA: 0x1803B8660
        public void SaveControllerMap(Player player, ControllerMap controllerMap)
        {
            if (unchecked((int)(this._actionMappingSaveMode)) != 0)
            {
                if (this._actionMappingSaveMode != UserDataStore_PlayerPrefs.ActionMappingSaveMode.ByControllerElementRole)
                {
                    NotImplementedException notImplementedException1 = new NotImplementedException();
                    throw notImplementedException1;
                }
                if (controllerMap == null)
                {
                    throw new NullReferenceException();
                }
                Controller controller1 = controllerMap.controller;
                this.SaveControllerMapByControllerElementRole(player, controller1, controllerMap);
                return;
            }
            this.SaveControllerMapByController(player, controllerMap); return;
        }
        // RVA: 0x3B83E0 VA: 0x1803B83E0
        public void SaveControllerMapByController(Player player, ControllerMap controllerMap)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_PlayerPrefs.SaveControllerMapByController(Player,ControllerMap)"); }
        // RVA: 0x3B7F60 VA: 0x1803B7F60
        public void SaveControllerMapByControllerElementRole(Player player, Controller controller, ControllerMap controllerMap)
        {
            if (controller == null)
            {
                return;
            }
            this.SaveControllerMapByController(player, controllerMap);
            if (controllerMap == null)
            {
                throw new NullReferenceException();
            }
            IList<ActionElementMap> elementMaps = controllerMap.ElementMaps;
            Dictionary<string, UserDataStore_PlayerPrefs.ControllerElementByRoleMap> maps = null;
            for (int i = 0; i < controller.elementCount; i++)
            {
                Controller.Element element = controller.Elements[i];
                if (element == null)
                {
                    throw new NullReferenceException();
                }
                ControllerElementIdentifier elementIdentifier = element.elementIdentifier;
                if (elementIdentifier == null)
                {
                    throw new NullReferenceException();
                }
                string role = elementIdentifier.role;
                if (string.IsNullOrEmpty(role))
                {
                    continue;
                }
                if (elementMaps == null)
                {
                    throw new NullReferenceException();
                }
                bool flag = false;
                for (int j = 0; j < elementMaps.Count; j++)
                {
                    ActionElementMap elementMap = elementMaps[j];
                    if (elementMap == null)
                    {
                        throw new NullReferenceException();
                    }
                    Controller.Element element2 = controller.GetElementById(elementMap.elementIdentifierId);
                    if (element2 == null)
                    {
                        continue;
                    }
                    ControllerElementIdentifier elementIdentifier2 = element2.elementIdentifier;
                    if (elementIdentifier2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (elementIdentifier2.role != role)
                    {
                        continue;
                    }
                    flag |= this.AddControllerElementByRoleMapEntry(player, controllerMap.controller, elementMap, ref maps);
                }
                if (!flag)
                {
                    if (maps == null)
                    {
                        maps = new Dictionary<string, UserDataStore_PlayerPrefs.ControllerElementByRoleMap>();
                    }
                    UserDataStore_PlayerPrefs.ControllerElementByRoleMap map = new UserDataStore_PlayerPrefs.ControllerElementByRoleMap();
                    map.role = role;
                    maps.Add(role, map);
                }
            }
            if (maps == null)
            {
                return;
            }
            foreach (KeyValuePair<string, UserDataStore_PlayerPrefs.ControllerElementByRoleMap> pair in maps)
            {
                string key = this.GetControllerElementByRoleMapPlayerPrefsKey(player, pair.Value.role, controllerMap.categoryId, controllerMap.layoutId, 0);
                string json = pair.Value.ToJson();
                PlayerPrefs.SetString(key, json);
            }
        }
        // RVA: 0x3B1220 VA: 0x1803B1220
        public bool AddControllerElementByRoleMapEntry(Player player, Controller controller, ActionElementMap elementMap, ref Dictionary<string, UserDataStore_PlayerPrefs.ControllerElementByRoleMap> maps)
        {
            if (elementMap == null)
            {
                throw new NullReferenceException();
            }
            if (controller == null)
            {
                throw new NullReferenceException();
            }
            ControllerElementIdentifier elementIdentifier = controller.GetElementIdentifierById(elementMap.elementIdentifierId);
            if (elementIdentifier != null && !string.IsNullOrEmpty(elementIdentifier.role))
            {
                if (maps == null)
                {
                    maps = new Dictionary<string, UserDataStore_PlayerPrefs.ControllerElementByRoleMap>();
                }
                UserDataStore_PlayerPrefs.ControllerElementByRoleMap map;
                if (!maps.TryGetValue(elementIdentifier.role, out map))
                {
                    map = new UserDataStore_PlayerPrefs.ControllerElementByRoleMap();
                    map.role = elementIdentifier.role;
                    maps.Add(elementIdentifier.role, map);
                }
                map.Add(elementMap);
                return true;
            }
            return false;
        }
        // RVA: 0x3B8ED0 VA: 0x1803B8ED0
        public void SaveInputBehaviors(Player player, PlayerSaveData playerSaveData)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_PlayerPrefs.SaveInputBehaviors(Player,PlayerSaveData)"); }
        // RVA: 0x3B8C60 VA: 0x1803B8C60
        public void SaveInputBehaviorNow(int playerId, int behaviorId)
        {
            RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
            ReInput.PlayerHelper playerHelper1 = ReInput.players;
            if (playerHelper1 != null)
            {
                Player player1 = playerHelper1.GetPlayer(playerId);
                if (player1 == null)
                {
                    return;
                }
                ReInput.MappingHelper mappingHelper1 = ReInput.mapping;
                if (mappingHelper1 != null)
                {
                    InputBehavior inputBehavior1 = mappingHelper1.GetInputBehavior(playerId, behaviorId);
                    if (inputBehavior1 == null)
                    {
                        return;
                    }
                    int num1 = inputBehavior1.id;
                    string text1 = this.GetInputBehaviorPlayerPrefsKey(player1, num1);
                    string text2 = inputBehavior1.ToXmlString();
                    PlayerPrefs.SetString(text1, text2);
                    PlayerPrefs.Save();
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3B8C10 VA: 0x1803B8C10
        public void SaveInputBehaviorNow(Player player, InputBehavior inputBehavior)
        {
            if (player != null)
            {
                if (inputBehavior != null)
                {
                    int num1 = inputBehavior.id;
                    string text1 = this.GetInputBehaviorPlayerPrefsKey(player, num1);
                    string text2 = inputBehavior.ToXmlString();
                    PlayerPrefs.SetString(text1, text2);
                }
            }
        }
        // RVA: 0x3B7810 VA: 0x1803B7810
        public bool SaveControllerAssignments()
        {
            UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo saveInfo = new UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo(ReInput.players.allPlayerCount);
            for (int i = 0; i < ReInput.players.allPlayerCount; i++)
            {
                Player player = ReInput.players.AllPlayers[i];
                UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.PlayerInfo playerInfo = new UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.PlayerInfo();
                saveInfo.players[i] = playerInfo;
                playerInfo.id = player.id;
                playerInfo.hasKeyboard = player.controllers.hasKeyboard;
                playerInfo.hasMouse = player.controllers.hasMouse;
                playerInfo.joysticks = new UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.JoystickInfo[player.controllers.joystickCount];
                for (int j = 0; j < player.controllers.joystickCount; j++)
                {
                    Joystick joystick = player.controllers.Joysticks[j];
                    playerInfo.joysticks[j] = new UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.JoystickInfo
                    {
                        instanceGuid = joystick.deviceInstanceGuid,
                        id = joystick.id,
                        hardwareIdentifier = joystick.hardwareIdentifier
                    };
                }
            }
            PlayerPrefs.SetString(string.Format("{0}_{1}", this.playerPrefsKeyPrefix, "ControllerAssignments"), JsonWriter.ToJson(saveInfo));
            PlayerPrefs.Save();
            return true;
        }
        // RVA: 0x3B22F0 VA: 0x1803B22F0
        public bool ControllerAssignmentSaveDataExists()
        {
            string text1 = string.Format("{0}_{1}", this.playerPrefsKeyPrefix, "ControllerAssignments");
            if (!(PlayerPrefs.HasKey(text1)))
            {
                return false;
            }
            string text2 = string.Format("{0}_{1}", this.playerPrefsKeyPrefix, "ControllerAssignments");
            string text3 = PlayerPrefs.GetString(text2);
            if (string.IsNullOrEmpty(text3))
            {
                return false;
            }
            return true;
        }
        // RVA: 0x3B2A20 VA: 0x1803B2A20
        public string GetControllerMapPlayerPrefsKey(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId, int ppKeyVersion)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_PlayerPrefs.GetControllerMapPlayerPrefsKey(Player,ControllerIdentifier,int,int,int)"); return default; }
        // RVA: 0x3B2550 VA: 0x1803B2550
        public string GetControllerElementByRoleMapPlayerPrefsKey(Player player, string elementRole, int categoryId, int layoutId, int ppKeyVersion)
        {
            StringBuilder stringBuilder1;
            if (this._sb == null)
            {
                stringBuilder1 = this._sb;
            }
            else
            {
                this._sb.Length = 0;
                if (this._sb == null)
                {
                    stringBuilder1 = this._sb;
                }
                else
                {
                    StringBuilder stringBuilder3;
                    StringBuilder stringBuilder2 = this._sb.Append(this.playerPrefsKeyPrefix);
                    if (this._sb == null)
                    {
                        stringBuilder3 = this._sb;
                    }
                    else
                    {
                        StringBuilder stringBuilder4 = this._sb;
                        StringBuilder stringBuilder5 = stringBuilder4.Append("|playerName=");
                        if (player != null)
                        {
                            string text1 = player.name;
                            StringBuilder stringBuilder6 = stringBuilder4.Append(text1);
                            if (this._sb == null)
                            {
                                stringBuilder3 = this._sb;
                            }
                            else
                            {
                                StringBuilder stringBuilder7 = this._sb;
                                StringBuilder stringBuilder8 = stringBuilder7.Append("|dataType=ElementRoleMap");
                                StringBuilder stringBuilder9 = stringBuilder7.Append("|kv=");
                                StringBuilder stringBuilder10 = stringBuilder7.Append(ppKeyVersion);
                                StringBuilder stringBuilder11 = stringBuilder7.Append("|categoryId=");
                                StringBuilder stringBuilder12 = stringBuilder7.Append(categoryId);
                                StringBuilder stringBuilder13 = stringBuilder7.Append("|layoutId=");
                                StringBuilder stringBuilder14 = stringBuilder7.Append(layoutId);
                                StringBuilder stringBuilder15 = stringBuilder7.Append("|role=");
                                StringBuilder stringBuilder16 = stringBuilder7.Append(elementRole);
                                if (this._sb == null)
                                {
                                    stringBuilder1 = this._sb;
                                }
                                else
                                {
                                    string text2 = this._sb.ToString();
                                    return text2;
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3B32D0 VA: 0x1803B32D0
        public string GetJoystickCalibrationMapPlayerPrefsKey(Joystick joystick)
        {
            this._sb.Length = 0;
            this._sb.Append(this.playerPrefsKeyPrefix);
            UserDataStore_PlayerPrefs.AppendJoystickCalibrationMapKey(this._sb, joystick);
            return this._sb.ToString();
        }
        // RVA: 0x3B2710 VA: 0x1803B2710
        public string GetControllerMapKnownActionIdsPlayerPrefsKey(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId, int ppKeyVersion)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_PlayerPrefs.GetControllerMapKnownActionIdsPlayerPrefsKey(Player,ControllerIdentifier,int,int,int)"); return default; }
        // RVA: 0x3B3150 VA: 0x1803B3150
        public string GetInputBehaviorPlayerPrefsKey(Player player, int inputBehaviorId)
        {
            StringBuilder stringBuilder1;
            if (this._sb == null)
            {
                stringBuilder1 = this._sb;
            }
            else
            {
                this._sb.Length = 0;
                if (this._sb == null)
                {
                    stringBuilder1 = this._sb;
                }
                else
                {
                    StringBuilder stringBuilder3;
                    StringBuilder stringBuilder2 = this._sb.Append(this.playerPrefsKeyPrefix);
                    if (this._sb == null)
                    {
                        stringBuilder3 = this._sb;
                    }
                    else
                    {
                        StringBuilder stringBuilder4 = this._sb;
                        StringBuilder stringBuilder5 = stringBuilder4.Append("|playerName=");
                        if (player != null)
                        {
                            string text1 = player.name;
                            StringBuilder stringBuilder6 = stringBuilder4.Append(text1);
                            if (this._sb == null)
                            {
                                stringBuilder3 = this._sb;
                            }
                            else
                            {
                                StringBuilder stringBuilder7 = this._sb;
                                StringBuilder stringBuilder8 = stringBuilder7.Append("|dataType=InputBehavior");
                                StringBuilder stringBuilder9 = stringBuilder7.Append("|id=");
                                StringBuilder stringBuilder10 = stringBuilder7.Append(inputBehaviorId);
                                if (this._sb == null)
                                {
                                    stringBuilder1 = this._sb;
                                }
                                else
                                {
                                    string text2 = this._sb.ToString();
                                    return text2;
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3B1A20 VA: 0x1803B1A20
        public static void AppendBaseKey(StringBuilder sb, string playerPrefsKeyPrefix)
        {
            if (sb == null)
            {
                throw new NullReferenceException();
            }
            sb.Append(playerPrefsKeyPrefix); return;
        }
        // RVA: 0x3B2280 VA: 0x1803B2280
        public static void AppendPlayerKey(StringBuilder sb, Player player)
        {
            if (sb != null)
            {
                StringBuilder stringBuilder1 = sb.Append("|playerName=");
                if (player != null)
                {
                    string text1 = player.name;
                    sb.Append(text1); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3B1F40 VA: 0x1803B1F40
        public static void AppendControllerMapKey(StringBuilder sb, Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId, int ppKeyVersion)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_PlayerPrefs.AppendControllerMapKey(StringBuilder,Player,ControllerIdentifier,int,int,int)"); }
        // RVA: 0x3B1FF0 VA: 0x1803B1FF0
        public static void AppendControllerMapKnownActionIdsKey(StringBuilder sb, Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId, int ppKeyVersion)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_PlayerPrefs.AppendControllerMapKnownActionIdsKey(StringBuilder,Player,ControllerIdentifier,int,int,int)"); }
        // RVA: 0x3B1B50 VA: 0x1803B1B50
        public static unsafe void AppendControllerMapKeyCommonSuffix(StringBuilder sb, Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId, int ppKeyVersion)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_PlayerPrefs.AppendControllerMapKeyCommonSuffix(StringBuilder,Player,ControllerIdentifier,int,int,int)"); }
        // RVA: 0x3B1A40 VA: 0x1803B1A40
        public static void AppendControllerElementByRoleMapKey(StringBuilder sb, string elementRole, int categoryId, int layoutId, int ppKeyVersion)
        {
            if (sb == null)
            {
                throw new NullReferenceException();
            }
            StringBuilder stringBuilder1 = sb.Append("|dataType=ElementRoleMap");
            StringBuilder stringBuilder2 = sb.Append("|kv=");
            StringBuilder stringBuilder3 = sb.Append(ppKeyVersion);
            StringBuilder stringBuilder4 = sb.Append("|categoryId=");
            StringBuilder stringBuilder5 = sb.Append(categoryId);
            StringBuilder stringBuilder6 = sb.Append("|layoutId=");
            StringBuilder stringBuilder7 = sb.Append(layoutId);
            StringBuilder stringBuilder8 = sb.Append("|role=");
            sb.Append(elementRole); return;
        }
        // RVA: 0x3B2120 VA: 0x1803B2120
        public static void AppendJoystickCalibrationMapKey(StringBuilder sb, Joystick joystick)
        {
            sb.Append("|dataType=CalibrationMap");
            sb.Append("|controllerType=");
            sb.Append(joystick.type.ToString());
            sb.Append("|hardwareIdentifier=");
            sb.Append(joystick.hardwareIdentifier);
            sb.Append("|hardwareGuid=");
            sb.Append(joystick.hardwareTypeGuid.ToString());
        }
        // RVA: 0x3B20A0 VA: 0x1803B20A0
        public static void AppendInputBehaviorKey(StringBuilder sb, int inputBehaviorId)
        {
            if (sb == null)
            {
                throw new NullReferenceException();
            }
            StringBuilder stringBuilder1 = sb.Append("|dataType=InputBehavior");
            StringBuilder stringBuilder2 = sb.Append("|id=");
            sb.Append(inputBehaviorId); return;
        }
        // RVA: 0x3B2CB0 VA: 0x1803B2CB0
        public string GetControllerMapXml(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_PlayerPrefs.GetControllerMapXml(Player,ControllerIdentifier,int,int)"); return default; }
        // RVA: 0x3B2870 VA: 0x1803B2870
        public List<int> GetControllerMapKnownActionIds(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_PlayerPrefs.GetControllerMapKnownActionIds(Player,ControllerIdentifier,int,int)"); return default; }
        // RVA: 0x3B3490 VA: 0x1803B3490
        public string GetJoystickCalibrationMapXml(Joystick joystick)
        {
            string text1 = this.GetJoystickCalibrationMapPlayerPrefsKey(joystick);
            if (!(PlayerPrefs.HasKey(text1)))
            {
                return string.Empty;
            }
            return PlayerPrefs.GetString(text1); /* tail */
        }
        // RVA: 0x3B3280 VA: 0x1803B3280
        public string GetInputBehaviorXml(Player player, int id)
        {
            string text1 = this.GetInputBehaviorPlayerPrefsKey(player, id);
            if (!(PlayerPrefs.HasKey(text1)))
            {
                return string.Empty;
            }
            return PlayerPrefs.GetString(text1); /* tail */
        }
        // RVA: 0x3B1480 VA: 0x1803B1480
        public void AddDefaultMappingsForNewActions(ControllerIdentifier controllerIdentifier, ControllerMap controllerMap, List<int> knownActionIds)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_PlayerPrefs.AddDefaultMappingsForNewActions(ControllerIdentifier,ControllerMap,List<int>)"); }
        // RVA: 0x3B23C0 VA: 0x1803B23C0
        public Joystick FindJoystickPrecise(UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.JoystickInfo joystickInfo)
        {
            if (joystickInfo != null && joystickInfo.instanceGuid != Guid.Empty)
            {
                IList<Joystick> joysticks = ReInput.controllers.Joysticks;
                for (int i = 0; i < joysticks.Count; i++)
                {
                    Joystick joystick = joysticks[i];
                    if (joystick.deviceInstanceGuid == joystickInfo.instanceGuid)
                    {
                        return joystick;
                    }
                }
            }
            return null;
        }
        // RVA: 0x3B9620 VA: 0x1803B9620
        public bool TryFindJoysticksImprecise(UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.JoystickInfo joystickInfo, out List<Joystick> matches)
        {
            matches = null;
            if (joystickInfo == null)
            {
                return false;
            }
            if (string.IsNullOrEmpty(joystickInfo.hardwareIdentifier))
            {
                return false;
            }
            IList<Joystick> joysticks = ReInput.controllers.Joysticks;
            for (int i = 0; i < joysticks.Count; i++)
            {
                Joystick joystick = joysticks[i];
                if (joystick == null)
                {
                    break;
                }
                if (string.Equals(joystick.hardwareIdentifier, joystickInfo.hardwareIdentifier, StringComparison.OrdinalIgnoreCase))
                {
                    if (matches == null)
                    {
                        matches = new List<Joystick>();
                    }
                    matches.Add(joystick);
                }
            }
            return matches != null;
        }
        // RVA: 0x3B2D50 VA: 0x1803B2D50
        public static int GetDuplicateIndex(Player player, ControllerIdentifier controllerIdentifier)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_PlayerPrefs.GetDuplicateIndex(Player,ControllerIdentifier)"); return default; }
        // RVA: 0x3B72A0 VA: 0x1803B72A0
        public void RefreshLayoutManager(int playerId)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_PlayerPrefs.RefreshLayoutManager(int)"); }
        // RVA: 0x3B6FE0 VA: 0x1803B6FE0
        public void OnControllerMapsSaved(Player player)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_PlayerPrefs.OnControllerMapsSaved(Player)"); }
        // RVA: 0x3B2B80 VA: 0x1803B2B80
        public static Type GetControllerMapType(ControllerType controllerType)
        {
            RuntimeTypeHandle runtimeTypeHandle1;
            if (unchecked((int)(controllerType)) == 0)
            {
                runtimeTypeHandle1 = typeof(KeyboardMap).TypeHandle;
            }
            else
            {
                int num1 = unchecked((int)(controllerType)) - 1;
                if (num1 == 0)
                {
                    runtimeTypeHandle1 = typeof(MouseMap).TypeHandle;
                }
                else if (num1 == 1)
                {
                    runtimeTypeHandle1 = typeof(JoystickMap).TypeHandle;
                }
                else if (controllerType == ControllerType.Custom)
                {
                    runtimeTypeHandle1 = typeof(CustomControllerMap).TypeHandle;
                }
                else
                {
                    Type type1 = typeof(ControllerType);
                    string text1 = type1.ToString();
                    string text2 = string.Concat("Rewired: Unknown ControllerType ", text1);
                    RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                    Debug.LogWarning(text2);
                    return null;
                }
            }
            RuntimeHelpers.RunClassConstructor(typeof(Type).TypeHandle);
            return Type.GetTypeFromHandle(runtimeTypeHandle1); /* tail */
        }
        // RVA: 0x39CCF0 VA: 0x18039CCF0
        public static int SortOldestToNewest(ControllerMapSaveData a, ControllerMapSaveData b)
        {
            ControllerMap mapA = a.map;
            if (mapA == null) return b.map != null ? -1 : 0;
            if (b.map == null) return 1;
            return a.map.modifiedTime.CompareTo(b.map.modifiedTime);
        }
        // RVA: 0x3B98D0 VA: 0x1803B98D0
        public UserDataStore_PlayerPrefs() : base()
        {
            this.playerPrefsKeyPrefix = "RewiredSaveData";
            this.allowImpreciseJoystickAssignmentMatching = true;
            StringBuilder stringBuilder1 = new StringBuilder();
            this._sb = stringBuilder1;
        }

        public partial class ControllerAssignmentSaveInfo
        {
            public UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.PlayerInfo[] players; // 0x10
            public int playerCount
            {
                // RVA: 0x39F6A0 VA: 0x18039F6A0
                get
                {
                    if (this.players == null)
                    {
                        return 0;
                    }
                    return this.players.Length;
                }
            }
            // RVA: 0x34A570 VA: 0x18034A570
            public ControllerAssignmentSaveInfo() : base()
            {
            }
            // RVA: 0x39F580 VA: 0x18039F580
            public ControllerAssignmentSaveInfo(int playerCount) : base()
            {
                unsafe
                {
                    UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.PlayerInfo[] playerInfoArray1 = new UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.PlayerInfo[playerCount];
                    this.players = playerInfoArray1;
                    if (playerCount <= 0)
                    {
                        return;
                    }
                    int num1 = 0;
                    while (true)
                    {
                        UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.PlayerInfo[] playerInfoArray2 = this.players;
                        UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.PlayerInfo playerInfo1 = new UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.PlayerInfo();
                        if (playerInfoArray2 == null)
                        {
                            break;
                        }
                        if (playerInfo1 != null)
                        {
                            var obj12 = playerInfo1;
                            if (obj12 == null)
                            {
                                throw new System.ArrayTypeMismatchException();
                            }
                        }
                        if (unchecked((uint)(num1)) >= unchecked((uint)(playerInfoArray2.Length)))
                        {
                            throw new IndexOutOfRangeException();
                        }
                        playerInfoArray2[num1] = playerInfo1;
                        if (!(num1 + 1 < playerCount))
                        {
                            return;
                        }
                        num1 += 1;
                    }
                    throw new NullReferenceException();
                    L_18039f67f:
                    throw new System.ArrayTypeMismatchException();
                    L_18039f68f:
                    throw new IndexOutOfRangeException();
                }
            }
            // RVA: 0x39F400 VA: 0x18039F400
            public int IndexOfPlayer(int playerId)
            {
                int num2;
                if (this.players != null)
                {
                    int num1 = 0;
                    while (!(num1 >= this.players.Length))
                    {
                        if (this.players == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (unchecked((uint)(num1)) >= unchecked((uint)(this.players.Length)))
                        {
                            throw new IndexOutOfRangeException();
                        }
                        if (this.players[unchecked((long)(int)(num1))] == null)
                        {
                            num1 += 1;
                        }
                        else
                        {
                            UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.PlayerInfo playerInfo1 = this.players[unchecked((long)(int)(num1))];
                            if (playerInfo1.id == playerId)
                            {
                                num2 = num1;
                                return num1;
                            }
                            num1 += 1;
                        }
                    }
                }
                num2 = -1;
                return num2;
                L_18039f44f:
                throw new IndexOutOfRangeException();
                L_18039f455:
                throw new NullReferenceException();
            }
            // RVA: 0x39F3A0 VA: 0x18039F3A0
            public bool ContainsPlayer(int playerId)
            {
                if (this.players != null)
                {
                    goto L_18039f3fb;
                }
                L_18039f3e5:
                int num1 = -1;
                L_18039f3ea:
                bool flag1 = unchecked((byte)((((unchecked((int)((uint)(num1) >> (int)(31)))) & -256) | unchecked((byte)(unchecked((byte)(unchecked((int)((uint)(num1) >> (int)(31))))) ^ 1))))) != 0;
                return flag1;
                L_18039f3fb:
                int num2 = 0;
                while (!(num2 >= this.players.Length))
                {
                    if (this.players == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (unchecked((uint)(num2)) >= unchecked((uint)(this.players.Length)))
                    {
                        throw new IndexOutOfRangeException();
                    }
                    if (this.players[unchecked((long)(int)(num2))] == null)
                    {
                        num2 += 1;
                    }
                    else
                    {
                        UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.PlayerInfo playerInfo1 = this.players[unchecked((long)(int)(num2))];
                        if (playerInfo1.id == playerId)
                        {
                            num1 = num2;
                            goto L_18039f3ea;
                        }
                        num2 += 1;
                    }
                }
                goto L_18039f3e5;
                L_18039f3f4:
                throw new IndexOutOfRangeException();
                L_18039f3fa:
                throw new NullReferenceException();
            }

            public partial class PlayerInfo
            {
                public int id; // 0x10
                public bool hasKeyboard; // 0x14
                public bool hasMouse; // 0x15
                public UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.JoystickInfo[] joysticks; // 0x18
                public int joystickCount
                {
                    // RVA: 0x3A55A0 VA: 0x1803A55A0
                    get
                    {
                        if (this.joysticks == null)
                        {
                            return 0;
                        }
                        return this.joysticks.Length;
                    }
                }
                // RVA: 0x3A5540 VA: 0x1803A5540
                public int IndexOfJoystick(int joystickId)
                {
                    int num2;
                    if (this.joysticks != null)
                    {
                        int num1 = 0;
                        while (!(num1 >= this.joysticks.Length))
                        {
                            if (this.joysticks == null)
                            {
                                throw new NullReferenceException();
                            }
                            if (unchecked((uint)(num1)) >= unchecked((uint)(this.joysticks.Length)))
                            {
                                throw new IndexOutOfRangeException();
                            }
                            if (this.joysticks[unchecked((long)(int)(num1))] == null)
                            {
                                num1 += 1;
                            }
                            else
                            {
                                UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.JoystickInfo joystickInfo1 = this.joysticks[unchecked((long)(int)(num1))];
                                if (joystickInfo1.id == joystickId)
                                {
                                    num2 = num1;
                                    return num1;
                                }
                                num1 += 1;
                            }
                        }
                    }
                    num2 = -1;
                    return num2;
                    L_1803a558f:
                    throw new IndexOutOfRangeException();
                    L_1803a5595:
                    throw new NullReferenceException();
                }
                // RVA: 0x3A54E0 VA: 0x1803A54E0
                public bool ContainsJoystick(int joystickId)
                {
                    if (this.joysticks != null)
                    {
                        goto L_1803a553b;
                    }
                    L_1803a5525:
                    int num1 = -1;
                    L_1803a552a:
                    bool flag1 = unchecked((byte)((((unchecked((int)((uint)(num1) >> (int)(31)))) & -256) | unchecked((byte)(unchecked((byte)(unchecked((int)((uint)(num1) >> (int)(31))))) ^ 1))))) != 0;
                    return flag1;
                    L_1803a553b:
                    int num2 = 0;
                    while (!(num2 >= this.joysticks.Length))
                    {
                        if (this.joysticks == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (unchecked((uint)(num2)) >= unchecked((uint)(this.joysticks.Length)))
                        {
                            throw new IndexOutOfRangeException();
                        }
                        if (this.joysticks[unchecked((long)(int)(num2))] == null)
                        {
                            num2 += 1;
                        }
                        else
                        {
                            UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.JoystickInfo joystickInfo1 = this.joysticks[unchecked((long)(int)(num2))];
                            if (joystickInfo1.id == joystickId)
                            {
                                num1 = num2;
                                goto L_1803a552a;
                            }
                            num2 += 1;
                        }
                    }
                    goto L_1803a5525;
                    L_1803a5534:
                    throw new IndexOutOfRangeException();
                    L_1803a553a:
                    throw new NullReferenceException();
                }
                // RVA: 0x34A570 VA: 0x18034A570
                public PlayerInfo() : base()
                {
                }
            }

            public partial class JoystickInfo
            {
                public Guid instanceGuid; // 0x10
                public string hardwareIdentifier; // 0x20
                public int id; // 0x28
                // RVA: 0x34A570 VA: 0x18034A570
                public JoystickInfo() : base()
                {
                }
            }
        }

        public partial class JoystickAssignmentHistoryInfo
        {
            public Joystick joystick; // 0x10
            public int oldJoystickId; // 0x18
            // RVA: 0x3A4660 VA: 0x1803A4660
            public JoystickAssignmentHistoryInfo(Joystick joystick, int oldJoystickId) : base()
            {
                if (joystick == null)
                {
                    ArgumentNullException argumentNullException1 = new ArgumentNullException("joystick");
                    throw argumentNullException1;
                }
                this.joystick = joystick;
                this.oldJoystickId = oldJoystickId;
            }
        }

        [Serializable]
        public partial class ControllerElementByRoleMap
        {
            public string role; // 0x10
            public List<UserDataStore_PlayerPrefs.ControllerElementByRoleMap.Entry> data; // 0x18
            // RVA: 0x39FE70 VA: 0x18039FE70
            public ControllerElementByRoleMap() : base()
            {
                List<UserDataStore_PlayerPrefs.ControllerElementByRoleMap.Entry> list11 = new List<UserDataStore_PlayerPrefs.ControllerElementByRoleMap.Entry>();
                this.data = list11;
            }
            // RVA: 0x39F7C0 VA: 0x18039F7C0
            public void Add(ActionElementMap elementMap)
            {
                if (elementMap == null)
                {
                    throw new NullReferenceException();
                }
                this.data.Add(new UserDataStore_PlayerPrefs.ControllerElementByRoleMap.Entry
                {
                    actionId = elementMap.actionId,
                    elementType = elementMap.elementType,
                    axisRange = elementMap.axisRange,
                    invert = elementMap.invert,
                    axisContribution = elementMap.axisContribution
                });
            }
            // RVA: 0x39F9F0 VA: 0x18039F9F0 Slot: 3
            public override string ToString()
            {
                StringBuilder stringBuilder1 = new StringBuilder();
                if (stringBuilder1 != null)
                {
                    goto L_18039fbdd;
                }
                L_18039fbd6:
                throw new NullReferenceException();
                L_18039fbdd:
                StringBuilder stringBuilder2 = stringBuilder1.Append("role: ");
                StringBuilder stringBuilder3 = stringBuilder1.Append(this.role);
                StringBuilder stringBuilder4 = stringBuilder1.Append("\nentries:");
                int num1;
                if (this.data == null)
                {
                    num1 = 0;
                }
                else
                {
                    int num2 = global::WebPort.Raw.L(this.data)._size;
                    var obj9 = this.data;
                    num1 = num2;
                }
                StringBuilder stringBuilder5 = stringBuilder1.Append(num1);
                StringBuilder stringBuilder6 = stringBuilder1.Append("\n");
                if (this.data != null)
                {
                    int num3 = 0;
                    while (!(num3 >= global::WebPort.Raw.L(this.data)._size))
                    {
                        StringBuilder stringBuilder7 = stringBuilder1.Append("Entry[");
                        StringBuilder stringBuilder8 = stringBuilder1.Append(num3);
                        StringBuilder stringBuilder9 = stringBuilder1.Append("]:\n");
                        if (this.data == null)
                        {
                            throw new NullReferenceException();
                        }
                        UserDataStore_PlayerPrefs.ControllerElementByRoleMap.Entry entry1 = this.data[num3];
                        Pole pole1 = entry1.axisContribution;
                        object obj19 = (object)(new UserDataStore_PlayerPrefs.ControllerElementByRoleMap.Entry { actionId = entry1.actionId, elementType = entry1.elementType, axisRange = entry1.axisRange, invert = entry1.invert, axisContribution = pole1 });
                        int num4 = entry1.actionId;
                        ControllerElementType controllerElementType1 = entry1.elementType;
                        AxisRange axisRange1 = entry1.axisRange;
                        bool flag1 = entry1.invert;
                        Pole pole2 = entry1.axisContribution;
                        int num5 = entry1.actionId;
                        ControllerElementType controllerElementType2 = entry1.elementType;
                        AxisRange axisRange2 = entry1.axisRange;
                        bool flag2 = entry1.invert;
                        StringBuilder stringBuilder10 = stringBuilder1.Append(obj19);
                        if (this.data == null)
                        {
                            throw new NullReferenceException();
                        }
                        num3 += 1;
                    }
                    var obj27 = this.data;
                }
                string text1 = stringBuilder1.ToString();
                return text1;
                L_18039fbdc:
                throw new NullReferenceException();
            }
            // RVA: 0x39F9E0 VA: 0x18039F9E0
            public string ToJson()
            {
                return JsonWriter.ToJson(this);
            }
            // RVA: 0x39F950 VA: 0x18039F950
            public static UserDataStore_PlayerPrefs.ControllerElementByRoleMap FromJson(string role, string json)
            {
                RuntimeHelpers.RunClassConstructor(typeof(JsonParser).TypeHandle);
                UserDataStore_PlayerPrefs.ControllerElementByRoleMap controllerElementByRoleMap1 = JsonParser.FromJson<UserDataStore_PlayerPrefs.ControllerElementByRoleMap>(json);
                if (controllerElementByRoleMap1 != null)
                {
                    controllerElementByRoleMap1.role = role;
                }
                return controllerElementByRoleMap1;
            }
[global::System.Serializable] 
            public partial struct Entry
            {
                public int actionId; // 0x10
                public ControllerElementType elementType; // 0x14
                public AxisRange axisRange; // 0x18
                public bool invert; // 0x1c
                public Pole axisContribution; // 0x20
                // RVA: 0x3A21C0 VA: 0x1803A21C0
                public bool TryGetElementAssignment(ControllerType controllerType, Controller.Element targetElement, out ElementAssignment assignment)
                {
                    if (targetElement == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (targetElement.type == this.elementType)
                    {
                        ControllerElementIdentifier elementIdentifier = targetElement.elementIdentifier;
                        if (elementIdentifier == null)
                        {
                            throw new NullReferenceException();
                        }
                        assignment = ElementAssignment.CompleteAssignment(controllerType, targetElement.type, elementIdentifier.id, this.axisRange, KeyCode.None, ModifierKeyFlags.None, this.actionId, this.axisContribution, this.invert);
                        return true;
                    }
                    if (this.elementType != ControllerElementType.Axis)
                    {
                        if (this.elementType == ControllerElementType.Button && targetElement.type == ControllerElementType.Axis)
                        {
                            ControllerElementIdentifier elementIdentifier2 = targetElement.elementIdentifier;
                            if (elementIdentifier2 == null)
                            {
                                throw new NullReferenceException();
                            }
                            assignment = ElementAssignment.CompleteAssignment(controllerType, targetElement.type, elementIdentifier2.id, AxisRange.Positive, KeyCode.None, ModifierKeyFlags.None, this.actionId, this.axisContribution, false);
                            return true;
                        }
                    }
                    else if (targetElement.type == ControllerElementType.Button)
                    {
                        Pole axisContribution = this.axisRange != AxisRange.Full ? this.axisContribution : (this.invert ? Pole.Negative : this.axisContribution);
                        ControllerElementIdentifier elementIdentifier3 = targetElement.elementIdentifier;
                        if (elementIdentifier3 == null)
                        {
                            throw new NullReferenceException();
                        }
                        assignment = ElementAssignment.CompleteAssignment(controllerType, targetElement.type, elementIdentifier3.id, AxisRange.Full, KeyCode.None, ModifierKeyFlags.None, this.actionId, axisContribution, false);
                        return true;
                    }
                    assignment = default;
                    return false;
                }
                // RVA: 0x3A1E40 VA: 0x1803A1E40 Slot: 3
                public override string ToString()
                {
                    StringBuilder stringBuilder1 = new StringBuilder();
                    if (stringBuilder1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    StringBuilder stringBuilder2 = stringBuilder1.Append("actionId: ");
                    StringBuilder stringBuilder3 = stringBuilder1.Append(this.actionId);
                    StringBuilder stringBuilder4 = stringBuilder1.Append("\nelementType: ");
                    ControllerElementType controllerElementType1 = this.elementType;
                    object obj8 = (object)(controllerElementType1);
                    StringBuilder stringBuilder5 = stringBuilder1.Append(obj8);
                    StringBuilder stringBuilder6 = stringBuilder1.Append("\naxisRange: ");
                    AxisRange axisRange1 = this.axisRange;
                    object obj12 = (object)(axisRange1);
                    StringBuilder stringBuilder7 = stringBuilder1.Append(obj12);
                    StringBuilder stringBuilder8 = stringBuilder1.Append("\ninvert: ");
                    bool flag1 = this.invert;
                    StringBuilder stringBuilder9 = stringBuilder1.Append(flag1);
                    StringBuilder stringBuilder10 = stringBuilder1.Append("\naxisContribution: ");
                    Pole pole1 = this.axisContribution;
                    object obj18 = (object)(pole1);
                    StringBuilder stringBuilder11 = stringBuilder1.Append(obj18);
                    string text1 = stringBuilder1.ToString();
                    return text1;
                }
            }
        }

        public enum ActionMappingSaveMode
        {
            ByController = 0,
            ByControllerElementRole = 1,
        }

        public sealed partial class __c__DisplayClass86_0
        {
            public Joystick joystick; // 0x10
            // RVA: 0x34A570 VA: 0x18034A570
            public __c__DisplayClass86_0() : base()
            {
            }
            // RVA: 0x3AFCF0 VA: 0x1803AFCF0
            public bool _LoadJoystickAssignmentsNow_b__0(UserDataStore_PlayerPrefs.JoystickAssignmentHistoryInfo x)
            {
                if (x == null)
                {
                    throw new NullReferenceException();
                }
                return x.joystick == this.joystick;
            }
        }

        public sealed partial class __c__DisplayClass86_1
        {
            public UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.JoystickInfo joystickInfo; // 0x10
            // RVA: 0x34A570 VA: 0x18034A570
            public __c__DisplayClass86_1() : base()
            {
            }
            // RVA: 0x3AFD10 VA: 0x1803AFD10
            public bool _LoadJoystickAssignmentsNow_b__1(UserDataStore_PlayerPrefs.JoystickAssignmentHistoryInfo x)
            {
                if (x != null)
                {
                    if (this.joystickInfo == null)
                    {
                        UserDataStore_PlayerPrefs.ControllerAssignmentSaveInfo.JoystickInfo joystickInfo1 = this.joystickInfo;
                    }
                    else
                    {
                        int num1 = this.joystickInfo.id;
                        int num2 = x.oldJoystickId;
                        return num2 == num1;
                    }
                }
                throw new NullReferenceException();
            }
        }

        public sealed partial class __c__DisplayClass86_2
        {
            public Joystick match; // 0x10
            // RVA: 0x34A570 VA: 0x18034A570
            public __c__DisplayClass86_2() : base()
            {
            }
            // RVA: 0x3AFCF0 VA: 0x1803AFCF0
            public bool _LoadJoystickAssignmentsNow_b__2(UserDataStore_PlayerPrefs.JoystickAssignmentHistoryInfo x)
            {
                if (x == null)
                {
                    throw new NullReferenceException();
                }
                return x.joystick == this.match;
            }
        }

        // iterator state machine for LoadJoystickAssignmentsDeferred (compiler-generated; MoveNext drives the inlined original body)
        public sealed partial class _LoadJoystickAssignmentsDeferred_d__88 : IEnumerator<object>, IEnumerator, IDisposable
        {
            public int __1__state; // 0x10
            public object __2__current; // 0x18
            public UserDataStore_PlayerPrefs __4__this; // 0x20
            object IEnumerator<object>.Current
            {
                // RVA: 0x3622C0 VA: 0x1803622C0
                get
                {
                    return this.__2__current;
                }
            }
            object IEnumerator.Current
            {
                // RVA: 0x3622C0 VA: 0x1803622C0
                get
                {
                    return this.__2__current;
                }
            }
            // RVA: 0x362310 VA: 0x180362310
            public _LoadJoystickAssignmentsDeferred_d__88(int __1__state) : base()
            {
                this.__1__state = __1__state;
            }
            // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
            void IDisposable.Dispose()
            {
            }
            // RVA: 0x3AFB80 VA: 0x1803AFB80 Slot: 6
            bool IEnumerator.MoveNext()
            {
                int state = this.__1__state;
                if (state == 0)
                {
                    this.__1__state = -1;
                    if (this.__4__this == null)
                    {
                        throw new NullReferenceException();
                    }
                    this.__4__this.deferredJoystickAssignmentLoadPending = true;
                    this.__2__current = new WaitForEndOfFrame();
                    this.__1__state = 1;
                    return true;
                }
                if (state != 1)
                {
                    return false;
                }
                this.__1__state = -1;
                UserDataStore_PlayerPrefs userDataStore = this.__4__this;
                if (!ReInput.isReady)
                {
                    return false;
                }
                if (userDataStore == null)
                {
                    throw new NullReferenceException();
                }
                userDataStore.LoadJoystickAssignmentsNow(null);
                userDataStore.SaveControllerAssignments();
                userDataStore.deferredJoystickAssignmentLoadPending = false;
                return false;
            }
            // RVA: 0x3AFCB0 VA: 0x1803AFCB0 Slot: 8
            void IEnumerator.Reset()
            {
                NotSupportedException notSupportedException1 = new NotSupportedException();
                throw notSupportedException1;
            }
        }
    }
}
