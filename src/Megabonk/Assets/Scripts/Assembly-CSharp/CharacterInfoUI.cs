// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5044

using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop.Rank;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Inventory__Items__Pickups;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class CharacterInfoUI : MonoBehaviour
{
    public CharacterMenu characterMenu; // 0x20
    public TextMeshProUGUI t_name; // 0x28
    public TextMeshProUGUI t_description; // 0x30
    public TextMeshProUGUI t_weaponName; // 0x38
    public TextMeshProUGUI t_weaponDesc; // 0x40
    public TextMeshProUGUI t_passiveName; // 0x48
    public TextMeshProUGUI t_passiveDesc; // 0x50
    public RawImage i_weapon; // 0x58
    public RawImage i_passive; // 0x60
    public SkinSelection skinSelection; // 0x68
    public RequirementsContainer reqContainer; // 0x70
    public TextMeshProUGUI t_rank; // 0x78
    public TextMeshProUGUI t_runs; // 0x80
    public RawImage i_rankFrame; // 0x88
    public RawImage i_rankIcon; // 0x90
    public RawImage progressBar; // 0x98
    public RawImage i_character; // 0xa0
    public RawImage i_runs; // 0xa8
    public GameObject star; // 0xb0
    // RVA: 0x548AC0 VA: 0x180548AC0
    public void Awake()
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
    }
    // RVA: 0x549900 VA: 0x180549900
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
    }
    // RVA: 0x548BF0 VA: 0x180548BF0
    public void OnCharacterSelected(MyButtonCharacter btn)
    {
        object obj12;
        Color color1;
        Color obj9;
        Color obj10;
        string num1 = default;
        string num2 = default;
        UnityEngine.Texture num3 = default;
        UnityEngine.Texture num4 = default;
        obj9.r = 0f;
        obj10.r = 0f;
        if (btn != null)
        {
            goto L_1805498ef;
        }
        L_1805498ee:
        throw new NullReferenceException();
        L_1805498ef:
        CharacterData characterData1 = btn.characterData;
        RuntimeHelpers.RunClassConstructor(typeof(MyAchievements).TypeHandle);
        if (!(MyAchievements.IsUnlocked(characterData1, out num1)))
        {
            if (this.reqContainer == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject1 = this.reqContainer.gameObject;
            if (gameObject1 == null)
            {
                throw new NullReferenceException();
            }
            gameObject1.SetActive(true);
            if (this.t_description == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject2 = this.t_description.gameObject;
            if (gameObject2 == null)
            {
                throw new NullReferenceException();
            }
            gameObject2.SetActive(false);
            if (this.i_runs == null)
            {
                throw new NullReferenceException();
            }
            this.i_runs.enabled = false;
            if (this.reqContainer == null)
            {
                throw new NullReferenceException();
            }
            this.reqContainer.Set(characterData1);
            if (characterData1 == null)
            {
                throw new NullReferenceException();
            }
            TextMeshProUGUI textMeshProUgui1 = this.t_name;
            string text1 = characterData1.GetName();
            if (textMeshProUgui1 == null)
            {
                throw new NullReferenceException();
            }
            textMeshProUgui1.text = text1;
            if (this.t_weaponName == null)
            {
                throw new NullReferenceException();
            }
            this.t_weaponName.text = "???";
            if (this.t_weaponDesc == null)
            {
                throw new NullReferenceException();
            }
            this.t_weaponDesc.text = "???";
            if (this.t_passiveName == null)
            {
                throw new NullReferenceException();
            }
            this.t_passiveName.text = "???";
            if (this.t_passiveDesc == null)
            {
                throw new NullReferenceException();
            }
            this.t_passiveDesc.text = "???";
            IconManager iconManager1 = IconManager.Instance;
            if (iconManager1 == null)
            {
                throw new NullReferenceException();
            }
            if (this.i_weapon == null)
            {
                throw new NullReferenceException();
            }
            this.i_weapon.texture = iconManager1.questionMark;
            IconManager iconManager2 = IconManager.Instance;
            if (iconManager2 == null)
            {
                throw new NullReferenceException();
            }
            if (this.i_passive == null)
            {
                throw new NullReferenceException();
            }
            this.i_passive.texture = iconManager2.questionMark;
            if (this.skinSelection == null)
            {
                throw new NullReferenceException();
            }
            this.skinSelection.SetNotUnlocked();
            IconManager iconManager3 = IconManager.Instance;
            if (iconManager3 == null)
            {
                throw new NullReferenceException();
            }
            if (this.i_character == null)
            {
                throw new NullReferenceException();
            }
            this.i_character.texture = iconManager3.questionMark;
            if (this.t_rank == null)
            {
                throw new NullReferenceException();
            }
            this.t_rank.text = "";
            if (this.t_runs == null)
            {
                throw new NullReferenceException();
            }
            this.t_runs.text = "";
            if (this.i_rankFrame == null)
            {
                throw new NullReferenceException();
            }
            color1 = default;
            this.i_rankFrame.color = new Color(0.0f, 0.0f, 0.0f, 0.0f);
            if (this.i_rankIcon == null)
            {
                throw new NullReferenceException();
            }
            color1.r = 0f;
            this.i_rankIcon.color = new Color(0.0f, 0.0f, 0.0f, 0.0f);
            if (this.progressBar == null)
            {
                throw new NullReferenceException();
            }
            Transform transform1 = this.progressBar.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            Transform transform2 = (Transform)(((Transform)(object)(transform1)).parent);
            if (transform2 == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject3 = transform2.gameObject;
            if (gameObject3 == null)
            {
                throw new NullReferenceException();
            }
            gameObject3.SetActive(false);
            if (characterData1.IsBlackedOutInCharacterSelectionScreen())
            {
                if (this.t_name == null)
                {
                    throw new NullReferenceException();
                }
                this.t_name.text = "??";
                if (this.reqContainer == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject4 = this.reqContainer.gameObject;
                if (gameObject4 == null)
                {
                    throw new NullReferenceException();
                }
                gameObject4.SetActive(false);
            }
        }
        else if (!(MyAchievements.IsUnlocked(characterData1, out num2)))
        {
        }
        else
        {
            object obj44;
            object obj66;
            bool flag4 = MyAchievements.IsPurchased(characterData1);
            if (this.reqContainer == null)
            {
                throw new NullReferenceException();
            }
            if (flag4)
            {
                goto L_1805498f1;
            }
            GameObject gameObject5 = this.reqContainer.gameObject;
            if (gameObject5 != null)
            {
                goto L_1805498f3;
            }
            throw new NullReferenceException();
            L_1805498f3:
            gameObject5.SetActive(true);
            if (this.t_description != null)
            {
                goto L_1805498f5;
            }
            obj12 = this.t_description;
            throw new NullReferenceException();
            L_1805498f5:
            GameObject gameObject6 = this.t_description.gameObject;
            if (gameObject6 != null)
            {
                goto L_1805498f7;
            }
            throw new NullReferenceException();
            L_1805498f7:
            gameObject6.SetActive(false);
            if (this.reqContainer != null)
            {
                goto L_1805498f9;
            }
            obj12 = this.reqContainer;
            throw new NullReferenceException();
            L_1805498f9:
            this.reqContainer.Set(characterData1);
            L_180548e50:
            if (characterData1 == null)
            {
                throw new NullReferenceException();
            }
            TextMeshProUGUI textMeshProUgui2 = this.t_name;
            string text2 = characterData1.GetName();
            if (textMeshProUgui2 == null)
            {
                throw new NullReferenceException();
            }
            textMeshProUgui2.text = text2;
            TextMeshProUGUI textMeshProUgui3 = this.t_description;
            string text3 = characterData1.GetDescription();
            if (textMeshProUgui3 == null)
            {
                throw new NullReferenceException();
            }
            textMeshProUgui3.text = text3;
            RawImage rawImage1 = this.i_character;
            Texture texture1 = characterData1.GetIcon();
            if (rawImage1 == null)
            {
                throw new NullReferenceException();
            }
            rawImage1.texture = texture1;
            if (characterData1.weapon == null)
            {
                throw new NullReferenceException();
            }
            TextMeshProUGUI textMeshProUgui4 = this.t_weaponName;
            string text4 = characterData1.weapon.GetName();
            if (textMeshProUgui4 == null)
            {
                throw new NullReferenceException();
            }
            textMeshProUgui4.text = text4;
            if (characterData1.weapon == null)
            {
                throw new NullReferenceException();
            }
            TextMeshProUGUI textMeshProUgui5 = this.t_weaponDesc;
            string text5 = characterData1.weapon.GetDescription();
            if (textMeshProUgui5 == null)
            {
                throw new NullReferenceException();
            }
            textMeshProUgui5.text = text5;
            if (characterData1.weapon == null)
            {
                throw new NullReferenceException();
            }
            RawImage rawImage2 = this.i_weapon;
            Texture texture2 = characterData1.weapon.GetIcon();
            if (rawImage2 == null)
            {
                throw new NullReferenceException();
            }
            rawImage2.texture = texture2;
            if (this.i_runs == null)
            {
                throw new NullReferenceException();
            }
            this.i_runs.enabled = true;
            PassiveData obj39;
            if (1 != 0)
            {
                obj39 = characterData1.passive;
            }
            else
            {
                PassiveData passiveData1 = characterData1.passive;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                obj39 = passiveData1;
            }
            if (!(obj39 == null))
            {
                goto L_1805498fb;
            }
            num2 = "None";
            if (this.t_passiveName != null)
            {
                goto L_1805498fd;
            }
            obj12 = this.t_passiveName;
            throw new NullReferenceException();
            L_1805498fd:
            TextMeshProUGUI textMeshProUgui6 = this.t_passiveDesc;
            this.t_passiveName.text = "None";
            if (textMeshProUgui6 != null)
            {
                goto L_1805498ff;
            }
            throw new NullReferenceException();
            L_1805498ff:
            textMeshProUgui6.text = "None";
            if (this.i_passive != null)
            {
                goto L_180549901;
            }
            obj12 = this.i_passive;
            throw new NullReferenceException();
            L_180549901:
            GameObject gameObject7 = this.i_passive.gameObject;
            if (gameObject7 != null)
            {
                goto L_180549903;
            }
            throw new NullReferenceException();
            L_180549903:
            GameObject gameObject8 = gameObject7;
            int num5 = 0;
            L_180549131:
            gameObject8.SetActive(((num5) != 0));
            if (this.skinSelection == null)
            {
                throw new NullReferenceException();
            }
            this.skinSelection.SetCharacter(btn);
            if (this.progressBar == null)
            {
                throw new NullReferenceException();
            }
            Transform transform3 = this.progressBar.transform;
            if (transform3 == null)
            {
                throw new NullReferenceException();
            }
            Transform transform4 = (Transform)(((Transform)(object)(transform3)).parent);
            if (transform4 == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject9 = transform4.gameObject;
            if (gameObject9 == null)
            {
                throw new NullReferenceException();
            }
            gameObject9.SetActive(true);
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 == null)
            {
                throw new NullReferenceException();
            }
            if (saveManager1.progression == null)
            {
                throw new NullReferenceException();
            }
            CharacterProgression characterProgression1 = saveManager1.progression.GetCharacterProgression(characterData1.eCharacter);
            if (characterProgression1 == null)
            {
                throw new NullReferenceException();
            }
            int num6 = characterProgression1.xp;
            int num7 = characterData1.GetDisplayRank();
            SaveManager saveManager2 = SaveManager.__field_Instance;
            if (saveManager2 == null)
            {
                throw new NullReferenceException();
            }
            if (saveManager2.progression == null)
            {
                throw new NullReferenceException();
            }
            CharacterProgression characterProgression2 = saveManager2.progression.GetCharacterProgression(characterData1.eCharacter);
            if (characterProgression2 == null)
            {
                throw new NullReferenceException();
            }
            int num8 = characterProgression2.numRuns;
            Ranks.GetRankTextures(num7, out num3, out num4, out obj9, out obj10);
            TextMeshProUGUI textMeshProUgui7 = this.t_rank;
            string text6 = LocalizationUtility.GetLocalizedString("Other", "RANK", "Rank", false);
            object obj54 = (object)(num7);
            string text7 = string.Format("{0} {1}", text6, obj54);
            if (textMeshProUgui7 == null)
            {
                throw new NullReferenceException();
            }
            textMeshProUgui7.text = text7;
            object obj56 = (object)(num8);
            TextMeshProUGUI textMeshProUgui8 = this.t_runs;
            string text8 = LocalizationUtility.GetLocalizedString("Other", "RUNS", "Runs", false);
            string text9 = string.Format("{0} {1}", obj56, text8);
            if (textMeshProUgui8 == null)
            {
                throw new NullReferenceException();
            }
            textMeshProUgui8.text = text9;
            if (this.i_rankFrame == null)
            {
                throw new NullReferenceException();
            }
            this.i_rankFrame.texture = num3;
            if (this.i_rankIcon == null)
            {
                throw new NullReferenceException();
            }
            this.i_rankIcon.texture = num4;
            if (this.i_rankFrame == null)
            {
                throw new NullReferenceException();
            }
            color1 = obj10;
            this.i_rankFrame.color = obj10;
            if (this.i_rankIcon == null)
            {
                throw new NullReferenceException();
            }
            color1 = obj9;
            this.i_rankIcon.color = obj9;
            if (this.progressBar == null)
            {
                throw new NullReferenceException();
            }
            Transform transform5 = this.progressBar.transform;
            RuntimeHelpers.RunClassConstructor(typeof(XpUtility).TypeHandle);
            float real1 = XpUtility.CurrentLevelProgress(num6);
            if (transform5 == null)
            {
                throw new NullReferenceException();
            }
            Color color2 = color1;
            color1.r = real1;
            float real2 = color2.a;
            transform5.localScale = new Vector3 { x = real1, y = 1.0f, z = 1.0f };
            goto L_1805498fc;
            L_1805498fb:
            if (characterData1.passive == null)
            {
                throw new NullReferenceException();
            }
            TextMeshProUGUI textMeshProUgui9 = this.t_passiveName;
            string text10 = characterData1.passive.GetName();
            if (textMeshProUgui9 == null)
            {
                throw new NullReferenceException();
            }
            textMeshProUgui9.text = text10;
            if (characterData1.passive == null)
            {
                throw new NullReferenceException();
            }
            TextMeshProUGUI textMeshProUgui10 = this.t_passiveDesc;
            string text11 = characterData1.passive.GetDescription();
            if (textMeshProUgui10 == null)
            {
                throw new NullReferenceException();
            }
            textMeshProUgui10.text = text11;
            if (characterData1.passive == null)
            {
                throw new NullReferenceException();
            }
            if (this.i_passive == null)
            {
                throw new NullReferenceException();
            }
            this.i_passive.texture = characterData1.passive.icon;
            if (this.i_passive == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject10 = this.i_passive.gameObject;
            if (gameObject10 == null)
            {
                throw new NullReferenceException();
            }
            gameObject8 = gameObject10;
            num5 = 1;
            goto L_180549131;
            L_1805498fc:
            goto L_1805498f2;
            L_1805498f1:
            GameObject gameObject11 = this.reqContainer.gameObject;
            if (gameObject11 == null)
            {
                throw new NullReferenceException();
            }
            gameObject11.SetActive(false);
            if (this.t_description == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject12 = this.t_description.gameObject;
            if (gameObject12 == null)
            {
                throw new NullReferenceException();
            }
            gameObject12.SetActive(true);
            goto L_180548e50;
            L_1805498f2: ;
        }
        GameObject gameObject13 = this.star;
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager3 = SaveManager.__field_Instance;
        if (saveManager3 == null)
        {
            throw new NullReferenceException();
        }
        if (characterData1 == null)
        {
            throw new NullReferenceException();
        }
        if (saveManager3.progression == null)
        {
            throw new NullReferenceException();
        }
        CharacterProgression characterProgression3 = saveManager3.progression.GetCharacterProgression(characterData1.eCharacter);
        if (characterProgression3 == null)
        {
            throw new NullReferenceException();
        }
        bool flag6 = characterProgression3.HasStar();
        if (gameObject13 == null)
        {
            throw new NullReferenceException();
        }
        gameObject13.SetActive(flag6);
        if (this.characterMenu == null)
        {
            throw new NullReferenceException();
        }
        this.characterMenu.FindAllButtonsInWindow();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public CharacterInfoUI() : base()
    {
        {} return;
    }
}
