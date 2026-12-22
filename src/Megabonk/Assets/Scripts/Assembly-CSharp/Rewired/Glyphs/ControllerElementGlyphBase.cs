using System.Collections;
using System.Reflection;
using System.Text;
using Rewired.Utils.Libraries.TinyJson;
using TMPro;
using UnityEngine.TextCore;
using UnityEngine.UI;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5293

using Rewired;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

namespace Rewired.Glyphs
{

    public abstract partial class ControllerElementGlyphBase : MonoBehaviour
    {
        public GameObject _glyphOrTextPrefab; // 0x20
        public ControllerElementGlyphBase.AllowedTypes _allowedTypes; // 0x28
        [global::System.NonSerialized] public List<ControllerElementGlyphBase.GlyphOrTextObject> _entries; // 0x30
        [global::System.NonSerialized] public List<object> _tempGlyphs; // 0x38
        [global::System.NonSerialized] public GameObject _lastGlyphOrTextPrefab; // 0x40
        public virtual GameObject glyphOrTextPrefab
        {
            // RVA: 0x3A0E70 VA: 0x1803A0E70
            get
            {
                return this._glyphOrTextPrefab;
            }
            // RVA: 0x3A0E80 VA: 0x1803A0E80
            set
            {
                this._glyphOrTextPrefab = value;
                this.RequireRebuild();
            }
        }
        public virtual ControllerElementGlyphBase.AllowedTypes allowedTypes
        {
            // RVA: 0x39D2F0 VA: 0x18039D2F0
            get
            {
                return this._allowedTypes;
            }
            // RVA: 0x39D740 VA: 0x18039D740
            set
            {
                this._allowedTypes = value;
            }
        }
        public List<ControllerElementGlyphBase.GlyphOrTextObject> entries
        {
            // RVA: 0x3A0E60 VA: 0x1803A0E60
            get
            {
                return this._entries;
            }
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 8
        public virtual void Awake()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 9
        public virtual void Start()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 10
        public virtual void OnDestroy()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 11
        public virtual void OnEnable()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 12
        public virtual void OnDisable()
        {
        }
        // RVA: 0x3A0C70 VA: 0x1803A0C70 Slot: 13
        public virtual void Update()
        {
            RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
            if (!ReInput.isReady)
            {
                return;
            }
            GameObject gameObject1 = this._lastGlyphOrTextPrefab;
            GameObject gameObject2 = this.GetGlyphOrTextPrefabOrDefault();
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(gameObject1 != gameObject2))
            {
                return;
            }
            GameObject gameObject3 = this.GetGlyphOrTextPrefabOrDefault();
            this._lastGlyphOrTextPrefab = gameObject3;
            this.RequireRebuild();
        }
        // RVA: 0x3A0750 VA: 0x1803A0750 Slot: 14
        public virtual void RequireRebuild()
        {
            this.ClearObjects();
        }
        // RVA: 0x39FEF0 VA: 0x18039FEF0 Slot: 15
        public virtual void ClearObjects()
        {
            object obj4;
            if (this._entries != null)
            {
                goto L_18039ffeb;
            }
            object obj3 = this._entries;
            L_18039ffea:
            throw new NullReferenceException();
            L_18039ffeb:
            int num1 = 0;
            while (true)
            {
                if (num1 >= global::WebPort.Raw.L(this._entries)._size)
                {
                    goto L_18039ffa6;
                }
                if (this._entries == null)
                {
                    obj3 = this._entries;
                    obj4 = this._entries;
                    break;
                }
                ControllerElementGlyphBase.GlyphOrTextObject glyphOrTextObject1 = this._entries[num1];
                if (glyphOrTextObject1 != null)
                {
                    if (this._entries == null)
                    {
                        obj4 = this._entries;
                        break;
                    }
                    ControllerElementGlyphBase.GlyphOrTextObject glyphOrTextObject2 = this._entries[num1];
                    if (glyphOrTextObject2 == null)
                    {
                        break;
                    }
                    glyphOrTextObject2.Destroy();
                }
                if (this._entries == null)
                {
                    obj3 = this._entries;
                    break;
                }
                num1 += 1;
            }
            throw new NullReferenceException();
            L_18039ffa6:
            if (this._entries == null)
            {
                throw new NullReferenceException();
            }
            int num2 = global::WebPort.Raw.L(this._entries)._size;
            global::WebPort.Raw.L(this._entries)._version += 1;
            global::WebPort.Raw.L(this._entries)._size = 0;
            if (num2 <= 0)
            {
                List<ControllerElementGlyphBase.GlyphOrTextObject> list11 = this._entries;
            }
            else
            {
                Array.Clear(global::WebPort.Raw.L(this._entries)._items, 0, num2);
            }
            this.Hide();
        }
        // RVA: 0x3A0490 VA: 0x1803A0490 Slot: 16
        public virtual void EvaluateObjectVisibility()
        {
            object obj3;
            if (this._entries == null)
            {
                obj3 = this._entries;
            }
            else
            {
                int num1 = 0;
                while (true)
                {
                    object obj4;
                    if (num1 >= global::WebPort.Raw.L(this._entries)._size)
                    {
                        return;
                    }
                    if (this._entries == null)
                    {
                        obj3 = this._entries;
                        obj4 = this._entries;
                        break;
                    }
                    ControllerElementGlyphBase.GlyphOrTextObject glyphOrTextObject1 = this._entries[num1];
                    if (glyphOrTextObject1 != null)
                    {
                        if (this._entries == null)
                        {
                            obj4 = this._entries;
                            break;
                        }
                        ControllerElementGlyphBase.GlyphOrTextObject glyphOrTextObject2 = this._entries[num1];
                        if (glyphOrTextObject2 == null)
                        {
                            break;
                        }
                        glyphOrTextObject2.HideIfIdle();
                    }
                    if (this._entries == null)
                    {
                        obj3 = this._entries;
                        break;
                    }
                    num1 += 1;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3A0550 VA: 0x1803A0550 Slot: 17
        public virtual void EvaluateObjectVisibility(Transform transform)
        {
            this.EvaluateObjectVisibility(transform, this._entries);
        }
        // RVA: 0x3A0340 VA: 0x1803A0340 Slot: 18
        public virtual void EvaluateObjectVisibility(Transform transform, List<ControllerElementGlyphBase.GlyphOrTextObject> entries)
        {
            if (transform == this.transform) return;
            if (entries == null) throw new NullReferenceException();
            bool anyVisible = false;
            for (int i = 0; i < entries.Count; i++)
            {
                ControllerElementGlyphBase.GlyphOrTextObject entry = entries[i];
                if (entry == null) throw new NullReferenceException();
                if (entry.isVisible) anyVisible = true;
            }
            if (transform.gameObject.activeSelf == anyVisible) return;
            transform.gameObject.SetActive(anyVisible);
        }
        // RVA: 0x3A0770 VA: 0x1803A0770 Slot: 19
        public virtual int ShowGlyphsOrText(ActionElementMap actionElementMap, Transform parent, List<ControllerElementGlyphBase.GlyphOrTextObject> entries)
        {
            if (this._tempGlyphs != null)
            {
                goto L_1803a09ff;
            }
            object obj7 = this._tempGlyphs;
            L_1803a09fe:
            throw new NullReferenceException();
            L_1803a09ff:
            int num1 = global::WebPort.Raw.L(this._tempGlyphs)._size;
            global::WebPort.Raw.L(this._tempGlyphs)._version += 1;
            global::WebPort.Raw.L(this._tempGlyphs)._size = 0;
            if (num1 <= 0)
            {
                List<object> list11 = this._tempGlyphs;
            }
            else
            {
                Array.Clear(global::WebPort.Raw.L(this._tempGlyphs)._items, 0, num1);
            }
            if (this.IsAllowed(ControllerElementGlyphBase.AllowedTypes.Glyphs))
            {
                goto L_1803a0a01;
            }
            L_1803a0962:
            if (this.IsAllowed(ControllerElementGlyphBase.AllowedTypes.Text))
            {
                goto L_1803a0a03;
            }
            int num2 = 0;
            L_1803a0948:
            int num3 = num2;
            return num2;
            L_1803a0a03:
            if (actionElementMap == null)
            {
                num2 = 0;
                goto L_1803a0948;
            }
            if (this.CreateObjectsAsNeeded(parent, entries, 1))
            {
                if (entries == null)
                {
                    throw new NullReferenceException();
                }
                ControllerElementGlyphBase.GlyphOrTextObject glyphOrTextObject1 = entries[0];
                string text1 = actionElementMap.elementIdentifierName;
                if (glyphOrTextObject1 == null)
                {
                    throw new NullReferenceException();
                }
                glyphOrTextObject1.ShowText(text1);
                num2 = 1;
                goto L_1803a0948;
            }
            goto L_1803a0a02;
            L_1803a0a01:
            if (actionElementMap == null)
            {
                goto L_1803a0962;
            }
            List<object> list12 = this._tempGlyphs;
            bool flag4 = actionElementMap.hasModifiers;
            int num4;
            if (!flag4)
            {
                num4 = 1;
            }
            else
            {
                int num5 = (unchecked((int)(actionElementMap.modifierKey1)) != 0 ? 1 : 0) + 1;
                int num6 = ((actionElementMap.modifierKey2 == ModifierKey.None) ? num5 : (((unchecked((int)(actionElementMap.modifierKey1)) != 0 ? 1 : 0) + 1) + 0x1));
                num4 = ((actionElementMap.modifierKey3 == ModifierKey.None) ? num6 : (((actionElementMap.modifierKey2 == ModifierKey.None) ? num5 : (((unchecked((int)(actionElementMap.modifierKey1)) != 0 ? 1 : 0) + 1) + 0x1)) + 0x1));
            }
            int num7 = actionElementMap.elementIdentifierGlyphCount;
            if (num7 != num4)
            {
                goto L_1803a0962;
            }
            int num8 = actionElementMap.GetElementIdentifierGlyphs(list12);
            if (this._tempGlyphs == null)
            {
                throw new NullReferenceException();
            }
            int num9 = global::WebPort.Raw.L(this._tempGlyphs)._size;
            if (this.CreateObjectsAsNeeded(parent, entries, num9))
            {
                object obj13;
                if (this._tempGlyphs == null)
                {
                    throw new NullReferenceException();
                }
                List<object> list13 = this._tempGlyphs;
                int num10 = 0;
                while (true)
                {
                    if (num10 >= global::WebPort.Raw.L(list13)._size)
                    {
                        goto L_1803a0938;
                    }
                    if (entries == null)
                    {
                        break;
                    }
                    ControllerElementGlyphBase.GlyphOrTextObject glyphOrTextObject2 = entries[num10];
                    if (this._tempGlyphs == null)
                    {
                        obj7 = this._tempGlyphs;
                        break;
                    }
                    object obj16 = this._tempGlyphs[num10];
                    if (glyphOrTextObject2 == null)
                    {
                        break;
                    }
                    glyphOrTextObject2.ShowGlyph(obj16);
                    if (this._tempGlyphs == null)
                    {
                        obj13 = this._tempGlyphs;
                        break;
                    }
                    list13 = this._tempGlyphs;
                    num10 += 1;
                }
                throw new NullReferenceException();
            }
            L_1803a0a02:
            num3 = 0;
            return num3;
            L_1803a0938:
            if (this._tempGlyphs == null)
            {
                throw new NullReferenceException();
            }
            int num11 = global::WebPort.Raw.L(this._tempGlyphs)._size;
            num2 = num11;
            goto L_1803a0948;
        }
        // RVA: 0x3A0A10 VA: 0x1803A0A10 Slot: 20
        public virtual int ShowGlyphsOrText(ActionElementMap actionElementMap)
        {
            Transform transform1 = this.transform;
            int num1 = this.ShowGlyphsOrText(actionElementMap, transform1, this._entries);
            return num1;
        }
        // RVA: 0x3A0A60 VA: 0x1803A0A60 Slot: 21
        public virtual int ShowGlyphsOrText(ControllerElementIdentifier elementIdentifier, AxisRange axisRange, Transform parent, List<ControllerElementGlyphBase.GlyphOrTextObject> entries)
        {
            int num2;
            if (elementIdentifier != null)
            {
                goto L_1803a0bf0;
            }
            L_1803a0bef:
            int num1 = 0;
            return num1;
            L_1803a0bf0:
            if (this.IsAllowed(ControllerElementGlyphBase.AllowedTypes.Glyphs))
            {
                goto L_1803a0bf2;
            }
            L_1803a0b57:
            if (!(this.IsAllowed(ControllerElementGlyphBase.AllowedTypes.Text)))
            {
                num2 = 0;
            }
            else
            {
                if (!(this.CreateObjectsAsNeeded(parent, entries, 1)))
                {
                    goto L_1803a0bef;
                }
                if (entries == null)
                {
                    throw new NullReferenceException();
                }
                ControllerElementGlyphBase.GlyphOrTextObject glyphOrTextObject1 = entries[0];
                string text1 = elementIdentifier.GetDisplayName(axisRange);
                if (glyphOrTextObject1 == null)
                {
                    throw new NullReferenceException();
                }
                glyphOrTextObject1.ShowText(text1);
                num1 = 1;
                return num1;
            }
            goto L_1803a0bf3;
            L_1803a0bf2:
            object obj9 = elementIdentifier.GetGlyph(axisRange);
            if (obj9 == null)
            {
                goto L_1803a0b57;
            }
            if (!(this.CreateObjectsAsNeeded(parent, entries, 1)))
            {
                goto L_1803a0bef;
            }
            if (entries == null)
            {
                throw new NullReferenceException();
            }
            ControllerElementGlyphBase.GlyphOrTextObject glyphOrTextObject2 = entries[0];
            if (glyphOrTextObject2 == null)
            {
                throw new NullReferenceException();
            }
            glyphOrTextObject2.ShowGlyph(obj9);
            num2 = 1;
            L_1803a0bf3:
            return num2;
        }
        // RVA: 0x3A0C10 VA: 0x1803A0C10 Slot: 22
        public virtual int ShowGlyphsOrText(ControllerElementIdentifier elementIdentifier, AxisRange axisRange)
        {
            Transform transform1 = this.transform;
            List<ControllerElementGlyphBase.GlyphOrTextObject> list11 = this._entries;
            int num1 = this.ShowGlyphsOrText(elementIdentifier, axisRange, transform1, list11);
            return num1;
        }
        // RVA: 0x3A0680 VA: 0x1803A0680 Slot: 23
        public virtual void Hide()
        {
            object obj3;
            if (this._entries == null)
            {
                obj3 = this._entries;
            }
            else
            {
                int num1 = 0;
                while (true)
                {
                    object obj4;
                    if (num1 >= global::WebPort.Raw.L(this._entries)._size)
                    {
                        return;
                    }
                    if (this._entries == null)
                    {
                        obj3 = this._entries;
                        obj4 = this._entries;
                        break;
                    }
                    ControllerElementGlyphBase.GlyphOrTextObject glyphOrTextObject1 = this._entries[num1];
                    if (glyphOrTextObject1 != null)
                    {
                        if (this._entries == null)
                        {
                            obj4 = this._entries;
                            break;
                        }
                        ControllerElementGlyphBase.GlyphOrTextObject glyphOrTextObject2 = this._entries[num1];
                        if (glyphOrTextObject2 == null)
                        {
                            break;
                        }
                        glyphOrTextObject2.Hide();
                    }
                    if (this._entries == null)
                    {
                        obj3 = this._entries;
                        break;
                    }
                    num1 += 1;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3A0570 VA: 0x1803A0570 Slot: 24
        public virtual GameObject GetGlyphOrTextPrefabOrDefault()
        {
            GameObject gameObject1 = this._glyphOrTextPrefab;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(gameObject1 != null))
            {
                GameObject gameObject2 = this.GetDefaultGlyphOrTextPrefab();
                return gameObject2;
            }
            return this._glyphOrTextPrefab;
        }
        public abstract GameObject GetDefaultGlyphOrTextPrefab();
        // RVA: 0x39FFF0 VA: 0x18039FFF0 Slot: 26
        public virtual bool CreateObjectsAsNeeded(Transform parent, List<ControllerElementGlyphBase.GlyphOrTextObject> entries, int count)
        {
            if (count <= 0) return false;
            GameObject prefab = this.GetGlyphOrTextPrefabOrDefault();
            if (prefab == null) { Debug.LogError("Rewired: Default prefab is null."); return false; }
            if (entries == null) return false;
            int current = entries.Count;
            if (current >= count) return true;
            Transform transform = parent;
            int num = current;
            do
            {
                GameObject go = UnityEngine.Object.Instantiate<GameObject>(prefab);
                if (go == null) break;
                go.name = "Object";
                go.hideFlags = HideFlags.DontSave;
                Transform goTransform = go.transform;
                if (goTransform == null) break;
                goTransform.SetParent(transform, false);
                GlyphOrTextBase glyphOrText = go.GetComponent<GlyphOrTextBase>();
                if (glyphOrText == null)
                {
                    Debug.LogError(string.Concat("Rewired: Prefab does not contain a ", typeof(GlyphOrTextBase).ToString(), " component."));
                    UnityEngine.Object.Destroy(go);
                }
                else
                {
                    ControllerElementGlyphBase.GlyphOrTextObject entry = new ControllerElementGlyphBase.GlyphOrTextObject(glyphOrText);
                    entries.Add(entry);
                    if (entries != this._entries)
                    {
                        if (this._entries == null) throw new NullReferenceException();
                        this._entries.Add(entry);
                    }
                }
                if (!(num + 1 < count)) return true;
                transform = parent;
                num++;
            }
            while (true);
            throw new NullReferenceException();
        }
        // RVA: 0x3A0740 VA: 0x1803A0740 Slot: 27
        public virtual bool IsAllowed(ControllerElementGlyphBase.AllowedTypes allowedType)
        {
            if (this._allowedTypes == ControllerElementGlyphBase.AllowedTypes.All)
            {
                return true;
            }
            return unchecked((int)(allowedType)) == unchecked((int)(this._allowedTypes));
        }
        // RVA: 0x3A05F0 VA: 0x1803A05F0
        public static int GetGlyphs(ActionElementMap actionElementMap, List<object> results)
        {
            if (actionElementMap == null)
            {
                return 0;
            }
            bool flag1 = actionElementMap.hasModifiers;
            int num1;
            if (!flag1)
            {
                num1 = 1;
            }
            else
            {
                int num2 = (unchecked((int)(actionElementMap.modifierKey1)) != 0 ? 1 : 0) + 1;
                int num3 = ((actionElementMap.modifierKey2 == ModifierKey.None) ? num2 : (((unchecked((int)(actionElementMap.modifierKey1)) != 0 ? 1 : 0) + 1) + 0x1));
                num1 = ((actionElementMap.modifierKey3 == ModifierKey.None) ? num3 : (((actionElementMap.modifierKey2 == ModifierKey.None) ? num2 : (((unchecked((int)(actionElementMap.modifierKey1)) != 0 ? 1 : 0) + 1) + 0x1)) + 0x1));
            }
            int num4 = actionElementMap.elementIdentifierGlyphCount;
            if (num4 != num1)
            {
                return 0;
            }
            int num5 = actionElementMap.GetElementIdentifierGlyphs(results);
            return num1;
        }
        // RVA: 0x3A0DA0 VA: 0x1803A0DA0
        public ControllerElementGlyphBase() : base()
        {
            List<ControllerElementGlyphBase.GlyphOrTextObject> list11 = new List<ControllerElementGlyphBase.GlyphOrTextObject>();
            this._entries = list11;
            List<object> list12 = new List<object>();
            this._tempGlyphs = list12;
            {} return;
        }

        public partial class GlyphOrTextObject
        {
            [global::System.NonSerialized] public GlyphOrTextBase _glyphOrText; // 0x10
            [global::System.NonSerialized] public int _frame; // 0x18
            [global::System.NonSerialized] public bool _isVisible; // 0x1c
            public virtual bool isVisible
            {
                // RVA: 0x3A26B0 VA: 0x1803A26B0
                get
                {
                    return this._isVisible;
                }
                // RVA: 0x3A26C0 VA: 0x1803A26C0
                set
                {
                    this._isVisible = value;
                }
            }
            public GlyphOrTextBase glyphOrText
            {
                // RVA: 0x3A1E20 VA: 0x1803A1E20
                get
                {
                    return this._glyphOrText;
                }
                // RVA: 0x3A1E30 VA: 0x1803A1E30
                set
                {
                    this._glyphOrText = value;
                }
            }
            // RVA: 0x3A2670 VA: 0x1803A2670
            public GlyphOrTextObject(GlyphOrTextBase glyphOrText) : base()
            {
                this._glyphOrText = glyphOrText;
            }
            // RVA: 0x3A2530 VA: 0x1803A2530 Slot: 6
            public virtual void ShowGlyph(object glyph)
            {
                GlyphOrTextBase glyphOrTextBase1 = this._glyphOrText;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (glyphOrTextBase1 == null)
                {
                    return;
                }
                if (this._glyphOrText == null)
                {
                    throw new NullReferenceException();
                }
                this._glyphOrText.ShowGlyph(glyph);
                int num1 = Time.frameCount;
                this._frame = num1;
                this._isVisible = true;
            }
            // RVA: 0x3A25D0 VA: 0x1803A25D0 Slot: 7
            public virtual void ShowText(string text)
            {
                GlyphOrTextBase glyphOrTextBase1 = this._glyphOrText;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (glyphOrTextBase1 == null)
                {
                    return;
                }
                if (this._glyphOrText == null)
                {
                    throw new NullReferenceException();
                }
                this._glyphOrText.ShowText(text);
                int num1 = Time.frameCount;
                this._frame = num1;
                this._isVisible = true;
            }
            // RVA: 0x3A24A0 VA: 0x1803A24A0 Slot: 8
            public virtual void Hide()
            {
                GlyphOrTextBase glyphOrTextBase1 = this._glyphOrText;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                bool flag1 = (glyphOrTextBase1 == null);
                if (flag1)
                {
                    return;
                }
                if (this._isVisible == flag1)
                {
                    return;
                }
                if (this._glyphOrText == null)
                {
                    throw new NullReferenceException();
                }
                this._glyphOrText.Hide();
                this._isVisible = false;
            }
            // RVA: 0x3A2460 VA: 0x1803A2460 Slot: 9
            public virtual void HideIfIdle()
            {
                int num1 = this._frame;
                int num2 = Time.frameCount;
                if (num1 != num2)
                {
                    this.Hide();
                }
            }
            // RVA: 0x3A23B0 VA: 0x1803A23B0 Slot: 10
            public virtual void Destroy()
            {
                GlyphOrTextBase glyphOrTextBase1 = this._glyphOrText;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (glyphOrTextBase1 == null)
                {
                    return;
                }
                if (this._glyphOrText == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject1 = this._glyphOrText.gameObject;
                UnityEngine.Object.Destroy(gameObject1);
                this._glyphOrText = null;
                this._isVisible = false;
            }
        }

        public enum AllowedTypes
        {
            All = 0,
            Glyphs = 1,
            Text = 2,
        }
    }
}
