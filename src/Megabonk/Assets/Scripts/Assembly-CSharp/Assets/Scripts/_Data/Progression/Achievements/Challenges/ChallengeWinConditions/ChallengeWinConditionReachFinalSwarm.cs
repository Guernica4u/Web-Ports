// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5388

using Assets.Scripts.Game.Spawning.New;
using System;

namespace Assets.Scripts._Data.Progression.Achievements.Challenges.ChallengeWinConditions
{

    public partial class ChallengeWinConditionReachFinalSwarm : ChallengeWinCondition
    {
        // RVA: 0x3BCBF0 VA: 0x1803BCBF0 Slot: 4
        public override void Init(ChallengeData challengeData)
        {
            Action action1 = SummonerController.A_FinalSwarmStarted;
            Action action2 = new Action(this.ChallengeCompleted);
            Delegate delegate1 = Delegate.Combine(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                SummonerController.A_FinalSwarmStarted = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                SummonerController.A_FinalSwarmStarted = null;
            }
        }
        // RVA: 0x3BCAC0 VA: 0x1803BCAC0 Slot: 5
        public override void Cleanup()
        {
            Action action1 = SummonerController.A_FinalSwarmStarted;
            Action action2 = new Action(this.ChallengeCompleted);
            Delegate delegate1 = Delegate.Remove(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                SummonerController.A_FinalSwarmStarted = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                SummonerController.A_FinalSwarmStarted = null;
            }
        }
        // RVA: 0x3BB1D0 VA: 0x1803BB1D0
        public ChallengeWinConditionReachFinalSwarm() : base()
        {
        }
    }
}
