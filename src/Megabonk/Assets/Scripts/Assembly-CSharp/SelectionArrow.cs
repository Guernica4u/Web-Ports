using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Rewired;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Progression;
using Assets.Scripts._Data.ShopItems;
using Actors.Enemies;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5104

using Assets.Scripts.Managers;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class SelectionArrow : MonoBehaviour
{
    public RectTransform rectTransform; // 0x20
    [global::System.NonSerialized] public RectTransform selectedRect; // 0x28
    public Image renderer; // 0x30
    public RectTransform mask; // 0x38
    [global::System.NonSerialized] public Transform defaultParent; // 0x40
    public static SelectionArrow Instance; // static @0x0
    public float sizeOffset; // 0x48
    [global::System.NonSerialized] public Vector2 newSize; // 0x4c
    [global::System.NonSerialized] public float fps; // 0x54
    [global::System.NonSerialized] public float nextUpdateTime; // 0x58
    // RVA: 0x577F30 VA: 0x180577F30
    public void Awake()
    {
        SelectionArrow selectionArrow1 = SelectionArrow.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (selectionArrow1 != null)
        {
            GameObject gameObject1 = this.gameObject;
            UnityEngine.Object.Destroy(gameObject1); return;
        }
        else
        {
            SelectionArrow.Instance = this;
            Transform transform1 = this.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            Transform transform2 = (Transform)(((Transform)(object)(transform1)).parent);
            this.defaultParent = transform2;
            RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
            Action<MyButton> action11 = ButtonManager.A_ButtonHover;
            Action<MyButton> action12 = new Action<MyButton>(this.OnButtonHover);
            Delegate delegate1 = Delegate.Combine(action11, action12);
            if (delegate1 != null)
            {
                Action<MyButton> action13 = delegate1 as Action<MyButton>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                ButtonManager.A_ButtonHover = action13;
                Action<MyButton> action14 = delegate1 as Action<MyButton>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ButtonManager.A_ButtonHover = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
            Action<int> action15 = CurrentSettings.A_ResolutionChanged;
            Action<int> action16 = new Action<int>(this.OnResolutionChanged);
            Delegate delegate2 = Delegate.Combine(action15, action16);
            if (delegate2 != null)
            {
                Action<int> action17 = delegate2 as Action<int>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                CurrentSettings.A_ResolutionChanged = action17;
                Action<int> action18 = delegate2 as Action<int>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                CurrentSettings.A_ResolutionChanged = null;
            }
            Action action1 = Window.A_WindowOpenedFirstTime;
            Action action2 = new Action(this.Refresh);
            Delegate delegate3 = Delegate.Combine(action1, action2);
            if (delegate3 != null)
            {
                Action action = delegate3 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                Window.A_WindowOpenedFirstTime = action;
                Action action3 = delegate3 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Window.A_WindowOpenedFirstTime = null;
            }
            return;
        }
    }
    // RVA: 0x578BF0 VA: 0x180578BF0
    public void Start()
    {
        this.Invoke("FirstSelection", 0.02f); return;
    }
    // RVA: 0x578490 VA: 0x180578490
    public void FirstSelection()
    {
        RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
        this.OnButtonHover(ButtonManager.selectedButton2); return;
    }
    // RVA: 0x578890 VA: 0x180578890
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
        Action<MyButton> action11 = ButtonManager.A_ButtonHover;
        Action<MyButton> action12 = new Action<MyButton>(this.OnButtonHover);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<MyButton> action13 = delegate1 as Action<MyButton>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            ButtonManager.A_ButtonHover = action13;
            Action<MyButton> action14 = delegate1 as Action<MyButton>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ButtonManager.A_ButtonHover = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        Action<int> action15 = CurrentSettings.A_ResolutionChanged;
        Action<int> action16 = new Action<int>(this.OnResolutionChanged);
        Delegate delegate2 = Delegate.Remove(action15, action16);
        if (delegate2 != null)
        {
            Action<int> action17 = delegate2 as Action<int>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            CurrentSettings.A_ResolutionChanged = action17;
            Action<int> action18 = delegate2 as Action<int>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            CurrentSettings.A_ResolutionChanged = null;
        }
        Action action1 = Window.A_WindowOpenedFirstTime;
        Action action2 = new Action(this.Refresh);
        Delegate delegate3 = Delegate.Remove(action1, action2);
        if (delegate3 != null)
        {
            Action action = delegate3 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            Window.A_WindowOpenedFirstTime = action;
            Action action3 = delegate3 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Window.A_WindowOpenedFirstTime = null;
        }
    }
    // RVA: 0x578550 VA: 0x180578550
    public void OnButtonHover(MyButton btn)
    {
        if (btn == null) return;
        this.OnButtonHover(btn.GetComponent<RectTransform>());
        ScrollRect scroll = btn.GetComponentInParent<ScrollRect>();
        RectTransform area;
        if (scroll != null)
        {
            area = scroll.viewport != null ? scroll.viewport : scroll.transform as RectTransform;
            this.mask.position = area.position;
            this.mask.rotation = area.rotation;
        }
        else
        {
            this.mask.localPosition = Vector3.zero;
            area = this.defaultParent as RectTransform;
        }
        this.mask.sizeDelta = area.rect.size;
    }
    // RVA: 0x5787F0 VA: 0x1805787F0
    public void OnButtonHover(RectTransform button)
    {
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (button == null)
        {
            return;
        }
        this.selectedRect = button;
        this.UpdatePosition();
        if (this.rectTransform == null)
        {
            throw new NullReferenceException();
        }
        this.rectTransform.sizeDelta = this.newSize;
    }
    // RVA: 0x578C40 VA: 0x180578C40
    public void UpdatePosition()
    {
        unsafe
        {
            RectTransform rectTransform2;
            RectTransform rectTransform1 = this.selectedRect;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (rectTransform1 == null)
            {
                return;
            }
            if (this.selectedRect == null)
            {
                rectTransform2 = this.selectedRect;
            }
            else
            {
                Vector2 vector21 = this.selectedRect.sizeDelta;
                Vector2 vector22 = vector21;
                if (this.selectedRect == null)
                {
                    RectTransform rectTransform3 = this.selectedRect;
                }
                else
                {
                    Vector3 vector31 = this.selectedRect.localScale;
                    RectTransform rectTransform4 = this.selectedRect;
                    float real1 = vector31.x * vector22.y + this.sizeOffset;
                    float real2 = vector31.x * vector21.x + this.sizeOffset;
                    this.newSize.y = real1;
                    this.newSize.x = real2;
                    if (rectTransform4 == null)
                    {
                        var obj12 = vector31.z;
                        float real3 = vector31.y;
                        float real4 = vector31.x;
                    }
                    else
                    {
                        float real5 = vector31.z;
                        float real6 = vector31.y;
                        float real7 = vector31.x;
                        Rect rect1 = rectTransform4.rect;
                        float num1 = 0;
                        float real8 = rect1.width * 0.5f + rect1.xMin;
                        float real9 = rect1.height * 0.5f + rect1.yMin;
                        float real11 = rect1.xMin;
                        float real12 = rect1.yMin;
                        float real13 = rect1.width;
                        float real14 = rect1.height;
                        Vector3 vector32 = rectTransform4.TransformPoint(new Vector3 { x = real8, y = real9, z = 0.0f });
                        if (this.rectTransform == null)
                        {
                            float real15 = vector32.z;
                            float real16 = vector32.y;
                            float real17 = vector32.x;
                            rectTransform2 = this.rectTransform;
                        }
                        else
                        {
                            num1 = vector32.z;
                            float real18 = vector32.z;
                            float real19 = vector32.y;
                            float real20 = vector32.x;
                            float real21 = vector32.x;
                            float real22 = vector32.y;
                            this.rectTransform.position = new Vector3 { x = real20, y = real19, z = real18 };
                            return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x578DA0 VA: 0x180578DA0
    public void Update()
    {
        this.CheckVisibility();
        if (!this.renderer.enabled) return;
        this.UpdatePosition();
        if (this.nextUpdateTime > Time.time) return;
        this.nextUpdateTime = 1f / this.fps + Time.time;
        this.rectTransform.sizeDelta = this.newSize + Vector2.one * (Mathf.Sin(Time.time * 6f) * 5f + 1f);
    }
    // RVA: 0x578370 VA: 0x180578370
    public void CheckVisibility()
    {
        Image image1 = this.renderer;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (image1 == null)
        {
            return;
        }
        RectTransform rectTransform1 = this.selectedRect;
        if (!(rectTransform1 == null))
        {
            RectTransform rectTransform2 = this.selectedRect;
            if (!(rectTransform2 != null))
            {
                return;
            }
            if (this.renderer != null)
            {
                if (this.renderer.enabled)
                {
                    return;
                }
                if (this.renderer != null)
                {
                    this.renderer.enabled = true; return;
                }
            }
        }
        else if (this.renderer == null)
        {
        }
        else
        {
            if (!(this.renderer.enabled))
            {
                var obj6 = this.selectedRect;
                if (!(obj6 != null))
                {
                    return;
                }
                if (this.renderer != null)
                {
                    if (this.renderer.enabled)
                    {
                        return;
                    }
                    if (this.renderer != null)
                    {
                        this.renderer.enabled = true; return;
                    }
                }
            }
            else if (this.renderer == null)
            {
            }
            else
            {
                this.renderer.enabled = false;
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x578BE0 VA: 0x180578BE0
    public void Refresh()
    {
        this.OnButtonHover(this.selectedRect); return;
    }
    // RVA: 0x578520 VA: 0x180578520
    public void Hide()
    {
        this.selectedRect = null;
        this.CheckVisibility(); return;
    }
    // RVA: 0x578BE0 VA: 0x180578BE0
    public void OnResolutionChanged(int i)
    {
        this.OnButtonHover(this.selectedRect); return;
    }
    // RVA: 0x578BE0 VA: 0x180578BE0
    public void OnWindowOpened(Window window)
    {
        this.OnButtonHover(this.selectedRect); return;
    }
    // RVA: 0x578EE0 VA: 0x180578EE0
    public SelectionArrow() : base()
    {
        this.sizeOffset = 30.0f;
        this.fps = 5.0f;
        {} return;
    }
}
