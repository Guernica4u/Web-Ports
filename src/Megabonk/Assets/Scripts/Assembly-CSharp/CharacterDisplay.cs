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
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts._Data;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5064

using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs;
using Assets.Scripts._Data.Hats;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class CharacterDisplay : MonoBehaviour
{
    public PlayerRenderer playerRenderer; // 0x20
    public LayerMask layerMask; // 0x28
    [global::System.NonSerialized] public CharacterData currentCharacter; // 0x30
    public Material lockedMaterial; // 0x38
    [global::System.NonSerialized] public bool usingNonOwnedSkin; // 0x40
    // RVA: 0x565710 VA: 0x180565710
    public void Start()
    {
        Action<MyButtonCharacter> action11 = MyButtonCharacter.A_Select;
        Action<MyButtonCharacter> action12 = new Action<MyButtonCharacter>(this.OnCharacterSelected);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<MyButtonCharacter> action13 = delegate1 as Action<MyButtonCharacter>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MyButtonCharacter.A_Select = action13;
            Action<MyButtonCharacter> action14 = delegate1 as Action<MyButtonCharacter>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyButtonCharacter.A_Select = null;
        }
        Action<SkinContainer> action15 = SkinContainer.A_Hover;
        Action<SkinContainer> action16 = new Action<SkinContainer>(this.OnSkinSelected);
        Delegate delegate2 = Delegate.Combine(action15, action16);
        if (delegate2 != null)
        {
            Action<SkinContainer> action17 = delegate2 as Action<SkinContainer>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            SkinContainer.A_Hover = action17;
            Action<SkinContainer> action18 = delegate2 as Action<SkinContainer>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SkinContainer.A_Hover = null;
        }
        Action<SkinContainer> action19 = SkinContainer.A_HoverMouse;
        Action<SkinContainer> action110 = new Action<SkinContainer>(this.OnSkinSelected);
        Delegate delegate3 = Delegate.Combine(action19, action110);
        if (delegate3 != null)
        {
            Action<SkinContainer> action111 = delegate3 as Action<SkinContainer>;
            if (action111 == null)
            {
                throw new InvalidCastException();
            }
            SkinContainer.A_HoverMouse = action111;
            Action<SkinContainer> action112 = delegate3 as Action<SkinContainer>;
            if (action112 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SkinContainer.A_HoverMouse = null;
        }
        Action<SkinContainer> action113 = SkinSelection.A_ForceSkinDisplay;
        Action<SkinContainer> action114 = new Action<SkinContainer>(this.OnSkinSelected);
        Delegate delegate4 = Delegate.Combine(action113, action114);
        if (delegate4 != null)
        {
            Action<SkinContainer> action115 = delegate4 as Action<SkinContainer>;
            if (action115 == null)
            {
                throw new InvalidCastException();
            }
            SkinSelection.A_ForceSkinDisplay = action115;
            Action<SkinContainer> action116 = delegate4 as Action<SkinContainer>;
            if (action116 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SkinSelection.A_ForceSkinDisplay = null;
        }
        Action action1 = MapSelectionUi.A_MapSelectionEnabled;
        Action action2 = new Action(this.OnMapSelectionEnabled);
        Delegate delegate5 = Delegate.Combine(action1, action2);
        if (delegate5 != null)
        {
            Action action = delegate5 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            MapSelectionUi.A_MapSelectionEnabled = action;
            Action action3 = delegate5 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MapSelectionUi.A_MapSelectionEnabled = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(HatSelection).TypeHandle);
        Action action4 = HatSelection.A_HatChanged;
        Action action5 = new Action(this.OnHatChanged);
        Delegate delegate6 = Delegate.Combine(action4, action5);
        if (delegate6 != null)
        {
            Action action6 = delegate6 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            HatSelection.A_HatChanged = action6;
            Action action7 = delegate6 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            HatSelection.A_HatChanged = null;
        }
        Action<HatData> action117 = HatSelection.A_HatHover;
        Action<HatData> action118 = new Action<HatData>(this.OnHatHover);
        Delegate delegate7 = Delegate.Combine(action117, action118);
        if (delegate7 != null)
        {
            Action<HatData> action119 = delegate7 as Action<HatData>;
            if (action119 == null)
            {
                throw new InvalidCastException();
            }
            HatSelection.A_HatHover = action119;
            Action<HatData> action120 = delegate7 as Action<HatData>;
            if (action120 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            HatSelection.A_HatHover = null;
        }
    }
    // RVA: 0x564A50 VA: 0x180564A50
    public void OnCharacterSelected(CharacterData characterData)
    {
        if (characterData == null || this.currentCharacter == characterData) return;
        CharacterData c = characterData.isEnabled ? characterData : null;
        this.currentCharacter = c;
        this.playerRenderer.SetCharacter(c, null, Vector3.zero);
        this.playerRenderer.SetIdle();
        this.playerRenderer.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        if (!MyAchievements.IsUnlocked(c, out string requirement)) this.playerRenderer.SetMaterial(this.lockedMaterial);
    }
    // RVA: 0x564CA0 VA: 0x180564CA0
    public void OnCharacterSelected(MyButtonCharacter btn)
    {
        if (btn == null)
        {
            throw new NullReferenceException();
        }
        this.OnCharacterSelected(btn.characterData); return;
    }
    // RVA: 0x565640 VA: 0x180565640
    public void OnSkinSelected(SkinContainer skinContainer)
    {
        string num1 = default;
        if (skinContainer != null)
        {
            SkinData skinData1 = skinContainer.skin;
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            if (!(MyAchievements.IsUnlocked(skinData1, out num1)))
            {
                return;
            }
            SkinData skinData2 = skinContainer.skin;
            bool flag2 = MyAchievements.IsPurchased(skinData2);
            this.usingNonOwnedSkin = !(flag2);
            if (this.playerRenderer == null)
            {
                var obj7 = this.playerRenderer;
            }
            else
            {
                this.playerRenderer.SetSkin(skinContainer.skin);
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5654D0 VA: 0x1805654D0
    public void OnMapSelectionEnabled()
    {
        if (!this.usingNonOwnedSkin) return;
        foreach (SkinData s in DataManager.Instance.GetSkins(this.currentCharacter.eCharacter))
            if ((int)s.skinType == 0) this.playerRenderer.SetSkin(s);
    }
    // RVA: 0x5653A0 VA: 0x1805653A0
    public void OnHatChanged()
    {
        PlayerRenderer playerRenderer1 = this.playerRenderer;
        DataManager dataManager1 = DataManager.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            object obj8;
            CharacterData characterData1;
            if (saveManager1.config == null)
            {
                obj8 = saveManager1.config;
            }
            else if (this.currentCharacter == null)
            {
                obj8 = saveManager1.config;
                characterData1 = this.currentCharacter;
            }
            else
            {
                Preferences preferences1 = saveManager1.config.preferences;
                if (preferences1 == null)
                {
                    obj8 = saveManager1.config;
                    characterData1 = this.currentCharacter;
                }
                else
                {
                    EHat eHat1 = preferences1.GetCharacterHat(this.currentCharacter.eCharacter);
                    if (dataManager1 != null)
                    {
                        HatData hatData1 = dataManager1.GetHat(eHat1);
                        if (playerRenderer1 != null)
                        {
                            playerRenderer1.SetHat(hatData1); return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5654B0 VA: 0x1805654B0
    public void OnHatHover(HatData hatData)
    {
        if (this.playerRenderer == null)
        {
            throw new NullReferenceException();
        }
        this.playerRenderer.SetHat(hatData); return;
    }
    // RVA: 0x564CD0 VA: 0x180564CD0
    public void OnDestroy()
    {
        Action<MyButtonCharacter> action11 = MyButtonCharacter.A_Select;
        Action<MyButtonCharacter> action12 = new Action<MyButtonCharacter>(this.OnCharacterSelected);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<MyButtonCharacter> action13 = delegate1 as Action<MyButtonCharacter>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MyButtonCharacter.A_Select = action13;
            Action<MyButtonCharacter> action14 = delegate1 as Action<MyButtonCharacter>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyButtonCharacter.A_Select = null;
        }
        Action<SkinContainer> action15 = SkinContainer.A_Hover;
        Action<SkinContainer> action16 = new Action<SkinContainer>(this.OnSkinSelected);
        Delegate delegate2 = Delegate.Remove(action15, action16);
        if (delegate2 != null)
        {
            Action<SkinContainer> action17 = delegate2 as Action<SkinContainer>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            SkinContainer.A_Hover = action17;
            Action<SkinContainer> action18 = delegate2 as Action<SkinContainer>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SkinContainer.A_Hover = null;
        }
        Action<SkinContainer> action19 = SkinContainer.A_HoverMouse;
        Action<SkinContainer> action110 = new Action<SkinContainer>(this.OnSkinSelected);
        Delegate delegate3 = Delegate.Remove(action19, action110);
        if (delegate3 != null)
        {
            Action<SkinContainer> action111 = delegate3 as Action<SkinContainer>;
            if (action111 == null)
            {
                throw new InvalidCastException();
            }
            SkinContainer.A_HoverMouse = action111;
            Action<SkinContainer> action112 = delegate3 as Action<SkinContainer>;
            if (action112 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SkinContainer.A_HoverMouse = null;
        }
        Action<SkinContainer> action113 = SkinSelection.A_ForceSkinDisplay;
        Action<SkinContainer> action114 = new Action<SkinContainer>(this.OnSkinSelected);
        Delegate delegate4 = Delegate.Remove(action113, action114);
        if (delegate4 != null)
        {
            Action<SkinContainer> action115 = delegate4 as Action<SkinContainer>;
            if (action115 == null)
            {
                throw new InvalidCastException();
            }
            SkinSelection.A_ForceSkinDisplay = action115;
            Action<SkinContainer> action116 = delegate4 as Action<SkinContainer>;
            if (action116 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SkinSelection.A_ForceSkinDisplay = null;
        }
        Action action1 = MapSelectionUi.A_MapSelectionEnabled;
        Action action2 = new Action(this.OnMapSelectionEnabled);
        Delegate delegate5 = Delegate.Remove(action1, action2);
        if (delegate5 != null)
        {
            Action action = delegate5 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            MapSelectionUi.A_MapSelectionEnabled = action;
            Action action3 = delegate5 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MapSelectionUi.A_MapSelectionEnabled = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(HatSelection).TypeHandle);
        Action action4 = HatSelection.A_HatChanged;
        Action action5 = new Action(this.OnHatChanged);
        Delegate delegate6 = Delegate.Remove(action4, action5);
        if (delegate6 != null)
        {
            Action action6 = delegate6 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            HatSelection.A_HatChanged = action6;
            Action action7 = delegate6 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            HatSelection.A_HatChanged = null;
        }
        Action<HatData> action117 = HatSelection.A_HatHover;
        Action<HatData> action118 = new Action<HatData>(this.OnHatHover);
        Delegate delegate7 = Delegate.Remove(action117, action118);
        if (delegate7 != null)
        {
            Action<HatData> action119 = delegate7 as Action<HatData>;
            if (action119 == null)
            {
                throw new InvalidCastException();
            }
            HatSelection.A_HatHover = action119;
            Action<HatData> action120 = delegate7 as Action<HatData>;
            if (action120 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            HatSelection.A_HatHover = null;
        }
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public CharacterDisplay() : base()
    {
        {} return;
    }
}
