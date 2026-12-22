using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.Video;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4922

using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class AlwaysUi : MonoBehaviour
{
    public UiTextPopup UiTextPopup; // 0x20
    public SelectionArrow selectionArrow; // 0x28
    public GameObject resolutionWindow; // 0x30
    public GameObject languageWindow; // 0x38
    public DynamicWindows dynamicWindows; // 0x40
    public ConfigWarning configWarning; // 0x48
    public TooltipNew tooltipNew; // 0x50
    public static AlwaysUi Instance; // static @0x0
    // RVA: 0x515840 VA: 0x180515840
    public void Awake()
    {
        AlwaysUi alwaysUi1 = AlwaysUi.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (alwaysUi1 != null)
        {
            GameObject gameObject1 = this.gameObject;
            UnityEngine.Object.Destroy(gameObject1); return;
        }
        else
        {
            AlwaysUi.Instance = this;
#if UNITY_WEBGL && !UNITY_EDITOR
            this.Vd_SetupBufferingVideos();
#endif
            return;
        }
    }
    // RVA: 0x515920 VA: 0x180515920
    public void OpenLanguageWindow()
    {
        if (this.languageWindow == null)
        {
            throw new NullReferenceException();
        }
        this.languageWindow.SetActive(true); return;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void OnGUI()
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void OnApplicationFocus(bool hasFocus)
    {
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void OnApplicationPause()
    {
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public AlwaysUi() : base()
    {
        {} return;
    }
}
