using System.Collections;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5016

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

public partial class MicrowaveUi : BaseEncounterWindow
{
    public GameObject itemPrefab; // 0x20
    [global::System.NonSerialized] public List<MicrowaveItemButton> itemPrefabs; // 0x28
    public TextMeshProUGUI t_price; // 0x30
    // RVA: 0x551620 VA: 0x180551620 Slot: 4
    public override unsafe void Open(EEncounter encounterType)
    {
        this.gameObject.SetActive(true);
        EItemRarity rarity = InteractableMicrowave.currentlyInteracting.__field_rarity;
        if (this.itemPrefabs == null)
        {
            this.itemPrefabs = new List<MicrowaveItemButton>();
            this.itemPrefabs.Add(this.itemPrefab.GetComponent<MicrowaveItemButton>());
        }
        List<EItem> items = new List<EItem>();
        foreach (EItem item in MyPlayer.Instance.inventory.itemInventory.items.Keys)
        {
            if (DataManager.Instance.GetItem(item).rarity == rarity)
            {
                items.Add(item);
            }
        }
        foreach (MicrowaveItemButton button in this.itemPrefabs)
        {
            button.gameObject.SetActive(false);
        }
        for (int i = 0; i < items.Count; i++)
        {
            if (this.itemPrefabs.Count <= i)
            {
                GameObject go = UnityEngine.Object.Instantiate<GameObject>(this.itemPrefab, this.itemPrefab.transform.parent);
                this.itemPrefabs.Add(go.GetComponent<MicrowaveItemButton>());
            }
            MicrowaveItemButton button = this.itemPrefabs[i];
            button.gameObject.SetActive(true);
            button.Set(this, items[i]);
        }
        this.t_price.text = string.Format("<size=110%><sprite name=gold></size> {0}", InteractableMicrowave.currentlyInteracting.GetPrice());
    }
    // RVA: 0x551DA0 VA: 0x180551DA0
    public void Update()
    {
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 != null)
        {
            if (!(gameObject1.activeInHierarchy))
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
            if (!(MyInputManager.GetButtonDown(MyInputManager.UICancel)))
            {
                return;
            }
            if (UiManager.Instance == null)
            {
                var obj2 = UiManager.Instance;
            }
            else
            {
                EncounterWindows encounterWindows1 = UiManager.Instance.encounterWindows;
                if (encounterWindows1 != null)
                {
                    encounterWindows1.RewardFinished(); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x551CF0 VA: 0x180551CF0
    public void SelectUpgrade(EItem eItem)
    {
        RuntimeHelpers.RunClassConstructor(typeof(InteractableMicrowave).TypeHandle);
        InteractableMicrowave interactableMicrowave1 = InteractableMicrowave.currentlyInteracting;
        if (interactableMicrowave1 != null)
        {
            interactableMicrowave1.UseMicrowave(eItem);
            if (UiManager.Instance == null)
            {
                var obj2 = UiManager.Instance;
            }
            else
            {
                EncounterWindows encounterWindows1 = UiManager.Instance.encounterWindows;
                if (encounterWindows1 != null)
                {
                    encounterWindows1.RewardFinished(); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5515D0 VA: 0x1805515D0
    public void CloseScreen()
    {
        if (UiManager.Instance == null)
        {
            var obj1 = UiManager.Instance;
        }
        else
        {
            EncounterWindows encounterWindows1 = UiManager.Instance.encounterWindows;
            if (encounterWindows1 != null)
            {
                encounterWindows1.RewardFinished(); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x351150 VA: 0x180351150 Slot: 5
    public override void OnClose()
    {
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        gameObject1.SetActive(false); return;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 6
    public override void ChooseOffer(int index)
    {
    }
    // RVA: 0x352DB0 VA: 0x180352DB0
    public MicrowaveUi() : base()
    {
    }
}
