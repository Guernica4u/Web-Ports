using System.Collections;
using System.Reflection;
using System.Text;
using Rewired;
using TMPro;
using UnityEngine.TextCore;
using UnityEngine.UI;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5288

using Rewired.Utils.Libraries.TinyJson;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

namespace Rewired.Localization
{

    public partial class LocalizedStringProvider : LocalizedStringProviderBase
    {
        public TextAsset _localizedStringsFile; // 0x28
        [global::System.NonSerialized] public Dictionary<string, string> _dictionary; // 0x30
        [global::System.NonSerialized] public bool _initialized; // 0x38
        public virtual Dictionary<string, string> dictionary
        {
            // RVA: 0x3A0E60 VA: 0x1803A0E60
            get
            {
                return this._dictionary;
            }
            // RVA: 0x3A5070 VA: 0x1803A5070
            set
            {
                this._dictionary = value;
            }
        }
        public virtual TextAsset localizedStringsFile
        {
            // RVA: 0x375D50 VA: 0x180375D50
            get
            {
                return this._localizedStringsFile;
            }
            // RVA: 0x3A5080 VA: 0x1803A5080
            set
            {
                this._localizedStringsFile = value;
                this.Reload();
            }
        }
        public override bool initialized
        {
            // RVA: 0x3A5060 VA: 0x1803A5060
            get
            {
                return this._initialized;
            }
        }
        // RVA: 0x3A4DD0 VA: 0x1803A4DD0 Slot: 12
        public override bool Initialize()
        {
            bool flag1 = this.TryLoadLocalizedStringData();
            this._initialized = flag1;
            return flag1;
        }
        // RVA: 0x3A4E90 VA: 0x1803A4E90 Slot: 19
        public virtual bool TryLoadLocalizedStringData()
        {
            this._dictionary.Clear();
            if (this._localizedStringsFile != null)
            {
                try
                {
                    this._dictionary = JsonParser.FromJson<Dictionary<string, string>>(this._localizedStringsFile.text);
                }
                catch (Exception ex)
                {
                    Debug.LogError(ex);
                }
            }
            return this._dictionary.Count > 0;
        }
        // RVA: 0x3A4E00 VA: 0x1803A4E00 Slot: 14
        public override bool TryGetLocalizedString(string key, out string result)
        {
            if (!this._initialized)
            {
                result = null;
                return false;
            }
            if (this._dictionary == null)
            {
                throw new NullReferenceException();
            }
            return this._dictionary.TryGetValue(key, out result);
        }
        // RVA: 0x3A4FE0 VA: 0x1803A4FE0
        public LocalizedStringProvider() : base()
        {
            Dictionary<string, string> dictionary21 = new Dictionary<string, string>();
            this._dictionary = dictionary21;
            {} return;
        }
    }
}
