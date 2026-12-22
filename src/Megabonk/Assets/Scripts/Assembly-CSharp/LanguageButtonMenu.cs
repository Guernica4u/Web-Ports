// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5168

using Assets.Scripts.UI.Localization;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

using static __SharedBodyStubs;

public partial class LanguageButtonMenu : MonoBehaviour
{
    public TextMeshProUGUI languageText; // 0x20
    public TextSizer textSizer; // 0x28
    public ButtonTextWrapper buttonTextWrapper; // 0x30
    // RVA: 0x38AA40 VA: 0x18038AA40
    public void Start()
    {
        Locale locale1 = LocalizationSettings.SelectedLocale;
        TextMeshProUGUI textMeshProUgui1 = this.languageText;
        string text1 = LocalizationUtility.GetLanguageName(locale1);
        if (textMeshProUgui1 == null)
        {
            throw new NullReferenceException();
        }
        textMeshProUgui1.text = text1;
        this.Invoke("DelayedRefresh", 0f); return;
    }
    // RVA: 0x38A800 VA: 0x18038A800
    public void Awake()
    {
        Action<Locale> action11 = new Action<Locale>(this.OnLocaleChanged);
        LocalizationSettings.SelectedLocaleChanged += action11; return;
    }
    // RVA: 0x38A940 VA: 0x18038A940
    public void OnDestroy()
    {
        Action<Locale> action11 = new Action<Locale>(this.OnLocaleChanged);
        LocalizationSettings.SelectedLocaleChanged -= action11; return;
    }
    // RVA: 0x38A9B0 VA: 0x18038A9B0
    public void OnLocaleChanged(Locale newLocale)
    {
        TextMeshProUGUI textMeshProUgui1 = this.languageText;
        string text1 = LocalizationUtility.GetLanguageName(newLocale);
        if (textMeshProUgui1 == null)
        {
            throw new NullReferenceException();
        }
        textMeshProUgui1.text = text1;
        this.Invoke("DelayedRefresh", 0f); return;
    }
    // RVA: 0x38A870 VA: 0x18038A870
    public void DelayedRefresh()
    {
        object obj5;
        TextSizer textSizer1 = this.textSizer;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(textSizer1 != null))
        {
            ButtonTextWrapper buttonTextWrapper1 = this.buttonTextWrapper;
            if (!(buttonTextWrapper1 != null))
            {
                return;
            }
            if (this.buttonTextWrapper == null)
            {
                obj5 = this.buttonTextWrapper;
            }
            else
            {
                this.buttonTextWrapper.Refresh();
                return;
            }
        }
        else if (this.textSizer == null)
        {
            obj5 = this.textSizer;
        }
        else
        {
            this.textSizer.Refresh();
            if (this.textSizer == null)
            {
                obj5 = this.textSizer;
            }
            else
            {
                this.textSizer.Recalculate();
                var obj6 = this.buttonTextWrapper;
                if (!(obj6 != null))
                {
                    return;
                }
                if (this.buttonTextWrapper == null)
                {
                    obj5 = this.buttonTextWrapper;
                }
                else
                {
                    this.buttonTextWrapper.Refresh();
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public LanguageButtonMenu() : base()
    {
        {} return;
    }
}
