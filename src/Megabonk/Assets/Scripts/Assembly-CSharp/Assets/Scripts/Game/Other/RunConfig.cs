// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5742

using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Assets.Scripts.Game.Other
{

    public partial class RunConfig
    {
        public MapData mapData; // 0x10
        public StageData stageData; // 0x18
        public int mapTierIndex; // 0x20
        public ChallengeData challenge; // 0x28
        public int musicTrackIndex = -1; // 0x30
        [global::System.NonSerialized] public Dictionary<int, float> tierSilverMultipliers; // 0x38
        // RVA: 0x481230 VA: 0x180481230
        public float GetEnemyHp(float hp)
        {
            if (this.mapData == null)
            {
                throw new NullReferenceException();
            }
            if (this.mapData.eMap == EMap.Graveyard)
            {
                return hp * 1.05f;
            }
            int num1 = this.mapTierIndex;
            if (num1 == 0)
            {
                return hp * 0.8f;
            }
            if (num1 == 1)
            {
                return hp * 0.95f;
            }
            if (num1 == 2)
            {
                return hp * 1.05f;
            }
            return hp;
        }
        // RVA: 0x4812A0 VA: 0x1804812A0
        public float GetEnemySpeed(float speed)
        {
            if (this.mapData == null)
            {
                throw new NullReferenceException();
            }
            if (this.mapData.eMap == EMap.Graveyard)
            {
                return speed * 1.065f;
            }
            int num1 = this.mapTierIndex;
            if (num1 == 0)
            {
                return speed * 0.85f;
            }
            if (num1 == 1)
            {
                return speed * 0.98f;
            }
            if (num1 == 2)
            {
                return speed * 1.065f;
            }
            return speed;
        }
        // RVA: 0x4811C0 VA: 0x1804811C0
        public float GetEnemyDamage(float value)
        {
            if (this.mapData == null)
            {
                throw new NullReferenceException();
            }
            if (this.mapData.eMap == EMap.Graveyard)
            {
                return value * 1.1f;
            }
            int num1 = this.mapTierIndex;
            if (num1 == 0)
            {
                return value * 0.75f;
            }
            if (num1 == 1)
            {
                return value * 0.95f;
            }
            if (num1 == 2)
            {
                return value * 1.1f;
            }
            return value;
        }
        // RVA: 0x4813D0 VA: 0x1804813D0
        public int GetIndexToMultiplier()
        {
            if (this.mapData == null)
            {
                throw new NullReferenceException();
            }
            if (this.mapData.eMap == EMap.Graveyard)
            {
                return 2;
            }
            int num1 = this.mapTierIndex;
            return num1;
        }
        // RVA: 0x481400 VA: 0x180481400
        public float GetSilverMultiplier()
        {
            Dictionary<int, float> dictionary21 = this.tierSilverMultipliers;
            if (dictionary21 != null)
            {
                float real2;
                int num1 = this.mapTierIndex;
                float real1 = dictionary21[num1];
                ChallengeData challengeData1 = this.challenge;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (!(challengeData1 != null))
                {
                    real2 = real1;
                    return real1;
                }
                if (this.challenge == null)
                {
                    ChallengeData challengeData2 = this.challenge;
                }
                else
                {
                    float real3 = this.challenge.silverMultiplier - 1.0f;
                    var obj8 = this.challenge;
                    real2 = real1 + (this.challenge.silverMultiplier - 1.0f);
                    return real2;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x481310 VA: 0x180481310
        public string GetFormattedSilverMultiplier()
        {
            float real2;
            Dictionary<int, float> dictionary21 = this.tierSilverMultipliers;
            if (dictionary21 != null)
            {
                goto L_1804813c7;
            }
            L_1804813c6:
            throw new NullReferenceException();
            L_1804813c7:
            int num1 = this.mapTierIndex;
            float real1 = dictionary21[num1];
            ChallengeData challengeData1 = this.challenge;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(challengeData1 != null))
            {
                real2 = real1;
            }
            else
            {
                if (this.challenge == null)
                {
                    throw new NullReferenceException();
                }
                float real3 = this.challenge.silverMultiplier - 1.0f;
                var obj8 = this.challenge;
                real2 = real1 + (this.challenge.silverMultiplier - 1.0f);
            }
            return MyStringUtil.ShowOnlyDecimals(real2); /* tail */
        }
        // RVA: 0x4814C0 VA: 0x1804814C0
        public RunConfig() : base()
        {
            Dictionary<int, float> dictionary21 = new Dictionary<int, float>();
            if (dictionary21 == null)
            {
                throw new NullReferenceException();
            }
            dictionary21.Add(0, 1.0f);
            dictionary21.Add(1, 1.1f);
            dictionary21.Add(2, 1.2f);
            this.tierSilverMultipliers = dictionary21;
        }
    }
}
