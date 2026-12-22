// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5386

using System;
using UnityEngine;

namespace Assets.Scripts._Data.Progression.Achievements.Challenges.ChallengeWinConditions
{

    public partial class ChallengeWinConditionEscapeFirstCrypt : ChallengeWinCondition
    {
        [global::System.NonSerialized] public ChallengeData challengeData; // 0x28
        // RVA: 0x3BC250 VA: 0x1803BC250 Slot: 4
        public override void Init(ChallengeData challengeData)
        {
            this.challengeData = challengeData;
            Action<float> action11 = InteractableCryptLeave.A_FirstDungeonCompleted;
            Action<float> action12 = new Action<float>(this.OnCryptCompleted);
            Delegate delegate1 = Delegate.Combine(action11, action12);
            if (delegate1 != null)
            {
                Action<float> action13 = delegate1 as Action<float>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                InteractableCryptLeave.A_FirstDungeonCompleted = action13;
                Action<float> action14 = delegate1 as Action<float>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableCryptLeave.A_FirstDungeonCompleted = null;
            }
        }
        // RVA: 0x3BC120 VA: 0x1803BC120 Slot: 5
        public override void Cleanup()
        {
            Action<float> action11 = InteractableCryptLeave.A_FirstDungeonCompleted;
            Action<float> action12 = new Action<float>(this.OnCryptCompleted);
            Delegate delegate1 = Delegate.Remove(action11, action12);
            if (delegate1 != null)
            {
                Action<float> action13 = delegate1 as Action<float>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                InteractableCryptLeave.A_FirstDungeonCompleted = action13;
                Action<float> action14 = delegate1 as Action<float>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableCryptLeave.A_FirstDungeonCompleted = null;
            }
        }
        // RVA: 0x3BC390 VA: 0x1803BC390
        public void OnCryptCompleted(float time)
        {
            if (this.challengeData == null)
            {
                throw new NullReferenceException();
            }
            float real1 = (float)(this.challengeData.targetValue);
            if ((real1 >= time) == false)
            {
                return;
            }
            this.ChallengeCompleted(); return;
        }
        // RVA: 0x3BB1D0 VA: 0x1803BB1D0
        public ChallengeWinConditionEscapeFirstCrypt() : base()
        {
        }
    }
}
