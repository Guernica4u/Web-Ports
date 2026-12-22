using System.Collections;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5251

using Rewired;
using Rewired.Utils.Libraries.CLZF2;
using Rewired.Utils.Libraries.TinyJson;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Rewired.Data
{

    public partial class UserDataStore_File : UserDataStore_KeyValue
    {
        public static string thisScriptName; // static @0x0
        public const string logPrefix = "Rewired: ";
        public const string defaultExtensionText = ".json";
        public const string defaultExtensionBinary = ".bin";
        public const string defaultFileName = "RewiredSaveData.json";
        public string _fileName; // 0x58
        public UserDataStore_File.DataFormat _dataFormat; // 0x60
        [global::System.NonSerialized] public string __directory; // 0x68
        [global::System.NonSerialized] public UserDataStore_File.DataStore _dataStore; // 0x70
        [global::System.NonSerialized] public UserDataStore_File.IDataHandler __dataHandler; // 0x78
        [global::System.NonSerialized] public bool _initialized; // 0x80
        public string directory
        {
            // RVA: 0x394A70 VA: 0x180394A70
            get
            {
                if (string.IsNullOrEmpty(this.__directory))
                {
                    RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
                    string text1 = Application.persistentDataPath;
                    this.__directory = text1;
                    return text1;
                }
                return this.__directory;
            }
            // RVA: 0x394B50 VA: 0x180394B50
            set
            {
                this.__directory = value;
                if (!this._initialized)
                {
                    return;
                }
                this.OnDataSourceChanged(); return;
            }
        }
        public string fileName
        {
            // RVA: 0x381660 VA: 0x180381660
            get
            {
                return this._fileName;
            }
            // RVA: 0x394B90 VA: 0x180394B90
            set
            {
                this._fileName = value;
                if (!this._initialized)
                {
                    return;
                }
                this.OnDataSourceChanged(); return;
            }
        }
        public UserDataStore_File.DataFormat dataFormat
        {
            // RVA: 0x394720 VA: 0x180394720
            get
            {
                return this._dataFormat;
            }
            // RVA: 0x394AF0 VA: 0x180394AF0
            set
            {
                bool flag1 = this._initialized;
                this._dataFormat = value;
                if (!flag1)
                {
                    return;
                }
                this.OnDataSourceChanged(); return;
            }
        }
        public UserDataStore_File.IDataHandler dataHandler
        {
            // RVA: 0x3948A0 VA: 0x1803948A0
            get
            {
                if (this.__dataHandler == null)
                {
                    Func<UserDataStore_File.DataFormat> func11 = new Func<UserDataStore_File.DataFormat>(this._get_dataHandler_b__17_0);
                    UserDataStore_File.CLZF2 clzf21 = new UserDataStore_File.CLZF2();
                    Rewired.Utils.Libraries.CLZF2.CLZF2 clzf22 = new Rewired.Utils.Libraries.CLZF2.CLZF2();
                    clzf21._cLZF2 = clzf22;
                    UserDataStore_File.LocalFileDataHandler localFileDataHandler1 = (global::Rewired.Data.UserDataStore_File.LocalFileDataHandler)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::Rewired.Data.UserDataStore_File.LocalFileDataHandler));
                    if (func11 == null)
                    {
                        ArgumentNullException argumentNullException1 = new ArgumentNullException("dataFormatDelegate");
                        throw argumentNullException1;
                    }
                    localFileDataHandler1._dataFormatDelegate = func11;
                    localFileDataHandler1._codec = clzf21;
                    this.__dataHandler = localFileDataHandler1;
                    return localFileDataHandler1;
                }
                return this.__dataHandler;
            }
            // RVA: 0x394B10 VA: 0x180394B10
            set
            {
                this.__dataHandler = value;
                if (!this._initialized)
                {
                    return;
                }
                this.OnDataSourceChanged(); return;
            }
        }
        public override UserDataStore_KeyValue.IDataStore dataStore
        {
            // RVA: 0x394A60 VA: 0x180394A60
            get
            {
                return this._dataStore;
            }
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 35
        public virtual void SetInitialValues()
        {
        }
        // RVA: 0x394660 VA: 0x180394660 Slot: 28
        protected override void OnInitialize()
        {
            this.SetInitialValues();
            this._initialized = true;
            this.OnDataSourceChanged();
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
        // RVA: 0x394320 VA: 0x180394320
        public void OnDataSourceChanged()
        {
            UserDataStore_File.IDataHandler dataHandler1;
            string text1 = string.IsNullOrEmpty(this._fileName) ? "RewiredSaveData.json" : this._fileName;
            string text2 = this.directory;
            if (this.__dataHandler == null)
            {
                Func<UserDataStore_File.DataFormat> func11 = new Func<UserDataStore_File.DataFormat>(this._get_dataHandler_b__17_0);
                UserDataStore_File.CLZF2 clzf21 = new UserDataStore_File.CLZF2();
                Rewired.Utils.Libraries.CLZF2.CLZF2 clzf22 = new Rewired.Utils.Libraries.CLZF2.CLZF2();
                clzf21._cLZF2 = clzf22;
                UserDataStore_File.LocalFileDataHandler localFileDataHandler1 = (global::Rewired.Data.UserDataStore_File.LocalFileDataHandler)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::Rewired.Data.UserDataStore_File.LocalFileDataHandler));
                if (func11 == null)
                {
                    ArgumentNullException argumentNullException1 = new ArgumentNullException("dataFormatDelegate");
                    throw argumentNullException1;
                }
                localFileDataHandler1._dataFormatDelegate = func11;
                localFileDataHandler1._codec = clzf21;
                this.__dataHandler = localFileDataHandler1;
                dataHandler1 = localFileDataHandler1;
            }
            else
            {
                dataHandler1 = this.__dataHandler;
            }
            UserDataStore_File.DataStore dataStore1 = (global::Rewired.Data.UserDataStore_File.DataStore)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::Rewired.Data.UserDataStore_File.DataStore));
            RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
            string text3 = Path.Combine(text2, text1);
            dataStore1._absFilePath = text3;
            if (dataHandler1 == null)
            {
                ArgumentNullException argumentNullException2 = new ArgumentNullException("dataHandler");
                throw argumentNullException2;
            }
            dataStore1._dataHandler = dataHandler1;
            Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
            dataStore1._data = dictionary21;
            bool flag2 = dataStore1.Load();
            this._dataStore = dataStore1;
        }
        // RVA: 0x3947D0 VA: 0x1803947D0
        public UserDataStore_File() : base()
        {
            this._fileName = "RewiredSaveData.json";
            RuntimeHelpers.RunClassConstructor(typeof(UserDataStore_KeyValue).TypeHandle);
            this._isEnabled = true;
            this._loadDataOnStart = true;
            this._loadJoystickAssignments = true;
            this._loadKeyboardAssignments = true;
            this._loadMouseAssignments = true;
            this._allowImpreciseJoystickAssignmentMatching = true;
            StringBuilder stringBuilder1 = new StringBuilder();
            this._sb = stringBuilder1;
        }
        // RVA: 0x394730 VA: 0x180394730
        static UserDataStore_File()
        {
            RuntimeHelpers.RunClassConstructor(typeof(Type).TypeHandle);
            Type type1 = Type.GetTypeFromHandle(typeof(UserDataStore_File).TypeHandle);
            if (type1 == null)
            {
                throw new NullReferenceException();
            }
            string text1 = type1.Name;
            UserDataStore_File.thisScriptName = text1;
        }
        // RVA: 0x394720 VA: 0x180394720
        public UserDataStore_File.DataFormat _get_dataHandler_b__17_0()
        {
            return this._dataFormat;
        }

        public sealed partial class DataStore : UserDataStore_KeyValue.IDataStore
        {
            [global::System.NonSerialized] public Dictionary<string, object> _data; // 0x10
            [global::System.NonSerialized] public string _absFilePath; // 0x18
            [global::System.NonSerialized] public UserDataStore_File.IDataHandler _dataHandler; // 0x20
            // RVA: 0x3839E0 VA: 0x1803839E0
            public DataStore(string fileName, string absDirectory, UserDataStore_File.IDataHandler dataHandler) : base()
            {
                RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
                string text1 = Path.Combine(absDirectory, fileName);
                this._absFilePath = text1;
                if (dataHandler == null)
                {
                    ArgumentNullException argumentNullException1 = new ArgumentNullException("dataHandler");
                    throw argumentNullException1;
                }
                this._dataHandler = dataHandler;
                Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
                this._data = dictionary21;
                this.Load(); return;
            }
            // RVA: 0x383940 VA: 0x180383940 Slot: 7
            public bool TryGetValue(string key, out object value)
            {
                if (string.IsNullOrEmpty(key))
                {
                    value = null;
                    return false;
                }
                if (this._data == null)
                {
                    throw new NullReferenceException();
                }
                return this._data.TryGetValue(key, out value);
            }
            // RVA: 0x3838B0 VA: 0x1803838B0 Slot: 8
            public bool SetValue(string key, object value)
            {
                if (string.IsNullOrEmpty(key))
                {
                    return false;
                }
                if (this._data == null)
                {
                    throw new NullReferenceException();
                }
                this._data[key] = value;
                return true;
            }
            // RVA: 0x3837A0 VA: 0x1803837A0 Slot: 4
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
            // RVA: 0x3835F0 VA: 0x1803835F0 Slot: 5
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
            // RVA: 0x3834C0 VA: 0x1803834C0 Slot: 6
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

        public sealed partial class LocalFileDataHandler : UserDataStore_File.IDataHandler
        {
            [global::System.NonSerialized] public Func<UserDataStore_File.DataFormat> _dataFormatDelegate; // 0x10
            [global::System.NonSerialized] public UserDataStore_File.Codec _codec; // 0x18
            // RVA: 0x38B330 VA: 0x18038B330
            public LocalFileDataHandler(Func<UserDataStore_File.DataFormat> dataFormatDelegate, UserDataStore_File.Codec codec) : base()
            {
                if (dataFormatDelegate == null)
                {
                    ArgumentNullException argumentNullException1 = new ArgumentNullException("dataFormatDelegate");
                    throw argumentNullException1;
                }
                this._dataFormatDelegate = dataFormatDelegate;
                UserDataStore_File.Codec obj6;
                if (codec != null)
                {
                    obj6 = codec;
                }
                else
                {
                    UserDataStore_File.UTF8Text utf8Text1 = new UserDataStore_File.UTF8Text();
                    obj6 = utf8Text1;
                }
                this._codec = obj6;
            }
            // RVA: 0x38B050 VA: 0x18038B050 Slot: 4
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
            // RVA: 0x38B1C0 VA: 0x18038B1C0 Slot: 5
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
            // RVA: 0x38AFE0 VA: 0x18038AFE0 Slot: 6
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

        public abstract partial class Codec
        {
            public abstract byte[] Encode(string string_);
            public abstract string Decode(byte[] data);
            // RVA: 0x34A570 VA: 0x18034A570
            public Codec() : base()
            {
            }
        }

        public sealed partial class UTF8Text : UserDataStore_File.Codec
        {
            // RVA: 0x393800 VA: 0x180393800 Slot: 4
            public override byte[] Encode(string string_)
            {
                Encoding encoding1 = Encoding.UTF8;
                if (encoding1 == null)
                {
                    throw new NullReferenceException();
                }
                byte[] byteArray1 = encoding1.GetBytes(string_);
                return byteArray1;
            }
            // RVA: 0x3937C0 VA: 0x1803937C0 Slot: 5
            public override string Decode(byte[] data)
            {
                Encoding encoding1 = Encoding.UTF8;
                if (encoding1 == null)
                {
                    throw new NullReferenceException();
                }
                string text1 = encoding1.GetString(data);
                return text1;
            }
            // RVA: 0x34A570 VA: 0x18034A570
            public UTF8Text() : base()
            {
            }
        }

        public sealed partial class CLZF2 : UserDataStore_File.Codec
        {
            [global::System.NonSerialized] public Rewired.Utils.Libraries.CLZF2.CLZF2 _cLZF2; // 0x10
            // RVA: 0x37F900 VA: 0x18037F900
            public CLZF2() : base()
            {
                Rewired.Utils.Libraries.CLZF2.CLZF2 clzf21 = new Rewired.Utils.Libraries.CLZF2.CLZF2();
                this._cLZF2 = clzf21;
            }
            // RVA: 0x37F8A0 VA: 0x18037F8A0 Slot: 4
            public override byte[] Encode(string string_)
            {
                Rewired.Utils.Libraries.CLZF2.CLZF2 clzf21 = this._cLZF2;
                Encoding encoding1 = Encoding.UTF8;
                if (encoding1 != null)
                {
                    byte[] byteArray1 = encoding1.GetBytes(string_);
                    if (clzf21 != null)
                    {
                        return clzf21.Compress(byteArray1); /* tail */
                    }
                }
                throw new NullReferenceException();
            }
            // RVA: 0x37F830 VA: 0x18037F830 Slot: 5
            public override string Decode(byte[] data)
            {
                Encoding encoding1 = Encoding.UTF8;
                if (this._cLZF2 == null)
                {
                    Rewired.Utils.Libraries.CLZF2.CLZF2 clzf21 = this._cLZF2;
                }
                else
                {
                    byte[] byteArray1 = this._cLZF2.Decompress(data);
                    if (encoding1 != null)
                    {
                        string text1 = encoding1.GetString(byteArray1);
                        return text1;
                    }
                }
                throw new NullReferenceException();
            }
        }

        public partial interface IDataHandler
        {
            bool Load(string absoluteFilePath, out string data);
            bool Save(string absoluteFilePath, string data);
            bool Clear(string absoluteFilePath);
        }

        public enum DataFormat
        {
            Text = 0,
            Binary = 1,
        }
    }
}
