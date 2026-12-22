using System.Collections;
using TMPro;
using Rewired;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Progression;
using Assets.Scripts._Data.ShopItems;
using Actors.Enemies;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5155

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class TabGridNavigation : MonoBehaviour
{
    public GameObject buttonsParent; // 0x20
    // RVA: 0x377C20 VA: 0x180377C20
    public void Set(Button tabButton)
    {
        var buttons = new List<Button>();
        foreach (Transform child in this.buttonsParent.transform)
        {
            Button b = child.GetComponent<Button>();
            if (b != null && b.gameObject.activeSelf) buttons.Add(b);
        }
        if (buttons.Count == 0) return;
        GridLayoutGroup grid = this.buttonsParent.GetComponent<GridLayoutGroup>();
        int columns = grid != null && grid.constraint == GridLayoutGroup.Constraint.FixedColumnCount ? grid.constraintCount : this.ComputeRowLengthByPosition(buttons);
        int rows = Mathf.CeilToInt((float)buttons.Count / columns);
        for (int i = 0; i < buttons.Count; i++)
        {
            int row = i / columns, column = i % columns;
            var nav = new Navigation { mode = Navigation.Mode.Explicit };
            nav.selectOnUp = row == 0 ? tabButton : buttons[i - columns];
            if (i + columns < buttons.Count) nav.selectOnDown = buttons[i + columns];
            else if (row == rows - 2) nav.selectOnDown = buttons[buttons.Count - 1];
            if (column > 0) nav.selectOnLeft = buttons[i - 1];
            if (column < columns - 1 && i + 1 < buttons.Count) nav.selectOnRight = buttons[i + 1];
            buttons[i].navigation = nav;
        }
    }
    // RVA: 0x3778C0 VA: 0x1803778C0
    public int ComputeRowLengthByPosition(List<Button> buttons)
    {
        TabGridNavigation.__c__DisplayClass2_0 obj5 = new TabGridNavigation.__c__DisplayClass2_0();
        if (this.buttonsParent == null)
        {
            GameObject gameObject1 = this.buttonsParent;
        }
        else
        {
            Func<Button, float> func22;
            Func<float, float> func25;
            RectTransform rectTransform1 = this.buttonsParent.GetComponent<RectTransform>();
            RuntimeHelpers.RunClassConstructor(typeof(LayoutRebuilder).TypeHandle);
            LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform1);
            RuntimeHelpers.RunClassConstructor(typeof(TabGridNavigation.__c).TypeHandle);
            Func<Button, float> func21 = TabGridNavigation.__c.__9__2_0;
            if (func21 != null)
            {
                func22 = func21;
            }
            else
            {
                TabGridNavigation.__c obj14 = TabGridNavigation.__c.__9;
                Func<Button, float> func23 = new Func<Button, float>(obj14._ComputeRowLengthByPosition_b__2_0);
                TabGridNavigation.__c.__9__2_0 = func23;
                func22 = func23;
            }
            IEnumerable<float> enumerable11 = Enumerable.Select<Button, float>(buttons, func22);
            IEnumerable<float> enumerable12 = Enumerable.Distinct<float>(enumerable11);
            Func<float, float> func24 = TabGridNavigation.__c.__9__2_1;
            if (func24 != null)
            {
                func25 = func24;
            }
            else
            {
                TabGridNavigation.__c obj20 = TabGridNavigation.__c.__9;
                Func<float, float> func26 = new Func<float, float>(obj20._ComputeRowLengthByPosition_b__2_1);
                TabGridNavigation.__c.__9__2_1 = func26;
                func25 = func26;
            }
            IOrderedEnumerable<float> orderedEnumerable11 = Enumerable.OrderByDescending<float, float>(enumerable12, func25);
            List<float> list11 = Enumerable.ToList<float>(orderedEnumerable11);
            if (list11 != null)
            {
                if (global::WebPort.Raw.L(list11)._size == 0)
                {
                    return 0;
                }
                float real1 = list11[0];
                if (obj5 != null)
                {
                    obj5.topRowY = real1;
                    Func<Button, bool> func27 = new Func<Button, bool>(obj5._ComputeRowLengthByPosition_b__2);
                    return Enumerable.Count<Button>(buttons, func27);
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public TabGridNavigation() : base()
    {
        {} return;
    }

    [Serializable]
    public sealed partial class __c
    {
        public static TabGridNavigation.__c __9; // static @0x0
        public static Func<Button, float> __9__2_0; // static @0x8
        public static Func<float, float> __9__2_1; // static @0x10
        // RVA: 0x379900 VA: 0x180379900
        static __c()
        {
            TabGridNavigation.__c obj1 = new TabGridNavigation.__c();
            TabGridNavigation.__c.__9 = obj1;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public __c() : base()
        {
        }
        // RVA: 0x379680 VA: 0x180379680
        public float _ComputeRowLengthByPosition_b__2_0(Button b)
        {
            if (b != null)
            {
                Transform transform1 = b.transform;
                if (transform1 != null)
                {
                    Vector3 vector31 = transform1.localPosition;
                    float real1 = vector31.x;
                    float real2 = vector31.y;
                    float real3 = vector31.z;
                    float real4 = (float)(UnityEngine.Mathf.Round(vector31.y * 100.0f));
                    return real4 / 100.0f;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3796D0 VA: 0x1803796D0
        public float _ComputeRowLengthByPosition_b__2_1(float y)
        {
            return y;
        }
    }

    public sealed partial class __c__DisplayClass2_0
    {
        public float topRowY; // 0x10
        // RVA: 0x34A570 VA: 0x18034A570
        public __c__DisplayClass2_0() : base()
        {
        }
        // RVA: 0x379730 VA: 0x180379730
        public bool _ComputeRowLengthByPosition_b__2(Button b)
        {
            if (b != null)
            {
                Transform transform1 = b.transform;
                if (transform1 != null)
                {
                    Vector3 vector31 = transform1.localPosition;
                    float real1 = vector31.x;
                    float real2 = vector31.y;
                    float real3 = vector31.z;
                    float real4 = (float)(UnityEngine.Mathf.Round(vector31.y * 100.0f));
                    float real5 = global::WebPort.Raw.Abs(real4 / 100.0f);
                    float real6 = global::WebPort.Raw.Abs(this.topRowY);
                    float real7 = (real5 > real6 ? real5 : real6) * 1e-06f;
                    float real8 = Mathf.Epsilon * 8.0f;
                    return ((real7 > real8 ? real7 : real8) > (global::WebPort.Raw.Abs(this.topRowY - real4 / 100.0f))) == true;
                }
            }
            throw new NullReferenceException();
        }
    }
}
