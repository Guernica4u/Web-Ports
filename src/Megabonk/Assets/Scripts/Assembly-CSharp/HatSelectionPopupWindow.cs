using System.Collections;
using System.Linq;
using TMPro;
using Rewired;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.UI;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Progression;
using Assets.Scripts._Data.ShopItems;
using Actors.Enemies;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5090

using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs;
using Assets.Scripts._Data.Hats;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class HatSelectionPopupWindow : Window
{
    public HatSelection hatSelection; // 0x50
    [global::System.NonSerialized] public List<MyButtonHat> hatButtons; // 0x58
    public GameObject hatButtonPrefab; // 0x60
    [global::System.NonSerialized] public HatData selectedHatBeforeOpenWindow; // 0x68
    public MyButton b_hats; // 0x70
    [global::System.NonSerialized] public HatData hatDataHover; // 0x78
    public RectTransform windowRect; // 0x80
    // RVA: 0x567CF0 VA: 0x180567CF0
    public void Update()
    {
        base.Update();
        if (Input.GetKeyDown(KeyCode.Mouse0) && !RectTransformUtility.RectangleContainsScreenPoint(this.windowRect, Input.mousePosition, null)) this.gameObject.SetActive(false);
    }
    // RVA: 0x567530 VA: 0x180567530
    public void FindStartButton(HatData hatData)
    {
        MyButtonHat start = this.hatButtons[0];
        foreach (MyButtonHat b in this.hatButtons) if (b.hatData == hatData) { start = b; break; }
        this.startBtn = start;
        foreach (MyButtonHat b in this.hatButtons) b.SetSelected(b.hatData == hatData);
    }
    // RVA: 0x567950 VA: 0x180567950
    public void RefreshHatButtons(List<HatData> availableHats, HatData selectedHat)
    {
        object obj9;
        if (this.hatButtons == null)
        {
            goto L_180567c3d;
        }
        L_180567a67:
        if (availableHats != null)
        {
            goto L_180567c3f;
        }
        L_180567c3c:
        throw new NullReferenceException();
        L_180567c3f:
        int num1 = 0;
        while (!(num1 >= global::WebPort.Raw.L(availableHats)._size))
        {
            object obj7;
            if (this.hatButtons == null)
            {
                throw new NullReferenceException();
            }
            if (global::WebPort.Raw.L(this.hatButtons)._size > num1)
            {
                List<MyButtonHat> list11 = this.hatButtons;
            }
            else
            {
                if (this.hatButtonPrefab == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject1 = this.hatButtonPrefab;
                Transform transform1 = this.hatButtonPrefab.transform;
                if (transform1 == null)
                {
                    throw new NullReferenceException();
                }
                Transform transform2 = (Transform)(((Transform)(object)(transform1)).parent);
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, transform2);
                if (gameObject2 == null)
                {
                    throw new NullReferenceException();
                }
                MyButtonHat myButtonHat1 = gameObject2.GetComponent<MyButtonHat>();
                if (this.hatButtons == null)
                {
                    throw new NullReferenceException();
                }
                object obj15 = (global::WebPort.Raw.Add(this.hatButtons, myButtonHat1));
            }
            if (this.hatButtons == null)
            {
                throw new NullReferenceException();
            }
            MyButtonHat myButtonHat2 = this.hatButtons[num1];
            HatData hatData1 = availableHats[num1];
            if (myButtonHat2 == null)
            {
                throw new NullReferenceException();
            }
            myButtonHat2.Set(hatData1);
            HatData hatData2 = availableHats[num1];
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            bool flag1 = (hatData2 == selectedHat);
            if (this.hatButtons == null)
            {
                throw new NullReferenceException();
            }
            object obj19 = null;
            if (flag1)
            {
                MyButtonHat myButtonHat3 = this.hatButtons[num1];
                this.startBtn = myButtonHat3;
                if (this.hatButtons == null)
                {
                    throw new NullReferenceException();
                }
                MyButtonHat myButtonHat4 = this.hatButtons[num1];
                if (myButtonHat4 == null)
                {
                    throw new NullReferenceException();
                }
                myButtonHat4.SetSelected(true);
                num1 += 1;
            }
            else
            {
                MyButtonHat myButtonHat5 = this.hatButtons[num1];
                if (myButtonHat5 == null)
                {
                    throw new NullReferenceException();
                }
                myButtonHat5.SetSelected(false);
                num1 += 1;
            }
        }
        this.FindAllButtonsInWindow(); return;
        goto L_180567c3e;
        L_180567c3d:
        List<MyButtonHat> list12 = new List<MyButtonHat>();
        this.hatButtons = list12;
        if (this.hatButtonPrefab == null)
        {
            throw new NullReferenceException();
        }
        List<MyButtonHat> list13 = this.hatButtons;
        MyButtonHat myButtonHat6 = this.hatButtonPrefab.GetComponent<MyButtonHat>();
        if (list13 == null)
        {
            throw new NullReferenceException();
        }
        object obj26 = (global::WebPort.Raw.Add(list13, myButtonHat6));
        goto L_180567a67;
        L_180567c3e: ;
    }
    // RVA: 0x5677F0 VA: 0x1805677F0
    public void HoverButton(HatData hatData)
    {
        unsafe
        {
            this.hatDataHover = hatData;
            if (this.hatSelection == null)
            {
                throw new NullReferenceException();
            }
            RuntimeHelpers.RunClassConstructor(typeof(HatSelection).TypeHandle);
            if (HatSelection.A_HatHover == null)
            {
                Action<HatData> action11 = HatSelection.A_HatHover;
            }
            else
            {
                HatSelection.A_HatHover.Invoke(hatData);
            }
            return;
        }
    }
    // RVA: 0x567C50 VA: 0x180567C50
    public void StopHoverButton(HatData hatData)
    {
        HatData hatData1 = this.hatDataHover;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (hatData1 != hatData)
        {
            return;
        }
        this.hatDataHover = null;
        if (this.hatSelection == null)
        {
            throw new NullReferenceException();
        }
        this.hatSelection.HoverHat(this.selectedHatBeforeOpenWindow);
    }
    // RVA: 0x567350 VA: 0x180567350
    public void ClickButton(HatData hatData)
    {
        unsafe
        {
            EHat eHat1;
            object obj9;
            this.selectedHatBeforeOpenWindow = hatData;
            if (this.hatSelection != null)
            {
                goto L_18056751d;
            }
            HatSelection hatSelection1 = this.hatSelection;
            L_18056751c:
            throw new NullReferenceException();
            L_18056751d:
            HatSelection hatSelection2 = this.hatSelection;
            this.hatSelection.CheckInit(false);
            hatSelection2.selectedHatData = hatData;
            HatData hatData1 = hatSelection2.selectedHatData;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(hatData1 != null))
            {
                eHat1 = default;
            }
            else
            {
                if (hatSelection2.selectedHatData == null)
                {
                    throw new NullReferenceException();
                }
                var obj10 = hatSelection2.selectedHatData;
                eHat1 = hatSelection2.selectedHatData.eHat;
            }
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 == null)
            {
                throw new NullReferenceException();
            }
            if (saveManager1.config == null)
            {
                throw new NullReferenceException();
            }
            Preferences preferences1 = saveManager1.config.preferences;
            if (preferences1 == null)
            {
                throw new NullReferenceException();
            }
            preferences1.SetCharacterHat(hatSelection2.character, eHat1);
            HatSelectionPopupWindow hatSelectionPopupWindow1 = hatSelection2.hatSelectionPopupWindow;
            if (hatSelectionPopupWindow1 == null)
            {
                throw new NullReferenceException();
            }
            hatSelectionPopupWindow1.FindStartButton(hatSelection2.selectedHatData);
            hatSelection2.UpdateHatText();
            RuntimeHelpers.RunClassConstructor(typeof(HatSelection).TypeHandle);
            Action action1 = HatSelection.A_HatChanged;
            if (action1 != null)
            {
                action1.Invoke();
            }
            GameObject gameObject1 = this.gameObject;
            if (gameObject1 == null)
            {
                throw new NullReferenceException();
            }
            gameObject1.SetActive(false); return;
        }
    }
    // RVA: 0x351150 VA: 0x180351150
    public void CloseWindow()
    {
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        gameObject1.SetActive(false); return;
    }
    // RVA: 0x567880 VA: 0x180567880
    public void OnDisable()
    {
        unsafe
        {
            base.OnDisable();
            if (this.hatSelection == null)
            {
                throw new NullReferenceException();
            }
            HatData hatData1 = this.selectedHatBeforeOpenWindow;
            RuntimeHelpers.RunClassConstructor(typeof(HatSelection).TypeHandle);
            if (HatSelection.A_HatHover == null)
            {
                Action<HatData> action11 = HatSelection.A_HatHover;
            }
            else
            {
                HatSelection.A_HatHover.Invoke(hatData1);
            }
            MyButton myButton1 = this.b_hats;
            RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
            ButtonManager.ForceHoverButton(myButton1); return;
        }
    }
    // RVA: 0x370A90 VA: 0x180370A90
    public HatSelectionPopupWindow() : base()
    {
    }
}
