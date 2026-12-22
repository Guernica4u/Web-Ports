using System.Collections;
using System.Collections.Generic;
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
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5142

using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class RequirementsContainer : MonoBehaviour
{
    public RequirementPrefab[] reqContainers; // 0x20
    // RVA: 0x371530 VA: 0x180371530
    public void Set(UnlockableBase unlockable)
    {
        foreach (RequirementPrefab r in this.reqContainers) r.gameObject.SetActive(false);
        int next = 0;
        MyAchievement achievement = unlockable.GetUnlockRequirement();
        if (achievement != null)
        {
            this.reqContainers[next].gameObject.SetActive(true);
            this.reqContainers[next++].Set(achievement);
        }
        UnlockableBase required = unlockable.GetUnlockableRequirement();
        if (required == null) return;
        this.reqContainers[next].gameObject.SetActive(true);
        this.reqContainers[next].Set(required);
    }
    // RVA: 0x371480 VA: 0x180371480
    public void HideBar()
    {
        if (this.reqContainers != null)
        {
            goto L_180371523;
        }
        RequirementPrefab[] requirementPrefabArray1 = this.reqContainers;
        L_180371522:
        throw new NullReferenceException();
        L_180371523:
        int num1 = 0;
        RequirementPrefab[] requirementPrefabArray2 = this.reqContainers;
        while (!(num1 >= requirementPrefabArray2.Length))
        {
            object obj8;
            if (unchecked((uint)(num1)) >= unchecked((uint)(requirementPrefabArray2.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            RequirementPrefab requirementPrefab1 = requirementPrefabArray2[unchecked((long)(int)(num1))];
            if (requirementPrefab1 == null)
            {
                throw new NullReferenceException();
            }
            if (requirementPrefab1.progress == null)
            {
                throw new NullReferenceException();
            }
            requirementPrefab1.progress.SetActive(false);
            if (requirementPrefab1.t_progress == null)
            {
                throw new NullReferenceException();
            }
            requirementPrefab1.t_progress.text = "";
            num1 += 1;
        }
        return;
        L_18037151c:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public RequirementsContainer() : base()
    {
        {} return;
    }
}
