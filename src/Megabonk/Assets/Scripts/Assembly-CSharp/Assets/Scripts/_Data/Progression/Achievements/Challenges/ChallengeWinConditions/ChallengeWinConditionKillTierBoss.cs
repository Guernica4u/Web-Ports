// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5387

using Assets.Scripts.Managers;
using System;
using System.Runtime.CompilerServices;

namespace Assets.Scripts._Data.Progression.Achievements.Challenges.ChallengeWinConditions
{

    public partial class ChallengeWinConditionKillTierBoss : ChallengeWinCondition
    {
        // RVA: 0x3BC6E0 VA: 0x1803BC6E0 Slot: 4
        public override void Init(ChallengeData challengeData)
        {
            Action<bool> action11 = InteractableBossSpawner.A_BossDefeated;
            Action<bool> action12 = new Action<bool>(this.OnStageBossDied);
            Delegate delegate1 = Delegate.Combine(action11, action12);
            if (delegate1 != null)
            {
                Action<bool> action13 = delegate1 as Action<bool>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                InteractableBossSpawner.A_BossDefeated = action13;
                Action<bool> action14 = delegate1 as Action<bool>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableBossSpawner.A_BossDefeated = null;
            }
            Action<bool> action15 = FinalFightController.A_BossDefeated;
            Action<bool> action16 = new Action<bool>(this.OnStageBossDied);
            Delegate delegate2 = Delegate.Combine(action15, action16);
            if (delegate2 != null)
            {
                Action<bool> action17 = delegate2 as Action<bool>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                FinalFightController.A_BossDefeated = action17;
                Action<bool> action18 = delegate2 as Action<bool>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                FinalFightController.A_BossDefeated = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(GraveyardBossRoom).TypeHandle);
            Action action1 = GraveyardBossRoom.A_BossDied;
            Action action2 = new Action(this.OnGhostBossDied);
            Delegate delegate3 = Delegate.Combine(action1, action2);
            if (delegate3 != null)
            {
                Action action = delegate3 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                GraveyardBossRoom.A_BossDied = action;
                Action action3 = delegate3 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GraveyardBossRoom.A_BossDied = null;
            }
        }
        // RVA: 0x3BC3C0 VA: 0x1803BC3C0 Slot: 5
        public override void Cleanup()
        {
            Action<bool> action11 = InteractableBossSpawner.A_BossDefeated;
            Action<bool> action12 = new Action<bool>(this.OnStageBossDied);
            Delegate delegate1 = Delegate.Remove(action11, action12);
            if (delegate1 != null)
            {
                Action<bool> action13 = delegate1 as Action<bool>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                InteractableBossSpawner.A_BossDefeated = action13;
                Action<bool> action14 = delegate1 as Action<bool>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableBossSpawner.A_BossDefeated = null;
            }
            Action<bool> action15 = FinalFightController.A_BossDefeated;
            Action<bool> action16 = new Action<bool>(this.OnStageBossDied);
            Delegate delegate2 = Delegate.Remove(action15, action16);
            if (delegate2 != null)
            {
                Action<bool> action17 = delegate2 as Action<bool>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                FinalFightController.A_BossDefeated = action17;
                Action<bool> action18 = delegate2 as Action<bool>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                FinalFightController.A_BossDefeated = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(GraveyardBossRoom).TypeHandle);
            Action action1 = GraveyardBossRoom.A_BossDied;
            Action action2 = new Action(this.OnGhostBossDied);
            Delegate delegate3 = Delegate.Remove(action1, action2);
            if (delegate3 != null)
            {
                Action action = delegate3 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                GraveyardBossRoom.A_BossDied = action;
                Action action3 = delegate3 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                GraveyardBossRoom.A_BossDied = null;
            }
        }
        // RVA: 0x3BCA60 VA: 0x1803BCA60
        public void OnStageBossDied(bool didPortalOpen)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            if (!(MapController.IsTierFinalStage()))
            {
                return;
            }
            this.ChallengeCompleted(); return;
        }
        // RVA: 0x3BCA00 VA: 0x1803BCA00
        public void OnGhostBossDied()
        {
            RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
            if (!(MapController.IsTierFinalStage()))
            {
                return;
            }
            this.ChallengeCompleted(); return;
        }
        // RVA: 0x3BB1D0 VA: 0x1803BB1D0
        public ChallengeWinConditionKillTierBoss() : base()
        {
        }
    }
}
