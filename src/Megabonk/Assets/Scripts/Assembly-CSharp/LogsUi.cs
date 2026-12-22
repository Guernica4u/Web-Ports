using System.Collections;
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
using Assets.Scripts.Game.Other;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5080

using Actors.Enemies;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Menu.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

public partial class LogsUi : MonoBehaviour
{
    public RectTransform content; // 0x20
    public RectTransform entryPrefab; // 0x28
    [global::System.NonSerialized] public List<MyButtonLog> logEntries; // 0x30
    [global::System.NonSerialized] public int page; // 0x38
    [global::System.NonSerialized] public int maxPages; // 0x3c
    [global::System.NonSerialized] public int entriesPerPage; // 0x40
    [global::System.NonSerialized] public List<EEnemy> enemies; // 0x48
    public TextMeshProUGUI t_pages; // 0x50
    public TextMeshProUGUI t_title; // 0x58
    public TabsExplicitNavigation entryNavigation; // 0x60
    [global::System.NonSerialized] public bool hasRefreshed; // 0x68
    public LogsDisplayEnemy logDisplay; // 0x70
    // RVA: 0x56D860 VA: 0x18056D860
    public void LateUpdate()
    {
        List<MyButtonLog> list11;
        if (this.hasRefreshed)
        {
            return;
        }
        this.hasRefreshed = true;
        this.TryInit();
        this.OpenPage(0, true);
        if (this.logEntries == null)
        {
            list11 = this.logEntries;
        }
        else
        {
            MyButtonLog myButtonLog1 = this.logEntries[0];
            RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
            ButtonManager.SetFirstButton(myButtonLog1);
            if (this.logEntries == null)
            {
                list11 = this.logEntries;
            }
            else
            {
                LogsDisplayEnemy logsDisplayEnemy1 = this.logDisplay;
                MyButtonLog myButtonLog2 = this.logEntries[0];
                if (myButtonLog2 != null)
                {
                    if (logsDisplayEnemy1 != null)
                    {
                        logsDisplayEnemy1.SetEnemy(myButtonLog2.eEnemy); return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x56D940 VA: 0x18056D940
    public void OnDisable()
    {
        this.hasRefreshed = false;
    }
    // RVA: 0x56DC50 VA: 0x18056DC50
    public void TryInit()
    {
        UiUtility.RebuildUi(this.transform);
        if (this.logEntries.Count == 0)
        {
            this.logEntries.Add(this.entryPrefab.GetComponent<MyButtonLog>());
            this.logEntries[0].StopHover();
        }
        this.entriesPerPage = Mathf.FloorToInt(this.content.rect.height / this.entryPrefab.rect.height);
        // guard: a collapsed layout would give a zero page size and an endless page count
        if (this.entriesPerPage < 1) this.entriesPerPage = 1;
        for (int i = 0; i < this.entriesPerPage - 1; i++)
            if (i >= this.logEntries.Count - 1) this.logEntries.Add(UnityEngine.Object.Instantiate<RectTransform>(this.entryPrefab, this.content).GetComponent<MyButtonLog>());
        this.enemies = Enum.GetValues(typeof(EEnemy)).Cast<EEnemy>().ToList();
        this.maxPages = Mathf.CeilToInt((float)this.enemies.Count / this.entriesPerPage);
        this.t_title.text = string.Format("Monster log [{0}/{1}]", LogUtility.GetNumUnlockedEntries(), LogUtility.GetNumMaxEntries());
    }
    // RVA: 0x56DB80 VA: 0x18056DB80
    public void Refresh()
    {
        List<MyButtonLog> list11;
        this.TryInit();
        this.OpenPage(0, true);
        if (this.logEntries == null)
        {
            list11 = this.logEntries;
        }
        else
        {
            MyButtonLog myButtonLog1 = this.logEntries[0];
            RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
            ButtonManager.SetFirstButton(myButtonLog1);
            if (this.logEntries == null)
            {
                list11 = this.logEntries;
            }
            else
            {
                LogsDisplayEnemy logsDisplayEnemy1 = this.logDisplay;
                MyButtonLog myButtonLog2 = this.logEntries[0];
                if (myButtonLog2 != null)
                {
                    if (logsDisplayEnemy1 != null)
                    {
                        logsDisplayEnemy1.SetEnemy(myButtonLog2.eEnemy); return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x56D950 VA: 0x18056D950
    public void OpenPage(int page, bool force = false)
    {
        object obj9;
        if (this.page == page)
        {
            goto L_18056dae8;
        }
        L_18056d9a3:
        int num1;
        if (page >= 0)
        {
            num1 = page;
        }
        else
        {
            int num2 = this.maxPages;
            num1 = num2 - 1;
        }
        int num3 = this.maxPages;
        int num4 = ((num1 < num3) ? num1 : 0);
        this.page = num4;
        int num5 = this.entriesPerPage;
        if (!(this.entriesPerPage <= 0))
        {
            goto L_18056daea;
        }
        L_18056dae7:
        int num6 = this.page;
        int num7 = num6 + 1;
        object obj5 = (object)(num7);
        int num8 = this.maxPages;
        object obj6 = (object)(num8);
        TextMeshProUGUI textMeshProUgui1 = this.t_pages;
        string text1 = string.Format("{0}/{1}", obj5, obj6);
        if (textMeshProUgui1 == null)
        {
            throw new NullReferenceException();
        }
        textMeshProUgui1.text = text1;
        if (this.entryNavigation == null)
        {
            obj9 = this.entryNavigation;
        }
        else
        {
            this.entryNavigation.Refresh();
            return;
        }
        throw new NullReferenceException();
        L_18056daea:
        int num10 = num4 * num5;
        int num11 = 0;
        while (true)
        {
            object obj10;
            if (this.enemies == null)
            {
                obj10 = this.enemies;
                break;
            }
            if (this.logEntries == null)
            {
                obj10 = this.enemies;
                obj9 = this.logEntries;
                break;
            }
            object obj11 = null;
            if (num11 + num10 >= global::WebPort.Raw.L(this.enemies)._size)
            {
                MyButtonLog myButtonLog1 = this.logEntries[num11];
                if (myButtonLog1 == null)
                {
                    break;
                }
                GameObject gameObject1 = myButtonLog1.gameObject;
                if (gameObject1 == null)
                {
                    break;
                }
                gameObject1.SetActive(false);
            }
            else
            {
                MyButtonLog myButtonLog2 = this.logEntries[num11];
                if (myButtonLog2 == null)
                {
                    break;
                }
                GameObject gameObject2 = myButtonLog2.gameObject;
                if (gameObject2 == null)
                {
                    break;
                }
                gameObject2.SetActive(true);
                if (this.logEntries == null)
                {
                    obj9 = this.logEntries;
                    break;
                }
                MyButtonLog myButtonLog3 = this.logEntries[num11];
                if (this.enemies == null)
                {
                    obj9 = this.enemies;
                    break;
                }
                EEnemy eEnemy1 = (EEnemy)(this.enemies[num11 + num10]);
                if (myButtonLog3 == null)
                {
                    break;
                }
                myButtonLog3.SetEnemy(eEnemy1, num11 + num10);
            }
            if (!(num11 + 1 < this.entriesPerPage))
            {
                goto L_18056dae7;
            }
            num11 += 1;
        }
        L_18056daeb:
        throw new NullReferenceException();
        L_18056dae8:
        if (!(force))
        {
            return;
        }
        goto L_18056d9a3;
    }
    // RVA: 0x56D850 VA: 0x18056D850
    public void FlipPage(int direction)
    {
        int num1 = this.page;
        this.OpenPage(direction + num1, false); return;
    }
    // RVA: 0x56E040 VA: 0x18056E040
    public void UpdatePageText()
    {
        int num1 = this.page;
        int num2 = num1 + 1;
        object obj5 = (object)(num2);
        int num3 = this.maxPages;
        object obj6 = (object)(num3);
        TextMeshProUGUI textMeshProUgui1 = this.t_pages;
        string text1 = string.Format("{0}/{1}", obj5, obj6);
        if (textMeshProUgui1 == null)
        {
            throw new NullReferenceException();
        }
        textMeshProUgui1.text = text1;
    }
    // RVA: 0x56E0F0 VA: 0x18056E0F0
    public LogsUi() : base()
    {
        List<MyButtonLog> list11 = new List<MyButtonLog>();
        this.logEntries = list11;
        this.page = -1;
        this.maxPages = 99;
        {} return;
    }
}
