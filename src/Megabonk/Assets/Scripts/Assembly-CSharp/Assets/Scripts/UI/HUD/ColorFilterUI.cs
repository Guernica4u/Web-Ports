// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5437

using Assets.Scripts.Objects;
using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

namespace Assets.Scripts.UI.HUD
{

    public partial class ColorFilterUI : MonoBehaviour
    {
        public CanvasGroup group; // 0x20
        public RawImage i_color; // 0x28
        [global::System.NonSerialized] public bool usingFilter; // 0x30
        [global::System.NonSerialized] public float fadeSeconds; // 0x34
        [global::System.NonSerialized] public float interpValue; // 0x38
        // RVA: 0x392260 VA: 0x180392260
        public void ResetFilter()
        {
            this.usingFilter = false;
        }
        // RVA: 0x3D8460 VA: 0x1803D8460
        public void Awake()
        {
            Action<ColorFilter> action11 = ColorFilter.A_FilterEnter;
            Action<ColorFilter> action12 = new Action<ColorFilter>(this.OnFilterEnter);
            Delegate delegate1 = Delegate.Combine(action11, action12);
            if (delegate1 != null)
            {
                Action<ColorFilter> action13 = delegate1 as Action<ColorFilter>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                ColorFilter.A_FilterEnter = action13;
                Action<ColorFilter> action14 = delegate1 as Action<ColorFilter>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ColorFilter.A_FilterEnter = null;
            }
            Action<ColorFilter> action15 = ColorFilter.A_FilterExit;
            Action<ColorFilter> action16 = new Action<ColorFilter>(this.OnFilterExit);
            Delegate delegate2 = Delegate.Combine(action15, action16);
            if (delegate2 != null)
            {
                Action<ColorFilter> action17 = delegate2 as Action<ColorFilter>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                ColorFilter.A_FilterExit = action17;
                Action<ColorFilter> action18 = delegate2 as Action<ColorFilter>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ColorFilter.A_FilterExit = null;
            }
        }
        // RVA: 0x3D8670 VA: 0x1803D8670
        public void OnDestroy()
        {
            Action<ColorFilter> action11 = ColorFilter.A_FilterEnter;
            Action<ColorFilter> action12 = new Action<ColorFilter>(this.OnFilterEnter);
            Delegate delegate1 = Delegate.Remove(action11, action12);
            if (delegate1 != null)
            {
                Action<ColorFilter> action13 = delegate1 as Action<ColorFilter>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                ColorFilter.A_FilterEnter = action13;
                Action<ColorFilter> action14 = delegate1 as Action<ColorFilter>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ColorFilter.A_FilterEnter = null;
            }
            Action<ColorFilter> action15 = ColorFilter.A_FilterExit;
            Action<ColorFilter> action16 = new Action<ColorFilter>(this.OnFilterExit);
            Delegate delegate2 = Delegate.Remove(action15, action16);
            if (delegate2 != null)
            {
                Action<ColorFilter> action17 = delegate2 as Action<ColorFilter>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                ColorFilter.A_FilterExit = action17;
                Action<ColorFilter> action18 = delegate2 as Action<ColorFilter>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ColorFilter.A_FilterExit = null;
            }
        }
        // RVA: 0x3D8880 VA: 0x1803D8880
        public void OnFilterEnter(ColorFilter filter)
        {
            if (filter != null)
            {
                float real1 = (0.0f - filter.color.g) * 0.5f + filter.color.g;
                float real2 = (0.0f - filter.color.b) * 0.5f + filter.color.b;
                float real3 = (0.0f - filter.color.r) * 0.5f + filter.color.r;
                if (this.i_color == null)
                {
                    var obj1 = this.i_color;
                }
                else
                {
                    float real7 = (0.0f - filter.color.r) * 0.5f + filter.color.r;
                    float real8 = (0.0f - filter.color.g) * 0.5f + filter.color.g;
                    float real9 = (0.0f - filter.color.b) * 0.5f + filter.color.b;
                    float real10 = (0.0f - filter.color.r) * 0.5f + filter.color.r;
                    float real11 = (0.0f - filter.color.g) * 0.5f + filter.color.g;
                    float real12 = (0.0f - filter.color.b) * 0.5f + filter.color.b;
                    this.i_color.color = new Color { r = real7, g = real8, b = real9, a = 0.6f };
                    this.usingFilter = true;
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x392260 VA: 0x180392260
        public void OnFilterExit(ColorFilter filter)
        {
            this.usingFilter = false;
        }
        // RVA: 0x3D8920 VA: 0x1803D8920
        public void Update()
        {
            CanvasGroup canvasGroup1;
            if (this.usingFilter)
            {
                goto L_1803d89bd;
            }
            L_1803d89bc:
            if (this.usingFilter)
            {
                return;
            }
            if (this.group == null)
            {
                canvasGroup1 = this.group;
            }
            else
            {
                float real1 = this.group.alpha;
                if (((real1) > (0f)) == false)
                {
                    return;
                }
                float real2 = this.interpValue;
                float real3 = Time.deltaTime;
                float real4 = real3 / this.fadeSeconds;
                float real5 = real2 - real4;
                this.interpValue = real5;
                if ((0f > real5) != false)
                {
                    this.interpValue = 0.0f;
                }
                CanvasGroup canvasGroup2 = this.group;
                float real6 = Easing.InOutQuad(this.interpValue);
                if (canvasGroup2 != null)
                {
                    canvasGroup2.alpha = real6;
                    return;
                }
            }
            throw new NullReferenceException();
            L_1803d89bd:
            if (this.group == null)
            {
                canvasGroup1 = this.group;
            }
            else
            {
                float real7 = this.group.alpha;
                if (((1.0f) > (real7)) == false)
                {
                    goto L_1803d89bc;
                }
                float real8 = this.interpValue;
                float real9 = Time.deltaTime;
                float real10 = real9 / this.fadeSeconds + real8;
                this.interpValue = real10;
                if ((real10 > 1.0f) == false)
                {
                    CanvasGroup canvasGroup3 = this.group;
                    float real11 = Easing.InOutQuad(this.interpValue);
                    if (canvasGroup3 != null)
                    {
                        canvasGroup3.alpha = real11;
                        return;
                    }
                }
                else
                {
                    this.interpValue = 1.0f;
                    CanvasGroup canvasGroup4 = this.group;
                    float real12 = Easing.InOutQuad(this.interpValue);
                    if (canvasGroup4 != null)
                    {
                        canvasGroup4.alpha = real12;
                        return;
                    }
                }
            }
            L_1803d89be:
            throw new NullReferenceException();
        }
        // RVA: 0x3D8A10 VA: 0x1803D8A10
        public ColorFilterUI() : base()
        {
            this.fadeSeconds = 0.1f;
            {} return;
        }
    }
}
