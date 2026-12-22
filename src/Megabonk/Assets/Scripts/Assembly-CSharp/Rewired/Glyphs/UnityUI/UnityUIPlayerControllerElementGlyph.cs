// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5316

using Rewired;
using Rewired.Glyphs;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Rewired.Glyphs.UnityUI
{

    public partial class UnityUIPlayerControllerElementGlyph : UnityUIPlayerControllerElementGlyphBase
    {
        public int _playerId; // 0x88
        public string _actionName; // 0x90
        [global::System.NonSerialized] public int _actionId = -1; // 0x98
        [global::System.NonSerialized] public bool _actionIdCached; // 0x9c
        public override int playerId
        {
            // RVA: 0x3CD8A0 VA: 0x1803CD8A0
            get
            {
                return this._playerId;
            }
            // RVA: 0x3CDA30 VA: 0x1803CDA30
            set
            {
                this._playerId = value;
            }
        }
        public override int actionId
        {
            // RVA: 0x3CD850 VA: 0x1803CD850
            get
            {
                if (this._actionIdCached)
                {
                    int num1 = this._actionId;
                    return num1;
                }
                this.CacheActionId();
                int num2 = this._actionId;
                return num2;
            }
            // RVA: 0x3CD8B0 VA: 0x1803CD8B0
            set
            {
                int num1 = value;
                RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                if (!ReInput.isReady)
                {
                    return;
                }
                ReInput.MappingHelper mappingHelper1 = ReInput.mapping;
                if (mappingHelper1 == null)
                {
                    throw new NullReferenceException();
                }
                InputAction inputAction1 = mappingHelper1.GetAction(value);
                if (inputAction1 == null)
                {
                    string text1 = num1.ToString();
                    string text2 = string.Concat("Invalid Action id: ", text1);
                    RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                    Debug.LogError(text2);
                    return;
                }
                this._actionName = inputAction1.name;
                this.CacheActionId();
            }
        }
        public string actionName
        {
            // RVA: 0x3CD890 VA: 0x1803CD890
            get
            {
                return this._actionName;
            }
            // RVA: 0x3CDA00 VA: 0x1803CDA00
            set
            {
                this._actionName = value;
                this.CacheActionId(); return;
            }
        }
        // RVA: 0x3CD630 VA: 0x1803CD630
        public void CacheActionId()
        {
            RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
            if (!ReInput.isReady)
            {
                return;
            }
            ReInput.MappingHelper mappingHelper1 = ReInput.mapping;
            if (mappingHelper1 == null)
            {
                throw new NullReferenceException();
            }
            InputAction inputAction1 = mappingHelper1.GetAction(this._actionName);
            if (inputAction1 == null)
            {
                this._actionId = -1;
                this._actionIdCached = true;
                return;
            }
            int num1 = inputAction1.id;
            this._actionId = num1;
            this._actionIdCached = true;
        }
        // RVA: 0x3CD720 VA: 0x1803CD720
        public UnityUIPlayerControllerElementGlyph() : base()
        {
            List<ActionElementMap> list11 = new List<ActionElementMap>();
            this._tempAems = list11;
            List<ActionElementMap> list12 = new List<ActionElementMap>();
            this._tempCombinedElementAems = list12;
            List<ControllerElementGlyphBase.GlyphOrTextObject> list13 = new List<ControllerElementGlyphBase.GlyphOrTextObject>();
            this._group1Objects = list13;
            List<ControllerElementGlyphBase.GlyphOrTextObject> list14 = new List<ControllerElementGlyphBase.GlyphOrTextObject>();
            this._group2Objects = list14;
        }
    }
}
