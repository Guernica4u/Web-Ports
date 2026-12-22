// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5030

using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class MyButtonCharacter : MyButton
{
    public GameObject hoverOverlay; // 0x58
    public GameObject unavailableOverlay; // 0x60
    public TextMeshProUGUI t_name; // 0x68
    public RawImage i_icon; // 0x70
    public GameObject requiresPurchaseOverlay; // 0x78
    public TextMeshProUGUI t_price; // 0x80
    public GameObject star; // 0x88
    public CharacterData characterData; // 0x90
    public Material lockedMaterial; // 0x98
    public static Action<MyButtonCharacter> A_Confirm; // static @0x0
    public static Action<MyButtonCharacter> A_Select; // static @0x8
    public bool canUseCharacter; // 0xa0
    [global::System.NonSerialized] public CharacterData data; // 0xa8
    public string cantUseCharacterReason; // 0xb0
    // RVA: 0x551E70 VA: 0x180551E70
    public void Awake()
    {
        Action<UnlockableBase> action11 = UnlocksFooter.A_Purchased;
        Action<UnlockableBase> action12 = new Action<UnlockableBase>(this.OnItemPurchased);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<UnlockableBase> action13 = delegate1 as Action<UnlockableBase>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            UnlocksFooter.A_Purchased = action13;
            Action<UnlockableBase> action14 = delegate1 as Action<UnlockableBase>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            UnlocksFooter.A_Purchased = null;
        }
    }
    // RVA: 0x5520D0 VA: 0x1805520D0
    public void OnEnable()
    {
        CharacterData characterData1 = this.data;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (characterData1 == null)
        {
            return;
        }
        if (this.data == null)
        {
            CharacterData characterData2 = this.data;
        }
        else
        {
            TextMeshProUGUI textMeshProUgui1 = this.t_name;
            string text1 = this.data.GetName();
            if (textMeshProUgui1 != null)
            {
                textMeshProUgui1.text = text1;
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x551FA0 VA: 0x180551FA0
    public void OnDestroy()
    {
        Action<UnlockableBase> action11 = UnlocksFooter.A_Purchased;
        Action<UnlockableBase> action12 = new Action<UnlockableBase>(this.OnItemPurchased);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<UnlockableBase> action13 = delegate1 as Action<UnlockableBase>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            UnlocksFooter.A_Purchased = action13;
            Action<UnlockableBase> action14 = delegate1 as Action<UnlockableBase>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            UnlocksFooter.A_Purchased = null;
        }
    }
    // RVA: 0x552180 VA: 0x180552180
    public void OnItemPurchased(UnlockableBase unlockable)
    {
        this.SetCharacter(this.data); return;
    }
    // RVA: 0x552190 VA: 0x180552190
    public void SetCharacter(CharacterData data)
    {
        object obj3;
        string num1 = default;
        this.data = data;
        this.canUseCharacter = false;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        bool flag1 = (data == null);
        if (flag1)
        {
            if (this.t_name == null)
            {
                obj3 = this.t_name;
            }
            else
            {
                this.t_name.text = "???";
                IconManager iconManager1 = IconManager.Instance;
                if (iconManager1 != null)
                {
                    if (this.i_icon == null)
                    {
                        obj3 = this.i_icon;
                    }
                    else
                    {
                        this.i_icon.texture = iconManager1.questionMark;
                        this.characterData = null;
                        this.cantUseCharacterReason = "Character not enabled..";
                        return;
                    }
                }
            }
        }
        else
        {
            if (data != null)
            {
                if (data.isEnabled != flag1)
                {
                    this.characterData = data;
                    if (this.characterData == null)
                    {
                        obj3 = this.characterData;
                    }
                    else
                    {
                        TextMeshProUGUI textMeshProUgui1 = this.t_name;
                        string text1 = this.characterData.GetName();
                        if (textMeshProUgui1 != null)
                        {
                            textMeshProUgui1.text = text1;
                            if (this.characterData == null)
                            {
                                obj3 = this.characterData;
                            }
                            else
                            {
                                RawImage rawImage1 = this.i_icon;
                                Texture texture1 = this.characterData.GetIcon();
                                if (rawImage1 != null)
                                {
                                    rawImage1.texture = texture1;
                                    GameObject gameObject1 = this.star;
                                    RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                                    SaveManager saveManager1 = SaveManager.__field_Instance;
                                    if (saveManager1 != null)
                                    {
                                        object obj12;
                                        if (this.characterData == null)
                                        {
                                            obj12 = this.characterData;
                                        }
                                        else if (saveManager1.progression == null)
                                        {
                                            obj3 = saveManager1.progression;
                                            obj12 = this.characterData;
                                        }
                                        else
                                        {
                                            CharacterProgression characterProgression1 = saveManager1.progression.GetCharacterProgression(this.characterData.eCharacter);
                                            if (characterProgression1 != null)
                                            {
                                                bool flag2 = characterProgression1.HasStar();
                                                if (gameObject1 != null)
                                                {
                                                    Color color1;
                                                    gameObject1.SetActive(flag2);
                                                    CharacterData characterData1 = this.characterData;
                                                    RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
                                                    bool flag3 = MyAchievements.IsUnlocked(characterData1, out num1);
                                                    if (this.i_icon == null)
                                                    {
                                                        obj3 = this.i_icon;
                                                    }
                                                    else if (flag3)
                                                    {
                                                        color1 = Color.white;
                                                        this.i_icon.color = color1;
                                                        this.canUseCharacter = true;
                                                        CharacterData characterData2 = this.characterData;
                                                        bool flag4 = MyAchievements.IsPurchased(characterData2);
                                                        GameObject gameObject2 = this.requiresPurchaseOverlay;
                                                        if (!(flag4))
                                                        {
                                                            if (gameObject2 != null)
                                                            {
                                                                gameObject2.SetActive(true);
                                                                if (this.characterData == null)
                                                                {
                                                                    var obj18 = this.characterData;
                                                                }
                                                                else
                                                                {
                                                                    TextMeshProUGUI textMeshProUgui2 = this.t_price;
                                                                    int num2 = this.characterData.GetPrice();
                                                                    object obj20 = (object)(num2);
                                                                    string text2 = string.Format("<size=110%><sprite name=silver></size> {0:N0}", obj20);
                                                                    if (textMeshProUgui2 != null)
                                                                    {
                                                                        textMeshProUgui2.text = text2;
                                                                        return;
                                                                    }
                                                                }
                                                            }
                                                            throw new NullReferenceException();
                                                        }
                                                        else if (gameObject2 == null)
                                                        {
                                                        }
                                                        else
                                                        {
                                                            gameObject2.SetActive(false);
                                                            return;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        color1 = Color.black;
                                                        this.i_icon.color = color1;
                                                        string text3 = LocalizationUtility.GetLocalizedString("PopupText", "CHARACTER_NOT_UNLOCKED");
                                                        this.cantUseCharacterReason = text3;
                                                        if (this.characterData == null)
                                                        {
                                                            obj3 = this.characterData;
                                                        }
                                                        else
                                                        {
                                                            if (!(this.characterData.IsBlackedOutInCharacterSelectionScreen()))
                                                            {
                                                                return;
                                                            }
                                                            if (this.unavailableOverlay == null)
                                                            {
                                                                obj3 = this.unavailableOverlay;
                                                            }
                                                            else
                                                            {
                                                                this.unavailableOverlay.SetActive(true);
                                                                if (this.t_name == null)
                                                                {
                                                                    obj3 = this.t_name;
                                                                }
                                                                else
                                                                {
                                                                    this.t_name.text = "??";
                                                                    return;
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                else if (this.t_name == null)
                {
                    obj3 = this.t_name;
                }
                else
                {
                    this.t_name.text = "???";
                    IconManager iconManager2 = IconManager.Instance;
                    if (iconManager2 != null)
                    {
                        if (this.i_icon == null)
                        {
                            obj3 = this.i_icon;
                        }
                        else
                        {
                            this.i_icon.texture = iconManager2.questionMark;
                            this.characterData = null;
                            this.cantUseCharacterReason = "Character not enabled..";
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x552180 VA: 0x180552180
    public void Refresh()
    {
        this.SetCharacter(this.data); return;
    }
    // RVA: 0x552660 VA: 0x180552660 Slot: 5
    public override void StartHover()
    {
        unsafe
        {
            this.isHovering = true;
            if (this.hoverOverlay == null)
            {
                throw new NullReferenceException();
            }
            this.hoverOverlay.SetActive(true);
            Action<MyButtonCharacter> action11 = MyButtonCharacter.A_Select;
            if (action11 == null)
            {
                return;
            }
            action11.Invoke(this);
            return;
        }
    }
    // RVA: 0x5526E0 VA: 0x1805526E0 Slot: 6
    public override void StopHover()
    {
        this.isHovering = false;
        if (this.hoverOverlay == null)
        {
            throw new NullReferenceException();
        }
        this.hoverOverlay.SetActive(false); return;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 7
    public override void OnClick()
    {
    }
    // RVA: 0x552710 VA: 0x180552710
    public void Update()
    {
        unsafe
        {
            base.Update();
            if (!this.isHovering)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
            if (!(MyInputManager.GetButtonDown(MyInputManager.UISubmit)))
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(ButtonManager).TypeHandle);
            MyButton myButton1 = ButtonManager.selectedButton2;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(myButton1 == this))
            {
                return;
            }
            AudioClip audioClip1 = this.customSfx;
            if (audioClip1 != null)
            {
                if (AudioManager.Instance == null)
                {
                    throw new NullReferenceException();
                }
                AudioManager.Instance.PlaySfx(this.customSfx);
            }
            else
            {
                if (AudioManager.Instance == null)
                {
                    throw new NullReferenceException();
                }
                AudioManager.Instance.PlayButtonEnter();
            }
            Action<MyButtonCharacter> action11 = MyButtonCharacter.A_Confirm;
            if (action11 == null)
            {
                return;
            }
            action11.Invoke(this);
            return;
        }
    }
    // RVA: 0x5515C0 VA: 0x1805515C0
    public MyButtonCharacter() : base()
    {
        this.hoverScale = 1.05f;
        {} return;
    }
}
