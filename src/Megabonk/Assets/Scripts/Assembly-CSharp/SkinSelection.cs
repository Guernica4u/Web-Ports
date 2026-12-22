using System.Collections;
using System.Linq;
using UnityEngine.Rendering.PostProcessing;
using Assets.Scripts.Managers;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Saves___Serialization.Progression;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5054

using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class SkinSelection : MonoBehaviour
{
    public GameObject skinContainerPrefab; // 0x20
    [global::System.NonSerialized] public List<SkinContainer> containers; // 0x28
    public MyButton b_confirm; // 0x30
    [global::System.NonSerialized] public List<SkinData> skins; // 0x38
    [global::System.NonSerialized] public int currentlySelected; // 0x40
    [global::System.NonSerialized] public SkinContainer previousSelected; // 0x48
    public static Action<SkinContainer> A_ForceSkinDisplay; // static @0x0
    [global::System.NonSerialized] public SkinContainer lastSelectedSkinContainer; // 0x50
    // RVA: 0x5595C0 VA: 0x1805595C0
    public void Awake()
    {
        Action<SkinContainer> action11 = SkinContainer.A_Hover;
        Action<SkinContainer> action12 = new Action<SkinContainer>(this.OnSkinHover);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<SkinContainer> action13 = delegate1 as Action<SkinContainer>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            SkinContainer.A_Hover = action13;
            Action<SkinContainer> action14 = delegate1 as Action<SkinContainer>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SkinContainer.A_Hover = null;
        }
        Action<SkinContainer> action15 = SkinContainer.A_HoverMouse;
        Action<SkinContainer> action16 = new Action<SkinContainer>(this.OnSkinHoverMouse);
        Delegate delegate2 = Delegate.Combine(action15, action16);
        if (delegate2 != null)
        {
            Action<SkinContainer> action17 = delegate2 as Action<SkinContainer>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            SkinContainer.A_HoverMouse = action17;
            Action<SkinContainer> action18 = delegate2 as Action<SkinContainer>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SkinContainer.A_HoverMouse = null;
        }
        Action<SkinContainer> action19 = SkinContainer.A_HoverMouseExit;
        Action<SkinContainer> action110 = new Action<SkinContainer>(this.OnSkinHoverMouseExit);
        Delegate delegate3 = Delegate.Combine(action19, action110);
        if (delegate3 != null)
        {
            Action<SkinContainer> action111 = delegate3 as Action<SkinContainer>;
            if (action111 == null)
            {
                throw new InvalidCastException();
            }
            SkinContainer.A_HoverMouseExit = action111;
            Action<SkinContainer> action112 = delegate3 as Action<SkinContainer>;
            if (action112 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SkinContainer.A_HoverMouseExit = null;
        }
    }
    // RVA: 0x559DE0 VA: 0x180559DE0
    public void OnDestroy()
    {
        Action<SkinContainer> action11 = SkinContainer.A_Hover;
        Action<SkinContainer> action12 = new Action<SkinContainer>(this.OnSkinHover);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<SkinContainer> action13 = delegate1 as Action<SkinContainer>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            SkinContainer.A_Hover = action13;
            Action<SkinContainer> action14 = delegate1 as Action<SkinContainer>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SkinContainer.A_Hover = null;
        }
        Action<SkinContainer> action15 = SkinContainer.A_HoverMouse;
        Action<SkinContainer> action16 = new Action<SkinContainer>(this.OnSkinHoverMouse);
        Delegate delegate2 = Delegate.Remove(action15, action16);
        if (delegate2 != null)
        {
            Action<SkinContainer> action17 = delegate2 as Action<SkinContainer>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            SkinContainer.A_HoverMouse = action17;
            Action<SkinContainer> action18 = delegate2 as Action<SkinContainer>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SkinContainer.A_HoverMouse = null;
        }
        Action<SkinContainer> action19 = SkinContainer.A_HoverMouseExit;
        Action<SkinContainer> action110 = new Action<SkinContainer>(this.OnSkinHoverMouseExit);
        Delegate delegate3 = Delegate.Remove(action19, action110);
        if (delegate3 != null)
        {
            Action<SkinContainer> action111 = delegate3 as Action<SkinContainer>;
            if (action111 == null)
            {
                throw new InvalidCastException();
            }
            SkinContainer.A_HoverMouseExit = action111;
            Action<SkinContainer> action112 = delegate3 as Action<SkinContainer>;
            if (action112 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            SkinContainer.A_HoverMouseExit = null;
        }
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void Start()
    {
    }
    // RVA: 0x55A1F0 VA: 0x18055A1F0
    public void OnSkinHover(SkinContainer skinContainer)
    {
        this.lastSelectedSkinContainer = skinContainer;
        if (this.containers != null)
        {
            goto L_18055a2fa;
        }
        var obj7 = this.containers;
        L_18055a2f9:
        throw new NullReferenceException();
        L_18055a2fa:
        int num1 = 0;
        while (!(num1 >= global::WebPort.Raw.L(this.containers)._size))
        {
            if (this.containers == null)
            {
                throw new NullReferenceException();
            }
            SkinContainer skinContainer1 = this.containers[num1];
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (skinContainer1 == skinContainer)
            {
                goto L_18055a2b9;
            }
            if (this.containers == null)
            {
                throw new NullReferenceException();
            }
            num1 += 1;
        }
        List<SkinContainer> list11 = this.containers;
        L_18055a2db:
        this.SetConfirmButtonNav(); return;
        L_18055a2b9:
        if (skinContainer == null)
        {
            throw new NullReferenceException();
        }
        if (skinContainer.skin == null)
        {
            throw new NullReferenceException();
        }
        this.SetCurrentlySelected(num1, skinContainer.skin.character);
        goto L_18055a2db;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void OnSkinHoverMouse(SkinContainer skinContainer)
    {
    }
    // RVA: 0x55A0E0 VA: 0x18055A0E0
    public void OnSkinHoverMouseExit(SkinContainer skinContainer)
    {
        SkinContainer skinContainer1 = this.lastSelectedSkinContainer;
        this.lastSelectedSkinContainer = skinContainer1;
        if (this.containers != null)
        {
            goto L_18055a1ea;
        }
        var obj8 = this.containers;
        L_18055a1e9:
        throw new NullReferenceException();
        L_18055a1ea:
        int num1 = 0;
        while (!(num1 >= global::WebPort.Raw.L(this.containers)._size))
        {
            if (this.containers == null)
            {
                throw new NullReferenceException();
            }
            SkinContainer skinContainer2 = this.containers[num1];
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (skinContainer2 == skinContainer1)
            {
                goto L_18055a1a9;
            }
            if (this.containers == null)
            {
                throw new NullReferenceException();
            }
            num1 += 1;
        }
        List<SkinContainer> list11 = this.containers;
        L_18055a1cb:
        this.SetConfirmButtonNav(); return;
        L_18055a1a9:
        if (skinContainer1 == null)
        {
            throw new NullReferenceException();
        }
        if (skinContainer1.skin == null)
        {
            throw new NullReferenceException();
        }
        this.SetCurrentlySelected(num1, skinContainer1.skin.character);
        goto L_18055a1cb;
    }
    // RVA: 0x55AAC0 VA: 0x18055AAC0
    public void SetCurrentlySelected(int index, ECharacter character)
    {
        unsafe
        {
            object obj11;
            if (this.containers != null)
            {
                goto L_18055ad21;
            }
            var obj5 = this.containers;
            L_18055ad20:
            throw new NullReferenceException();
            L_18055ad21:
            SkinContainer skinContainer1 = this.containers[index];
            if (skinContainer1 == null)
            {
                throw new NullReferenceException();
            }
            SkinData skinData1 = skinContainer1.skin;
            RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
            bool flag1 = MyAchievements.IsPurchased(skinData1);
            this.currentlySelected = index;
            if (flag1)
            {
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
                if (preferences1.characterSkins == null)
                {
                    throw new NullReferenceException();
                }
                int num1 = this.currentlySelected;
                preferences1.characterSkins[character] = num1;
            }
            if (this.previousSelected == null)
            {
                SkinContainer skinContainer2 = this.previousSelected;
            }
            else
            {
                GameObject gameObject1 = this.previousSelected.notSelectedOverlay;
                if (gameObject1 == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject2 = gameObject1.gameObject;
                if (gameObject2 == null)
                {
                    throw new NullReferenceException();
                }
                gameObject2.SetActive(true);
            }
            if (this.containers == null)
            {
                throw new NullReferenceException();
            }
            SkinContainer skinContainer3 = this.containers[index];
            if (skinContainer3 == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject3 = skinContainer3.notSelectedOverlay;
            if (gameObject3 == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject4 = gameObject3.gameObject;
            if (gameObject4 == null)
            {
                throw new NullReferenceException();
            }
            gameObject4.SetActive(false);
            if (this.containers == null)
            {
                throw new NullReferenceException();
            }
            SkinContainer skinContainer4 = this.containers[index];
            this.previousSelected = skinContainer4;
            if (this.containers == null)
            {
                throw new NullReferenceException();
            }
            SkinContainer skinContainer5 = this.containers[index];
            this.lastSelectedSkinContainer = skinContainer5;
            Action<SkinContainer> action11 = SkinSelection.A_ForceSkinDisplay;
            if (action11 != null)
            {
                action11.Invoke(this.lastSelectedSkinContainer);
            }
            return;
        }
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void DisableNavigation()
    {
    }
    // RVA: 0x5598C0 VA: 0x1805598C0
    public void CreateNavigation(Button backButton) { this.EnableNavigation(backButton); }
    // RVA: 0x559B50 VA: 0x180559B50
    public void EnableNavigation(Button backButton)
    {
        for (int i = 0; i < this.skins.Count; i++)
        {
            var nav = new Navigation { mode = Navigation.Mode.Explicit };
            nav.selectOnLeft = i == 0 ? backButton : this.containers[i - 1].GetButton();
            if (i < this.containers.Count - 1) nav.selectOnRight = this.containers[i + 1].GetButton();
            nav.selectOnDown = this.b_confirm.GetButton();
            this.containers[i].GetButton().navigation = nav;
        }
        this.SetConfirmButtonNav();
    }
    // RVA: 0x55A9C0 VA: 0x18055A9C0
    public void SetConfirmButtonNav()
    {
        Navigation nav = this.b_confirm.GetButton().navigation;
        nav.mode = Navigation.Mode.Explicit;
        nav.selectOnUp = this.containers[this.currentlySelected].GetButton();
        this.b_confirm.GetButton().navigation = nav;
    }
    // RVA: 0x55A300 VA: 0x18055A300
    public void SetCharacter(MyButtonCharacter charButton)
    {
        object obj12;
        object obj20;
        if (charButton != null)
        {
            goto L_18055a9b5;
        }
        L_18055a9b4:
        throw new NullReferenceException();
        L_18055a9b5:
        CharacterData characterData1 = charButton.characterData;
        if (characterData1 == null)
        {
            throw new NullReferenceException();
        }
        if (DataManager.Instance == null)
        {
            throw new NullReferenceException();
        }
        ECharacter eCharacter1 = characterData1.eCharacter;
        List<SkinData> list11 = DataManager.Instance.GetSkins(characterData1.eCharacter);
        this.skins = list11;
        List<SkinData> list12 = this.skins;
        RuntimeHelpers.RunClassConstructor(typeof(SkinSelection.__c).TypeHandle);
        Comparison<SkinData> comparison11 = SkinSelection.__c.__9__19_0;
        Comparison<SkinData> obj17;
        if (comparison11 != null)
        {
            obj17 = comparison11;
        }
        else
        {
            SkinSelection.__c obj18 = SkinSelection.__c.__9;
            Comparison<SkinData> comparison12 = new Comparison<SkinData>(obj18._SetCharacter_b__19_0);
            SkinSelection.__c.__9__19_0 = comparison12;
            obj17 = comparison12;
        }
        if (list12 == null)
        {
            throw new NullReferenceException();
        }
        list12.Sort(obj17);
        if (this.containers == null)
        {
            goto L_18055a9b7;
        }
        L_18055a58c:
        if (this.skins == null)
        {
            throw new NullReferenceException();
        }
        if (this.containers == null)
        {
            throw new NullReferenceException();
        }
        int num1 = global::WebPort.Raw.L(this.containers)._size;
        if (!(global::WebPort.Raw.L(this.skins)._size <= num1))
        {
            goto L_18055a9b9;
        }
        ECharacter eCharacter2 = eCharacter1;
        List<SkinData> list13 = this.skins;
        L_18055a6b7:
        if (this.containers == null)
        {
            throw new NullReferenceException();
        }
        ECharacter eCharacter3 = eCharacter2;
        int num2 = 0;
        while (!(num2 >= global::WebPort.Raw.L(this.containers)._size))
        {
            if (this.skins == null)
            {
                throw new NullReferenceException();
            }
            if (this.containers == null)
            {
                throw new NullReferenceException();
            }
            object obj24 = null;
            if (num2 < global::WebPort.Raw.L(this.skins)._size)
            {
                SkinContainer skinContainer1 = this.containers[num2];
                if (skinContainer1 == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject1 = skinContainer1.gameObject;
                if (gameObject1 == null)
                {
                    throw new NullReferenceException();
                }
                gameObject1.SetActive(true);
                if (this.containers == null)
                {
                    throw new NullReferenceException();
                }
                SkinContainer skinContainer2 = this.containers[num2];
                if (skinContainer2 == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject2 = skinContainer2.notSelectedOverlay;
                if (gameObject2 == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject3 = gameObject2.gameObject;
                if (gameObject3 == null)
                {
                    throw new NullReferenceException();
                }
                gameObject3.SetActive(true);
                if (this.containers == null)
                {
                    throw new NullReferenceException();
                }
                SkinContainer skinContainer3 = this.containers[num2];
                if (this.skins == null)
                {
                    throw new NullReferenceException();
                }
                SkinData skinData1 = this.skins[num2];
                if (skinContainer3 == null)
                {
                    throw new NullReferenceException();
                }
                skinContainer3.SetSkin(skinData1);
            }
            else
            {
                SkinContainer skinContainer4 = this.containers[num2];
                if (skinContainer4 == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject4 = skinContainer4.gameObject;
                if (gameObject4 == null)
                {
                    throw new NullReferenceException();
                }
                gameObject4.SetActive(false);
            }
            if (this.containers == null)
            {
                throw new NullReferenceException();
            }
            num2 += 1;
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
        if (preferences1.characterSkins == null)
        {
            throw new NullReferenceException();
        }
        int num3 = (int)(preferences1.characterSkins[eCharacter3]);
        if (this.containers == null)
        {
            throw new NullReferenceException();
        }
        SkinContainer skinContainer5 = this.containers[num3];
        if (skinContainer5 == null)
        {
            throw new NullReferenceException();
        }
        SkinData skinData2 = skinContainer5.skin;
        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
        bool flag1 = MyAchievements.IsPurchased(skinData2);
        this.SetCurrentlySelected(((flag1) ? num3 : 0), eCharacter3);
        Button button1 = charButton.button;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (button1 == null)
        {
            Button button2 = charButton.GetComponent<Button>();
            charButton.button = button2;
        }
        this.CreateNavigation(charButton.button); return;
        goto L_18055a9ba;
        L_18055a9b9:
        int num4 = global::WebPort.Raw.L(this.skins)._size;
        int num5 = global::WebPort.Raw.L(this.containers)._size;
        if (num4 - num5 <= 0)
        {
            eCharacter2 = eCharacter1;
            var obj40 = this.containers;
            list13 = this.skins;
            goto L_18055a6b7;
        }
        ECharacter eCharacter4 = eCharacter1;
        int num6 = num4 - num5;
        List<SkinContainer> list14 = this.containers;
        List<SkinData> list15 = this.skins;
        int num7 = 0;
        while (true)
        {
            GameObject gameObject5 = this.skinContainerPrefab;
            if (gameObject5 == null)
            {
                break;
            }
            Transform transform1 = gameObject5.transform;
            if (transform1 == null)
            {
                break;
            }
            Transform transform2 = (Transform)(((Transform)(object)(transform1)).parent);
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            GameObject gameObject6 = UnityEngine.Object.Instantiate<GameObject>(gameObject5, transform2);
            if (gameObject6 == null)
            {
                break;
            }
            List<SkinContainer> list16 = this.containers;
            SkinContainer skinContainer6 = gameObject6.GetComponent<SkinContainer>();
            if (list16 == null)
            {
                break;
            }
            object obj50 = null;
            global::WebPort.Raw.L(list16)._version += 1;
            if (global::WebPort.Raw.L(list16)._items == null)
            {
                obj12 = global::WebPort.Raw.L(list16)._items;
                break;
            }
            int num8 = global::WebPort.Raw.L(list16)._size;
            long num9 = unchecked((long)(int)(num8));
            if (unchecked((uint)(unchecked((int)(num9)))) < unchecked((uint)(global::WebPort.Raw.L(list16)._items.Length)))
            {
                global::WebPort.Raw.L(list16)._size = unchecked((int)(num9)) + 0x1;
                if (unchecked((uint)(unchecked((int)(num9)))) >= unchecked((uint)(global::WebPort.Raw.L(list16)._items.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                global::WebPort.Raw.L(list16)._items[num9] = skinContainer6;
            }
            else
            {
                list16.Add(skinContainer6);
            }
            if (!(num7 + 1 < num6))
            {
                eCharacter2 = eCharacter4;
                goto L_18055a6b7;
            }
            num7 += 1;
        }
        throw new NullReferenceException();
        L_18055a9ba:
        throw new IndexOutOfRangeException();
        L_18055a9b7:
        List<SkinContainer> list17 = new List<SkinContainer>();
        this.containers = list17;
        GameObject gameObject7 = this.skinContainerPrefab;
        if (gameObject7 == null)
        {
            throw new NullReferenceException();
        }
        List<SkinContainer> list18 = this.containers;
        SkinContainer skinContainer7 = gameObject7.GetComponent<SkinContainer>();
        if (list18 == null)
        {
            throw new NullReferenceException();
        }
        object obj55 = (global::WebPort.Raw.Add(list18, skinContainer7));
        goto L_18055a58c;
        L_18055a9b8:
        L_18055a9ae:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x55AD30 VA: 0x18055AD30
    public void SetNotUnlocked()
    {
        if (this.containers == null)
        {
            return;
        }
        List<SkinContainer>.Enumerator list11 = this.containers.GetEnumerator();
        List<SkinContainer>.Enumerator list12 = list11;
        long num1 = 0;
        object obj4 = null;
        try
        {
            while (true)
            {
                if (!(list12.MoveNext()))
                {
                    break;
                }
                if (list12.Current == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject1 = list12.Current.gameObject;
                if (gameObject1 == null)
                {
                    throw new NullReferenceException();
                }
                gameObject1.SetActive(false);
            }
        }
        catch (System.Exception __ex)
        {
            ;
            throw;
        }
        list12.Dispose();
        return;
        L_18055ae2e:
        throw new NullReferenceException();
        L_18055ae34:
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public SkinSelection() : base()
    {
        {} return;
    }

    [Serializable]
    public sealed partial class __c
    {
        public static SkinSelection.__c __9; // static @0x0
        public static Comparison<SkinData> __9__19_0; // static @0x8
        // RVA: 0x55E380 VA: 0x18055E380
        static __c()
        {
            SkinSelection.__c obj1 = new SkinSelection.__c();
            SkinSelection.__c.__9 = obj1;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public __c() : base()
        {
        }
        // RVA: 0x55E350 VA: 0x18055E350
        public int _SetCharacter_b__19_0(SkinData a, SkinData b)
        {
            if (a == null)
            {
                throw new NullReferenceException();
            }
            return a.CompareTo(b); /* tail */
        }
    }
}
