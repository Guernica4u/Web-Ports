// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5208

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public partial class ChallengeModifierSpeedrun : ChallengeModifier
{
    public float timeLimitMinutes; // 0x28
    [global::System.NonSerialized] public bool isFinalBossKilled; // 0x2c
    [global::System.NonSerialized] public float __field_timeLeftOnStage; // 0x30
    public float timeLeftOnStage
    {
        // RVA: 0x381500 VA: 0x180381500
        get
        {
            return this.__field_timeLeftOnStage;
        }
        // RVA: 0x35B520 VA: 0x18035B520
        set
        {
            this.__field_timeLeftOnStage = value;
        }
    }
    // RVA: 0x380E80 VA: 0x180380E80 Slot: 4
    public override void Init(ChallengeData challengeData)
    {
        Action action1 = GameManager.A_StageStarted;
        Action action2 = new Action(this.OnStageStarted);
        Delegate delegate1 = Delegate.Combine(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            GameManager.A_StageStarted = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            GameManager.A_StageStarted = null;
        }
        Action<bool> action11 = InteractableBossSpawner.A_BossDefeated;
        Action<bool> action12 = new Action<bool>(this.OnStageBossDied);
        Delegate delegate2 = Delegate.Combine(action11, action12);
        if (delegate2 != null)
        {
            Action<bool> action13 = delegate2 as Action<bool>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            InteractableBossSpawner.A_BossDefeated = action13;
            Action<bool> action14 = delegate2 as Action<bool>;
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
        Action<bool> action16 = new Action<bool>(this.OnFinalBossDefeated);
        Delegate delegate3 = Delegate.Combine(action15, action16);
        if (delegate3 != null)
        {
            Action<bool> action17 = delegate3 as Action<bool>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            FinalFightController.A_BossDefeated = action17;
            Action<bool> action18 = delegate3 as Action<bool>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            FinalFightController.A_BossDefeated = null;
        }
    }
    // RVA: 0x380B60 VA: 0x180380B60 Slot: 5
    public override void Cleanup()
    {
        Action action1 = GameManager.A_StageStarted;
        Action action2 = new Action(this.OnStageStarted);
        Delegate delegate1 = Delegate.Remove(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            GameManager.A_StageStarted = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            GameManager.A_StageStarted = null;
        }
        Action<bool> action11 = InteractableBossSpawner.A_BossDefeated;
        Action<bool> action12 = new Action<bool>(this.OnStageBossDied);
        Delegate delegate2 = Delegate.Remove(action11, action12);
        if (delegate2 != null)
        {
            Action<bool> action13 = delegate2 as Action<bool>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            InteractableBossSpawner.A_BossDefeated = action13;
            Action<bool> action14 = delegate2 as Action<bool>;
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
        Action<bool> action16 = new Action<bool>(this.OnFinalBossDefeated);
        Delegate delegate3 = Delegate.Remove(action15, action16);
        if (delegate3 != null)
        {
            Action<bool> action17 = delegate3 as Action<bool>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            FinalFightController.A_BossDefeated = action17;
            Action<bool> action18 = delegate3 as Action<bool>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            FinalFightController.A_BossDefeated = null;
        }
    }
    // RVA: 0x3811A0 VA: 0x1803811A0
    public void OnFinalBossDefeated(bool obj)
    {
        this.isFinalBossKilled = true;
    }
    // RVA: 0x3811B0 VA: 0x1803811B0
    public void OnStageBossDied(bool obj)
    {
        RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
        if (MapController.IsTierFinalStage())
        {
            this.isFinalBossKilled = true;
        }
    }
    // RVA: 0x381200 VA: 0x180381200
    public void OnStageStarted()
    {
        this.isFinalBossKilled = false;
        float real1 = this.timeLimitMinutes;
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real2 = real1 * 60.0f - MyTime.runTimer;
        RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
        double real3 = Math.Round(real2);
        this.__field_timeLeftOnStage = (float)((real3 >= -2147483648d && real3 < 2147483648d ? unchecked((int)real3) : int.MinValue));
    }
    // RVA: 0x3812C0 VA: 0x1803812C0 Slot: 6
    public override void Tick()
    {
        object obj4;
        GameManager gameManager1 = GameManager.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (gameManager1 == null)
        {
            return;
        }
        if (GameManager.Instance == null)
        {
            obj4 = GameManager.Instance;
        }
        else
        {
            object obj5;
            if (!GameManager.Instance.isPlaying)
            {
                obj5 = GameManager.Instance;
                return;
            }
            if (this.isFinalBossKilled)
            {
                obj5 = GameManager.Instance;
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                return;
            }
            MyPlayer myPlayer2 = MyPlayer.Instance;
            if (myPlayer2 != null)
            {
                if (MyPlayer.Instance.inventory == null)
                {
                    return;
                }
                MyPlayer myPlayer3 = MyPlayer.Instance;
                if (myPlayer3 != null)
                {
                    if (myPlayer3.inventory == null)
                    {
                        obj4 = myPlayer3.inventory;
                    }
                    else
                    {
                        PlayerHealth playerHealth1 = myPlayer3.inventory.playerHealth;
                        if (playerHealth1 == null)
                        {
                            obj4 = myPlayer3.inventory;
                        }
                        else
                        {
                            if (playerHealth1.IsDead())
                            {
                                return;
                            }
                            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                            float real1 = MyTime.runTimer;
                            float real2 = this.timeLimitMinutes * 60.0f;
                            if (((real1) >= (real2)) == false)
                            {
                                return;
                            }
                            MyPlayer myPlayer4 = MyPlayer.Instance;
                            if (myPlayer4 != null)
                            {
                                if (myPlayer4.inventory == null)
                                {
                                    obj4 = myPlayer4.inventory;
                                }
                                else
                                {
                                    PlayerHealth playerHealth2 = myPlayer4.inventory.playerHealth;
                                    if (playerHealth2 == null)
                                    {
                                        obj4 = myPlayer4.inventory;
                                    }
                                    else
                                    {
                                        playerHealth2.KillPlayer();
                                        return;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3804B0 VA: 0x1803804B0
    public ChallengeModifierSpeedrun() : base()
    {
    }
}
