using System.Collections;
using UnityEngine.Rendering.PostProcessing;
using Assets.Scripts.Managers;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5094

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class MapSelectionWindow : MonoBehaviour
{
    public GameObject mapEntryPrefab; // 0x20
    public SelectionGroupToggleSingle selectionGroup; // 0x28
    // RVA: 0x570E30 VA: 0x180570E30
    public void InitButtons()
    {
        int i = 0;
        foreach (MapData map in DataManager.Instance.maps.OrderBy(a => a.unlockOrder).ToList())
        {
            GameObject entry = i <= 0 ? this.mapEntryPrefab : UnityEngine.Object.Instantiate<GameObject>(this.mapEntryPrefab, this.mapEntryPrefab.transform.parent);
            entry.GetComponent<MapEntry>().Set(map);
            i++;
        }
        Transform list = this.mapEntryPrefab.transform.parent;
        for (int c = 0; c < list.childCount; c++)
        {
            Button b = list.GetChild(c).GetComponent<Button>();
            Navigation nav = b.navigation;
            if (c > 0) nav.selectOnUp = list.GetChild(c - 1).GetComponent<Button>();
            if (c < list.childCount - 1) nav.selectOnDown = list.GetChild(c + 1).GetComponent<Button>();
            b.navigation = nav;
        }
        this.selectionGroup.FindButtons();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public MapSelectionWindow() : base()
    {
        {} return;
    }

    [Serializable]
    public sealed partial class __c
    {
        public static MapSelectionWindow.__c __9; // static @0x0
        public static Func<MapData, int> __9__2_0; // static @0x8
        // RVA: 0x57B620 VA: 0x18057B620
        static __c()
        {
            MapSelectionWindow.__c obj1 = new MapSelectionWindow.__c();
            MapSelectionWindow.__c.__9 = obj1;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public __c() : base()
        {
        }
        // RVA: 0x57B4A0 VA: 0x18057B4A0
        public int _InitButtons_b__2_0(MapData a)
        {
            if (a == null)
            {
                throw new NullReferenceException();
            }
            int num1 = a.unlockOrder;
            return num1;
        }
    }
}
