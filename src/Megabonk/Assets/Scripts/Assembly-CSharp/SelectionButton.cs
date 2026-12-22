using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5051

using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

using static __SharedBodyStubs;

public abstract partial class SelectionButton : MonoBehaviour, ISelectHandler, IEventSystemHandler, IDeselectHandler
{
    public GameObject selectionOverlay; // 0x20
    public RawImage i_icon; // 0x28
    public TextMeshProUGUI t_name; // 0x30
    [global::System.NonSerialized] public Button button; // 0x38
    [global::System.NonSerialized] public bool clicked; // 0x40
    [global::System.NonSerialized] public bool selected; // 0x41
    // RVA: 0x557C20 VA: 0x180557C20
    public void Awake()
    {
        Button button1 = this.GetComponent<Button>();
        this.button = button1;
        if (this.button == null)
        {
            Button button2 = this.button;
        }
        else
        {
            Button.ButtonClickedEvent buttonClickedEvent1 = this.button.onClick;
            UnityAction unityAction1 = new UnityAction(this.OnClick);
            if (buttonClickedEvent1 != null)
            {
                buttonClickedEvent1.AddListener(unityAction1);
                this.Init();
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x557E50 VA: 0x180557E50
    public void OnDestroy()
    {
        if (this.button == null)
        {
            Button button1 = this.button;
        }
        else
        {
            Button.ButtonClickedEvent buttonClickedEvent1 = this.button.onClick;
            UnityAction unityAction1 = new UnityAction(this.OnClick);
            if (buttonClickedEvent1 != null)
            {
                buttonClickedEvent1.RemoveListener(unityAction1);
                this.Cleanup();
                return;
            }
        }
        throw new NullReferenceException();
    }
    public abstract void Init();
    public abstract void Cleanup();
    // RVA: 0x557F90 VA: 0x180557F90
    public void Update()
    {
        if (this.i_icon == null) return;               // binary: NRE on missing icon
        Transform icon = this.i_icon.transform;
        if (icon == null) return;
        bool big = this.selected || this.clicked;
        // icon: target 1.1 while selected/clicked, else 0.9, at 6x speed
        icon.localScale = Vector3.Lerp(icon.localScale, big ? Vector3.one * 1.1f : Vector3.one * 0.9f, Mathf.Clamp01(Time.deltaTime * 6f));
        if (this.t_name == null) return;               // binary: NRE on missing name label
        Transform name = this.t_name.transform;
        if (name == null) return;
        // name: target 1.1 while selected/clicked, else 1.0, at 10x speed
        name.localScale = Vector3.Lerp(name.localScale, big ? Vector3.one * 1.1f : Vector3.one, Mathf.Clamp01(Time.deltaTime * 10f));
    }
    // RVA: 0x557D60 VA: 0x180557D60
    public void Enable()
    {
        this.clicked = false;
        if (this.button != null)
        {
            goto L_180557dbd;
        }
        var obj1 = this.button;
        L_180557dbc:
        throw new NullReferenceException();
        L_180557dbd:
        this.button.interactable = true;
        if (!(this.selected))
        {
            if (!(this.clicked))
            {
                if (this.selectionOverlay == null)
                {
                    throw new NullReferenceException();
                }
                this.selectionOverlay.SetActive(false); return;
            }
        }
        if (this.selectionOverlay == null)
        {
            throw new NullReferenceException();
        }
        this.selectionOverlay.SetActive(true); return;
    }
    // RVA: 0x557D00 VA: 0x180557D00
    public void Disable()
    {
        if (this.button != null)
        {
            goto L_180557d59;
        }
        var obj1 = this.button;
        L_180557d58:
        throw new NullReferenceException();
        L_180557d59:
        this.button.interactable = false;
        if (!(this.selected))
        {
            if (!(this.clicked))
            {
                if (this.selectionOverlay == null)
                {
                    throw new NullReferenceException();
                }
                this.selectionOverlay.SetActive(false); return;
            }
        }
        if (this.selectionOverlay == null)
        {
            throw new NullReferenceException();
        }
        this.selectionOverlay.SetActive(true); return;
    }
    // RVA: 0x557DD0 VA: 0x180557DD0
    public void OnClick()
    {
        this.clicked = true;
        if (this.selectionOverlay == null)
        {
            throw new NullReferenceException();
        }
        this.selectionOverlay.SetActive(true);
        this.OnClicked();
    }
    public abstract void OnClicked();
    // RVA: 0x557F40 VA: 0x180557F40
    public void UpdateSelectionOverlay()
    {
        GameObject gameObject1;
        if (this.selected)
        {
            if (this.selectionOverlay == null)
            {
                gameObject1 = this.selectionOverlay;
            }
            else
            {
                this.selectionOverlay.SetActive(true); return;
            }
        }
        else
        {
            if (this.clicked)
            {
                if (this.selectionOverlay == null)
                {
                    gameObject1 = this.selectionOverlay;
                }
                else
                {
                    this.selectionOverlay.SetActive(true); return;
                }
            }
            else
            {
                if (this.selectionOverlay == null)
                {
                    gameObject1 = this.selectionOverlay;
                }
                else
                {
                    this.selectionOverlay.SetActive(false); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x557F00 VA: 0x180557F00 Slot: 4
    public void OnSelect(BaseEventData eventData)
    {
        this.selected = true;
        if (this.selectionOverlay == null)
        {
            throw new NullReferenceException();
        }
        this.selectionOverlay.SetActive(true);
        this.OnSelectedCharacter();
    }
    // RVA: 0x557F00 VA: 0x180557F00
    public void SelectCharacter()
    {
        this.selected = true;
        if (this.selectionOverlay == null)
        {
            throw new NullReferenceException();
        }
        this.selectionOverlay.SetActive(true);
        this.OnSelectedCharacter();
    }
    public abstract void OnSelectedCharacter();
    // RVA: 0x557E10 VA: 0x180557E10 Slot: 5
    public void OnDeselect(BaseEventData eventData)
    {
        this.selected = false;
        if (this.selectionOverlay == null)
        {
            throw new NullReferenceException();
        }
        if (this.clicked)
        {
            this.selectionOverlay.SetActive(true); return;
        }
        else
        {
            this.selectionOverlay.SetActive(false); return;
        }
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public SelectionButton() : base()
    {
        {} return;
    }
}
