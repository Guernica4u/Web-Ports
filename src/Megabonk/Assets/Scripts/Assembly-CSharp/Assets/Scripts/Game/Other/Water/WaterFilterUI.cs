// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5743

using System;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

namespace Assets.Scripts.Game.Other.Water
{

    public partial class WaterFilterUI : MonoBehaviour
    {
        public CanvasGroup group; // 0x20
        public RawImage i_color; // 0x28
        [global::System.NonSerialized] public bool usingFilter; // 0x30
        [global::System.NonSerialized] public float fadeSeconds; // 0x34
        // RVA: 0x48A450 VA: 0x18048A450
        public void Awake()
        {
            Action<global::Water> action11 = global::Water.A_CameraEnterWater;
            Action<global::Water> action12 = new Action<global::Water>(this.OnFilterEnter);
            Delegate delegate1 = Delegate.Combine(action11, action12);
            if (delegate1 != null)
            {
                Action<global::Water> action13 = delegate1 as Action<global::Water>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                global::Water.A_CameraEnterWater = action13;
                Action<global::Water> action14 = delegate1 as Action<global::Water>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                global::Water.A_CameraEnterWater = null;
            }
            Action<global::Water> action15 = global::Water.A_CameraExitWater;
            Action<global::Water> action16 = new Action<global::Water>(this.OnFilterExit);
            Delegate delegate2 = Delegate.Combine(action15, action16);
            if (delegate2 != null)
            {
                Action<global::Water> action17 = delegate2 as Action<global::Water>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                global::Water.A_CameraExitWater = action17;
                Action<global::Water> action18 = delegate2 as Action<global::Water>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                global::Water.A_CameraExitWater = null;
            }
        }
        // RVA: 0x48A660 VA: 0x18048A660
        public void OnDestroy()
        {
            Action<global::Water> action11 = global::Water.A_CameraEnterWater;
            Action<global::Water> action12 = new Action<global::Water>(this.OnFilterEnter);
            Delegate delegate1 = Delegate.Remove(action11, action12);
            if (delegate1 != null)
            {
                Action<global::Water> action13 = delegate1 as Action<global::Water>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                global::Water.A_CameraEnterWater = action13;
                Action<global::Water> action14 = delegate1 as Action<global::Water>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                global::Water.A_CameraEnterWater = null;
            }
            Action<global::Water> action15 = global::Water.A_CameraExitWater;
            Action<global::Water> action16 = new Action<global::Water>(this.OnFilterExit);
            Delegate delegate2 = Delegate.Remove(action15, action16);
            if (delegate2 != null)
            {
                Action<global::Water> action17 = delegate2 as Action<global::Water>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                global::Water.A_CameraExitWater = action17;
                Action<global::Water> action18 = delegate2 as Action<global::Water>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                global::Water.A_CameraExitWater = null;
            }
        }
        // RVA: 0x48A870 VA: 0x18048A870
        public void OnFilterEnter(global::Water filter)
        {
            if (filter != null)
            {
                float real1 = (0.0f - filter.__field_color.g) * 0.6f + filter.__field_color.g;
                float real2 = (0.0f - filter.__field_color.b) * 0.6f + filter.__field_color.b;
                float real3 = (0.0f - filter.__field_color.r) * 0.6f + filter.__field_color.r;
                if (this.i_color == null)
                {
                    var obj1 = this.i_color;
                }
                else
                {
                    float real7 = (0.0f - filter.__field_color.r) * 0.6f + filter.__field_color.r;
                    float real8 = (0.0f - filter.__field_color.g) * 0.6f + filter.__field_color.g;
                    float real9 = (0.0f - filter.__field_color.b) * 0.6f + filter.__field_color.b;
                    float real10 = (0.0f - filter.__field_color.r) * 0.6f + filter.__field_color.r;
                    float real11 = (0.0f - filter.__field_color.g) * 0.6f + filter.__field_color.g;
                    float real12 = (0.0f - filter.__field_color.b) * 0.6f + filter.__field_color.b;
                    this.i_color.color = new Color { r = real7, g = real8, b = real9, a = 0.6f };
                    this.usingFilter = true;
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x392260 VA: 0x180392260
        public void OnFilterExit(global::Water filter)
        {
            this.usingFilter = false;
        }
        // RVA: 0x48A910 VA: 0x18048A910
        public void Update()
        {
            CanvasGroup canvasGroup1;
            CanvasGroup canvasGroup2;
            CanvasGroup canvasGroup4;
            float real5;
            if (this.usingFilter)
            {
                goto L_18048a992;
            }
            L_18048a991:
            if (this.usingFilter)
            {
                return;
            }
            if (this.group == null)
            {
                throw new NullReferenceException();
            }
            float real1 = this.group.alpha;
            if (((real1) > (0f)) == false)
            {
                return;
            }
            if (this.group == null)
            {
                throw new NullReferenceException();
            }
            CanvasGroup canvasGroup3 = this.group;
            float real2 = this.group.alpha;
            float real3 = Time.deltaTime;
            float real4 = real3 / this.fadeSeconds;
            canvasGroup4 = canvasGroup3;
            real5 = real2 - real3 / this.fadeSeconds;
            float real6 = real2 - real3 / this.fadeSeconds;
            goto L_18048a993;
            L_18048a992:
            if (this.group == null)
            {
                throw new NullReferenceException();
            }
            float real7 = this.group.alpha;
            if (((1.0f) > (real7)) == false)
            {
                goto L_18048a991;
            }
            if (this.group == null)
            {
                throw new NullReferenceException();
            }
            CanvasGroup canvasGroup5 = this.group;
            float real8 = this.group.alpha;
            float real9 = Time.deltaTime;
            canvasGroup4 = canvasGroup5;
            float real10 = real9 / this.fadeSeconds + real8;
            real5 = real9 / this.fadeSeconds + real8;
            L_18048a993:
            canvasGroup4.alpha = real5;
        }
        // RVA: 0x48A9F0 VA: 0x18048A9F0
        public WaterFilterUI() : base()
        {
            this.fadeSeconds = 0.06f;
            {} return;
        }
    }
}
