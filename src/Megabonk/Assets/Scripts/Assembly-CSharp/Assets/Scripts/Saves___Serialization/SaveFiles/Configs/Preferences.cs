using System.Linq;
using UnityEngine;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.ShopItems;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5482

using Assets.Scripts._Data.Hats;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Saves___Serialization.SaveFiles.Configs
{

    public partial class Preferences
    {
        public Dictionary<ECharacter, int> characterSkins; // 0x10
        public Dictionary<ECharacter, EHat> characterHats; // 0x18
        public ECharacter selectedCharacter; // 0x20
        public bool hasShownUnlocks; // 0x24
        public bool hasShownQuests; // 0x25
        public bool hasShownShop; // 0x26
        public bool hasShownLeaderboards; // 0x27
        public bool hasShownQuickQuests; // 0x28
        public bool hasShownWarningForChestSkip; // 0x29
        // RVA: 0x40F220 VA: 0x18040F220
        public void Init()
        {
            foreach (ECharacter c in Enum.GetValues(typeof(ECharacter))) if (!this.characterSkins.ContainsKey(c)) this.characterSkins.Add(c, 0);
            foreach (ECharacter c in Enum.GetValues(typeof(ECharacter))) if (!this.characterHats.ContainsKey(c)) this.characterHats.Add(c, (EHat)0);
        }
        // RVA: 0x40F760 VA: 0x18040F760
        public void SetCharacterHat(ECharacter character, EHat hat)
        {
            Dictionary<ECharacter, EHat> dictionary21;
            if (this.characterHats == null)
            {
                dictionary21 = this.characterHats;
            }
            else
            {
                bool flag1 = (bool)(this.characterHats.ContainsKey(character));
                if (this.characterHats == null)
                {
                    dictionary21 = this.characterHats;
                }
                else if (!flag1)
                {
                    this.characterHats.Add(character, hat); return;
                }
                else
                {
                    this.characterHats[character] = hat; return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x40F180 VA: 0x18040F180
        public EHat GetCharacterHat(ECharacter character)
        {
            if (!this.characterHats.ContainsKey(character)) this.characterHats.Add(character, (EHat)0);
            return this.characterHats[character];
        }
        // RVA: 0x40F810 VA: 0x18040F810
        public Preferences() : base()
        {
            Dictionary<ECharacter, int> dictionary21 = new Dictionary<ECharacter, int>();
            this.characterSkins = dictionary21;
            Dictionary<ECharacter, EHat> dictionary22 = new Dictionary<ECharacter, EHat>();
            this.characterHats = dictionary22;
        }
    }
}
