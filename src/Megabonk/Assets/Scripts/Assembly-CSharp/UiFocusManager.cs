using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.UI;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Progression;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5193

using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

using static __SharedBodyStubs;

public partial class UiFocusManager : MonoBehaviour
{
    [global::System.NonSerialized] public GameObject lastSelected; // 0x20
    // RVA: 0x393840 VA: 0x180393840
    public void Update()
    {
        EventSystem es = EventSystem.current;
        if (es == null) return;
        if (es.currentSelectedGameObject != null) { this.lastSelected = es.currentSelectedGameObject; return; }
        if (this.lastSelected != null && Input.GetMouseButtonDown(0)) es.SetSelectedGameObject(this.lastSelected);
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public UiFocusManager() : base()
    {
        {} return;
    }
}
