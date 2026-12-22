using System.Collections;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5453

using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Progression;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

namespace Assets.Scripts.Tools
{

    public partial class AchievementGenerator : MonoBehaviour
    {
        public LocalizedString stageBossLocalizedKey; // 0x20
        public LocalizedString tierLocalizedKey; // 0x28
        public LocalizedString finalBossLocalizedKey; // 0x30
        public LocalizedString rankLocalizedKey; // 0x38
        public LocalizedString localizedKills; // 0x40
        public LocalizedString localizedLevel; // 0x48
        public LocalizedString localizedFinalBoss; // 0x50
        public LocalizedString localizedSpeedrun; // 0x58
        public LocalizedString localizedGold; // 0x60
        public DataManager dataManager; // 0x68
        public static Dictionary<ValueTuple<ECharacter, ESkinType>, string> skinAchievementNameCache; // static @0x0
        // RVA: 0x3D6B40 VA: 0x1803D6B40
        public string GetPath()
        {
            return "Assets/Scripts/_Data/Progression/Achievements/Skins";
        }
        // RVA: 0x3D6D50 VA: 0x1803D6D50
        public static int GetSkinAchValue(ESkinType skinType)
        {
            if (unchecked((uint)((skinType - 0x1))) > 7)
            {
                return 0;
            }
            long num1 = unchecked((long)(int)((skinType - 0x1)));
            switch (num1)
            {
                case 0:
                {
                    return 15000;
                }
                case 1:
                {
                    return 6;
                }
                case 2:
                {
                    return 0;
                }
                case 3:
                {
                    return 100;
                }
                case 4:
                {
                    return 50000;
                }
                case 5:
                {
                    return 100000;
                }
                case 6:
                {
                    return 250000;
                }
                case 7:
                default:
                {
                    return 500000;
                }
            }
        }
        // RVA: 0x3D6B70 VA: 0x1803D6B70
        public string GetSkinAchValueStat(ESkinType skinType, ECharacter character)
        {
            Type type1;
            char character1 = ((char)(0));
            if (unchecked((uint)((skinType - 0x1))) > 5)
            {
                return "";
            }
            long num1 = unchecked((long)(int)((skinType - 0x1)));
            switch (num1)
            {
                case 0:
                case 4:
                case 5:
                {
                    type1 = typeof(ECharacter);
                    string text1 = type1.ToString();
                    if (text1 != null)
                    {
                        char character2 = text1[0];
                        RuntimeHelpers.RunClassConstructor(typeof(char).TypeHandle);
                        char character3 = char.ToLower(unchecked((char)(unchecked((ushort)(unchecked((ushort)(character2)))))));
                        character1 = character3;
                        string text2 = (string)((character1).ToString());
                        Type type2 = typeof(ECharacter);
                        string text3 = (character).ToString();
                        if (text3 != null)
                        {
                            string text4 = text3.Substring(1);
                            string text5 = string.Concat(text2, text4, "Kills");
                            return text5;
                        }
                    }
                    throw new NullReferenceException();
                    break;
                }
                case 1:
                case 2:
                {
                    return "";
                }
                case 3:
                default:
                {
                    type1 = typeof(ECharacter);
                    string text6 = type1.ToString();
                    if (text6 == null)
                    {
                        throw new NullReferenceException();
                    }
                    string text7 = text6.ToLower();
                    string text8 = string.Concat(text7, "Rank");
                    return text8;
                    break;
                }
            }
        }
        // RVA: 0x3D6790 VA: 0x1803D6790
        public LocalizedString GetLocalizedDescription(ESkinType skinType)
        {
            var obj1 = skinType - 0x1;
            if (unchecked((uint)(obj1)) > 5)
            {
                return null;
            }
            switch (unchecked((long)(int)((skinType - 0x1))))
            {
                case 0:
                case 4:
                case 5:
                {
                    return this.localizedKills;
                }
                case 1:
                {
                    return this.localizedSpeedrun;
                }
                case 2:
                {
                    return this.localizedFinalBoss;
                }
                case 3:
                default:
                {
                    return this.localizedGold;
                }
            }
        }
        // RVA: 0x3D67F0 VA: 0x1803D67F0
        public List<LocalizationKey> GetLocalizedKeys(ESkinType skinType, CharacterData characterData)
        {
            switch (skinType)
            {
                case ESkinType.Kills:
                case ESkinType.Extra1:
                case ESkinType.Extra2:
                    return new List<LocalizationKey>
                    {
                        new LocalizationKey("character", characterData.localizedName)
                    };
                case ESkinType.Speedrun:
                    return new List<LocalizationKey>
                    {
                        new LocalizationKey("character", characterData.localizedName),
                        new LocalizationKey("stage_boss", this.stageBossLocalizedKey)
                    };
                case ESkinType.FinalBoss:
                    return new List<LocalizationKey>
                    {
                        new LocalizationKey("character", characterData.localizedName),
                        new LocalizationKey("tier", this.tierLocalizedKey),
                        new LocalizationKey("final_boss", this.finalBossLocalizedKey)
                    };
                case ESkinType.Gold:
                    return new List<LocalizationKey>
                    {
                        new LocalizationKey("character", characterData.localizedName),
                        new LocalizationKey("rank", this.rankLocalizedKey)
                    };
                default:
                    return null;
            }
        }
        // RVA: 0x3D6DC0 VA: 0x1803D6DC0
        public static unsafe string GetSkinAchievementName(ECharacter character, ESkinType skinType)
        {
            ValueTuple<ECharacter, ESkinType> key = new ValueTuple<ECharacter, ESkinType>(character, skinType);
            string name;
            if (AchievementGenerator.skinAchievementNameCache.TryGetValue(key, out name)) return name;
            string text = character.ToString();
            name = string.Format("a_skin_{0}{1}", char.ToLower(text[0]).ToString() + character.ToString().Substring(1), skinType);
            AchievementGenerator.skinAchievementNameCache[key] = name;
            return name;
        }
        // RVA: 0x3D7020 VA: 0x1803D7020
        public static EAchievementDifficulty GetSkinDifficulty(ESkinType skinType)
        {
            if (unchecked((uint)((skinType - 0x1))) > 7)
            {
                return unchecked((EAchievementDifficulty)(1));
            }
            long num1 = unchecked((long)(int)((skinType - 0x1)));
            switch (num1)
            {
                case 0:
                {
                    return 0;
                }
                case 1:
                case 2:
                case 3:
                case 7:
                {
                    return unchecked((EAchievementDifficulty)(2));
                }
                case 4:
                case 5:
                case 6:
                default:
                {
                    return unchecked((EAchievementDifficulty)(1));
                }
            }
        }
        // RVA: 0x3321F0 VA: 0x1803321F0
        public AchievementGenerator() : base()
        {
            {} return;
        }
        // RVA: 0x3D7070 VA: 0x1803D7070
        static AchievementGenerator()
        {
            Dictionary<ValueTuple<ECharacter, ESkinType>, string> dictionary21 = new Dictionary<ValueTuple<ECharacter, ESkinType>, string>();
            AchievementGenerator.skinAchievementNameCache = dictionary21;
        }
    }
}
