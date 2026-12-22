// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5025

using Assets.Scripts.UI;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

using static __SharedBodyStubs;

public partial class ResizeOnLocalization : MonoBehaviour
{
    public Transform rebuildTransform; // 0x20
    public LocalizeStringEvent localizeStringEvent; // 0x28
    public TextSizer textSizer; // 0x30
    public ButtonTextWrapper buttonTextWrapper; // 0x38
    [global::System.NonSerialized] public bool expectingRebuild; // 0x40
    [global::System.NonSerialized] public bool expectingRefresh; // 0x41
    // RVA: 0x557730 VA: 0x180557730
    public void Start()
    {
        LocalizeStringEvent localizeStringEvent1 = this.localizeStringEvent;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(localizeStringEvent1 != null))
        {
            return;
        }
        LocalizeStringEvent localizeStringEvent2 = this.localizeStringEvent;
        if (localizeStringEvent2 != null)
        {
            LocalizedString localizedString1 = localizeStringEvent2.StringReference;
            LocalizedString.ChangeHandler changeHandler1 = new LocalizedString.ChangeHandler(this.OnLocalizedStringChanged);
            if (localizedString1 != null)
            {
                localizedString1.StringChanged += changeHandler1;
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x557420 VA: 0x180557420
    public void OnDestroy()
    {
        LocalizeStringEvent localizeStringEvent1 = this.localizeStringEvent;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(localizeStringEvent1 != null))
        {
            return;
        }
        LocalizeStringEvent localizeStringEvent2 = this.localizeStringEvent;
        if (localizeStringEvent2 != null)
        {
            LocalizedString localizedString1 = localizeStringEvent2.StringReference;
            LocalizedString.ChangeHandler changeHandler1 = new LocalizedString.ChangeHandler(this.OnLocalizedStringChanged);
            if (localizedString1 != null)
            {
                localizedString1.StringChanged -= changeHandler1;
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5574F0 VA: 0x1805574F0
    public void OnEnable()
    {
        if (this.expectingRebuild)
        {
            this.Invoke("Rebuild", 0f);
        }
        if (!this.expectingRefresh)
        {
            return;
        }
        this.Invoke("DelayedRefresh", 0f); return;
    }
    // RVA: 0x557570 VA: 0x180557570
    public void OnLocalizedStringChanged(string updatedString)
    {
        this.Invoke("DelayedRefresh", 0f);
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        if (!(gameObject1.activeInHierarchy))
        {
            this.expectingRefresh = true;
        }
    }
    // RVA: 0x5572D0 VA: 0x1805572D0
    public void DelayedRefresh()
    {
        object obj7;
        TextSizer textSizer1 = this.textSizer;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (textSizer1 != null)
        {
            goto L_180557375;
        }
        L_180557374:
        ButtonTextWrapper buttonTextWrapper1 = this.buttonTextWrapper;
        if (!(buttonTextWrapper1 != null))
        {
            Transform transform1 = this.rebuildTransform;
            if (!(transform1 != null))
            {
                return;
            }
            GameObject gameObject1 = this.gameObject;
            if (gameObject1 != null)
            {
                if (!(gameObject1.activeInHierarchy))
                {
                    this.expectingRebuild = true;
                    return;
                }
                this.Invoke("Rebuild", 0f);
                return;
            }
        }
        else if (this.buttonTextWrapper == null)
        {
            obj7 = this.buttonTextWrapper;
        }
        else
        {
            this.buttonTextWrapper.Refresh();
            var obj8 = this.rebuildTransform;
            if (!(obj8 != null))
            {
                return;
            }
            GameObject gameObject2 = this.gameObject;
            if (gameObject2 != null)
            {
                if (!(gameObject2.activeInHierarchy))
                {
                    this.expectingRebuild = true;
                    return;
                }
                this.Invoke("Rebuild", 0f);
                return;
            }
        }
        throw new NullReferenceException();
        L_180557375:
        if (this.textSizer == null)
        {
            obj7 = this.textSizer;
        }
        else
        {
            this.textSizer.Refresh();
            if (this.textSizer == null)
            {
                obj7 = this.textSizer;
            }
            else
            {
                this.textSizer.Recalculate();
                goto L_180557374;
            }
        }
        L_180557376:
        throw new NullReferenceException();
    }
    // RVA: 0x557720 VA: 0x180557720
    public void Rebuild()
    {
        this.expectingRebuild = false;
        UiUtility.RebuildUi(this.rebuildTransform); return;
    }
    // RVA: 0x5575E0 VA: 0x1805575E0
    public void OnValidate()
    {
        LocalizeStringEvent localizeStringEvent1 = this.localizeStringEvent;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (localizeStringEvent1 == null)
        {
            LocalizeStringEvent localizeStringEvent2 = (((Component)this)).GetComponentInChildren<LocalizeStringEvent>();
            this.localizeStringEvent = localizeStringEvent2;
        }
        TextSizer textSizer1 = this.textSizer;
        if (textSizer1 == null)
        {
            TextSizer textSizer2 = (((Component)this)).GetComponentInChildren<TextSizer>();
            this.textSizer = textSizer2;
        }
        ButtonTextWrapper buttonTextWrapper1 = this.buttonTextWrapper;
        if (buttonTextWrapper1 == null)
        {
            ButtonTextWrapper buttonTextWrapper2 = (((Component)this)).GetComponentInChildren<ButtonTextWrapper>();
            this.buttonTextWrapper = buttonTextWrapper2;
        }
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ResizeOnLocalization() : base()
    {
        {} return;
    }
}
