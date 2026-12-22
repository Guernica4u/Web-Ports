// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5194

using Assets.Scripts.Audio.Music;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI.Localization;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class CharacterData : UnlockableBase
{
    public ECharacter eCharacter; // 0x50
    public Texture icon; // 0x58
    public List<StatModifier> statModifiers; // 0x60
    public GameObject prefab; // 0x68
    public AudioClip[] audioFootsteps; // 0x70
    public MusicTrack themeSong; // 0x78
    public WeaponData weapon; // 0x80
    public PassiveData passive; // 0x88
    public float colliderHeight; // 0x90
    public float colliderWidth; // 0x94
    public Dictionary<EStatCategory, float> categoryScores; // 0x98
    public Dictionary<EStatCategory, float> categoryRatios; // 0xa0
    public List<StatCategoryRatio> StatCategoryRatios; // 0xa8
    public MyAchievement achievementRequirement; // 0xb0
    public int numQuestsRequiredForVisibilityInCharacterSelection; // 0xb8
    public Mesh meshDefault; // 0xc0
    public Mesh meshLow; // 0xc8
    public Mesh meshLowest; // 0xd0
    // RVA: 0x3817E0 VA: 0x1803817E0
    public void Init()
    {
        unsafe
        {
            CharacterData characterData1 = this;
            Dictionary<EStatCategory, float> dictionary21 = new Dictionary<EStatCategory, float>();
            this.categoryRatios = dictionary21;
            if (this.StatCategoryRatios == null)
            {
                List<StatCategoryRatio> list11 = this.StatCategoryRatios;
            }
            else
            {
                CharacterData characterData2;
                List<StatCategoryRatio>.Enumerator list12 = this.StatCategoryRatios.GetEnumerator();
                List<StatCategoryRatio>.Enumerator list13 = list12;
                long num1 = 0;
                object obj9 = null;
                try
                {
                    while (true)
                    {
                        if (!(list13.MoveNext()))
                        {
                            break;
                        }
                        if (list13.Current == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (this.categoryRatios == null)
                        {
                            throw new NullReferenceException();
                        }
                        this.categoryRatios[((global::Assets.Scripts.Inventory__Items__Pickups.Stats.EStatCategory)((int)(((int)list13.Current.category))))] = list13.Current.value;
                    }
                }
                catch (System.Exception __ex)
                {
                    ;
                    throw;
                    characterData2 = characterData1;
                }
                list13.Dispose();
                characterData2 = this;
                PassiveData passiveData1 = characterData2.passive;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (!(passiveData1 != null))
                {
                    return;
                }
                if (characterData2.passive == null)
                {
                    var obj12 = characterData2.passive;
                }
                else
                {
                    if (characterData2.passive.dummyPassive != null)
                    {
                        PassiveData passiveData2 = characterData2.passive;
                        return;
                    }
                    PassiveData passiveData3 = characterData2.passive;
                    PassiveAbility passiveAbility1 = PassiveAbilityFactory.CreatePassiveAbility(passiveData3);
                    passiveData3.dummyPassive = passiveAbility1;
                    return;
                }
            }
            throw new NullReferenceException();
            L_1803819c9:
            throw new NullReferenceException();
            L_1803819cf:
            throw new NullReferenceException();
        }
    }
    // RVA: 0x381660 VA: 0x180381660 Slot: 8
    public override Texture GetIcon()
    {
        return this.icon;
    }
    // RVA: 0x3816D0 VA: 0x1803816D0 Slot: 9
    public override MyAchievement GetUnlockRequirement()
    {
        return this.achievementRequirement;
    }
    // RVA: 0x3819E0 VA: 0x1803819E0
    public bool IsBlackedOutInCharacterSelectionScreen()
    {
        MyAchievement myAchievement1 = this.achievementRequirement;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (myAchievement1 != null)
        {
            MyAchievement myAchievement2 = this.achievementRequirement;
            if (myAchievement2 == null)
            {
                throw new NullReferenceException();
            }
            if (myAchievement2.IsUnlocked())
            {
                return false;
            }
        }
        Type type1 = typeof(EMyStat);
        string text1 = (EMyStat.questsCompleted).ToString();
        RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
        float real1 = MyStats.GetStat(text1);
        float real2 = (float)(this.numQuestsRequiredForVisibilityInCharacterSelection);
        if ((real1 >= real2) == true)
        {
            return false;
        }
        return true;
    }
    // RVA: 0x3816E0 VA: 0x1803816E0 Slot: 10
    public override UnlockableBase GetUnlockableRequirement()
    {
        if (this.weapon == null)
        {
            throw new NullReferenceException();
        }
        MyAchievement myAchievement1 = this.weapon.GetUnlockRequirement();
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (myAchievement1 == null)
        {
            return null;
        }
        return this.weapon;
    }
    // RVA: 0x381770 VA: 0x180381770 Slot: 11
    public override string GetUnlockableTypeDisplayString()
    {
        string text1 = LocalizationUtility.GetLocalizedString("Unlockables", "CHARACTER", "Character", true);
        return text1;
    }
    // RVA: 0x381670 VA: 0x180381670 Slot: 12
    public override string GetInternalName()
    {
        Type type1 = typeof(ECharacter);
        ECharacter eCharacter1 = this.eCharacter;
        string text1 = (eCharacter1).ToString();
        return text1;
    }
    // RVA: 0x3815B0 VA: 0x1803815B0
    public int GetDisplayRank()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            if (saveManager1.progression == null)
            {
                var obj2 = saveManager1.progression;
            }
            else
            {
                CharacterProgression characterProgression1 = saveManager1.progression.GetCharacterProgression(this.eCharacter);
                if (characterProgression1 != null)
                {
                    return characterProgression1.GetRank(); /* tail */
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x381AF0 VA: 0x180381AF0
    public CharacterData() : base()
    {
        this.colliderHeight = 3.85f;
        this.colliderWidth = 0.7f;
    }
}
