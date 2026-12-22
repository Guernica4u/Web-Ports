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
        if (!(this.selected))
        {
            goto L_1805583b9;
        }
        L_1805581ca:
        if (this.i_icon != null)
        {
            goto L_1805583bb;
        }
        object obj21 = this.i_icon;
        goto L_1805583bc;
        L_1805583bb:
        Transform transform1 = this.i_icon.transform;
        if (this.i_icon != null)
        {
            goto L_1805583bd;
        }
        obj21 = this.i_icon;
        goto L_1805583be;
        L_1805583bd:
        Transform transform2 = this.i_icon.transform;
        if (transform2 != null)
        {
            goto L_1805583bf;
        }
        goto L_1805583c0;
        L_1805583bf:
        Vector3 vector31 = transform2.localScale;
        float real1 = vector31.z;
        float real2 = vector31.y;
        float real3 = vector31.x;
        Vector3 vector32 = Vector3.one * 1.1f;
        float real4 = Vector3.one.y * 1.1f;
        float real5 = Vector3.one.z * 1.1f;
        float real6 = Time.deltaTime;
        float real7 = (0f > real6 * 6.0f) == true ? 0f : ((real6 * 6.0f) > (1.0f)) == false ? real6 * 6.0f : 1.0f;
        if (transform1 != null)
        {
            goto L_1805583c1;
        }
        goto L_1805583c2;
        L_1805583c1:
        float real10 = (vector32.x - real3) * real7 + real3;
        transform1.localScale = new Vector3 { x = real10, y = (real4 - real2) * real7 + real2, z = (real5 - real1) * real7 + real1 };
        if (this.t_name != null)
        {
            goto L_1805583c3;
        }
        obj21 = this.t_name;
        goto L_1805583c4;
        L_1805583c3:
        Transform transform3 = this.t_name.transform;
        if (this.t_name != null)
        {
            goto L_1805583c5;
        }
        obj21 = this.t_name;
        goto L_1805583c6;
        L_1805583c5:
        Transform transform4 = this.t_name.transform;
        if (transform4 != null)
        {
            goto L_1805583c7;
        }
        goto L_1805583c8;
        L_1805583c7:
        vector31 = transform4.localScale;
        float real11 = vector31.z;
        float real12 = vector31.y;
        float real13 = vector31.x;
        Vector3 vector33 = Vector3.one * 1.1f;
        float real14 = Vector3.one.y * 1.1f;
        float real15 = Vector3.one.z * 1.1f;
        float real16 = Time.deltaTime;
        if ((0f > real16 * 10.0f) != true)
        {
            goto L_1805583c9;
        }
        Transform transform5 = transform3;
        float real17 = real13;
        float real18 = real12;
        float real19 = real11;
        Vector3 vector34 = vector33;
        float real20 = real14;
        float real21 = real15;
        L_1805583b8:
        Transform transform6 = transform5;
        float real22 = 0f;
        float real23 = real17;
        float real24 = real18;
        float real25 = real19;
        Vector3 vector35 = vector34;
        float real26 = real20;
        float real27 = real21;
        goto L_1805583ca;
        L_1805583c9:
        if (((real16 * 10.0f) > (1.0f)) == false)
        {
            transform6 = transform3;
            real22 = real16 * 10.0f;
            real23 = real13;
            real24 = real12;
            real25 = real11;
            vector35 = vector33;
            real26 = real14;
            real27 = real15;
        }
        else
        {
            transform6 = transform3;
            real22 = 1.0f;
            real23 = real13;
            real24 = real12;
            real25 = real11;
            vector35 = vector33;
            real26 = real14;
            real27 = real15;
        }
        L_1805583ca:
        if (transform6 != null)
        {
            float real28 = (vector35.x - real23) * real22 + real23;
            transform6.localScale = new Vector3 { x = real28, y = (real26 - real24) * real22 + real24, z = (real27 - real25) * real22 + real25 };
            return;
        }
        L_1805583c8:
        L_1805583c6:
        L_1805583c4:
        L_1805583c2:
        L_1805583c0:
        L_1805583be:
        L_1805583bc:
        throw new NullReferenceException();
        L_1805583b9:
        if (this.clicked)
        {
            goto L_1805581ca;
        }
        if (this.i_icon == null)
        {
            obj21 = this.i_icon;
        }
        else
        {
            Transform transform7 = this.i_icon.transform;
            if (this.i_icon == null)
            {
                obj21 = this.i_icon;
            }
            else
            {
                Transform transform8 = this.i_icon.transform;
                if (transform8 != null)
                {
                    Vector3 vector36 = transform8.localScale;
                    float real29 = vector36.z;
                    float real30 = vector36.y;
                    float real31 = vector36.x;
                    Vector3 vector37 = Vector3.one * 0.9f;
                    float real32 = Vector3.one.y * 0.9f;
                    float real33 = Vector3.one.z * 0.9f;
                    float real34 = Time.deltaTime;
                    float real35 = (0f > real34 * 6.0f) == true ? 0f : ((real34 * 6.0f) > (1.0f)) == false ? real34 * 6.0f : 1.0f;
                    if (transform7 != null)
                    {
                        float real36 = (vector37.x - real31) * real35 + real31;
                        transform7.localScale = new Vector3 { x = real36, y = (real32 - real30) * real35 + real30, z = (real33 - real29) * real35 + real29 };
                        if (this.t_name == null)
                        {
                            obj21 = this.t_name;
                        }
                        else
                        {
                            Transform transform9 = this.t_name.transform;
                            if (this.t_name == null)
                            {
                                obj21 = this.t_name;
                            }
                            else
                            {
                                Transform transform10 = this.t_name.transform;
                                if (transform10 != null)
                                {
                                    vector36 = transform10.localScale;
                                    float real37 = vector36.z;
                                    float real38 = vector36.y;
                                    float real39 = vector36.x;
                                    Vector3 vector38 = Vector3.one;
                                    float real40 = Vector3.one.y;
                                    float real41 = Vector3.one.z;
                                    float real42 = Time.deltaTime;
                                    if ((0f > real42 * 10.0f) == true)
                                    {
                                        transform5 = transform9;
                                        real17 = real39;
                                        real18 = real38;
                                        real19 = real37;
                                        vector34 = vector38;
                                        real20 = real40;
                                        real21 = real41;
                                        goto L_1805583b8;
                                    }
                                    if (((real42 * 10.0f) > (1.0f)) == false)
                                    {
                                        transform6 = transform9;
                                        real22 = real42 * 10.0f;
                                        real23 = real39;
                                        if (transform9 != null)
                                        {
                                            float real43 = (vector38.x - real23) * real22 + real23;
                                            transform6.localScale = new Vector3 { x = real43, y = (real40 - real38) * real22 + real38, z = (real41 - real37) * real22 + real37 };
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        transform6 = transform9;
                                        real22 = 1.0f;
                                        real23 = real39;
                                        if (transform9 != null)
                                        {
                                            float real44 = (vector38.x - real23) * real22 + real23;
                                            transform6.localScale = new Vector3 { x = real44, y = (real40 - real38) * real22 + real38, z = (real41 - real37) * real22 + real37 };
                                            return;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        L_1805583ba:
        throw new NullReferenceException();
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
