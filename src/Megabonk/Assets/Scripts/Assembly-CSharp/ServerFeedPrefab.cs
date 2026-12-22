// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4952

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ServerFeedPrefab : MonoBehaviour
{
    public CanvasGroup canvasGroup; // 0x20
    public RawImage i_icon; // 0x28
    public TextMeshProUGUI t_info; // 0x30
    [global::System.NonSerialized] public float currentTime; // 0x38
    [global::System.NonSerialized] public float fadeTime; // 0x3c
    [global::System.NonSerialized] public float startFadeTime; // 0x40
    [global::System.NonSerialized] public float destroyTime; // 0x44
    [global::System.NonSerialized] public Action<ServerFeedPrefab> timeoutAction; // 0x48
    // RVA: 0x540600 VA: 0x180540600
    public void SetFeed(string f, float duration, Action<ServerFeedPrefab> timeoutAction, Texture icon = default)
    {
        this.timeoutAction = timeoutAction;
        if (this.t_info != null)
        {
            goto L_18054076e;
        }
        var obj7 = this.t_info;
        L_18054076d:
        throw new NullReferenceException();
        L_18054076e:
        GameObject gameObject1 = this.t_info.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        gameObject1.SetActive(true);
        if (this.t_info == null)
        {
            throw new NullReferenceException();
        }
        this.t_info.text = f;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        bool flag1 = (icon == null);
        if (this.i_icon == null)
        {
            throw new NullReferenceException();
        }
        if (flag1)
        {
            this.i_icon.enabled = false;
        }
        else
        {
            this.i_icon.enabled = true;
            if (this.i_icon == null)
            {
                throw new NullReferenceException();
            }
            this.i_icon.texture = icon;
        }
        this.startFadeTime = duration;
        this.currentTime = 0.0f;
        ServerFeedPrefab._Show_d__9 obj9 = (global::ServerFeedPrefab._Show_d__9)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::ServerFeedPrefab._Show_d__9));
        obj9.__1__state = 0;
        obj9.__4__this = this;
        ((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj9)); return;
    }
    // RVA: 0x540780 VA: 0x180540780
    public IEnumerator Show()
    {
        ServerFeedPrefab._Show_d__9 obj3 = (global::ServerFeedPrefab._Show_d__9)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::ServerFeedPrefab._Show_d__9));
        obj3.__1__state = 0;
        obj3.__4__this = this;
        return obj3;
    }
    // RVA: 0x5407F0 VA: 0x1805407F0
    public ServerFeedPrefab() : base()
    {
        this.fadeTime = 0.5f;
        this.startFadeTime = 8.5f;
        {} return;
    }

    // iterator state machine for Show (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _Show_d__9 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public ServerFeedPrefab __4__this; // 0x20
        public float _timer_5__2; // 0x28
        object IEnumerator<object>.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        object IEnumerator.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        // RVA: 0x362310 VA: 0x180362310
        public _Show_d__9(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x545F90 VA: 0x180545F90 Slot: 6
        bool IEnumerator.MoveNext()
        {
            unsafe
            {
                ServerFeedPrefab serverFeedPrefab1;
                ServerFeedPrefab serverFeedPrefab3;
                object obj14;
                int num2;
                int num1 = this.__1__state;
                if (num1 == 0)
                {
                    this.__1__state = -1;
                    this._timer_5__2 = 0.0f;
                    if (this.__4__this == null)
                    {
                        throw new NullReferenceException();
                    }
                    CanvasGroup canvasGroup1 = (this.__4__this).canvasGroup;
                    if (canvasGroup1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    ServerFeedPrefab serverFeedPrefab2 = this.__4__this;
                    canvasGroup1.alpha = 0f;
                    serverFeedPrefab3 = serverFeedPrefab2;
                    if (((1.0f) > (this._timer_5__2)) == false)
                    {
                        if (serverFeedPrefab2 == null)
                        {
                            throw new NullReferenceException();
                        }
                        float real1 = serverFeedPrefab3.startFadeTime;
                        WaitForSeconds waitForSeconds1 = new WaitForSeconds(real1);
                        this.__2__current = waitForSeconds1;
                        this.__1__state = 2;
                    }
                    else
                    {
                        float real2 = this._timer_5__2;
                        float real3 = Time.deltaTime;
                        this._timer_5__2 = real3 + real3 + real2;
                        if (serverFeedPrefab3 == null)
                        {
                            throw new NullReferenceException();
                        }
                        float real4 = (0f > real3 + real3 + real2) == true ? 0f : ((real3 + real3 + real2) > (1.0f)) == false ? real3 + real3 + real2 : 1.0f;
                        if (serverFeedPrefab3.canvasGroup == null)
                        {
                            throw new NullReferenceException();
                        }
                        serverFeedPrefab3.canvasGroup.alpha = real4 + 0f;
                        this.__2__current = null;
                        this.__1__state = 1;
                    }
                }
                else if (num1 == 1)
                {
                    this.__1__state = -1;
                    serverFeedPrefab3 = this.__4__this;
                    if (((1.0f) > (this._timer_5__2)) == false)
                    {
                        if (serverFeedPrefab3 == null)
                        {
                            throw new NullReferenceException();
                        }
                        float real5 = serverFeedPrefab3.startFadeTime;
                        var obj15 = new WaitForSeconds(real5);
                        this.__2__current = obj15;
                        this.__1__state = 2;
                    }
                    else
                    {
                        float real6 = this._timer_5__2;
                        float real7 = Time.deltaTime;
                        this._timer_5__2 = real7 + real7 + real6;
                        if (serverFeedPrefab3 == null)
                        {
                            throw new NullReferenceException();
                        }
                        float real8 = (0f > real7 + real7 + real6) == true ? 0f : ((real7 + real7 + real6) > (1.0f)) == false ? real7 + real7 + real6 : 1.0f;
                        if (serverFeedPrefab3.canvasGroup == null)
                        {
                            throw new NullReferenceException();
                        }
                        serverFeedPrefab3.canvasGroup.alpha = real8 + 0f;
                        this.__2__current = null;
                        this.__1__state = 1;
                    }
                }
                else
                {
                    if (num1 != 2)
                    {
                        goto L_180546035;
                    }
                    this.__1__state = -1;
                    this._timer_5__2 = 0.0f;
                    if (this.__4__this != null)
                    {
                        goto L_180546037;
                    }
                    serverFeedPrefab1 = this.__4__this;
                    throw new NullReferenceException();
                    L_180546037:
                    CanvasGroup canvasGroup2 = (this.__4__this).canvasGroup;
                    if (canvasGroup2 != null)
                    {
                        goto L_180546039;
                    }
                    serverFeedPrefab1 = this.__4__this;
                    throw new NullReferenceException();
                    L_180546039:
                    ServerFeedPrefab serverFeedPrefab4 = this.__4__this;
                    canvasGroup2.alpha = 1.0f;
                    ServerFeedPrefab serverFeedPrefab5 = serverFeedPrefab4;
                    L_180546034:
                    if (((1.0f) > (this._timer_5__2)) == false)
                    {
                        if (serverFeedPrefab5 == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (serverFeedPrefab5.timeoutAction == null)
                        {
                            Action<ServerFeedPrefab> action11 = serverFeedPrefab5.timeoutAction;
                        }
                        else
                        {
                            serverFeedPrefab5.timeoutAction.Invoke(serverFeedPrefab5);
                        }
                        num2 = 0;
                        return unchecked((byte)(num2)) != 0;
                    }
                    float real9 = this._timer_5__2;
                    float real10 = Time.deltaTime;
                    this._timer_5__2 = real10 + real10 + real9;
                    if (serverFeedPrefab5 == null)
                    {
                        throw new NullReferenceException();
                    }
                    float real11 = (0f > real10 + real10 + real9) == true ? 0f : ((real10 + real10 + real9) > (1.0f)) == false ? real10 + real10 + real9 : 1.0f;
                    if (serverFeedPrefab5.canvasGroup == null)
                    {
                        throw new NullReferenceException();
                    }
                    serverFeedPrefab5.canvasGroup.alpha = real11 * -1.0f + 1.0f;
                    this.__2__current = null;
                    this.__1__state = 3;
                    goto L_180546036;
                    L_180546035:
                    if (num1 != 3)
                    {
                        ServerFeedPrefab serverFeedPrefab6 = this.__4__this;
                        num2 = 0;
                        return unchecked((byte)(num2)) != 0;
                    }
                    this.__1__state = -1;
                    serverFeedPrefab5 = this.__4__this;
                    goto L_180546034;
                    L_180546036: ;
                }
                num2 = 1;
                return unchecked((byte)(num2)) != 0;
            }
        }
        // RVA: 0x546200 VA: 0x180546200 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
