using System.Linq;
using UnityEngine.UI;
using Easing = UnityEngine.UIElements.Experimental.Easing;
using Actors.Enemies;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5014

using Assets.Scripts.Managers;
using Assets.Scripts.UI;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Menu.Windows;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

public partial class EncounterUi : BaseEncounterWindow
{
    public TextMeshProUGUI t_name; // 0x20
    public TextMeshProUGUI t_description; // 0x28
    public GameObject b_generic; // 0x30
    [global::System.NonSerialized] public List<EncounterButton> genericButtons; // 0x38
    [global::System.NonSerialized] public List<EncounterButton> rarityButtons; // 0x40
    public GameObject particles; // 0x48
    public TabsExplicitNavigation tabsExplicitNavigation; // 0x50
    [global::System.NonSerialized] public EncounterOffer[] offers; // 0x58
    [global::System.NonSerialized] public float openedAtTime; // 0x60
    [global::System.NonSerialized] public int rebuildAfterFrames; // 0x64
    [global::System.NonSerialized] public bool needRebuild; // 0x68
    // RVA: 0x54DB20 VA: 0x18054DB20 Slot: 4
    public override void Open(EEncounter encounterType)
    {
        object obj10;
        object obj23;
        float real1 = Time.time;
        this.openedAtTime = real1;
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 != null)
        {
            goto L_18054df1d;
        }
        L_18054df16:
        throw new NullReferenceException();
        L_18054df1d:
        gameObject1.SetActive(true);
        if (this.particles == null)
        {
            throw new NullReferenceException();
        }
        GameObject gameObject2 = this.particles.gameObject;
        if (gameObject2 == null)
        {
            throw new NullReferenceException();
        }
        gameObject2.SetActive(true);
        if (DataManager.Instance == null)
        {
            throw new NullReferenceException();
        }
        EncounterData encounterData1 = DataManager.Instance.GetEncounter(encounterType);
        if (encounterData1 == null)
        {
            throw new NullReferenceException();
        }
        EncounterOffer[] encounterOfferArray1 = encounterData1.GetOffers();
        this.offers = encounterOfferArray1;
        TextMeshProUGUI textMeshProUgui1 = this.t_name;
        string text1 = encounterData1.GetName();
        if (textMeshProUgui1 == null)
        {
            throw new NullReferenceException();
        }
        textMeshProUgui1.text = text1;
        TextMeshProUGUI textMeshProUgui2 = this.t_description;
        string text2 = encounterData1.GetDescription();
        if (textMeshProUgui2 == null)
        {
            throw new NullReferenceException();
        }
        textMeshProUgui2.text = text2;
        List<EncounterButton> list11 = this.genericButtons;
        List<EncounterButton> list12 = !(encounterData1.HasRarity()) ? list11 : this.rarityButtons;
        if (list12 == null)
        {
            throw new NullReferenceException();
        }
        if (!(global::WebPort.Raw.L(list12)._size > 0))
        {
            if (this.b_generic == null)
            {
                throw new NullReferenceException();
            }
            EncounterButton encounterButton1 = this.b_generic.GetComponent<EncounterButton>();
            object obj21 = (global::WebPort.Raw.Add(list12, encounterButton1));
            EncounterButton encounterButton2 = list12[0];
            if (encounterButton2 == null)
            {
                throw new NullReferenceException();
            }
            encounterButton2.encounterUi = this;
            encounterButton2.index = 0;
        }
        this.HideButtons();
        if (this.offers == null)
        {
            throw new NullReferenceException();
        }
        EncounterData encounterData2 = encounterData1;
        List<EncounterButton> list13 = list12;
        int num1 = 0;
        while (true)
        {
            EncounterOffer[] encounterOfferArray2;
            int num2 = this.offers.Length;
            if (num1 >= num2 + 1)
            {
                break;
            }
            if (!(num1 < global::WebPort.Raw.L(list13)._size))
            {
                if (this.b_generic == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject3 = this.b_generic;
                Transform transform1 = this.b_generic.transform;
                if (transform1 == null)
                {
                    throw new NullReferenceException();
                }
                Transform transform2 = (Transform)(((Transform)(object)(transform1)).parent);
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                GameObject gameObject4 = UnityEngine.Object.Instantiate<GameObject>(gameObject3, transform2);
                if (gameObject4 == null)
                {
                    throw new NullReferenceException();
                }
                EncounterButton encounterButton3 = gameObject4.GetComponent<EncounterButton>();
                if (encounterButton3 == null)
                {
                    throw new NullReferenceException();
                }
                encounterButton3.encounterUi = this;
                encounterButton3.index = num1;
                object obj31 = (global::WebPort.Raw.Add(list13, encounterButton3));
            }
            EncounterButton encounterButton4 = list13[num1];
            if (encounterButton4 == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject5 = encounterButton4.gameObject;
            if (gameObject5 == null)
            {
                throw new NullReferenceException();
            }
            gameObject5.SetActive(true);
            if (this.offers == null)
            {
                throw new NullReferenceException();
            }
            int num3 = this.offers.Length;
            object obj34 = null;
            if (num1 <= num3 - 1)
            {
                EncounterButton encounterButton5 = list13[num1];
                if (this.offers == null)
                {
                    throw new NullReferenceException();
                }
                if (unchecked((uint)(num1)) >= unchecked((uint)(this.offers.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                EncounterOffer encounterOffer1 = this.offers[unchecked((long)(int)(num1))];
                bool flag2 = encounterData2.HasRarity();
                if (encounterButton5 == null)
                {
                    throw new NullReferenceException();
                }
                encounterButton5.SetOffer(encounterOffer1, flag2);
            }
            else
            {
                EncounterButton encounterButton6 = list13[num1];
                if (this.offers == null)
                {
                    throw new NullReferenceException();
                }
                if (encounterButton6 == null)
                {
                    throw new NullReferenceException();
                }
                int num4 = this.offers.Length;
                encounterButton6.SetDeclineOffer(num4);
            }
            if (this.offers == null)
            {
                throw new NullReferenceException();
            }
            num1 += 1;
        }
        TabsExplicitNavigation tabsExplicitNavigation1 = this.tabsExplicitNavigation;
        if (tabsExplicitNavigation1 == null)
        {
            throw new NullReferenceException();
        }
        tabsExplicitNavigation1.Refresh();
        this.rebuildAfterFrames = 3;
        return;
        L_18054df1c:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x54D980 VA: 0x18054D980
    public void Update() => this.KeyboardInput();
    // RVA: 0x54D980 VA: 0x18054D980
    public void KeyboardInput()
    {
        if (this.openedAtTime + 0.15f > Time.time) return;
        int i = NumberKey();
        if (i >= 0 && i < this.offers.Length) this.ChooseOffer(i);
    }
    // RVA: 0x54DA60 VA: 0x18054DA60
    public void LateUpdate()
    {
        if (this.rebuildAfterFrames < 0)
        {
            return;
        }
        int num1 = unchecked((int)(this.rebuildAfterFrames));
        int num2 = unchecked((int)(num1 - 1));
        this.rebuildAfterFrames = num2;
        if (num2 != 0)
        {
            return;
        }
        Transform transform1 = this.transform;
        UiUtility.RebuildUi(transform1);
        RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
        ButtonManager.Refresh(); return;
    }
    // RVA: 0x54D780 VA: 0x18054D780
    public void HideButtons()
    {
        foreach (EncounterButton b in this.genericButtons) b.gameObject.SetActive(false);
        foreach (EncounterButton b in this.rarityButtons) b.gameObject.SetActive(false);
    }
    // RVA: 0x54DAD0 VA: 0x18054DAD0 Slot: 5
    public override void OnClose()
    {
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 != null)
        {
            gameObject1.SetActive(false);
            if (this.particles == null)
            {
                GameObject gameObject2 = this.particles;
            }
            else
            {
                GameObject gameObject3 = this.particles.gameObject;
                if (gameObject3 != null)
                {
                    gameObject3.SetActive(false); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x54D6F0 VA: 0x18054D6F0 Slot: 6
    public override void ChooseOffer(int index)
    {
        if (index >= this.offers.Length) return;
        this.offers[index].ApplyEffects(true);
        UiManager.Instance.encounterWindows.RewardFinished();
    }
    // RVA: 0x54DF30 VA: 0x18054DF30
    public EncounterUi() : base()
    {
        List<EncounterButton> list11 = new List<EncounterButton>();
        this.genericButtons = list11;
        List<EncounterButton> list12 = new List<EncounterButton>();
        this.rarityButtons = list12;
        this.rebuildAfterFrames = -1;
    }
}
