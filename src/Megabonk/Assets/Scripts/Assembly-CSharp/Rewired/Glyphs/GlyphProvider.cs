using System.Text.RegularExpressions;
using TMPro;
using UnityEngine.UI;
using Assets.Scripts.UI;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5301

using Rewired;
using Rewired.Interfaces;
using Rewired.Utils;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Rewired.Glyphs
{

    public partial class GlyphProvider : MonoBehaviour, IGlyphProvider
    {
        public bool _prefetch; // 0x20
        public List<GlyphSetCollection> _glyphSetCollections; // 0x28
        [global::System.NonSerialized] public Dictionary<string, object> _glyphs; // 0x30
        [global::System.NonSerialized] public bool _initialized; // 0x38
        public bool prefetch
        {
            // RVA: 0x381590 VA: 0x180381590
            get
            {
                return this._prefetch;
            }
            // RVA: 0x3A32B0 VA: 0x1803A32B0
            set
            {
                this._prefetch = value;
                if (!(this.isActiveAndEnabled))
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                if (!ReInput.isReady)
                {
                    return;
                }
                ReInput.GlyphHelper glyphHelper1 = ReInput.glyphs;
                if (glyphHelper1 != null)
                {
                    IGlyphProvider glyphProvider1 = glyphHelper1.glyphProvider;
                    if (glyphProvider1 != this)
                    {
                        return;
                    }
                    ReInput.GlyphHelper glyphHelper2 = ReInput.glyphs;
                    if (glyphHelper2 != null)
                    {
                        glyphHelper2.prefetch = value;
                        return;
                    }
                }
                throw new NullReferenceException();
            }
        }
        public List<GlyphSetCollection> glyphSetCollections
        {
            // RVA: 0x375D50 VA: 0x180375D50
            get
            {
                return this._glyphSetCollections;
            }
            // RVA: 0x3A3190 VA: 0x1803A3190
            set
            {
                this._glyphSetCollections = value;
                bool flag1 = this.Initialize();
                if (!(this.isActiveAndEnabled))
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                if (!ReInput.isReady)
                {
                    return;
                }
                ReInput.GlyphHelper glyphHelper1 = ReInput.glyphs;
                if (glyphHelper1 != null)
                {
                    IGlyphProvider glyphProvider1 = glyphHelper1.glyphProvider;
                    if (glyphProvider1 != this)
                    {
                        return;
                    }
                    ReInput.GlyphHelper glyphHelper2 = ReInput.glyphs;
                    if (glyphHelper2 != null)
                    {
                        glyphHelper2.Reload(); return;
                    }
                }
                throw new NullReferenceException();
            }
        }
        public Dictionary<string, object> glyphs
        {
            // RVA: 0x3A0E60 VA: 0x1803A0E60
            get
            {
                return this._glyphs;
            }
        }
        // RVA: 0x3A2D20 VA: 0x1803A2D20 Slot: 5
        public virtual void OnEnable()
        {
            if (!(this._initialized))
            {
                bool flag2 = this.Initialize();
            }
            this.TrySetGlyphProvider();
        }
        // RVA: 0x3A2BD0 VA: 0x1803A2BD0 Slot: 6
        public virtual void OnDisable()
        {
            unsafe
            {
                RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                if (!ReInput.isReady)
                {
                    Action action1 = null;
                    if (this != null)
                    {
                        action1 = this.TrySetGlyphProvider;
                        ReInput.InitializedEvent -= action1; return;
                    }
                }
                else
                {
                    ReInput.GlyphHelper glyphHelper1 = ReInput.glyphs;
                    if (glyphHelper1 != null)
                    {
                        IGlyphProvider glyphProvider1 = glyphHelper1.glyphProvider;
                        if (glyphProvider1 != this)
                        {
                            Action action2 = null;
                            if (this != null)
                            {
                                action2 = this.TrySetGlyphProvider;
                                ReInput.InitializedEvent -= action2; return;
                            }
                        }
                        else
                        {
                            ReInput.GlyphHelper glyphHelper2 = ReInput.glyphs;
                            if (glyphHelper2 != null)
                            {
                                glyphHelper2.glyphProvider = null;
                                Action action3 = null;
                                if (this != null)
                                {
                                    action3 = this.TrySetGlyphProvider;
                                    ReInput.InitializedEvent -= action3; return;
                                }
                            }
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
        public virtual void Update()
        {
        }
        // RVA: 0x3A2F00 VA: 0x1803A2F00 Slot: 8
        public virtual void TrySetGlyphProvider()
        {
            unsafe
            {
                Action action1 = null;
                if (this != null)
                {
                    action1 = this.TrySetGlyphProvider;
                    RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                    ReInput.InitializedEvent -= action1;
                    Action action2 = new Action(this.TrySetGlyphProvider);
                    ReInput.InitializedEvent += action2;
                    if (!ReInput.isReady)
                    {
                        return;
                    }
                    ReInput.GlyphHelper glyphHelper1 = ReInput.glyphs;
                    if (glyphHelper1 != null)
                    {
                        IGlyphProvider glyphProvider1 = glyphHelper1.glyphProvider;
                        RuntimeHelpers.RunClassConstructor(typeof(UnityTools).TypeHandle);
                        if (!(UnityTools.IsNullOrDestroyed<IGlyphProvider>(glyphProvider1)))
                        {
                            RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                            Debug.LogWarning("Rewired: A glyph provider is already set. Only one glyph provider can exist at a time."); return;
                        }
                        else
                        {
                            ReInput.GlyphHelper glyphHelper2 = ReInput.glyphs;
                            if (glyphHelper2 != null)
                            {
                                glyphHelper2.glyphProvider = this;
                                ReInput.GlyphHelper glyphHelper3 = ReInput.glyphs;
                                if (glyphHelper3 != null)
                                {
                                    bool flag2 = this._prefetch;
                                    glyphHelper3.prefetch = flag2;
                                    return;
                                }
                            }
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x3A26D0 VA: 0x1803A26D0 Slot: 9
        public virtual bool Initialize()
        {
            this._initialized = false;
            this._glyphs.Clear();
            foreach (GlyphSetCollection collection in this._glyphSetCollections)
            {
                if (collection == null) continue;
                foreach (GlyphSet set in collection.IterateSetsRecursively())
                {
                    if (set == null || set._baseKeys == null) continue;
                    foreach (string baseKey in set._baseKeys)
                    {
                        if (string.IsNullOrEmpty(baseKey)) continue;
                        int count = set.glyphCount;
                        for (int i = 0; i < count; i++)
                        {
                            GlyphSet.EntryBase entry = set.GetEntry(i);
                            if (entry == null || string.IsNullOrEmpty(entry._key)) continue;
                            object value = entry.GetValue();
                            if (value == null) continue;
                            string key = baseKey + "/" + entry._key;
                            if (this._glyphs.ContainsKey(key)) Debug.LogError("Rewired: Duplicate glyph key found: " + key);
                            else this._glyphs.Add(key, value);
                        }
                    }
                }
            }
            this._initialized = true;
            return true;
        }
        // RVA: 0x3A2D60 VA: 0x1803A2D60
        public void Reload()
        {
            bool flag1 = this.Initialize();
            if (!(this.isActiveAndEnabled))
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
            if (!ReInput.isReady)
            {
                return;
            }
            ReInput.GlyphHelper glyphHelper1 = ReInput.glyphs;
            if (glyphHelper1 != null)
            {
                IGlyphProvider glyphProvider1 = glyphHelper1.glyphProvider;
                if (glyphProvider1 != this)
                {
                    return;
                }
                ReInput.GlyphHelper glyphHelper2 = ReInput.glyphs;
                if (glyphHelper2 != null)
                {
                    glyphHelper2.Reload(); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3A2E70 VA: 0x1803A2E70 Slot: 4
        bool IGlyphProvider.TryGetGlyph(string key, out object result)
        {
            if (!this._initialized)
            {
                result = null;
                return false;
            }
            if (this._glyphs == null)
            {
                throw new NullReferenceException();
            }
            return this._glyphs.TryGetValue(key, out result);
        }
        // RVA: 0x3A3110 VA: 0x1803A3110
        public GlyphProvider() : base()
        {
            Dictionary<string, object> dictionary21 = new Dictionary<string, object>();
            this._glyphs = dictionary21;
            {} return;
        }
    }
}
