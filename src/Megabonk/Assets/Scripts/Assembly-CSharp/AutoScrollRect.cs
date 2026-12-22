using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Rewired;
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
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5150

using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class AutoScrollRect : MonoBehaviour
{
    public ScrollRect scrollRect; // 0x20
    public RectTransform viewport; // 0x28
    public RectTransform content; // 0x30
    public GameObject lastSelected; // 0x38
    // RVA: 0x363B40 VA: 0x180363B40
    public void Update()
    {
        if (EventSystem.current == null) return;
        GameObject selected = EventSystem.current.currentSelectedGameObject;
        if (selected == null || !selected.transform.IsChildOf(this.content) || selected == this.lastSelected) return;
        this.EnsureVisible(selected.GetComponent<RectTransform>(), 20f);
        this.lastSelected = selected;
    }
    // RVA: 0x3637C0 VA: 0x1803637C0
    public void EnsureVisible(RectTransform target, float padding = 20.0f)
    {
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(this.content);
        var view = new Vector3[4];
        var item = new Vector3[4];
        this.viewport.GetWorldCorners(view);
        target.GetWorldCorners(item);
        float viewTop = this.viewport.InverseTransformPoint(view[1]).y, viewBottom = this.viewport.InverseTransformPoint(view[0]).y;
        float top = this.viewport.InverseTransformPoint(item[1]).y, bottom = this.viewport.InverseTransformPoint(item[0]).y;
        float offset = top > viewTop - padding ? top - (viewTop - padding) : viewBottom + padding > bottom ? bottom - (viewBottom + padding) : 0f;
        this.content.anchoredPosition -= new Vector2(0f, offset);
        SelectionArrow.Instance.Refresh();
    }
    // RVA: 0x363AA0 VA: 0x180363AA0
    public void ManualRefresh()
    {
        GameObject gameObject1 = this.lastSelected;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (gameObject1 == null)
        {
            return;
        }
        GameObject gameObject2 = this.lastSelected;
        if (gameObject2 == null)
        {
            throw new NullReferenceException();
        }
        RectTransform rectTransform1 = gameObject2.GetComponent<RectTransform>();
        this.EnsureVisible(rectTransform1, 20.0f);
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public AutoScrollRect() : base()
    {
        {} return;
    }
}
