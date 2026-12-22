// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5102

using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class QuickQuestContainer : MonoBehaviour
{
    public RawImage icon; // 0x20
    public RawImage progress; // 0x28
    public TextMeshProUGUI t_name; // 0x30
    public TextMeshProUGUI t_desc; // 0x38
    public TextMeshProUGUI t_progress; // 0x40
    [global::System.NonSerialized] public MyAchievement currentAchievement; // 0x48
    // RVA: 0x5769C0 VA: 0x1805769C0
    public void Awake()
    {
        Action<Locale> action11 = new Action<Locale>(this.OnLocaleChanged);
        LocalizationSettings.SelectedLocaleChanged += action11; return;
    }
    // RVA: 0x576A30 VA: 0x180576A30
    public void OnDestroy()
    {
        Action<Locale> action11 = new Action<Locale>(this.OnLocaleChanged);
        LocalizationSettings.SelectedLocaleChanged -= action11; return;
    }
    // RVA: 0x576AA0 VA: 0x180576AA0
    public void OnLocaleChanged(Locale obj)
    {
        this.SetQuest(this.currentAchievement); return;
    }
    // RVA: 0x576AB0 VA: 0x180576AB0
    public void SetQuest(MyAchievement ach)
    {
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (ach == null)
        {
            return;
        }
        this.currentAchievement = ach;
        if (ach != null)
        {
            RawImage rawImage1 = this.icon;
            Texture texture1 = ach.GetIcon();
            if (rawImage1 != null)
            {
                rawImage1.texture = texture1;
                TextMeshProUGUI textMeshProUgui1 = this.t_name;
                string text1 = ach.GetDisplayName();
                if (textMeshProUgui1 != null)
                {
                    textMeshProUgui1.text = text1;
                    TextMeshProUGUI textMeshProUgui2 = this.t_desc;
                    string text2 = (string)(ach.GetUnlockRequirement());
                    if (textMeshProUgui2 != null)
                    {
                        textMeshProUgui2.text = text2;
                        float real1 = ach.GetProgress();
                        if (this.progress == null)
                        {
                            RawImage rawImage2 = this.progress;
                        }
                        else
                        {
                            Transform transform1 = this.progress.transform;
                            if (transform1 != null)
                            {
                                float real3;
                                float real4;
                                float real5;
                                float real6;
                                float num1 = (1f);
                                float num2 = (1f);
                                transform1.localScale = new Vector3 { x = real1, y = 1.0f, z = 1.0f };
                                RawImage rawImage3 = this.progress;
                                RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                                Color color1 = MyColorUtility.GetRedToGreenGradient(real1);
                                if (rawImage3 == null)
                                {
                                    real3 = color1.a;
                                    real4 = color1.b;
                                    real5 = color1.g;
                                    real6 = color1.r;
                                }
                                else
                                {
                                    float real7 = color1.r;
                                    float real8 = color1.g;
                                    float real9 = color1.b;
                                    float real10 = color1.a;
                                    float real11 = color1.r;
                                    float real12 = color1.g;
                                    float real13 = color1.b;
                                    float real14 = color1.a;
                                    rawImage3.color = new Color { r = real7, g = real8, b = real9, a = real10 };
                                    TextMeshProUGUI textMeshProUgui3 = this.t_progress;
                                    color1 = MyColorUtility.GetRedToGreenGradient(real1);
                                    float real15 = (1.0f - color1.g) * 0.5f + color1.g;
                                    float real16 = (1.0f - color1.b) * 0.5f + color1.b;
                                    float real17 = (1.0f - color1.r) * 0.5f + color1.r;
                                    float real18 = (1.0f - color1.a) * 0.5f + color1.a;
                                    if (textMeshProUgui3 == null)
                                    {
                                        real3 = color1.a;
                                        real4 = color1.b;
                                        real5 = color1.g;
                                        real6 = color1.r;
                                    }
                                    else
                                    {
                                        num1 = real15;
                                        num2 = real16;
                                        float real20 = (1.0f - color1.a) * 0.5f + color1.a;
                                        textMeshProUgui3.color = new Color { r = real17, g = num1, b = num2, a = real18 };
                                        TextMeshProUGUI textMeshProUgui4 = this.t_progress;
                                        int num3 = ach.GetCurrentValue();
                                        object obj21 = (object)(num3);
                                        int num5 = ach.targetValue;
                                        object obj22 = (object)(num5);
                                        string text3 = string.Format("{0} / {1}", obj21, obj22);
                                        if (textMeshProUgui4 != null)
                                        {
                                            textMeshProUgui4.text = text3;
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
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public QuickQuestContainer() : base()
    {
        {} return;
    }
}
