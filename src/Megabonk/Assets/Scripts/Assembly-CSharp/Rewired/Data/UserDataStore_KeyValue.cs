using System.IO;
using System.Reflection;
using TMPro;
using UnityEngine.TextCore;
using UnityEngine.UI;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5264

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

    public abstract partial class UserDataStore_KeyValue : UserDataStore
    {
        public static string thisScriptName; // static @0x0
        public const string logPrefix = "Rewired: ";
        public const string key_controllerAssignments = "ControllerAssignments";
        public const int controllerMapKeyVersion = 0;
        public const int controllerElementByRoleMapKeyVersion = 0;
        public bool _isEnabled = true; // 0x20
        public bool _loadDataOnStart = true; // 0x21
        public bool _loadJoystickAssignments = true; // 0x22
        public bool _loadKeyboardAssignments = true; // 0x23
        public bool _loadMouseAssignments = true; // 0x24
        public UserDataStore_KeyValue.ActionMappingSaveMode _actionMappingSaveMode; // 0x28
        [global::System.NonSerialized] public bool _allowImpreciseJoystickAssignmentMatching = true; // 0x2c
        [global::System.NonSerialized] public bool _deferredJoystickAssignmentLoadPending; // 0x2d
        [global::System.NonSerialized] public bool _wasJoystickEverDetected; // 0x2e
        [global::System.NonSerialized] public List<int> __allActionIds; // 0x30
        [global::System.NonSerialized] public string __allActionIdsString; // 0x38
        [global::System.NonSerialized] public StringBuilder _sb = new StringBuilder(); // 0x40
        [global::System.NonSerialized] public Dictionary<string, UserDataStore_KeyValue.ControllerElementByRoleMap> _tempElementByRoleMaps; // 0x48
        [global::System.NonSerialized] public Dictionary<string, bool> _tempElementByRoleMapsEnabled; // 0x50
        public bool isEnabled
        {
            // RVA: 0x381590 VA: 0x180381590
            get
            {
                return this._isEnabled;
            }
            // RVA: 0x3815A0 VA: 0x1803815A0
            set
            {
                this._isEnabled = value;
            }
        }
        public bool loadDataOnStart
        {
            // RVA: 0x39D700 VA: 0x18039D700
            get
            {
                return this._loadDataOnStart;
            }
            // RVA: 0x39D750 VA: 0x18039D750
            set
            {
                this._loadDataOnStart = value;
            }
        }
        public bool loadJoystickAssignments
        {
            // RVA: 0x39D710 VA: 0x18039D710
            get
            {
                return this._loadJoystickAssignments;
            }
            // RVA: 0x39D760 VA: 0x18039D760
            set
            {
                this._loadJoystickAssignments = value;
            }
        }
        public bool loadKeyboardAssignments
        {
            // RVA: 0x39D720 VA: 0x18039D720
            get
            {
                return this._loadKeyboardAssignments;
            }
            // RVA: 0x39D770 VA: 0x18039D770
            set
            {
                this._loadKeyboardAssignments = value;
            }
        }
        public bool loadMouseAssignments
        {
            // RVA: 0x39D730 VA: 0x18039D730
            get
            {
                return this._loadMouseAssignments;
            }
            // RVA: 0x39D780 VA: 0x18039D780
            set
            {
                this._loadMouseAssignments = value;
            }
        }
        public UserDataStore_KeyValue.ActionMappingSaveMode actionMappingSaveMode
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
        public abstract UserDataStore_KeyValue.IDataStore dataStore { get; }
        public bool loadControllerAssignments
        {
            // RVA: 0x39D6E0 VA: 0x18039D6E0
            get
            {
                if (this._loadKeyboardAssignments)
                {
                    return true;
                }
                if (this._loadMouseAssignments)
                {
                    return true;
                }
                return this._loadJoystickAssignments;
            }
        }
        public List<int> allActionIds
        {
            // RVA: 0x39D460 VA: 0x18039D460
            get
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_KeyValue.get_allActionIds"); return default; }
        }
        public string allActionIdsString
        {
            // RVA: 0x39D300 VA: 0x18039D300
            get
            {
                if (string.IsNullOrEmpty(this.__allActionIdsString))
                {
                    goto L_18039d44c;
                }
                return this.__allActionIdsString;
                L_18039d44c:
                StringBuilder stringBuilder1 = new StringBuilder();
                List<int> list11 = this.allActionIds;
                if (list11 != null)
                {
                    goto L_18039d44e;
                }
                L_18039d44b:
                throw new NullReferenceException();
                L_18039d44e:
                int num1 = 0;
                StringBuilder stringBuilder2 = stringBuilder1;
                List<int> list12 = list11;
                while (true)
                {
                    StringBuilder stringBuilder3;
                    if (num1 >= global::WebPort.Raw.L(list12)._size)
                    {
                        goto L_18039d400;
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
                L_18039d400:
                if (stringBuilder2 == null)
                {
                    throw new NullReferenceException();
                }
                string text1 = stringBuilder2.ToString();
                this.__allActionIdsString = text1;
                return this.__allActionIdsString;
            }
        }
        // RVA: 0x39CC10 VA: 0x18039CC10 Slot: 21
        public override void Save()
        {
            if (!this._isEnabled)
            {
                RuntimeHelpers.RunClassConstructor(typeof(UserDataStore_KeyValue).TypeHandle);
                string text1 = string.Concat("Rewired: ", UserDataStore_KeyValue.thisScriptName, " is disabled and will not save any data.");
                RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                Debug.LogWarning(text1, this); return;
            }
            else
            {
                this.SaveAll(); return;
            }
        }
        // RVA: 0x39AF70 VA: 0x18039AF70 Slot: 22
        public override void SaveControllerData(int playerId, ControllerType controllerType, int controllerId)
        {
            if (!this._isEnabled)
            {
                RuntimeHelpers.RunClassConstructor(typeof(UserDataStore_KeyValue).TypeHandle);
                string text1 = string.Concat("Rewired: ", UserDataStore_KeyValue.thisScriptName, " is disabled and will not save any data.");
                RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                Debug.LogWarning(text1, this); return;
            }
            else
            {
                this.SaveControllerMaps(playerId, controllerType, controllerId);
                this.SaveControllerData(controllerType, controllerId);
                return;
            }
        }
        // RVA: 0x39AE70 VA: 0x18039AE70 Slot: 23
        public override void SaveControllerData(ControllerType controllerType, int controllerId)
        {
            if (!this._isEnabled)
            {
                RuntimeHelpers.RunClassConstructor(typeof(UserDataStore_KeyValue).TypeHandle);
                string text1 = string.Concat("Rewired: ", UserDataStore_KeyValue.thisScriptName, " is disabled and will not save any data.");
                RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                Debug.LogWarning(text1, this);
                return;
            }
            if (controllerType != ControllerType.Joystick)
            {
                return;
            }
            this.SaveJoystickCalibrationData(controllerId); return;
        }
        // RVA: 0x39CA90 VA: 0x18039CA90 Slot: 24
        public override void SavePlayerData(int playerId)
        {
            if (!this._isEnabled)
            {
                RuntimeHelpers.RunClassConstructor(typeof(UserDataStore_KeyValue).TypeHandle);
                string text1 = string.Concat("Rewired: ", UserDataStore_KeyValue.thisScriptName, " is disabled and will not save any data.");
                RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                Debug.LogWarning(text1, this); return;
            }
            else
            {
                RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                ReInput.PlayerHelper playerHelper1 = ReInput.players;
                if (playerHelper1 != null)
                {
                    Player player1 = playerHelper1.GetPlayer(playerId);
                    this.SavePlayerDataNow(player1);
                    UserDataStore_KeyValue.IDataStore dataStore1 = this.dataStore;
                    if (dataStore1 != null)
                    {
                        bool flag1 = dataStore1.Save();
                        this.OnControllerMapsSaved(player1); return;
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x39C140 VA: 0x18039C140 Slot: 25
        public override void SaveInputBehavior(int playerId, int behaviorId)
        {
            if (!this._isEnabled)
            {
                RuntimeHelpers.RunClassConstructor(typeof(UserDataStore_KeyValue).TypeHandle);
                string text1 = string.Concat("Rewired: ", UserDataStore_KeyValue.thisScriptName, " is disabled and will not save any data.");
                RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                Debug.LogWarning(text1, this);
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
            ReInput.MappingHelper mappingHelper1 = ReInput.mapping;
            if (mappingHelper1 == null)
            {
                throw new NullReferenceException();
            }
            InputBehavior inputBehavior1 = mappingHelper1.GetInputBehavior(playerId, behaviorId);
            if (inputBehavior1 == null)
            {
                return;
            }
            int num1 = inputBehavior1.id;
            string text2 = this.GetInputBehaviorKey(player1, num1);
            UserDataStore_KeyValue.IDataStore dataStore1 = this.dataStore;
            string text3 = inputBehavior1.ToJsonString();
            if (dataStore1 == null)
            {
                throw new NullReferenceException();
            }
            dataStore1.SetValue(text2, text3);
            UserDataStore_KeyValue.IDataStore dataStore2 = this.dataStore;
            if (dataStore2 == null)
            {
                throw new NullReferenceException();
            }
            dataStore2.Save();
        }
        // RVA: 0x399E90 VA: 0x180399E90 Slot: 16
        public override void Load()
        {
            if (!this._isEnabled)
            {
                RuntimeHelpers.RunClassConstructor(typeof(UserDataStore_KeyValue).TypeHandle);
                string text1 = string.Concat("Rewired: ", UserDataStore_KeyValue.thisScriptName, " is disabled and will not load any data.");
                RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                Debug.LogWarning(text1, this); return;
            }
            else
            {
                this.LoadAll(); return;
            }
        }
        // RVA: 0x396E20 VA: 0x180396E20 Slot: 17
        public override void LoadControllerData(int playerId, ControllerType controllerType, int controllerId)
        {
            if (!this._isEnabled)
            {
                RuntimeHelpers.RunClassConstructor(typeof(UserDataStore_KeyValue).TypeHandle);
                string text1 = string.Concat("Rewired: ", UserDataStore_KeyValue.thisScriptName, " is disabled and will not load any data.");
                RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                Debug.LogWarning(text1, this);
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
        // RVA: 0x396D20 VA: 0x180396D20 Slot: 18
        public override void LoadControllerData(ControllerType controllerType, int controllerId)
        {
            if (!this._isEnabled)
            {
                RuntimeHelpers.RunClassConstructor(typeof(UserDataStore_KeyValue).TypeHandle);
                string text1 = string.Concat("Rewired: ", UserDataStore_KeyValue.thisScriptName, " is disabled and will not load any data.");
                RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                Debug.LogWarning(text1, this);
                return;
            }
            if (controllerType != ControllerType.Joystick)
            {
                return;
            }
            this.LoadJoystickCalibrationData(controllerId); return;
        }
        // RVA: 0x399D60 VA: 0x180399D60 Slot: 19
        public override void LoadPlayerData(int playerId)
        {
            if (!this._isEnabled)
            {
                RuntimeHelpers.RunClassConstructor(typeof(UserDataStore_KeyValue).TypeHandle);
                string text1 = string.Concat("Rewired: ", UserDataStore_KeyValue.thisScriptName, " is disabled and will not load any data.");
                RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                Debug.LogWarning(text1, this); return;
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
        // RVA: 0x398270 VA: 0x180398270 Slot: 20
        public override void LoadInputBehavior(int playerId, int behaviorId)
        {
            if (!(this._isEnabled))
            {
                RuntimeHelpers.RunClassConstructor(typeof(UserDataStore_KeyValue).TypeHandle);
                string text1 = string.Concat("Rewired: ", UserDataStore_KeyValue.thisScriptName, " is disabled and will not load any data.");
                RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                Debug.LogWarning(text1, this);
                return;
            }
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
                    int num1 = this.LoadInputBehaviorNow(player1, inputBehavior1);
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x39A280 VA: 0x18039A280 Slot: 28
        protected override void OnInitialize()
        {
            if (!this._loadDataOnStart)
            {
                return;
            }
            this.Load();
            if (!(this._loadKeyboardAssignments))
            {
                if (!(this._loadMouseAssignments))
                {
                    if (!this._loadJoystickAssignments)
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
            this._wasJoystickEverDetected = true;
            this.SaveControllerAssignments(); return;
        }
        // RVA: 0x399F70 VA: 0x180399F70 Slot: 29
        protected override void OnControllerConnected(ControllerStatusChangedEventArgs args)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_KeyValue.OnControllerConnected(ControllerStatusChangedEventArgs)"); }
        // RVA: 0x39A250 VA: 0x18039A250 Slot: 32
        protected override void OnControllerPreDisconnect(ControllerStatusChangedEventArgs args)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_KeyValue.OnControllerPreDisconnect(ControllerStatusChangedEventArgs)"); }
        // RVA: 0x39A040 VA: 0x18039A040 Slot: 30
        protected override void OnControllerDisconnected(ControllerStatusChangedEventArgs args)
        {
            if (!this._isEnabled)
            {
                return;
            }
            if (!(this._loadKeyboardAssignments))
            {
                if (!(this._loadMouseAssignments))
                {
                    if (!this._loadJoystickAssignments)
                    {
                        return;
                    }
                }
            }
            this.SaveControllerAssignments(); return;
        }
        // RVA: 0x39B920 VA: 0x18039B920 Slot: 26
        public override void SaveControllerMap(int playerId, ControllerMap controllerMap)
        {
            if (controllerMap == null)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
            ReInput.PlayerHelper playerHelper1 = ReInput.players;
            if (playerHelper1 != null)
            {
                Player player1 = playerHelper1.GetPlayer(playerId);
                if (player1 == null)
                {
                    return;
                }
                this.SaveControllerMap(player1, controllerMap);
                UserDataStore_KeyValue.IDataStore dataStore1 = this.dataStore;
                if (dataStore1 != null)
                {
                    bool flag1 = dataStore1.Save();
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x397320 VA: 0x180397320 Slot: 27
        public override ControllerMap LoadControllerMap(int playerId, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_KeyValue.LoadControllerMap(int,ControllerIdentifier,int,int)"); return default; }
        // RVA: 0x3956B0 VA: 0x1803956B0 Slot: 34
        public virtual void ClearSaveData()
        {
            UserDataStore_KeyValue.IDataStore dataStore1 = this.dataStore;
            if (dataStore1 == null)
            {
                throw new NullReferenceException();
            }
            dataStore1.Clear();
            return;
        }
        // RVA: 0x396940 VA: 0x180396940
        public int LoadAll()
        {
            if (!ReInput.isReady) return 0;
            int num = this._loadKeyboardAssignments || this._loadMouseAssignments || this._loadJoystickAssignments
                ? (this.LoadControllerAssignmentsNow() ? 1 : 0)
                : 0;
            IList<Player> allPlayers = ReInput.players.AllPlayers;
            for (int i = 0; i < allPlayers.Count; i++)
            {
                num += this.LoadPlayerDataNow(allPlayers[i]);
            }
            return this.LoadAllJoystickCalibrationData() + num;
        }
        // RVA: 0x399A40 VA: 0x180399A40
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
        // RVA: 0x399AC0 VA: 0x180399AC0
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
        // RVA: 0x3966B0 VA: 0x1803966B0
        public int LoadAllJoystickCalibrationData()
        {
            int num = 0;
            IList<Joystick> joysticks = ReInput.controllers.Joysticks;
            for (int i = 0; i < joysticks.Count; i++)
            {
                Joystick joystick = joysticks[i];
                if (joystick != null)
                {
                    string json;
                    UserDataStore_KeyValue.TryGetString(this.dataStore, this.GetJoystickCalibrationMapKey(joystick), out json);
                    if (joystick.ImportCalibrationMapFromJsonString(json))
                    {
                        num++;
                    }
                }
            }
            return num;
        }
        // RVA: 0x399360 VA: 0x180399360
        public int LoadJoystickCalibrationData(Joystick joystick)
        {
            if (joystick == null)
            {
                return 0;
            }
            string num1 = default;
            string text1 = this.GetJoystickCalibrationMapKey(joystick);
            UserDataStore_KeyValue.IDataStore dataStore1 = this.dataStore;
            RuntimeHelpers.RunClassConstructor(typeof(UserDataStore_KeyValue).TypeHandle);
            bool flag1 = UserDataStore_KeyValue.TryGetString(dataStore1, text1, out num1);
            if (!(joystick.ImportCalibrationMapFromJsonString(num1)))
            {
                return 0;
            }
            return 1;
        }
        // RVA: 0x399430 VA: 0x180399430
        public int LoadJoystickCalibrationData(int joystickId)
        {
            RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
            ReInput.ControllerHelper controllerHelper1 = ReInput.controllers;
            if (controllerHelper1 == null)
            {
                throw new NullReferenceException();
            }
            Joystick joystick1 = controllerHelper1.GetJoystick(joystickId);
            return this.LoadJoystickCalibrationData(joystick1); /* tail */
        }
        // RVA: 0x3994B0 VA: 0x1803994B0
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
            return this.LoadJoystickCalibrationData(ReInput.controllers.GetJoystick(joystickId)) + num;
        }
        // RVA: 0x396CC0 VA: 0x180396CC0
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
        // RVA: 0x396CA0 VA: 0x180396CA0
        public int LoadControllerDataNow(ControllerType controllerType, int controllerId)
        {
            if (controllerType != ControllerType.Joystick)
            {
                return 0;
            }
            return this.LoadJoystickCalibrationData(controllerId); /* tail */
        }
        // RVA: 0x3973E0 VA: 0x1803973E0
        public int LoadControllerMaps(int playerId, ControllerType controllerType, int controllerId)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_KeyValue.LoadControllerMaps(int,ControllerType,int)"); return default; }
        // RVA: 0x397120 VA: 0x180397120
        public ControllerMap LoadControllerMap(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_KeyValue.LoadControllerMap(Player,ControllerIdentifier,int,int)"); return default; }
        // RVA: 0x396F30 VA: 0x180396F30
        public bool LoadControllerElementMapByRole(Player player, Controller controller, string role, int mapCategoryId, int layoutId, Dictionary<string, UserDataStore_KeyValue.ControllerElementByRoleMap> elementByRoleMaps)
        {
            if (string.IsNullOrEmpty(role))
            {
                return false;
            }
            this._sb.Length = 0;
            this._sb.Append("playerId=");
            this._sb.Append(player.id);
            UserDataStore_KeyValue.AppendControllerElementByRoleMapKey(this._sb, role, mapCategoryId, layoutId, 0);
            UserDataStore_KeyValue.IDataStore dataStore = this.dataStore;
            string key = this._sb.ToString();
            string json;
            if (!UserDataStore_KeyValue.TryGetString(dataStore, key, out json))
            {
                return false;
            }
            if (string.IsNullOrEmpty(json))
            {
                return false;
            }
            UserDataStore_KeyValue.ControllerElementByRoleMap map = UserDataStore_KeyValue.ControllerElementByRoleMap.FromJson(role, json);
            if (map == null)
            {
                return false;
            }
            if (elementByRoleMaps == null)
            {
                throw new NullReferenceException();
            }
            elementByRoleMaps[role] = map;
            return true;
        }
        // RVA: 0x398400 VA: 0x180398400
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
                num += this.LoadInputBehaviorNow(player, inputBehaviors[i]);
            }
            return num;
        }
        // RVA: 0x398190 VA: 0x180398190
        public int LoadInputBehaviorNow(int playerId, int behaviorId)
        {
            int num2;
            RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
            ReInput.PlayerHelper playerHelper1 = ReInput.players;
            if (playerHelper1 != null)
            {
                goto L_18039825f;
            }
            L_18039825e:
            throw new NullReferenceException();
            L_18039825f:
            Player player1 = playerHelper1.GetPlayer(playerId);
            if (player1 != null)
            {
                ReInput.MappingHelper mappingHelper1 = ReInput.mapping;
                if (mappingHelper1 == null)
                {
                    throw new NullReferenceException();
                }
                InputBehavior inputBehavior1 = mappingHelper1.GetInputBehavior(playerId, behaviorId);
                if (inputBehavior1 != null)
                {
                    int num1 = this.LoadInputBehaviorNow(player1, inputBehavior1);
                    num2 = num1;
                    return num1;
                }
            }
            num2 = 0;
            return num2;
        }
        // RVA: 0x398070 VA: 0x180398070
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
            string num2 = default;
            string text1 = this.GetInputBehaviorKey(player, num1);
            UserDataStore_KeyValue.IDataStore dataStore1 = this.dataStore;
            RuntimeHelpers.RunClassConstructor(typeof(UserDataStore_KeyValue).TypeHandle);
            bool flag1 = UserDataStore_KeyValue.TryGetString(dataStore1, text1, out num2);
            if (num2 == null)
            {
                return 0;
            }
            if ((bool)(string.Equals(num2, string.Empty)))
            {
                return 0;
            }
            if (!(inputBehavior.ImportJsonString(num2)))
            {
                return 0;
            }
            return 1;
        }
        // RVA: 0x396C30 VA: 0x180396C30
        public bool LoadControllerAssignmentsNow()
        {
            UserDataStore_KeyValue.ControllerAssignmentSaveInfo data = this.LoadControllerAssignmentData();
            if (data == null)
            {
                return false;
            }
            if (this._loadKeyboardAssignments || this._loadMouseAssignments)
            {
                this.LoadKeyboardAndMouseAssignmentsNow(data);
            }
            if (this._loadJoystickAssignments)
            {
                this.LoadJoystickAssignmentsNow(data);
            }
            return true;
        }
        // RVA: 0x399740 VA: 0x180399740
        public bool LoadKeyboardAndMouseAssignmentsNow(UserDataStore_KeyValue.ControllerAssignmentSaveInfo data)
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
                    UserDataStore_KeyValue.ControllerAssignmentSaveInfo.PlayerInfo playerInfo = data.players[data.IndexOfPlayer(player.id)];
                    if (this._loadKeyboardAssignments)
                    {
                        player.controllers.hasKeyboard = playerInfo.hasKeyboard;
                    }
                    if (this._loadMouseAssignments)
                    {
                        player.controllers.hasMouse = playerInfo.hasMouse;
                    }
                }
            }
            return true;
        }
        // RVA: 0x3986A0 VA: 0x1803986A0
        public bool LoadJoystickAssignmentsNow(UserDataStore_KeyValue.ControllerAssignmentSaveInfo data)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_KeyValue.LoadJoystickAssignmentsNow(UserDataStore_KeyValue.ControllerAssignmentSaveInfo)"); return default; }
        // RVA: 0x396B30 VA: 0x180396B30
        public UserDataStore_KeyValue.ControllerAssignmentSaveInfo LoadControllerAssignmentData()
        {
            UserDataStore_KeyValue.ControllerAssignmentSaveInfo controllerAssignmentSaveInfo1;
            string num1 = default;
            try
            {
                UserDataStore_KeyValue.IDataStore dataStore1 = this.dataStore;
                RuntimeHelpers.RunClassConstructor(typeof(UserDataStore_KeyValue).TypeHandle);
                if (!(UserDataStore_KeyValue.TryGetString(dataStore1, "ControllerAssignments", out num1)))
                {
                    controllerAssignmentSaveInfo1 = null;
                }
                else if (string.IsNullOrEmpty(num1))
                {
                    controllerAssignmentSaveInfo1 = null;
                }
                else
                {
                    RuntimeHelpers.RunClassConstructor(typeof(JsonParser).TypeHandle);
                    UserDataStore_KeyValue.ControllerAssignmentSaveInfo controllerAssignmentSaveInfo2 = JsonParser.FromJson<UserDataStore_KeyValue.ControllerAssignmentSaveInfo>(num1);
                    if (controllerAssignmentSaveInfo2 == null)
                    {
                        controllerAssignmentSaveInfo1 = null;
                    }
                    else
                    {
                        int num2 = controllerAssignmentSaveInfo2.playerCount;
                        controllerAssignmentSaveInfo1 = num2 == 0 ? null : controllerAssignmentSaveInfo2;
                    }
                }
            }
            catch (System.Exception __ex)
            {
                controllerAssignmentSaveInfo1 = null;
            }
            return controllerAssignmentSaveInfo1;
        }
        // RVA: 0x398630 VA: 0x180398630
        public IEnumerator LoadJoystickAssignmentsDeferred()
        {
            UserDataStore_KeyValue._LoadJoystickAssignmentsDeferred_d__81 obj3 = new UserDataStore_KeyValue._LoadJoystickAssignmentsDeferred_d__81(0);
            if (obj3 == null)
            {
                throw new NullReferenceException();
            }
            obj3.__4__this = this;
            return obj3;
        }
        // RVA: 0x39A620 VA: 0x18039A620
        public void SaveAll()
        {
            IList<Player> allPlayers = ReInput.players.AllPlayers;
            for (int i = 0; i < allPlayers.Count; i++)
            {
                this.SavePlayerDataNow(allPlayers[i]);
            }
            this.SaveAllJoystickCalibrationData();
            if (this._loadKeyboardAssignments || this._loadMouseAssignments || this._loadJoystickAssignments)
            {
                this.SaveControllerAssignments();
            }
            UserDataStore_KeyValue.IDataStore dataStore = this.dataStore;
            if (dataStore == null)
            {
                throw new NullReferenceException();
            }
            dataStore.Save();
            for (int j = 0; j < allPlayers.Count; j++)
            {
                this.OnControllerMapsSaved(allPlayers[j]);
            }
        }
        // RVA: 0x39C850 VA: 0x18039C850
        public void SavePlayerDataNow(int playerId)
        {
            RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
            ReInput.PlayerHelper playerHelper1 = ReInput.players;
            if (playerHelper1 != null)
            {
                Player player1 = playerHelper1.GetPlayer(playerId);
                this.SavePlayerDataNow(player1);
                UserDataStore_KeyValue.IDataStore dataStore1 = this.dataStore;
                if (dataStore1 != null)
                {
                    bool flag1 = dataStore1.Save();
                    this.OnControllerMapsSaved(player1); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x39C910 VA: 0x18039C910
        public void SavePlayerDataNow(Player player)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_KeyValue.SavePlayerDataNow(Player)"); }
        // RVA: 0x39A3B0 VA: 0x18039A3B0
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
                string key = this.GetJoystickCalibrationMapKey(joystick);
                UserDataStore_KeyValue.IDataStore dataStore = this.dataStore;
                if (saveData == null)
                {
                    throw new NullReferenceException();
                }
                CalibrationMap map = saveData.map;
                if (map == null)
                {
                    throw new NullReferenceException();
                }
                string json = map.ToJsonString();
                if (dataStore == null)
                {
                    throw new NullReferenceException();
                }
                dataStore.SetValue(key, json);
            }
        }
        // RVA: 0x39C490 VA: 0x18039C490
        public void SaveJoystickCalibrationData(int joystickId)
        {
            RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
            ReInput.ControllerHelper controllerHelper1 = ReInput.controllers;
            if (controllerHelper1 == null)
            {
                throw new NullReferenceException();
            }
            Joystick joystick1 = controllerHelper1.GetJoystick(joystickId);
            this.SaveJoystickCalibrationData(joystick1); return;
        }
        // RVA: 0x39C510 VA: 0x18039C510
        public void SaveJoystickCalibrationData(Joystick joystick)
        {
            if (joystick == null)
            {
                return;
            }
            JoystickCalibrationMapSaveData saveData = joystick.GetCalibrationMapSaveData();
            string key = this.GetJoystickCalibrationMapKey(joystick);
            UserDataStore_KeyValue.IDataStore dataStore = this.dataStore;
            if (saveData != null && saveData.map != null)
            {
                string json = saveData.map.ToJsonString();
                if (dataStore != null)
                {
                    dataStore.SetValue(key, json);
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x39C5E0 VA: 0x18039C5E0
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
            this.SaveJoystickCalibrationData(ReInput.controllers.GetJoystick(joystickId));
        }
        // RVA: 0x39AE00 VA: 0x18039AE00
        public void SaveControllerDataNow(int playerId, ControllerType controllerType, int controllerId)
        {
            this.SaveControllerMaps(playerId, controllerType, controllerId);
            this.SaveControllerData(controllerType, controllerId);
        }
        // RVA: 0x39AE50 VA: 0x18039AE50
        public void SaveControllerDataNow(ControllerType controllerType, int controllerId)
        {
            if (controllerType != ControllerType.Joystick)
            {
                return;
            }
            this.SaveJoystickCalibrationData(controllerId); return;
        }
        // RVA: 0x39BD30 VA: 0x18039BD30
        public void SaveControllerMaps(Player player, PlayerSaveData playerSaveData)
        {
            IEnumerable<ControllerMapSaveData> enumerable11 = playerSaveData.AllControllerMapSaveData;
            List<ControllerMapSaveData> list11 = new List<ControllerMapSaveData>(enumerable11);
            if (this._actionMappingSaveMode == UserDataStore_KeyValue.ActionMappingSaveMode.ByControllerElementRole)
            {
                goto L_18039bef8;
            }
            if (list11 != null)
            {
                goto L_18039befa;
            }
            L_18039bef7:
            throw new NullReferenceException();
            L_18039befa:
            int num1 = 0;
            L_18039be31:
            while (!(num1 >= global::WebPort.Raw.L(list11)._size))
            {
                ControllerMapSaveData controllerMapSaveData1 = list11[num1];
                if (controllerMapSaveData1 == null)
                {
                    throw new NullReferenceException();
                }
                ControllerMap controllerMap1 = controllerMapSaveData1.map;
                UserDataStore_KeyValue.ActionMappingSaveMode actionMappingSaveMode1 = this._actionMappingSaveMode;
                if (unchecked((int)(actionMappingSaveMode1)) != 0)
                {
                    if (actionMappingSaveMode1 != UserDataStore_KeyValue.ActionMappingSaveMode.ByControllerElementRole)
                    {
                        goto L_18039bebe;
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
            goto L_18039bef9;
            L_18039bef8:
            Comparison<ControllerMapSaveData> comparison11 = new Comparison<ControllerMapSaveData>(UserDataStore_KeyValue.SortOldestToNewest);
            if (list11 == null)
            {
                throw new NullReferenceException();
            }
            list11.Sort(comparison11);
            num1 = 0;
            goto L_18039be31;
            L_18039bef9:
            L_18039bebe:
            NotImplementedException notImplementedException1 = new NotImplementedException();
            throw notImplementedException1;
        }
        // RVA: 0x39BAB0 VA: 0x18039BAB0
        public void SaveControllerMaps(int playerId, ControllerType controllerType, int controllerId)
        {
            RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
            ReInput.PlayerHelper playerHelper1 = ReInput.players;
            if (playerHelper1 != null)
            {
                goto L_18039bd1e;
            }
            L_18039bd1d:
            throw new NullReferenceException();
            L_18039bd1e:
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
                if (this._actionMappingSaveMode == UserDataStore_KeyValue.ActionMappingSaveMode.ByControllerElementRole)
                {
                    List<ControllerMapSaveData> list11 = new List<ControllerMapSaveData>(controllerMapSaveDataArray1);
                    Comparison<ControllerMapSaveData> comparison11 = new Comparison<ControllerMapSaveData>(UserDataStore_KeyValue.SortOldestToNewest);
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
                    UserDataStore_KeyValue.ActionMappingSaveMode actionMappingSaveMode1 = this._actionMappingSaveMode;
                    if (unchecked((int)(actionMappingSaveMode1)) != 0)
                    {
                        if (actionMappingSaveMode1 != UserDataStore_KeyValue.ActionMappingSaveMode.ByControllerElementRole)
                        {
                            goto L_18039bcde;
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
            L_18039bcde:
            NotImplementedException notImplementedException1 = new NotImplementedException();
            throw notImplementedException1;
            L_18039bd17:
            throw new IndexOutOfRangeException();
        }
        // RVA: 0x39B9F0 VA: 0x18039B9F0
        public void SaveControllerMap(Player player, ControllerMap controllerMap)
        {
            if (unchecked((int)(this._actionMappingSaveMode)) != 0)
            {
                if (this._actionMappingSaveMode != UserDataStore_KeyValue.ActionMappingSaveMode.ByControllerElementRole)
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
        // RVA: 0x39B5E0 VA: 0x18039B5E0
        public void SaveControllerMapByController(Player player, ControllerMap controllerMap)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_KeyValue.SaveControllerMapByController(Player,ControllerMap)"); }
        // RVA: 0x39B080 VA: 0x18039B080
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
            Dictionary<string, UserDataStore_KeyValue.ControllerElementByRoleMap> maps = null;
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
                        maps = new Dictionary<string, UserDataStore_KeyValue.ControllerElementByRoleMap>();
                    }
                    UserDataStore_KeyValue.ControllerElementByRoleMap map = new UserDataStore_KeyValue.ControllerElementByRoleMap();
                    map.role = role;
                    maps.Add(role, map);
                }
            }
            if (maps == null)
            {
                return;
            }
            foreach (KeyValuePair<string, UserDataStore_KeyValue.ControllerElementByRoleMap> pair in maps)
            {
                this._sb.Length = 0;
                this._sb.Append("playerId=");
                this._sb.Append(player.id);
                UserDataStore_KeyValue.AppendControllerElementByRoleMapKey(this._sb, pair.Value.role, controllerMap.categoryId, controllerMap.layoutId, 0);
                UserDataStore_KeyValue.IDataStore dataStore = this.dataStore;
                string key = this._sb.ToString();
                string json = pair.Value.ToJson();
                if (dataStore == null)
                {
                    throw new NullReferenceException();
                }
                dataStore.SetValue(key, json);
            }
        }
        // RVA: 0x394BD0 VA: 0x180394BD0
        public bool AddControllerElementByRoleMapEntry(Player player, Controller controller, ActionElementMap elementMap, ref Dictionary<string, UserDataStore_KeyValue.ControllerElementByRoleMap> maps)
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
                    maps = new Dictionary<string, UserDataStore_KeyValue.ControllerElementByRoleMap>();
                }
                UserDataStore_KeyValue.ControllerElementByRoleMap map;
                if (!maps.TryGetValue(elementIdentifier.role, out map))
                {
                    map = new UserDataStore_KeyValue.ControllerElementByRoleMap();
                    map.role = elementIdentifier.role;
                    maps.Add(elementIdentifier.role, map);
                }
                map.Add(elementMap);
                return true;
            }
            return false;
        }
        // RVA: 0x39C380 VA: 0x18039C380
        public void SaveInputBehaviors(Player player, PlayerSaveData playerSaveData)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_KeyValue.SaveInputBehaviors(Player,PlayerSaveData)"); }
        // RVA: 0x39BF00 VA: 0x18039BF00
        public void SaveInputBehaviorNow(int playerId, int behaviorId)
        {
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
            ReInput.MappingHelper mappingHelper1 = ReInput.mapping;
            if (mappingHelper1 == null)
            {
                throw new NullReferenceException();
            }
            InputBehavior inputBehavior1 = mappingHelper1.GetInputBehavior(playerId, behaviorId);
            if (inputBehavior1 == null)
            {
                return;
            }
            int num1 = inputBehavior1.id;
            string text1 = this.GetInputBehaviorKey(player1, num1);
            UserDataStore_KeyValue.IDataStore dataStore1 = this.dataStore;
            string text2 = inputBehavior1.ToJsonString();
            if (dataStore1 == null)
            {
                throw new NullReferenceException();
            }
            dataStore1.SetValue(text1, text2);
            UserDataStore_KeyValue.IDataStore dataStore2 = this.dataStore;
            if (dataStore2 == null)
            {
                throw new NullReferenceException();
            }
            dataStore2.Save();
        }
        // RVA: 0x39C080 VA: 0x18039C080
        public void SaveInputBehaviorNow(Player player, InputBehavior inputBehavior)
        {
            if (player == null)
            {
                return;
            }
            if (inputBehavior == null)
            {
                return;
            }
            int num1 = inputBehavior.id;
            string text1 = this.GetInputBehaviorKey(player, num1);
            UserDataStore_KeyValue.IDataStore dataStore1 = this.dataStore;
            string text2 = inputBehavior.ToJsonString();
            if (dataStore1 == null)
            {
                throw new NullReferenceException();
            }
            dataStore1.SetValue(text1, text2);
        }
        // RVA: 0x39A950 VA: 0x18039A950
        public bool SaveControllerAssignments()
        {
            UserDataStore_KeyValue.ControllerAssignmentSaveInfo saveInfo = new UserDataStore_KeyValue.ControllerAssignmentSaveInfo(ReInput.players.allPlayerCount);
            for (int i = 0; i < ReInput.players.allPlayerCount; i++)
            {
                Player player = ReInput.players.AllPlayers[i];
                UserDataStore_KeyValue.ControllerAssignmentSaveInfo.PlayerInfo playerInfo = new UserDataStore_KeyValue.ControllerAssignmentSaveInfo.PlayerInfo();
                saveInfo.players[i] = playerInfo;
                playerInfo.id = player.id;
                playerInfo.hasKeyboard = player.controllers.hasKeyboard;
                playerInfo.hasMouse = player.controllers.hasMouse;
                playerInfo.joysticks = new UserDataStore_KeyValue.ControllerAssignmentSaveInfo.JoystickInfo[player.controllers.joystickCount];
                for (int j = 0; j < player.controllers.joystickCount; j++)
                {
                    Joystick joystick = player.controllers.Joysticks[j];
                    playerInfo.joysticks[j] = new UserDataStore_KeyValue.ControllerAssignmentSaveInfo.JoystickInfo
                    {
                        instanceGuid = joystick.deviceInstanceGuid,
                        id = joystick.id,
                        hardwareIdentifier = joystick.hardwareIdentifier
                    };
                }
            }
            string json = JsonWriter.ToJson(saveInfo);
            this.dataStore.SetValue("ControllerAssignments", json);
            this.dataStore.Save();
            return true;
        }
        // RVA: 0x395640 VA: 0x180395640
        public static void AppendPlayerKey(StringBuilder sb, Player player)
        {
            if (sb != null)
            {
                StringBuilder stringBuilder1 = sb.Append("playerId=");
                if (player != null)
                {
                    int num1 = player.id;
                    sb.Append(num1); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3959B0 VA: 0x1803959B0
        public string GetControllerMapKey(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId, int ppKeyVersion)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_KeyValue.GetControllerMapKey(Player,ControllerIdentifier,int,int,int)"); return default; }
        // RVA: 0x395B20 VA: 0x180395B20
        public string GetControllerMapKnownActionIdsKey(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId, int ppKeyVersion)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_KeyValue.GetControllerMapKnownActionIdsKey(Player,ControllerIdentifier,int,int,int)"); return default; }
        // RVA: 0x3953E0 VA: 0x1803953E0
        public static unsafe void AppendControllerMapKeyCommonSuffix(StringBuilder sb, Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId, int keyVersion)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_KeyValue.AppendControllerMapKeyCommonSuffix(StringBuilder,Player,ControllerIdentifier,int,int,int)"); }
        // RVA: 0x3952D0 VA: 0x1803952D0
        public static void AppendControllerElementByRoleMapKey(StringBuilder sb, string elementRole, int categoryId, int layoutId, int keyVersion)
        {
            if (sb == null)
            {
                throw new NullReferenceException();
            }
            StringBuilder stringBuilder1 = sb.Append("|dataType=ElementRoleMap");
            StringBuilder stringBuilder2 = sb.Append("|kv=");
            StringBuilder stringBuilder3 = sb.Append(keyVersion);
            StringBuilder stringBuilder4 = sb.Append("|categoryId=");
            StringBuilder stringBuilder5 = sb.Append(categoryId);
            StringBuilder stringBuilder6 = sb.Append("|layoutId=");
            StringBuilder stringBuilder7 = sb.Append(layoutId);
            StringBuilder stringBuilder8 = sb.Append("|role=");
            sb.Append(elementRole); return;
        }
        // RVA: 0x396510 VA: 0x180396510
        public string GetJoystickCalibrationMapKey(Joystick joystick)
        {
            this._sb.Length = 0;
            this._sb.Append("dataType=CalibrationMap");
            this._sb.Append("|controllerType=");
            this._sb.Append((int)joystick.type);
            this._sb.Append("|hardwareIdentifier=");
            this._sb.Append(joystick.hardwareIdentifier);
            this._sb.Append("|hardwareGuid=");
            this._sb.Append(joystick.hardwareTypeGuid.ToString());
            return this._sb.ToString();
        }
        // RVA: 0x396320 VA: 0x180396320
        public string GetInputBehaviorKey(Player player, int inputBehaviorId)
        {
            StringBuilder stringBuilder1;
            if (this._sb == null)
            {
                stringBuilder1 = this._sb;
            }
            else
            {
                this._sb.Length = 0;
                StringBuilder stringBuilder2 = this._sb;
                RuntimeHelpers.RunClassConstructor(typeof(UserDataStore_KeyValue).TypeHandle);
                if (stringBuilder2 != null)
                {
                    StringBuilder stringBuilder3 = stringBuilder2.Append("playerId=");
                    if (player != null)
                    {
                        int num1 = player.id;
                        StringBuilder stringBuilder4 = stringBuilder2.Append(num1);
                        if (this._sb == null)
                        {
                            stringBuilder1 = this._sb;
                        }
                        else
                        {
                            StringBuilder stringBuilder5 = this._sb.Append("|dataType=InputBehavior");
                            if (this._sb == null)
                            {
                                stringBuilder1 = this._sb;
                            }
                            else
                            {
                                StringBuilder stringBuilder6 = this._sb.Append("|id=");
                                if (this._sb == null)
                                {
                                    stringBuilder1 = this._sb;
                                }
                                else
                                {
                                    StringBuilder stringBuilder7 = this._sb.Append(inputBehaviorId);
                                    if (this._sb == null)
                                    {
                                        stringBuilder1 = this._sb;
                                    }
                                    else
                                    {
                                        string text1 = this._sb.ToString();
                                        return text1;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3958A0 VA: 0x1803958A0
        public string GetControllerMapJson(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_KeyValue.GetControllerMapJson(Player,ControllerIdentifier,int,int)"); return default; }
        // RVA: 0x395C90 VA: 0x180395C90
        public List<int> GetControllerMapKnownActionIds(Player player, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_KeyValue.GetControllerMapKnownActionIds(Player,ControllerIdentifier,int,int)"); return default; }
        // RVA: 0x396470 VA: 0x180396470
        public string GetJoystickCalibrationMapJson(Joystick joystick)
        {
            string num1 = default;
            string text1 = this.GetJoystickCalibrationMapKey(joystick);
            UserDataStore_KeyValue.IDataStore dataStore1 = this.dataStore;
            RuntimeHelpers.RunClassConstructor(typeof(UserDataStore_KeyValue).TypeHandle);
            bool flag1 = UserDataStore_KeyValue.TryGetString(dataStore1, text1, out num1);
            return num1;
        }
        // RVA: 0x396270 VA: 0x180396270
        public string GetInputBehaviorJson(Player player, int id)
        {
            string num1 = default;
            string text1 = this.GetInputBehaviorKey(player, id);
            UserDataStore_KeyValue.IDataStore dataStore1 = this.dataStore;
            RuntimeHelpers.RunClassConstructor(typeof(UserDataStore_KeyValue).TypeHandle);
            bool flag1 = UserDataStore_KeyValue.TryGetString(dataStore1, text1, out num1);
            return num1;
        }
        // RVA: 0x394D70 VA: 0x180394D70
        public void AddDefaultMappingsForNewActions(ControllerIdentifier controllerIdentifier, ControllerMap controllerMap, List<int> knownActionIds)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_KeyValue.AddDefaultMappingsForNewActions(ControllerIdentifier,ControllerMap,List<int>)"); }
        // RVA: 0x395710 VA: 0x180395710
        public Joystick FindJoystickPrecise(UserDataStore_KeyValue.ControllerAssignmentSaveInfo.JoystickInfo joystickInfo)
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
        // RVA: 0x39CDB0 VA: 0x18039CDB0
        public bool TryFindJoysticksImprecise(UserDataStore_KeyValue.ControllerAssignmentSaveInfo.JoystickInfo joystickInfo, out List<Joystick> matches)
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
        // RVA: 0x39A320 VA: 0x18039A320
        public void RefreshLayoutManager(int playerId)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_KeyValue.RefreshLayoutManager(int)"); }
        // RVA: 0x39A060 VA: 0x18039A060
        public void OnControllerMapsSaved(Player player)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_KeyValue.OnControllerMapsSaved(Player)"); }
        // RVA: 0x395E70 VA: 0x180395E70
        public static int GetDuplicateIndex(Player player, ControllerIdentifier controllerIdentifier)
{ global::WebPort.NotPorted.Hit("Rewired.Data.UserDataStore_KeyValue.GetDuplicateIndex(Player,ControllerIdentifier)"); return default; }
        // RVA: 0x39D060 VA: 0x18039D060
        public static bool TryGetString(UserDataStore_KeyValue.IDataStore store, string key, out string result)
        {
            if (store != null && !string.IsNullOrEmpty(key))
            {
                object obj;
                if (store.TryGetValue(key, out obj))
                {
                    result = obj as string;
                    return result != null;
                }
            }
            result = null;
            return false;
        }
        // RVA: 0x39CCF0 VA: 0x18039CCF0
        public static int SortOldestToNewest(ControllerMapSaveData a, ControllerMapSaveData b)
        {
            ControllerMap mapA = a.map;
            if (mapA == null) return b.map != null ? -1 : 0;
            if (b.map == null) return 1;
            return a.map.modifiedTime.CompareTo(b.map.modifiedTime);
        }
        // RVA: 0x39D270 VA: 0x18039D270
        public UserDataStore_KeyValue() : base()
        {
        }
        // RVA: 0x39D1D0 VA: 0x18039D1D0
        static UserDataStore_KeyValue()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Type).TypeHandle);
            Type type1 = Type.GetTypeFromHandle(typeof(UserDataStore_KeyValue).TypeHandle);
            if (type1 == null)
            {
                throw new NullReferenceException();
            }
            string text1 = type1.Name;
            UserDataStore_KeyValue.thisScriptName = text1;
        }

        public partial class ControllerAssignmentSaveInfo
        {
            public UserDataStore_KeyValue.ControllerAssignmentSaveInfo.PlayerInfo[] players; // 0x10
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
            // RVA: 0x39F460 VA: 0x18039F460
            public ControllerAssignmentSaveInfo(int playerCount) : base()
            {
                unsafe
                {
                    UserDataStore_KeyValue.ControllerAssignmentSaveInfo.PlayerInfo[] playerInfoArray1 = new UserDataStore_KeyValue.ControllerAssignmentSaveInfo.PlayerInfo[playerCount];
                    this.players = playerInfoArray1;
                    if (playerCount <= 0)
                    {
                        return;
                    }
                    int num1 = 0;
                    while (true)
                    {
                        UserDataStore_KeyValue.ControllerAssignmentSaveInfo.PlayerInfo[] playerInfoArray2 = this.players;
                        UserDataStore_KeyValue.ControllerAssignmentSaveInfo.PlayerInfo playerInfo1 = new UserDataStore_KeyValue.ControllerAssignmentSaveInfo.PlayerInfo();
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
                    L_18039f55f:
                    throw new System.ArrayTypeMismatchException();
                    L_18039f56f:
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
                            UserDataStore_KeyValue.ControllerAssignmentSaveInfo.PlayerInfo playerInfo1 = this.players[unchecked((long)(int)(num1))];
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
                        UserDataStore_KeyValue.ControllerAssignmentSaveInfo.PlayerInfo playerInfo1 = this.players[unchecked((long)(int)(num2))];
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
                public UserDataStore_KeyValue.ControllerAssignmentSaveInfo.JoystickInfo[] joysticks; // 0x18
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
                                UserDataStore_KeyValue.ControllerAssignmentSaveInfo.JoystickInfo joystickInfo1 = this.joysticks[unchecked((long)(int)(num1))];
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
                            UserDataStore_KeyValue.ControllerAssignmentSaveInfo.JoystickInfo joystickInfo1 = this.joysticks[unchecked((long)(int)(num2))];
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
            // RVA: 0x3A46F0 VA: 0x1803A46F0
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

        public partial interface IDataStore
        {
            bool Save();
            bool Load();
            bool Clear();
            bool TryGetValue(string key, out object result);
            bool SetValue(string key, object value);
        }

        [Serializable]
        public partial class ControllerElementByRoleMap
        {
            public string role; // 0x10
            public List<UserDataStore_KeyValue.ControllerElementByRoleMap.Entry> data; // 0x18
            // RVA: 0x39FDF0 VA: 0x18039FDF0
            public ControllerElementByRoleMap() : base()
            {
                List<UserDataStore_KeyValue.ControllerElementByRoleMap.Entry> list11 = new List<UserDataStore_KeyValue.ControllerElementByRoleMap.Entry>();
                this.data = list11;
            }
            // RVA: 0x39F6C0 VA: 0x18039F6C0
            public void Add(ActionElementMap elementMap)
            {
                if (elementMap == null)
                {
                    throw new NullReferenceException();
                }
                this.data.Add(new UserDataStore_KeyValue.ControllerElementByRoleMap.Entry
                {
                    actionId = elementMap.actionId,
                    elementType = elementMap.elementType,
                    axisRange = elementMap.axisRange,
                    invert = elementMap.invert,
                    axisContribution = elementMap.axisContribution
                });
            }
            // RVA: 0x39FBF0 VA: 0x18039FBF0 Slot: 3
            public override string ToString()
            {
                StringBuilder stringBuilder1 = new StringBuilder();
                if (stringBuilder1 != null)
                {
                    goto L_18039fddd;
                }
                L_18039fdd6:
                throw new NullReferenceException();
                L_18039fddd:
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
                        UserDataStore_KeyValue.ControllerElementByRoleMap.Entry entry1 = this.data[num3];
                        Pole pole1 = entry1.axisContribution;
                        object obj19 = (object)(new UserDataStore_KeyValue.ControllerElementByRoleMap.Entry { actionId = entry1.actionId, elementType = entry1.elementType, axisRange = entry1.axisRange, invert = entry1.invert, axisContribution = pole1 });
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
                L_18039fddc:
                throw new NullReferenceException();
            }
            // RVA: 0x39F9E0 VA: 0x18039F9E0
            public string ToJson()
            {
                return JsonWriter.ToJson(this);
            }
            // RVA: 0x39F8C0 VA: 0x18039F8C0
            public static UserDataStore_KeyValue.ControllerElementByRoleMap FromJson(string role, string json)
            {
                RuntimeHelpers.RunClassConstructor(typeof(JsonParser).TypeHandle);
                UserDataStore_KeyValue.ControllerElementByRoleMap controllerElementByRoleMap1 = JsonParser.FromJson<UserDataStore_KeyValue.ControllerElementByRoleMap>(json);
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
                // RVA: 0x3A2000 VA: 0x1803A2000 Slot: 3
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

        public sealed partial class __c__DisplayClass79_0
        {
            public Joystick joystick; // 0x10
            // RVA: 0x34A570 VA: 0x18034A570
            public __c__DisplayClass79_0() : base()
            {
            }
            // RVA: 0x3AFCF0 VA: 0x1803AFCF0
            public bool _LoadJoystickAssignmentsNow_b__0(UserDataStore_KeyValue.JoystickAssignmentHistoryInfo x)
            {
                if (x == null)
                {
                    throw new NullReferenceException();
                }
                return x.joystick == this.joystick;
            }
        }

        public sealed partial class __c__DisplayClass79_1
        {
            public UserDataStore_KeyValue.ControllerAssignmentSaveInfo.JoystickInfo joystickInfo; // 0x10
            // RVA: 0x34A570 VA: 0x18034A570
            public __c__DisplayClass79_1() : base()
            {
            }
            // RVA: 0x3AFD10 VA: 0x1803AFD10
            public bool _LoadJoystickAssignmentsNow_b__1(UserDataStore_KeyValue.JoystickAssignmentHistoryInfo x)
            {
                if (x != null)
                {
                    if (this.joystickInfo == null)
                    {
                        UserDataStore_KeyValue.ControllerAssignmentSaveInfo.JoystickInfo joystickInfo1 = this.joystickInfo;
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

        public sealed partial class __c__DisplayClass79_2
        {
            public Joystick match; // 0x10
            // RVA: 0x34A570 VA: 0x18034A570
            public __c__DisplayClass79_2() : base()
            {
            }
            // RVA: 0x3AFCF0 VA: 0x1803AFCF0
            public bool _LoadJoystickAssignmentsNow_b__2(UserDataStore_KeyValue.JoystickAssignmentHistoryInfo x)
            {
                if (x == null)
                {
                    throw new NullReferenceException();
                }
                return x.joystick == this.match;
            }
        }

        // iterator state machine for LoadJoystickAssignmentsDeferred (compiler-generated; MoveNext drives the inlined original body)
        public sealed partial class _LoadJoystickAssignmentsDeferred_d__81 : IEnumerator<object>, IEnumerator, IDisposable
        {
            public int __1__state; // 0x10
            public object __2__current; // 0x18
            public UserDataStore_KeyValue __4__this; // 0x20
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
            public _LoadJoystickAssignmentsDeferred_d__81(int __1__state) : base()
            {
                this.__1__state = __1__state;
            }
            // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
            void IDisposable.Dispose()
            {
            }
            // RVA: 0x3AFA10 VA: 0x1803AFA10 Slot: 6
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
                    this.__4__this._deferredJoystickAssignmentLoadPending = true;
                    this.__2__current = new WaitForEndOfFrame();
                    this.__1__state = 1;
                    return true;
                }
                if (state != 1)
                {
                    return false;
                }
                this.__1__state = -1;
                UserDataStore_KeyValue userDataStore = this.__4__this;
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
                userDataStore._deferredJoystickAssignmentLoadPending = false;
                return false;
            }
            // RVA: 0x3AFB40 VA: 0x1803AFB40 Slot: 8
            void IEnumerator.Reset()
            {
                NotSupportedException notSupportedException1 = new NotSupportedException();
                throw notSupportedException1;
            }
        }
    }
}
