// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5006

using Assets.Scripts.Game.Other;
using Assets.Scripts.Managers;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class RunConfigUi : MonoBehaviour
{
    public TextMeshProUGUI t_mapName; // 0x20
    public TextMeshProUGUI t_mapTier; // 0x28
    public TextMeshProUGUI t_silverMultiplier; // 0x30
    public TextMeshProUGUI t_challengeName; // 0x38
    public TextMeshProUGUI t_challengeDescription; // 0x40
    public Image mapOutline; // 0x48
    public GameObject challenge; // 0x50
    public GameObject challengeFailedOverlay; // 0x58
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void OnEnable()
    {
    }
    // RVA: 0x557800 VA: 0x180557800
    public void Start()
    {
        object obj7;
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        if (this.mapOutline == null)
        {
            obj7 = this.mapOutline;
        }
        else
        {
            RunConfig runConfig1 = MapController.runConfig;
            Material material1 = this.mapOutline.material;
            if (runConfig1 != null)
            {
                float real1;
                float real2;
                float real3;
                float real4;
                int num1 = runConfig1.mapTierIndex;
                RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                Color color1 = MyColorUtility.GetTierColor(num1);
                if (material1 == null)
                {
                    real1 = color1.a;
                    real2 = color1.b;
                    real3 = color1.g;
                    real4 = color1.r;
                }
                else
                {
                    float real5 = color1.r;
                    float real6 = color1.g;
                    float real7 = color1.b;
                    float real8 = color1.a;
                    float real9 = color1.r;
                    float real10 = color1.g;
                    float real11 = color1.b;
                    float real12 = color1.a;
                    material1.SetColor("_Color", new Color { r = real5, g = real6, b = real7, a = real8 });
                    int num2 = runConfig1.mapTierIndex;
                    TextMeshProUGUI textMeshProUgui1 = this.t_mapName;
                    color1 = MyColorUtility.GetTierColor(num2);
                    if (textMeshProUgui1 == null)
                    {
                        real1 = color1.a;
                        real2 = color1.b;
                        real3 = color1.g;
                        real4 = color1.r;
                    }
                    else
                    {
                        float real13 = color1.r;
                        float real14 = color1.g;
                        float real15 = color1.b;
                        float real16 = color1.a;
                        float real17 = color1.r;
                        float real18 = color1.g;
                        float real19 = color1.b;
                        float real20 = color1.a;
                        textMeshProUgui1.color = new Color { r = real13, g = real14, b = real15, a = real16 };
                        int num3 = runConfig1.mapTierIndex;
                        TextMeshProUGUI textMeshProUgui2 = this.t_mapTier;
                        color1 = MyColorUtility.GetTierColor(num3);
                        if (textMeshProUgui2 == null)
                        {
                            real1 = color1.a;
                            real2 = color1.b;
                            real3 = color1.g;
                            real4 = color1.r;
                        }
                        else
                        {
                            float real21 = color1.r;
                            float real22 = color1.g;
                            float real23 = color1.b;
                            float real24 = color1.a;
                            float real25 = color1.r;
                            float real26 = color1.g;
                            float real27 = color1.b;
                            float real28 = color1.a;
                            textMeshProUgui2.color = new Color { r = real21, g = real22, b = real23, a = real24 };
                            if (runConfig1.mapData == null)
                            {
                                obj7 = runConfig1.mapData;
                            }
                            else
                            {
                                TextMeshProUGUI textMeshProUgui3 = this.t_mapName;
                                string text1 = runConfig1.mapData.GetName();
                                if (textMeshProUgui3 != null)
                                {
                                    textMeshProUgui3.text = text1;
                                    TextMeshProUGUI textMeshProUgui4 = this.t_mapTier;
                                    Dictionary<string, string> dictionary21 = new Dictionary<string, string>();
                                    int num4 = runConfig1.mapTierIndex;
                                    int num5 = num4 + 1;
                                    string text2 = num5.ToString();
                                    if (dictionary21 != null)
                                    {
                                        dictionary21.Add("tier", text2);
                                        string text3 = LocalizationUtility.GetLocalizedString("Other", "TIER_SMART", dictionary21);
                                        if (textMeshProUgui4 != null)
                                        {
                                            textMeshProUgui4.text = text3;
                                            TextMeshProUGUI textMeshProUgui5 = this.t_silverMultiplier;
                                            float real29 = runConfig1.GetSilverMultiplier();
                                            object obj23 = (object)(real29);
                                            string text4 = string.Format("<sprite name=silver> <size=90%>{0}x", obj23);
                                            if (textMeshProUgui5 != null)
                                            {
                                                object obj28;
                                                textMeshProUgui5.text = text4;
                                                ChallengeData challengeData1 = runConfig1.challenge;
                                                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                                                if (!(challengeData1 != null))
                                                {
                                                    Transform transform1 = this.transform;
                                                    if (transform1 != null)
                                                    {
                                                        Transform transform2 = (Transform)(((Transform)(object)(transform1)).parent);
                                                        UiUtility.RebuildUi(transform2);
                                                        return;
                                                    }
                                                }
                                                else if (this.challenge == null)
                                                {
                                                    obj28 = this.challenge;
                                                }
                                                else
                                                {
                                                    this.challenge.SetActive(true);
                                                    if (runConfig1.challenge == null)
                                                    {
                                                        obj28 = runConfig1.challenge;
                                                    }
                                                    else
                                                    {
                                                        TextMeshProUGUI textMeshProUgui6 = this.t_challengeName;
                                                        string text5 = runConfig1.challenge.GetDisplayName();
                                                        if (textMeshProUgui6 != null)
                                                        {
                                                            textMeshProUgui6.text = ((text5 != null) ? text5 : "");
                                                            if (runConfig1.challenge == null)
                                                            {
                                                                obj28 = runConfig1.challenge;
                                                            }
                                                            else
                                                            {
                                                                TextMeshProUGUI textMeshProUgui7 = this.t_challengeDescription;
                                                                string text6 = (string)(runConfig1.challenge.GetUnlockRequirement());
                                                                if (textMeshProUgui7 != null)
                                                                {
                                                                    textMeshProUgui7.text = text6;
                                                                    Transform transform3 = this.transform;
                                                                    if (transform3 != null)
                                                                    {
                                                                        Transform transform4 = (Transform)(((Transform)(object)(transform3)).parent);
                                                                        UiUtility.RebuildUi(transform4);
                                                                        return;
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                                throw new NullReferenceException();
                                            }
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
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void Refresh()
    {
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public RunConfigUi() : base()
    {
        {} return;
    }
}
