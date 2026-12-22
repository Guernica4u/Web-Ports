using System.Collections;
using System.Reflection;
using System.Text;
using Rewired.Utils.Libraries.TinyJson;
using TMPro;
using UnityEngine.TextCore;
using UnityEngine.UI;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5317

using Rewired;
using Rewired.Glyphs;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

namespace Rewired.Glyphs.UnityUI
{

    public abstract partial class UnityUIPlayerControllerElementGlyphBase : UnityUIControllerElementGlyphBase
    {
        public ControllerElementGlyphSelectorOptionsSOBase _options; // 0x48
        public AxisRange _actionRange; // 0x50
        public Transform _group1; // 0x58
        public Transform _group2; // 0x60
        [global::System.NonSerialized] public List<ActionElementMap> _tempAems; // 0x68
        [global::System.NonSerialized] public List<ActionElementMap> _tempCombinedElementAems; // 0x70
        [global::System.NonSerialized] public List<ControllerElementGlyphBase.GlyphOrTextObject> _group1Objects; // 0x78
        [global::System.NonSerialized] public List<ControllerElementGlyphBase.GlyphOrTextObject> _group2Objects; // 0x80
        public virtual ControllerElementGlyphSelectorOptionsSOBase options
        {
            // RVA: 0x33D830 VA: 0x18033D830
            get
            {
                return this._options;
            }
            // RVA: 0x3CD600 VA: 0x1803CD600
            set
            {
                this._options = value;
                this.RequireRebuild();
            }
        }
        public abstract int playerId { get; set; }
        public abstract int actionId { get; set; }
        public virtual AxisRange actionRange
        {
            // RVA: 0x3CD500 VA: 0x1803CD500
            get
            {
                return this._actionRange;
            }
            // RVA: 0x3CD590 VA: 0x1803CD590
            set
            {
                this._actionRange = value;
            }
        }
        public virtual Transform group1
        {
            // RVA: 0x381660 VA: 0x180381660
            get
            {
                return this._group1;
            }
            // RVA: 0x3CD5A0 VA: 0x1803CD5A0
            set
            {
                this._group1 = value;
                this.RequireRebuild();
            }
        }
        public virtual Transform group2
        {
            // RVA: 0x388410 VA: 0x180388410
            get
            {
                return this._group2;
            }
            // RVA: 0x3CD5D0 VA: 0x1803CD5D0
            set
            {
                this._group2 = value;
                this.RequireRebuild();
            }
        }
        public virtual bool isMousePrioritizedOverKeyboard
        {
            // RVA: 0x3CD510 VA: 0x1803CD510
            get
{ global::WebPort.NotPorted.Hit("Rewired.Glyphs.UnityUI.UnityUIPlayerControllerElementGlyphBase.get_isMousePrioritizedOverKeyboard"); return default; }
        }
        // RVA: 0x3CD1C0 VA: 0x1803CD1C0 Slot: 41
        public virtual bool TryGetControllerTypeOrder(int index, out ControllerType controllerType)
        {
            ControllerElementGlyphSelectorOptions controllerElementGlyphSelectorOptions1 = this.GetOptionsOrDefault();
            if (controllerElementGlyphSelectorOptions1 == null)
            {
                throw new NullReferenceException();
            }
            bool flag1 = controllerElementGlyphSelectorOptions1.TryGetControllerTypeOrder(index, out controllerType);
            return flag1;
        }
        // RVA: 0x3CD210 VA: 0x1803CD210 Slot: 13
        public override void Update()
        {
            Rewired.ActionElementMap num1 = default;
            Rewired.ActionElementMap num2 = default;
            base.Update();
            RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
            if (!ReInput.isReady)
            {
                return;
            }
            int num3 = this.playerId;
            int num4 = this.actionId;
            AxisRange axisRange1 = this.actionRange;
            ControllerElementGlyphSelectorOptions controllerElementGlyphSelectorOptions1 = this.GetOptionsOrDefault();
            List<ActionElementMap> list11 = this._tempAems;
            if (!(GlyphTools.TryGetActionElementMaps(num3, num4, axisRange1, controllerElementGlyphSelectorOptions1, list11, out num1, out num2)))
            {
                this.Hide();
                return;
            }
            if (num1 == null)
            {
                if (num2 == null)
                {
                    return;
                }
                bool flag2 = this.ShowBinding(num2);
                return;
            }
            if (num2 != null)
            {
                bool flag3 = this.ShowSplitAxisBindings(num1, num2);
                return;
            }
            bool flag4 = this.ShowBinding(num1);
        }
        // RVA: 0x3CC790 VA: 0x1803CC790 Slot: 15
        public override void ClearObjects()
        {
            List<ControllerElementGlyphBase.GlyphOrTextObject> list11;
            if (this._group1Objects == null)
            {
                list11 = this._group1Objects;
            }
            else
            {
                int num1 = global::WebPort.Raw.L(this._group1Objects)._size;
                global::WebPort.Raw.L(this._group1Objects)._version += 1;
                global::WebPort.Raw.L(this._group1Objects)._size = 0;
                if (num1 <= 0)
                {
                    List<ControllerElementGlyphBase.GlyphOrTextObject> list12 = this._group1Objects;
                }
                else
                {
                    Array.Clear(global::WebPort.Raw.L(this._group1Objects)._items, 0, num1);
                }
                if (this._group2Objects == null)
                {
                    list11 = this._group2Objects;
                }
                else
                {
                    int num2 = global::WebPort.Raw.L(this._group2Objects)._size;
                    global::WebPort.Raw.L(this._group2Objects)._version += 1;
                    global::WebPort.Raw.L(this._group2Objects)._size = 0;
                    if (num2 <= 0)
                    {
                        List<ControllerElementGlyphBase.GlyphOrTextObject> list13 = this._group2Objects;
                    }
                    else
                    {
                        Array.Clear(global::WebPort.Raw.L(this._group2Objects)._items, 0, num2);
                    }
                    base.ClearObjects(); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3CCDC0 VA: 0x1803CCDC0 Slot: 42
        public virtual bool ShowBinding(ActionElementMap actionElementMap)
        {
            if (actionElementMap == null)
            {
                return false;
            }
            Transform transform1 = this.GetObjectGroupTransform(0);
            int num1 = this.ShowGlyphsOrText(actionElementMap, transform1, this._group1Objects);
            this.EvaluateObjectVisibility();
            return num1 > 0;
        }
        // RVA: 0x3CCFE0 VA: 0x1803CCFE0 Slot: 43
        public virtual bool ShowSplitAxisBindings(ActionElementMap negativeAem, ActionElementMap positiveAem)
        {
            int num3;
            if (negativeAem == null)
            {
                if (positiveAem == null)
                {
                    return false;
                }
            }
            if (negativeAem == null)
            {
                Transform transform1 = this.GetObjectGroupTransform(0);
                int num1 = this.ShowGlyphsOrText(negativeAem, transform1, this._group1Objects);
                Transform transform2 = this.GetObjectGroupTransform(1);
                int num2 = this.ShowGlyphsOrText(positiveAem, transform2, this._group2Objects);
                num3 = num1 + num2;
            }
            else if (positiveAem == null)
            {
                Transform transform3 = this.GetObjectGroupTransform(0);
                int num4 = this.ShowGlyphsOrText(negativeAem, transform3, this._group1Objects);
                Transform transform4 = this.GetObjectGroupTransform(1);
                int num5 = this.ShowGlyphsOrText(positiveAem, transform4, this._group2Objects);
                num3 = num4 + num5;
            }
            else
            {
                List<ActionElementMap> list11 = this._tempCombinedElementAems;
                if (list11 == null)
                {
                    throw new NullReferenceException();
                }
                int num6 = global::WebPort.Raw.L(list11)._size;
                global::WebPort.Raw.L(list11)._version += 1;
                global::WebPort.Raw.L(list11)._size = 0;
                if (!(num6 <= 0))
                {
                    Array.Clear(global::WebPort.Raw.L(list11)._items, 0, num6);
                }
                List<ActionElementMap> list12 = this._tempCombinedElementAems;
                if (list12 == null)
                {
                    throw new NullReferenceException();
                }
                object obj15 = (global::WebPort.Raw.Add(list12, negativeAem));
                List<ActionElementMap> list13 = this._tempCombinedElementAems;
                if (list13 == null)
                {
                    throw new NullReferenceException();
                }
                object obj17 = (global::WebPort.Raw.Add(list13, positiveAem));
                List<ActionElementMap> list14 = this._tempCombinedElementAems;
                Transform transform5 = this.GetObjectGroupTransform(0);
                int num7 = this.ShowGlyphsOrText(list14, transform5, this._group1Objects);
                if (num7 != 0)
                {
                    num3 = num7;
                }
                else
                {
                    Transform transform6 = this.GetObjectGroupTransform(0);
                    int num8 = this.ShowGlyphsOrText(negativeAem, transform6, this._group1Objects);
                    Transform transform7 = this.GetObjectGroupTransform(1);
                    int num9 = this.ShowGlyphsOrText(positiveAem, transform7, this._group2Objects);
                    num3 = num8 + num9;
                }
            }
            this.EvaluateObjectVisibility();
            return num3 > 0;
        }
        // RVA: 0x3CC830 VA: 0x1803CC830 Slot: 16
        public override void EvaluateObjectVisibility()
        {
            base.EvaluateObjectVisibility();
            Transform transform1 = this.GetObjectGroupTransform(0);
            Transform transform2 = this.GetObjectGroupTransform(1);
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (transform1 == transform2)
            {
                this.EvaluateObjectVisibility(transform1);
                return;
            }
            this.EvaluateObjectVisibility(transform1, this._group1Objects);
            this.EvaluateObjectVisibility(transform2, this._group2Objects);
        }
        // RVA: 0x3CCE40 VA: 0x1803CCE40 Slot: 44
        public virtual int ShowGlyphsOrText(IList<ActionElementMap> bindings, Transform parent, List<ControllerElementGlyphBase.GlyphOrTextObject> objects)
        {
            object num1 = default;
            string num2 = default;
            if (bindings == null)
            {
                return 0;
            }
            if (!(this.IsAllowed(ControllerElementGlyphBase.AllowedTypes.Glyphs)))
            {
                if (!(this.IsAllowed(ControllerElementGlyphBase.AllowedTypes.Text)))
                {
                    return 0;
                }
                if (!(ActionElementMap.TryGetCombinedElementIdentifierName(bindings, out num2)))
                {
                    return 0;
                }
                if (!(this.CreateObjectsAsNeeded(parent, objects, 1)))
                {
                    return 0;
                }
                if (objects != null)
                {
                    ControllerElementGlyphBase.GlyphOrTextObject glyphOrTextObject1 = objects[0];
                    if (glyphOrTextObject1 != null)
                    {
                        glyphOrTextObject1.ShowText(num2);
                        return 1;
                    }
                }
            }
            else if (!(ActionElementMap.TryGetCombinedElementIdentifierGlyph(bindings, out num1)))
            {
                if (!(this.IsAllowed(ControllerElementGlyphBase.AllowedTypes.Text)))
                {
                    return 0;
                }
                if (!(ActionElementMap.TryGetCombinedElementIdentifierName(bindings, out num2)))
                {
                    return 0;
                }
                if (!(this.CreateObjectsAsNeeded(parent, objects, 1)))
                {
                    return 0;
                }
                if (objects != null)
                {
                    ControllerElementGlyphBase.GlyphOrTextObject glyphOrTextObject2 = objects[0];
                    if (glyphOrTextObject2 != null)
                    {
                        glyphOrTextObject2.ShowText(num2);
                        return 1;
                    }
                }
            }
            else
            {
                if (!(this.CreateObjectsAsNeeded(parent, objects, 1)))
                {
                    return 0;
                }
                if (objects != null)
                {
                    ControllerElementGlyphBase.GlyphOrTextObject glyphOrTextObject3 = objects[0];
                    if (glyphOrTextObject3 != null)
                    {
                        glyphOrTextObject3.ShowGlyph(num1);
                        return 1;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3CCC60 VA: 0x1803CCC60 Slot: 23
        public override void Hide()
        {
            Transform transform5;
            base.Hide();
            Transform transform1 = this._group1;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(transform1 != null))
            {
                Transform transform2 = this._group2;
                if (!(transform2 != null))
                {
                    return;
                }
                Transform transform3 = this._group2;
                Transform transform4 = this.transform;
                if (!(transform3 != transform4))
                {
                    return;
                }
                if (this._group2 == null)
                {
                    transform5 = this._group2;
                }
                else
                {
                    GameObject gameObject1 = this._group2.gameObject;
                    if (gameObject1 != null)
                    {
                        gameObject1.SetActive(false);
                        return;
                    }
                }
            }
            else
            {
                Transform transform6 = this._group1;
                Transform transform7 = this.transform;
                if (!(transform6 != transform7))
                {
                    var obj13 = this._group2;
                    if (!(obj13 != null))
                    {
                        return;
                    }
                    var obj14 = this._group2;
                    var obj15 = this.transform;
                    if (!(obj14 != obj15))
                    {
                        return;
                    }
                    if (this._group2 == null)
                    {
                        transform5 = this._group2;
                    }
                    else
                    {
                        GameObject gameObject2 = this._group2.gameObject;
                        if (gameObject2 != null)
                        {
                            gameObject2.SetActive(false);
                            return;
                        }
                    }
                }
                else if (this._group1 == null)
                {
                    transform5 = this._group1;
                }
                else
                {
                    GameObject gameObject3 = this._group1.gameObject;
                    if (gameObject3 != null)
                    {
                        gameObject3.SetActive(false);
                        var obj18 = this._group2;
                        if (!(obj18 != null))
                        {
                            return;
                        }
                        var obj19 = this._group2;
                        var obj20 = this.transform;
                        if (!(obj19 != obj20))
                        {
                            return;
                        }
                        if (this._group2 == null)
                        {
                            transform5 = this._group2;
                        }
                        else
                        {
                            GameObject gameObject4 = this._group2.gameObject;
                            if (gameObject4 != null)
                            {
                                gameObject4.SetActive(false);
                                return;
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3CC930 VA: 0x1803CC930 Slot: 45
        public virtual Transform GetObjectGroupTransform(int groupIndex)
        {
            if (unchecked((uint)(groupIndex)) > 1)
            {
                ArgumentOutOfRangeException argumentOutOfRangeException1 = new ArgumentOutOfRangeException();
                throw argumentOutOfRangeException1;
            }
            if (groupIndex != 0)
            {
                if (groupIndex != 1)
                {
                    NotImplementedException notImplementedException1 = new NotImplementedException();
                    throw notImplementedException1;
                }
                Transform transform1 = this._group1;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (!(transform1 == null))
                {
                    Transform transform2 = this._group2;
                    if (transform2 != null)
                    {
                        return this._group2;
                    }
                    Transform transform3 = this._group1;
                    if (transform3 != null)
                    {
                        return this._group1;
                    }
                }
            }
            else
            {
                Transform transform4 = this._group1;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (transform4 != null)
                {
                    return this._group1;
                }
            }
            return this.transform; /* tail */
        }
        // RVA: 0x3CCAD0 VA: 0x1803CCAD0 Slot: 46
        public virtual ControllerElementGlyphSelectorOptions GetOptionsOrDefault()
        {
            if (this._options == null) return ControllerElementGlyphSelectorOptions.defaultOptions;
            if (this._options.options == null)
            {
                Debug.LogError(string.Concat("Rewired: Options missing on ", typeof(ControllerElementGlyphSelectorOptions).Name, ". Global default options will be used instead."));
                return ControllerElementGlyphSelectorOptions.defaultOptions;
            }
            return this._options.options;
        }
        // RVA: 0x3CD3E0 VA: 0x1803CD3E0
        public UnityUIPlayerControllerElementGlyphBase() : base()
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
