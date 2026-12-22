using System.Collections;
using System.Collections.Generic;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5029

using Assets.Scripts.Managers;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public abstract partial class MyButton : MonoBehaviour, ISelectHandler, IEventSystemHandler
{
    [global::System.NonSerialized] public bool isHovering; // 0x20
    public Transform scaleOnHover; // 0x28
    [global::System.NonSerialized] public Button button; // 0x30
    public float hoverScale; // 0x38
    [global::System.NonSerialized] public MyButton.EButtonState state; // 0x3c
    public GameObject disabledOverlay; // 0x40
    public AudioClip customSfx; // 0x48
    [global::System.NonSerialized] public float selectedAtTime; // 0x50
    // RVA: 0x5556C0 VA: 0x1805556C0
    public void Awake()
    {
        unsafe
        {
            Button button1 = this.GetButton();
            if (button1 != null)
            {
                Button.ButtonClickedEvent buttonClickedEvent1 = button1.onClick;
                UnityAction unityAction1 = null;
                if (this != null)
                {
                    unityAction1 = this.OnClick;
                    if (buttonClickedEvent1 != null)
                    {
                        buttonClickedEvent1.AddListener(unityAction1);
                        Button button2 = this.GetButton();
                        if (button2 != null)
                        {
                            Button.ButtonClickedEvent buttonClickedEvent2 = button2.onClick;
                            UnityAction unityAction2 = new UnityAction(this.PlaySfx);
                            if (buttonClickedEvent2 != null)
                            {
                                buttonClickedEvent2.AddListener(unityAction2); return;
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x555BA0 VA: 0x180555BA0
    public void SetFocus(bool focus)
    {
        Button button1 = this.GetButton();
        if (button1 != null)
        {
            button1.enabled = focus;
            Button button2 = this.GetButton();
            if (button2 != null)
            {
                button2.interactable = focus;
                if (focus)
                {
                    this.RefreshState();
                }
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x555C30 VA: 0x180555C30
    public void SetInteractable(bool interactable)
    {
        this.state = (MyButton.EButtonState)(interactable ? 0 : 1);
        this.RefreshState();
    }
    // RVA: 0x555C10 VA: 0x180555C10
    public void SetInteractableButKeepSelectionOn(bool interactable)
    {
        this.state = unchecked((MyButton.EButtonState)((!(interactable) ? 1 : 0) + (!(interactable) ? 1 : 0)));
        this.RefreshState(); return;
    }
    // RVA: 0x555990 VA: 0x180555990
    public void RefreshState()
    {
        GameObject gameObject2;
        Button button4;
        int num2;
        if (unchecked((int)(this.state)) != 0)
        {
            goto L_180555b01;
        }
        Button button1 = this.GetButton();
        if (button1 != null)
        {
            goto L_180555b03;
        }
        L_180555b00:
        throw new NullReferenceException();
        L_180555b03:
        button1.enabled = true;
        Button button2 = this.GetButton();
        if (button2 == null)
        {
            throw new NullReferenceException();
        }
        button2.interactable = true;
        GameObject gameObject1 = this.disabledOverlay;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(gameObject1 != null))
        {
            return;
        }
        if (this.disabledOverlay == null)
        {
            throw new NullReferenceException();
        }
        this.disabledOverlay.SetActive(false); return;
        goto L_180555b02;
        L_180555b01:
        int num1 = unchecked((int)(this.state)) - 1;
        if (num1 == 0)
        {
            Button button3 = this.GetButton();
            if (button3 == null)
            {
                throw new NullReferenceException();
            }
            button4 = button3;
            num2 = 0;
        }
        else
        {
            if (num1 != 1)
            {
                return;
            }
            Button button5 = this.GetButton();
            if (button5 == null)
            {
                throw new NullReferenceException();
            }
            button4 = button5;
            num2 = 1;
        }
        button4.enabled = ((num2) != 0);
        Button button6 = this.GetButton();
        if (button6 == null)
        {
            throw new NullReferenceException();
        }
        button6.interactable = false;
        GameObject gameObject3 = this.disabledOverlay;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(gameObject3 != null))
        {
            return;
        }
        if (this.disabledOverlay == null)
        {
            throw new NullReferenceException();
        }
        this.disabledOverlay.SetActive(true);
        return;
        L_180555b02: ;
    }
    // RVA: 0x555B10 VA: 0x180555B10
    public void SetDisabledOverlayButKeepInteractable(bool enabled)
    {
        GameObject gameObject1 = this.disabledOverlay;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(gameObject1 != null))
        {
            return;
        }
        if (this.disabledOverlay == null)
        {
            throw new NullReferenceException();
        }
        this.disabledOverlay.SetActive(enabled);
    }
    public abstract void StartHover();
    public abstract void StopHover();
    public abstract void OnClick();
    // RVA: 0x5558E0 VA: 0x1805558E0
    public void PlaySfx()
    {
        AudioClip audioClip1 = this.customSfx;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (audioClip1 != null)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySfx(this.customSfx); return;
            }
        }
        else
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayButtonEnter(); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x555850 VA: 0x180555850 Slot: 4
    public void OnSelect(BaseEventData eventData)
    {
        float real1 = Time.time;
        this.selectedAtTime = real1;
        RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
        ButtonManager.StartedHoveringButton(this);
        if (AudioManager.Instance == null)
        {
            return;
        }
        AudioManager.Instance.PlayButtonSelect(); return;
    }
    // RVA: 0x555C50 VA: 0x180555C50
    public void Update()
    {
        float real1;
        float real2;
        float real3;
        Transform transform3;
        float real4;
        float real5;
        float real6;
        float real7;
        Transform transform1 = this.scaleOnHover;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (transform1 == null)
        {
            return;
        }
        if (this.scaleOnHover == null)
        {
            throw new NullReferenceException();
        }
        float real8;
        if (!this.isHovering)
        {
            Transform transform2 = this.scaleOnHover;
            Vector3 vector31 = transform2.localScale;
            real1 = vector31.z;
            real2 = vector31.y;
            real3 = vector31.x;
            transform3 = transform2;
            real4 = vector31.y;
            real5 = Vector3.one.x;
            real6 = Vector3.one.z;
            real7 = Vector3.one.y;
            real8 = vector31.x;
        }
        else
        {
            Transform transform4 = this.scaleOnHover;
            Vector3 vector32 = transform4.localScale;
            Vector3 vector33 = Vector3.one;
            real1 = vector32.z;
            real2 = Vector3.one.y;
            real3 = Vector3.one.x;
            transform3 = transform4;
            real4 = vector32.y;
            real5 = (this.hoverScale * vector33).x;
            real6 = this.hoverScale * Vector3.one.z;
            real7 = this.hoverScale * Vector3.one.y;
            real8 = vector32.x;
        }
        float real9 = Time.deltaTime;
        float real10 = (0f > real9 * 18.0f) == true ? 0f : ((real9 * 18.0f) > (1.0f)) == false ? real9 * 18.0f : 1.0f;
        transform3.localScale = new Vector3 { x = (real5 - real8) * real10 + real8, y = (real7 - real4) * real10 + real4, z = (real6 - real1) * real10 + real1 };
    }
    // RVA: 0x5557C0 VA: 0x1805557C0
    public Button GetButton()
    {
        Button button1 = this.button;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (button1 == null)
        {
            Button button2 = (((Component)this)).GetComponent<Button>();
            this.button = button2;
        }
        return this.button;
    }
    // RVA: 0x5515C0 VA: 0x1805515C0
    public MyButton() : base()
    {
        this.hoverScale = 1.05f;
        {} return;
    }

    public enum EButtonState
    {
        Active = 0,
        Inactive = 1,
        InactiveWithSelection = 2,
    }
}
