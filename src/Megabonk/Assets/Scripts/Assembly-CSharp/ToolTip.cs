using System.Collections.Generic;
using System.Linq;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Progression;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5158

using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

public partial class ToolTip : MonoBehaviour
{
    public TextMeshProUGUI t_tip; // 0x20
    public CanvasGroup group; // 0x28
    public Canvas parentCanvas; // 0x30
    public RectTransform backDrop; // 0x38
    public static ToolTip Instance; // static @0x0
    [global::System.NonSerialized] public bool visible; // 0x40
    [global::System.NonSerialized] public bool useMouse; // 0x41
    [global::System.NonSerialized] public float x; // 0x44
    [global::System.NonSerialized] public float speed; // 0x48
    [global::System.NonSerialized] public float offset; // 0x4c
    // RVA: 0x378270 VA: 0x180378270
    public void Awake()
    {
        ToolTip toolTip1 = ToolTip.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (toolTip1 != null)
        {
            GameObject gameObject1 = this.gameObject;
            UnityEngine.Object.Destroy(gameObject1); return;
        }
        else
        {
            ToolTip.Instance = this;
            Action action1 = TransitionUI.A_transitionStart;
            Action action2 = new Action(this.HideTip);
            Delegate delegate1 = Delegate.Combine(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                TransitionUI.A_transitionStart = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                TransitionUI.A_transitionStart = null;
            }
            Action action4 = TransitionUI.A_transitionEnd;
            Action action5 = new Action(this.HideTip);
            Delegate delegate2 = Delegate.Combine(action4, action5);
            if (delegate2 != null)
            {
                Action action6 = delegate2 as Action;
                if (action6 == null)
                {
                    throw new InvalidCastException();
                }
                TransitionUI.A_transitionEnd = action6;
                Action action7 = delegate2 as Action;
                if (action7 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                TransitionUI.A_transitionEnd = null;
            }
            return;
        }
    }
    // RVA: 0x378530 VA: 0x180378530
    public void OnDestroy()
    {
        Action action1 = TransitionUI.A_transitionStart;
        Action action2 = new Action(this.HideTip);
        Delegate delegate1 = Delegate.Remove(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            TransitionUI.A_transitionStart = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            TransitionUI.A_transitionStart = null;
        }
        Action action4 = TransitionUI.A_transitionEnd;
        Action action5 = new Action(this.HideTip);
        Delegate delegate2 = Delegate.Remove(action4, action5);
        if (delegate2 != null)
        {
            Action action6 = delegate2 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            TransitionUI.A_transitionEnd = action6;
            Action action7 = delegate2 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            TransitionUI.A_transitionEnd = null;
        }
    }
    // RVA: 0x378730 VA: 0x180378730
    public void SetTip(string text)
    {
        if (this.t_tip == null)
        {
            throw new NullReferenceException();
        }
        this.t_tip.text = text;
        this.visible = true;
        this.useMouse = true;
    }
    // RVA: 0x378770 VA: 0x180378770
    public void SetTip(string text, RectTransform uiElement)
    {
        this.t_tip.text = text;
        this.visible = true;
        this.useMouse = false;
        Vector3[] c = new Vector3[4];
        uiElement.GetWorldCorners(c);
        this.transform.position = (c[2] + c[1]) * 0.5f + Vector3.up * 5f;
    }
    // RVA: 0x36EC40 VA: 0x18036EC40
    public void HideTip()
    {
        this.visible = false;
    }
    // RVA: 0x378920 VA: 0x180378920
    public void Update()
    {
        float step = Time.deltaTime * this.speed;
        this.x = Mathf.Clamp01(this.visible ? this.x + step : this.x - step);
        float e = Easing.InOutQuad(this.x);
        this.group.alpha = this.x;
        this.group.transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, e);
        if (this.useMouse)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(this.parentCanvas.transform as RectTransform, Input.mousePosition, this.parentCanvas.worldCamera, out Vector2 local);
            Vector3 world = this.parentCanvas.transform.TransformPoint(local);
            Vector2 off = this.offset * this.parentCanvas.scaleFactor * Vector2.one;
            this.transform.position = new Vector3(world.x + off.x, world.y + off.y, 0f);
        }
        // keep the box on screen
        Vector3[] c = new Vector3[4];
        this.backDrop.GetWorldCorners(c);
        float dx = c[2].x > Screen.width ? c[2].x - Screen.width : (c[0].x < 0f ? c[0].x : 0f);
        float dy = c[2].y > Screen.height ? c[2].y - Screen.height : (c[0].y < 0f ? c[0].y : 0f);
        Vector3 p = this.transform.position;
        this.transform.position = new Vector3(p.x - dx, p.y - dy, p.z);
    }
    // RVA: 0x378E40 VA: 0x180378E40
    public ToolTip() : base()
    {
        this.speed = 6.0f;
        this.offset = 4.0f;
        {} return;
    }
}
