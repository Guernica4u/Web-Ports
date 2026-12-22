using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Rewired;
using Rewired.Utils.Libraries.TinyJson;
using UnityEngine;

// Rewired data-store members (Rewired.Data.UserDataStore_File / _KeyValue / _PlayerPrefs)
// recovered from the decompiled output and the x64 disassembly (helper prefix Rd3_).
// Rewired_Core is an empty shell in this port and ReInput is never ready, so these are the
// data-manipulation members: file IO, key building, save/load loops and the small nested
// record types.
// Skipped on purpose (not recoverable faithfully):
//   - members reading obfuscated ControllerIdentifier internals: GetControllerMapKey/Json/
//     KnownActionIds(+Key), AppendControllerMapKey(+CommonSuffix/KnownActionIdsKey),
//     LoadControllerMap, SaveControllerMapByController
//   - GetDuplicateIndex: the Joystick cast and Guid comparison structure was lost by the decompiler
//   - PlayerSaveData internals: SavePlayerDataNow(Player), SaveInputBehaviors
//   - ControllerMapLayoutManager / ControllerStatusChangedEventArgs internals:
//     OnControllerMapsSaved, RefreshLayoutManager, OnControllerConnected, OnControllerPreDisconnect
//   - long control flow whose variables were lost: LoadControllerMaps,
//     LoadJoystickAssignmentsNow, AddDefaultMappingsForNewActions
//   - get_allActionIds: property accessor (this pipeline only matches methods/constructors)
namespace Rewired.Data
{
    public partial class UserDataStore_File
    {
        public sealed partial class DataStore
        {
            // RVA: 0x3837A0. JsonWriter.ToJson(_data) then IDataHandler.Save(path, json).
            public bool Save()
            {
                try
                {
                    UserDataStore_File.IDataHandler dataHandler = this._dataHandler;
                    string text = JsonWriter.ToJson(this._data);
                    if (dataHandler == null)
                    {
                        throw new NullReferenceException();
                    }
                    return dataHandler.Save(this._absFilePath, text);
                }
                catch (Exception exception)
                {
                    Debug.LogError(exception);
                }
                return false;
            }

            // RVA: 0x3835F0. IDataHandler.Load(path, out json); on success parse the JSON object.
            public bool Load()
            {
                try
                {
                    if (this._dataHandler == null)
                    {
                        throw new NullReferenceException();
                    }
                    string text;
                    bool flag = this._dataHandler.Load(this._absFilePath, out text);
                    if (flag)
                    {
                        Dictionary<string, object> dictionary = JsonParser.FromJson<Dictionary<string, object>>(text);
                        this._data = dictionary ?? new Dictionary<string, object>();
                    }
                    return flag;
                }
                catch (Exception exception)
                {
                    Debug.LogError(exception);
                }
                return false;
            }

            // RVA: 0x3834C0. IDataHandler.Clear(path) then empty the cached dictionary; the
            // handler's result is the return value.
            public bool Clear()
            {
                try
                {
                    if (this._dataHandler == null)
                    {
                        throw new NullReferenceException();
                    }
                    bool flag = this._dataHandler.Clear(this._absFilePath);
                    if (this._data == null)
                    {
                        throw new NullReferenceException();
                    }
                    this._data.Clear();
                    return flag;
                }
                catch (Exception exception)
                {
                    Debug.LogError(exception);
                }
                return false;
            }
        }

        public sealed partial class LocalFileDataHandler
        {
            // RVA: 0x38B050. Text: File.ReadAllText; Binary: File.ReadAllBytes through the codec.
            public bool Load(string absoluteFilePath, out string data)
            {
                data = null;
                if (string.IsNullOrEmpty(absoluteFilePath))
                {
                    return false;
                }
                if (!File.Exists(absoluteFilePath))
                {
                    return false;
                }
                try
                {
                    if (this._dataFormatDelegate == null)
                    {
                        throw new NullReferenceException();
                    }
                    switch (this._dataFormatDelegate())
                    {
                        case UserDataStore_File.DataFormat.Text:
                            data = File.ReadAllText(absoluteFilePath);
                            return !string.IsNullOrEmpty(data);
                        case UserDataStore_File.DataFormat.Binary:
                        {
                            byte[] bytes = File.ReadAllBytes(absoluteFilePath);
                            if (this._codec == null)
                            {
                                throw new NullReferenceException();
                            }
                            data = this._codec.Decode(bytes);
                            return bytes != null && bytes.Length > 0;
                        }
                        default:
                            throw new NotImplementedException();
                    }
                }
                catch (Exception exception)
                {
                    Debug.LogError(exception);
                }
                return false;
            }

            // RVA: 0x38B1C0. Creates the directory, then writes text or codec-encoded bytes.
            public bool Save(string absoluteFilePath, string data)
            {
                if (string.IsNullOrEmpty(absoluteFilePath))
                {
                    return false;
                }
                try
                {
                    string directory = Path.GetDirectoryName(absoluteFilePath);
                    if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                    {
                        Directory.CreateDirectory(directory);
                    }
                    if (this._dataFormatDelegate == null)
                    {
                        throw new NullReferenceException();
                    }
                    switch (this._dataFormatDelegate())
                    {
                        case UserDataStore_File.DataFormat.Text:
                            File.WriteAllText(absoluteFilePath, data);
                            break;
                        case UserDataStore_File.DataFormat.Binary:
                        {
                            if (this._codec == null)
                            {
                                throw new NullReferenceException();
                            }
                            byte[] bytes = this._codec.Encode(data);
                            File.WriteAllBytes(absoluteFilePath, bytes);
                            break;
                        }
                        default:
                            throw new NotImplementedException();
                    }
                    return true;
                }
                catch (Exception exception)
                {
                    Debug.LogError(exception);
                }
                return false;
            }

            // RVA: 0x38AFE0. Deletes the file when it exists.
            public bool Clear(string absoluteFilePath)
            {
                if (string.IsNullOrEmpty(absoluteFilePath))
                {
                    return false;
                }
                try
                {
                    if (File.Exists(absoluteFilePath))
                    {
                        File.Delete(absoluteFilePath);
                        return true;
                    }
                }
                catch (Exception exception)
                {
                    Debug.LogError(exception);
                }
                return false;
            }
        }
    }

    public abstract partial class UserDataStore_KeyValue
    {
        // RVA: 0x39D060. IDataStore.TryGetValue; the value is kept only when it is a string.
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

        // RVA: 0x396510. The native code appends the ControllerType as an int
        // (StringBuilder.Append(int), no boxing), not as its enum name.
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

        // RVA: 0x39CD10. Match a saved joystick by its instance GUID.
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

        // RVA: 0x39CDB0. Fallback match by hardware identifier; returns whether any matched.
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

        // RVA: 0x396940. Assignment load (0/1) plus every player's data plus calibration data.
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

        // RVA: 0x3966B0. Imports every connected joystick's calibration map; counts successes.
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

        // RVA: 0x3994B0. Loads the joystick's maps for every player that has it, then its calibration.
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

        // RVA: 0x3982D0. Loads every InputBehavior of the player; returns how many imported.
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

        // RVA: 0x396C30. Keyboard/mouse and joystick assignments from the saved data.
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

        // RVA: 0x399740. Applies the saved hasKeyboard/hasMouse flags to each known player.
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

        // RVA: 0x39A6A0. Saves every player, the calibration data and the assignments, then flushes.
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

        // RVA: 0x39A3B0. Writes every connected joystick's calibration map as JSON.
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

        // RVA: 0x39C5E0. Saves the joystick's maps for every player that has it, then its calibration.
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

        // RVA: 0x39AA10. Snapshot of every player's controller assignment, stored as JSON.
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

        // RVA: 0x399AC0. Loads input behaviors, keyboard/mouse maps, every joystick's maps, then
        // refreshes the layout manager; returns the sum of the imported/loaded counts.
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

        // RVA: 0x39C510. Stores the joystick's calibration map JSON in the data store.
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

        // RVA: 0x398650. Reads one element-by-role map JSON from the data store.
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

        // RVA: 0x39CC40. Adds the element map to the role-keyed map, creating the map entry
        // when the role is new. The out variable of TryGetValue was lost by the decompiler.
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

        // RVA: 0x39B5D0. Groups the map's element assignments by element role and stores each
        // role map as JSON. The decompiler lost the KeyValuePair/out variables; the roles and
        // the flag accumulation were recovered from the native code.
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

        public sealed partial class ControllerElementByRoleMap
        {
            // RVA: 0x39F6C0. Copies the element map's fields into a new Entry.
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

            public partial struct Entry
            {
                // RVA: 0x3A21C0. Builds an ElementAssignment for the target element.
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
            }
        }

        public sealed partial class _LoadJoystickAssignmentsDeferred_d__81
        {
            // RVA: 0x3AFA10. Yields one frame, then (only when ReInput is ready) loads and saves
            // the joystick assignments.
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
        }
    }

    public partial class UserDataStore_PlayerPrefs
    {
        // RVA: 0x3B2200. Same shape as the KeyValue version: assignment load (0/1), every
        // player's data, then calibration data.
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

        // RVA: 0x3B6D00. Imports every connected joystick's calibration map XML; counts successes.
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

        // RVA: 0x3B6580. Loads the joystick's maps for every player that has it, then its calibration.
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

        // RVA: 0x3B5350. Loads every InputBehavior XML of the player; returns how many imported.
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

        // RVA: 0x3B6AA0. Keyboard/mouse and joystick assignments from the saved data.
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

        // RVA: 0x3B66F0. Applies the saved hasKeyboard/hasMouse flags to each known player.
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

        // RVA: 0x3B75A0. Saves every player, calibration data and assignments, flushes PlayerPrefs.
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

        // RVA: 0x3B73C0. Writes every connected joystick's calibration map XML.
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

        // RVA: 0x3B90D0. Saves the joystick's maps for every player that has it, then its calibration.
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

        // RVA: 0x3B79A0. Snapshot of every player's controller assignment, stored in PlayerPrefs.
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

        // RVA: 0x3B32D0. The native output has AppendJoystickCalibrationMapKey inlined here.
        public string GetJoystickCalibrationMapPlayerPrefsKey(Joystick joystick)
        {
            this._sb.Length = 0;
            this._sb.Append(this.playerPrefsKeyPrefix);
            UserDataStore_PlayerPrefs.AppendJoystickCalibrationMapKey(this._sb, joystick);
            return this._sb.ToString();
        }

        // RVA: 0x3B2CD0. The enum is appended by name here (Enum.ToString),
        // unlike UserDataStore_KeyValue.GetJoystickCalibrationMapKey which appends its int value.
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

        // RVA: 0x3B9620. Match a saved joystick by its instance GUID.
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

        // RVA: 0x3B9620. Fallback match by hardware identifier; returns whether any matched.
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

        // RVA: 0x3B6A60. Loads input behaviors, keyboard/mouse maps, every joystick's maps, then
        // refreshes the layout manager; returns the sum of the imported/loaded counts.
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

        // RVA: 0x3B4E00. Loads one InputBehavior's XML from PlayerPrefs.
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

        // RVA: 0x3B8F90. Stores the joystick's calibration map XML in PlayerPrefs.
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

        // RVA: 0x3B9050. Stores the joystick's calibration map XML in PlayerPrefs.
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

        // RVA: 0x3B50A0. Reads one element-by-role map JSON from PlayerPrefs.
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

        // RVA: 0x3B1440. Adds the element map to the role-keyed map, creating the map entry
        // when the role is new. The out variable of TryGetValue was lost by the decompiler.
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

        // RVA: 0x3B83D0. Groups the map's element assignments by element role and stores each
        // role map as JSON in PlayerPrefs. Same recovered structure as the KeyValue version.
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

        public sealed partial class ControllerElementByRoleMap
        {
            // RVA: 0x3B6E80. Copies the element map's fields into a new Entry.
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

            public partial struct Entry
            {
                // RVA: 0x3A21C0. Builds an ElementAssignment for the target element.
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
            }
        }

        public sealed partial class _LoadJoystickAssignmentsDeferred_d__88
        {
            // RVA: 0x3AFB80. Yields one frame, then (only when ReInput is ready) loads and saves
            // the joystick assignments.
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
        }
    }
}
