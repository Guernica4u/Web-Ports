using UnityEngine.Pool;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Rewired;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.UI;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Progression;
using Assets.Scripts._Data.ShopItems;
using Actors.Enemies;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5173

using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;
[ExecuteInEditMode] 
public partial class TextSizer : MonoBehaviour
{
    public TMP_Text Text; // 0x20
    public bool ResizeTextObject; // 0x28
    public Vector2 Padding; // 0x2c
    public Vector2 MaxSize; // 0x34
    public Vector2 MinSize; // 0x3c
    public TextSizer.Mode ControlAxes; // 0x44
    [global::System.NonSerialized] public string _lastText; // 0x48
    [global::System.NonSerialized] public TextSizer.Mode _lastControlAxes; // 0x50
    [global::System.NonSerialized] public Vector2 _lastSize; // 0x54
    [global::System.NonSerialized] public bool _forceRefresh; // 0x5c
    [global::System.NonSerialized] public bool _isTextNull; // 0x5d
    [global::System.NonSerialized] public RectTransform _textRectTransform; // 0x60
    [global::System.NonSerialized] public RectTransform _selfRectTransform; // 0x68
    public virtual float MinX
    {
        // RVA: 0x391A50 VA: 0x180391A50
        get
        {
            byte num1 = unchecked((byte)(this.ControlAxes));
            if ((unchecked((sbyte)(num1)) & 1) != 0)
            {
                return this.MinSize.x;
            }
            if (this._selfRectTransform == null)
            {
                throw new NullReferenceException();
            }
            Rect rect1 = this._selfRectTransform.rect;
            return rect1.width - this.Padding.x;
        }
    }
    public virtual float MinY
    {
        // RVA: 0x391AA0 VA: 0x180391AA0
        get
        {
            byte num1 = unchecked((byte)(this.ControlAxes));
            if ((unchecked((sbyte)(num1)) & 2) != 0)
            {
                return this.MinSize.y;
            }
            if (this._selfRectTransform == null)
            {
                throw new NullReferenceException();
            }
            Rect rect1 = this._selfRectTransform.rect;
            return rect1.height - this.Padding.y;
        }
    }
    public virtual float MaxX
    {
        // RVA: 0x3919B0 VA: 0x1803919B0
        get
        {
            byte num1 = unchecked((byte)(this.ControlAxes));
            if ((unchecked((sbyte)(num1)) & 1) != 0)
            {
                return this.MaxSize.x;
            }
            if (this._selfRectTransform == null)
            {
                throw new NullReferenceException();
            }
            Rect rect1 = this._selfRectTransform.rect;
            return rect1.width - this.Padding.x;
        }
    }
    public virtual float MaxY
    {
        // RVA: 0x391A00 VA: 0x180391A00
        get
        {
            byte num1 = unchecked((byte)(this.ControlAxes));
            if ((unchecked((sbyte)(num1)) & 2) != 0)
            {
                return this.MaxSize.y;
            }
            if (this._selfRectTransform == null)
            {
                throw new NullReferenceException();
            }
            Rect rect1 = this._selfRectTransform.rect;
            return rect1.height - this.Padding.y;
        }
    }
    // RVA: 0x3915E0 VA: 0x1803915E0
    public void Start()
    {
        this.Refresh();
    }
    // RVA: 0x391970 VA: 0x180391970 Slot: 8
    public virtual void Update()
    {
        this.Recalculate(); return;
    }
    // RVA: 0x391600 VA: 0x180391600
    public void Recalculate()
    {
        if (this._isTextNull) return;
        if (this.Text == null) throw new NullReferenceException();

        if (this.Text.text == this._lastText)
        {
            if (this._selfRectTransform == null) throw new NullReferenceException();
            Rect rect = this._selfRectTransform.rect;
            float dx = this._lastSize.x - rect.width;
            float dy = this._lastSize.y - rect.height;
            // 1e-10 squared-distance tolerance, and only skip when nothing forces a refresh.
            if (1e-10f > dx * dx + dy * dy
                && !this._forceRefresh
                && (int)this.ControlAxes == (int)this._lastControlAxes)
            {
                return;
            }
        }

        this.Up_RecalculateCore();
    }
    // RVA: 0x3918A0 VA: 0x1803918A0 Slot: 9
    public virtual void Refresh()
    {
        this._forceRefresh = true;
        TMP_Text tmpText1 = this.Text;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        bool flag1 = (tmpText1 == null);
        this._isTextNull = flag1;
        if ((bool)((UnityEngine.Object)(this.Text)))
        {
            TMP_Text tmpText2 = this.Text;
            if (tmpText2 == null)
            {
                throw new NullReferenceException();
            }
            RectTransform rectTransform1 = (((Component)tmpText2)).GetComponent<RectTransform>();
            this._textRectTransform = rectTransform1;
        }
        RectTransform rectTransform2 = (((Component)this)).GetComponent<RectTransform>();
        this._selfRectTransform = rectTransform2;
    }
    // RVA: 0x3915E0 VA: 0x1803915E0
    public void OnValidate()
    {
        this.Refresh();
    }
    // RVA: 0x391980 VA: 0x180391980
    public TextSizer() : base()
    {
        this.ResizeTextObject = true;
        this.MaxSize = new Vector2(1000f, float.PositiveInfinity);
        this.ControlAxes = TextSizer.Mode.Both;
        this._isTextNull = true;
    }

    public enum Mode
    {
        None = 0,
        Horizontal = 1,
        Vertical = 2,
        Both = 3,
    }
}
