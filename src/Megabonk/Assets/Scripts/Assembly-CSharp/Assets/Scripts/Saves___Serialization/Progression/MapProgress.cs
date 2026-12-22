using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Progression;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5489

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

using static __SharedBodyStubs;

namespace Assets.Scripts.Saves___Serialization.Progression
{

    [Serializable]
    public partial class MapProgress
    {
        public HashSet<int> tierNotifications; // 0x10
        public HashSet<int> tierChallengeNotifications; // 0x18
        public bool newMapNotification; // 0x20
        public int lastSelectTier; // 0x24
        public List<int> completedTiers; // 0x28
        public Dictionary<int, HashSet<ECharacter>> tierCompletionsWithCharacters; // 0x30
        public Dictionary<int, int> numRunsByTier; // 0x38
        public Dictionary<int, float> tierHighscores; // 0x40
        public Dictionary<int, float> tierFastestTimes; // 0x48
        // RVA: 0x402920 VA: 0x180402920
        public void OnRunFinished(ECharacter character, bool victory, int tier)
        {
            if (this.numRunsByTier != null)
            {
                goto L_180402ad6;
            }
            var obj3 = this.numRunsByTier;
            L_180402ad5:
            throw new NullReferenceException();
            L_180402ad6:
            if (!(this.numRunsByTier.ContainsKey(tier)))
            {
                if (this.numRunsByTier == null)
                {
                    throw new NullReferenceException();
                }
                this.numRunsByTier[tier] = 0;
            }
            if (this.numRunsByTier == null)
            {
                throw new NullReferenceException();
            }
            Dictionary<int, int> dictionary21 = this.numRunsByTier;
            int num1 = this.numRunsByTier[tier];
            dictionary21[tier] = (num1 + 0x1);
            if (!(victory))
            {
                return;
            }
            Dictionary<int, HashSet<ECharacter>> dictionary22 = this.tierCompletionsWithCharacters;
            if (dictionary22 == null)
            {
                throw new NullReferenceException();
            }
            if (!(dictionary22.ContainsKey(tier)))
            {
                Dictionary<int, HashSet<ECharacter>> dictionary23 = this.tierCompletionsWithCharacters;
                HashSet<ECharacter> hashSet11 = new HashSet<ECharacter>();
                if (dictionary23 == null)
                {
                    throw new NullReferenceException();
                }
                dictionary23.Add(tier, hashSet11);
            }
            Dictionary<int, HashSet<ECharacter>> dictionary24 = this.tierCompletionsWithCharacters;
            if (dictionary24 == null)
            {
                throw new NullReferenceException();
            }
            HashSet<ECharacter> hashSet12 = dictionary24[tier];
            if (hashSet12 == null)
            {
                throw new NullReferenceException();
            }
            var obj11 = (hashSet12.Add(character));
            this.CompleteTier(tier);
        }
        // RVA: 0x402400 VA: 0x180402400
        public int GetNumTierRuns(int tier)
        {
            if (this.numRunsByTier != null)
            {
                goto L_18040249a;
            }
            Dictionary<int, int> dictionary21 = this.numRunsByTier;
            L_180402499:
            throw new NullReferenceException();
            L_18040249a:
            if (!(this.numRunsByTier.ContainsKey(tier)))
            {
                if (this.numRunsByTier == null)
                {
                    throw new NullReferenceException();
                }
                this.numRunsByTier[tier] = 0;
            }
            if (this.numRunsByTier == null)
            {
                throw new NullReferenceException();
            }
            return this.numRunsByTier[tier];
        }
        // RVA: 0x4024A0 VA: 0x1804024A0
        public List<ECharacter> GetTierCompletionCharacters(int tier)
        {
            if (!this.tierCompletionsWithCharacters.ContainsKey(tier)) this.tierCompletionsWithCharacters[tier] = new HashSet<ECharacter>();
            return this.tierCompletionsWithCharacters[tier].ToList();
        }
        // RVA: 0x402300 VA: 0x180402300
        public void CompleteTier(int tier)
        {
            object obj3;
            if (this.completedTiers == null)
            {
                obj3 = this.completedTiers;
            }
            else
            {
                if (this.completedTiers.Contains(tier))
                {
                    return;
                }
                if (this.completedTiers == null)
                {
                    obj3 = this.completedTiers;
                }
                else
                {
                    object obj4 = null;
                    int[] intArray1 = global::WebPort.Raw.L(this.completedTiers)._items;
                    global::WebPort.Raw.L(this.completedTiers)._version += 1;
                    if (intArray1 == null)
                    {
                        obj3 = this.completedTiers;
                    }
                    else
                    {
                        int num1 = global::WebPort.Raw.L(this.completedTiers)._size;
                        long num2 = unchecked((long)(int)(num1));
                        if (unchecked((uint)(unchecked((int)(num2)))) < unchecked((uint)(global::WebPort.Raw.L(this.completedTiers)._items.Length)))
                        {
                            int num3 = unchecked((int)(unchecked((long)(int)(num1)))) + 0x1;
                            global::WebPort.Raw.L(this.completedTiers)._size = unchecked((int)(num2)) + 0x1;
                            if (unchecked((uint)(unchecked((int)(num2)))) >= unchecked((uint)(global::WebPort.Raw.L(this.completedTiers)._items.Length)))
                            {
                                throw new IndexOutOfRangeException();
                            }
                            intArray1[num2] = tier;
                            List<int> list11 = this.completedTiers;
                        }
                        else
                        {
                            this.completedTiers.Add(tier);
                        }
                        if (this.tierNotifications == null)
                        {
                            obj3 = this.tierNotifications;
                        }
                        else
                        {
                            bool flag2 = this.tierNotifications.Add((tier + 0x1));
                            HashSet<int> hashSet11 = this.tierChallengeNotifications;
                            if (hashSet11 != null)
                            {
                                bool flag3 = hashSet11.Add(tier);
                                return;
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4028C0 VA: 0x1804028C0
        public bool IsTierCompleted(int tier)
        {
            if (this.completedTiers == null)
            {
                throw new NullReferenceException();
            }
            return this.completedTiers.Contains(tier);
        }
        // RVA: 0x402AE0 VA: 0x180402AE0
        public void SetCompletedTime(float time)
        {
            if (this.tierFastestTimes != null)
            {
                goto L_180402b85;
            }
            Dictionary<int, float> dictionary21 = this.tierFastestTimes;
            L_180402b84:
            throw new NullReferenceException();
            L_180402b85:
            int num1 = this.lastSelectTier;
            if (this.tierFastestTimes.ContainsKey(num1))
            {
                if (this.tierFastestTimes == null)
                {
                    throw new NullReferenceException();
                }
                int num2 = this.lastSelectTier;
                float real1 = this.tierFastestTimes[num2];
                if (((real1) > (time)) == false)
                {
                    return;
                }
            }
            if (this.tierFastestTimes == null)
            {
                throw new NullReferenceException();
            }
            int num3 = this.lastSelectTier;
            this.tierFastestTimes[num3] = time;
        }
        // RVA: 0x402B90 VA: 0x180402B90
        public void SetKills(int kills)
        {
            if (this.tierHighscores != null)
            {
                goto L_180402c48;
            }
            Dictionary<int, float> dictionary21 = this.tierHighscores;
            L_180402c47:
            throw new NullReferenceException();
            L_180402c48:
            int num1 = this.lastSelectTier;
            if (this.tierHighscores.ContainsKey(num1))
            {
                if (this.tierHighscores == null)
                {
                    throw new NullReferenceException();
                }
                int num2 = this.lastSelectTier;
                float real1 = this.tierHighscores[num2];
                if (((float)(kills) > real1) == false)
                {
                    return;
                }
            }
            if (this.tierHighscores == null)
            {
                throw new NullReferenceException();
            }
            int num3 = this.lastSelectTier;
            this.tierHighscores[num3] = (float)(kills);
        }
        // RVA: 0x4027B0 VA: 0x1804027B0
        public string GetTierHighscoreString(int tier)
        {
            Dictionary<int, float> dictionary21;
            if (this.tierHighscores == null)
            {
                dictionary21 = this.tierHighscores;
            }
            else
            {
                if (!(this.tierHighscores.ContainsKey(tier)))
                {
                    return "-";
                }
                if (this.tierHighscores == null)
                {
                    dictionary21 = this.tierHighscores;
                }
                else
                {
                    float real1 = this.tierHighscores[tier];
                    RuntimeHelpers.RunClassConstructor(typeof(DamageNumbers).TypeHandle);
                    string text1 = DamageNumbers.FormatDamageNumber(real1, "0.0");
                    return string.Concat("<size=110%><sprite name=skull></size> ", text1); /* tail */
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4025B0 VA: 0x1804025B0
        public string GetTierFastestTimeString(int tier)
        {
            if (!this.tierFastestTimes.ContainsKey(tier)) return "-";
            float s = this.tierFastestTimes[tier];
            TimeSpan ts = TimeSpan.FromSeconds(s);
            float sec = s % 60f;
            return "<size=110%><sprite name=clock></size> " + string.Format("{0:D2}:{1:00}<size=75%>.{2}</size>", ts.Minutes, Math.Floor(sec), (int)((sec % 1f) * 10f));
        }
        // RVA: 0x402C50 VA: 0x180402C50
        public MapProgress() : base()
        {
            HashSet<int> hashSet11 = new HashSet<int>();
            this.tierNotifications = hashSet11;
            HashSet<int> hashSet12 = new HashSet<int>();
            this.tierChallengeNotifications = hashSet12;
            List<int> list11 = new List<int>();
            this.completedTiers = list11;
            Dictionary<int, HashSet<ECharacter>> dictionary21 = new Dictionary<int, HashSet<ECharacter>>();
            this.tierCompletionsWithCharacters = dictionary21;
            Dictionary<int, int> dictionary22 = new Dictionary<int, int>();
            this.numRunsByTier = dictionary22;
            Dictionary<int, float> dictionary23 = new Dictionary<int, float>();
            this.tierHighscores = dictionary23;
            Dictionary<int, float> dictionary24 = new Dictionary<int, float>();
            this.tierFastestTimes = dictionary24;
        }
    }
}
