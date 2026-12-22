using System.Collections;
using UnityEngine.Rendering.PostProcessing;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Saves___Serialization.Progression;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5045

using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class CharacterMenu : Window
{
    public BackEscape windowBackEscape; // 0x50
    public static ECharacter selectedCharacter; // static @0x0
    public Transform characterGridParent; // 0x58
    public GameObject characterPrefabUi; // 0x60
    public MyButton b_confirm; // 0x68
    public MyButton b_purchase; // 0x70
    public MyButton b_back; // 0x78
    public MyButton b_hatPrev; // 0x80
    [global::System.NonSerialized] public List<MyButtonCharacter> characterButtons; // 0x88
    public SkinSelection skinSelection; // 0x90
    public GameObject hatSelection; // 0x98
    public MyButton b_hats; // 0xa0
    [global::System.NonSerialized] public MyButtonCharacter selectedButton; // 0xa8
    public MainMenu mainMenu; // 0xb0
    public UnlocksUi shopUi; // 0xb8
    // RVA: 0x549C70 VA: 0x180549C70
    public void FocusWindow()
    {
        this.TryInit();
        base.FocusWindow(); return;
    }
    // RVA: 0x549A30 VA: 0x180549A30
    public void Awake()
    {
        base.Awake();
        this.TryInit(); return;
    }
    // RVA: 0x54A080 VA: 0x18054A080
    public void OnEnable()
    {
        base.OnEnable();
        if (this.selectedButton != null) this.selectedButton.StartHover();
        bool anyHat = false;
        foreach (HatData hat in DataManager.Instance.unsortedHats) if (MyAchievements.IsPurchased(hat)) { anyHat = true; break; }
        this.hatSelection.SetActive(anyHat);
    }
    // RVA: 0x54A8E0 VA: 0x18054A8E0
    public void TryInit()
    {
        if (this.characterButtons != null && this.characterButtons.Count > 0) return;
        this.characterButtons = new List<MyButtonCharacter> { this.characterPrefabUi.GetComponent<MyButtonCharacter>() };
        List<CharacterData> characters = DataManager.Instance.unsortedCharacterData.ToList();
        characters.Sort();
        int i = 0;
        foreach (CharacterData c in characters)
        {
            if (i >= this.characterButtons.Count) this.characterButtons.Add(UnityEngine.Object.Instantiate<GameObject>(this.characterPrefabUi, this.characterGridParent).GetComponent<MyButtonCharacter>());
            this.characterButtons[i].SetCharacter(DataManager.Instance.GetCharacterData(c.eCharacter));
            i++;
        }
        for (int f = 0; f < MyAchievements.fakeCharacters; f++)
        {
            MyButtonCharacter fake = UnityEngine.Object.Instantiate<GameObject>(this.characterPrefabUi, this.characterGridParent).GetComponent<MyButtonCharacter>();
            this.characterButtons.Add(fake);
            fake.SetCharacter(null);
        }
        this.FindAllButtonsInWindow();
        this.SetupButtonNavigation();
        foreach (MyButtonCharacter b in this.characterButtons)
            if (b.characterData != null && b.characterData.eCharacter == SaveManager.__field_Instance.config.preferences.selectedCharacter) { this.startBtn = b; break; }
        MyButtonCharacter.A_Select += this.OnSelectCharacter;
        MyButtonCharacter.A_Confirm += this.OnConfirmCharacter;
    }
    // RVA: 0x54A620 VA: 0x18054A620
    public void SetupButtonNavigation()
    {
        for (int i = 0; i < this.characterButtons.Count; i++)
        {
            var nav = new Navigation { mode = Navigation.Mode.Explicit };
            if (i - 4 >= 0) nav.selectOnUp = this.characterButtons[i - 4].GetButton();
            if (i + 4 < this.characterButtons.Count) nav.selectOnDown = this.characterButtons[i + 4].GetButton();
            if (i % 4 > 0) nav.selectOnLeft = this.characterButtons[i - 1].GetButton();
            if (i % 4 < 3 && i + 1 < this.characterButtons.Count) nav.selectOnRight = this.characterButtons[i + 1].GetButton();
            if (i / 4 == 0) nav.selectOnUp = this.b_back.GetButton();
            this.characterButtons[i].GetButton().navigation = nav;
        }
    }
    // RVA: 0x54A290 VA: 0x18054A290
    public void OnSelectCharacter(MyButtonCharacter characterButton)
    {
        Navigation nav = this.b_confirm.GetButton().navigation;
        nav.selectOnLeft = characterButton.GetButton();
        nav.selectOnDown = this.b_hats.GetButton();
        this.b_confirm.GetButton().navigation = nav;
        this.windowBackEscape.enabled = true;
        this.selectedButton = characterButton;
        this.b_purchase.gameObject.SetActive(false);
        this.b_confirm.gameObject.SetActive(true);
        if (!MyAchievements.IsUnlocked(characterButton.characterData, out string _)) { this.b_confirm.state = MyButton.EButtonState.Inactive; this.b_confirm.RefreshState(); return; }
        if (!MyAchievements.IsPurchased(characterButton.characterData)) { this.b_purchase.gameObject.SetActive(true); this.b_confirm.gameObject.SetActive(false); return; }
        this.b_confirm.state = MyButton.EButtonState.Active;
        this.b_confirm.RefreshState();
        CharacterMenu.selectedCharacter = characterButton.characterData.eCharacter;
        SaveManager.__field_Instance.config.preferences.selectedCharacter = CharacterMenu.selectedCharacter;
    }
    // RVA: 0x549AA0 VA: 0x180549AA0
    public void DisableNavigationStatWindow()
    {
        Navigation nav = this.b_confirm.GetButton().navigation;
        nav.mode = Navigation.Mode.None;
        this.b_confirm.GetButton().navigation = nav;
        this.skinSelection.DisableNavigation();
    }
    // RVA: 0x549B40 VA: 0x180549B40
    public void EnableNavigationStatWindow()
    {
        Navigation nav = this.b_confirm.GetButton().navigation;
        nav.mode = Navigation.Mode.Explicit;
        nav.selectOnLeft = this.selectedButton.GetButton();
        nav.selectOnDown = this.b_hatPrev.GetButton();
        this.b_confirm.GetButton().navigation = nav;
        this.skinSelection.EnableNavigation(this.selectedButton.GetButton());
    }
    // RVA: 0x549C90 VA: 0x180549C90
    public void OnConfirmCharacter(MyButtonCharacter characterButton)
    {
        if (characterButton != null)
        {
            object obj5;
            if (!characterButton.canUseCharacter)
            {
                if (AlwaysUi.Instance == null)
                {
                    obj5 = AlwaysUi.Instance;
                }
                else
                {
                    UiTextPopup uiTextPopup1 = AlwaysUi.Instance.UiTextPopup;
                    string text1 = characterButton.cantUseCharacterReason;
                    Transform transform1 = characterButton.transform;
                    if (transform1 != null)
                    {
                        Vector3 vector31 = transform1.position;
                        if (uiTextPopup1 == null)
                        {
                            float real1 = vector31.z;
                            float real2 = vector31.y;
                            float real3 = vector31.x;
                        }
                        else
                        {
                            Color color1 = Color.red;
                            float real10 = 1.0f;
                            float real4 = vector31.z;
                            float real5 = vector31.z;
                            float real6 = vector31.y;
                            float real7 = vector31.x;
                            float real8 = vector31.x;
                            float real9 = vector31.y;
                            uiTextPopup1.SetText(text1, new Vector3 { x = real7, y = real6, z = real5 }, color1, real10);
                            return;
                        }
                    }
                }
            }
            else
            {
                if (this.b_purchase == null)
                {
                    var obj14 = this.b_purchase;
                }
                else
                {
                    GameObject gameObject1 = this.b_purchase.gameObject;
                    if (gameObject1 != null)
                    {
                        MyButton myButton1 = gameObject1.activeInHierarchy ? this.b_purchase : this.b_confirm;
                        RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
                        ButtonManager.ForceHoverButton(myButton1);
                        characterButton.StartHover();
                        if (this.windowBackEscape == null)
                        {
                            obj5 = this.windowBackEscape;
                        }
                        else
                        {
                            this.windowBackEscape.enabled = false;
                            this.selectedButton = characterButton;
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x549A50 VA: 0x180549A50
    public void BuyCharacter()
    {
        object obj1;
        if (this.mainMenu == null)
        {
            obj1 = this.mainMenu;
        }
        else
        {
            MyButtonCharacter myButtonCharacter1;
            this.mainMenu.GoToUnlocks();
            if (this.selectedButton == null)
            {
                myButtonCharacter1 = this.selectedButton;
            }
            else if (this.shopUi == null)
            {
                obj1 = this.shopUi;
                myButtonCharacter1 = this.selectedButton;
            }
            else
            {
                this.shopUi.FocusCharacterPurchase(this.selectedButton.characterData); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x54B150 VA: 0x18054B150
    public void Update()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
        if (!(MyInputManager.GetButtonDown(MyInputManager.UICancel)))
        {
            return;
        }
        if (this.windowBackEscape == null)
        {
            throw new NullReferenceException();
        }
        if (this.windowBackEscape.enabled)
        {
            var obj1 = this.windowBackEscape;
            return;
        }
        MyButtonCharacter myButtonCharacter1 = this.selectedButton;
        RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
        ButtonManager.ForceHoverButton(myButtonCharacter1); return;
    }
    // RVA: 0x54A050 VA: 0x18054A050
    public void OnDisable()
    {
        base.OnDisable();
        this.savedBtn = this.selectedButton;
    }
    // RVA: 0x549E30 VA: 0x180549E30
    public void OnDestroy()
    {
        base.OnDestroy();
        Action<MyButtonCharacter> action11 = MyButtonCharacter.A_Select;
        Action<MyButtonCharacter> action12 = new Action<MyButtonCharacter>(this.OnSelectCharacter);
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
        Action<MyButtonCharacter> action15 = MyButtonCharacter.A_Confirm;
        Action<MyButtonCharacter> action16 = new Action<MyButtonCharacter>(this.OnConfirmCharacter);
        Delegate delegate2 = Delegate.Remove(action15, action16);
        if (delegate2 != null)
        {
            Action<MyButtonCharacter> action17 = delegate2 as Action<MyButtonCharacter>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            MyButtonCharacter.A_Confirm = action17;
            Action<MyButtonCharacter> action18 = delegate2 as Action<MyButtonCharacter>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyButtonCharacter.A_Confirm = null;
        }
    }
    // RVA: 0x370A90 VA: 0x180370A90
    public CharacterMenu() : base()
    {
    }
    // RVA: 0x54B200 VA: 0x18054B200
    static CharacterMenu()
    {
        CharacterMenu.selectedCharacter = ECharacter.Amog;
    }
}
