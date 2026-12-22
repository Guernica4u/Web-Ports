using System;
using System.Runtime.CompilerServices;
using Rewired;
using Rewired.Utils.Libraries.TinyJson;
using UnityEngine;

// Raw-native sweep: the members whose recovered bodies still contained an unresolved native
// access (work/report/unresolved-native.txt) after the portfix raw-field pass. Every body below
// was re-read from the x64 disassembly with tools/disasm.py:
//   sub_180002470(slot, type, obj)      = il2cpp interface call, slot of `type`
//   sub_1800031a0(slot, type, obj, a0, a1) = il2cpp interface call with one argument in r9 and
//                                        the second one on the stack ([rsp+20])
//   sub_1817b2820(obj)                 = Rewired.Utils.Libraries.TinyJson.JsonWriter.ToJson(obj)
//                                        (the shared body's owners are JsonWriter.ToJson and
//                                        SerializedObject.ToJsonString; the argument here is the
//                                        role map, not a SerializedObject)
// IDataStore's slots are 0 Save(), 1 Load(), 2 Clear(), 3 TryGetValue(string, out object),
// 4 SetValue(string, object) - see the interface in Rewired/Data/UserDataStore_KeyValue.cs.
// The decompiler dropped the second argument of SetValue at every call site; the native code
// keeps the key in r9 and the JSON string in [rsp+20].
namespace Rewired.Data
{
    public partial class UserDataStore_KeyValue
    {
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

        public partial class ControllerElementByRoleMap
        {
            // RVA: 0x39F9E0 VA: 0x18039F9E0
            public string ToJson()
            {
                return JsonWriter.ToJson(this);
            }
        }
    }

    public partial class UserDataStore_PlayerPrefs
    {
        public partial class ControllerElementByRoleMap
        {
            // RVA: 0x39F9E0 VA: 0x18039F9E0
            public string ToJson()
            {
                return JsonWriter.ToJson(this);
            }
        }
    }
}
