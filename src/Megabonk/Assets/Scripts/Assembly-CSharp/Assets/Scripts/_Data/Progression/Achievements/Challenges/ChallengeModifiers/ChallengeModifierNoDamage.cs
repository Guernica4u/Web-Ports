// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5393

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Assets.Scripts._Data.Progression.Achievements.Challenges.ChallengeModifiers
{

    public partial class ChallengeModifierNoDamage : ChallengeModifier
    {
        [global::System.NonSerialized] public bool hasBeenCalled; // 0x28
        [global::System.NonSerialized] public bool hasBeenKilled; // 0x29
        // RVA: 0x3BBDF0 VA: 0x1803BBDF0 Slot: 4
        public override void Init(ChallengeData challengeData)
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action action1 = PlayerHealth.A_DamagePlayerCalled;
            Action action2 = new Action(this.OnDamagePlayer);
            Delegate delegate1 = Delegate.Combine(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_DamagePlayerCalled = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_DamagePlayerCalled = null;
            }
        }
        // RVA: 0x3BBCB0 VA: 0x1803BBCB0 Slot: 5
        public override void Cleanup()
        {
            RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
            Action action1 = PlayerHealth.A_DamagePlayerCalled;
            Action action2 = new Action(this.OnDamagePlayer);
            Delegate delegate1 = Delegate.Remove(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                PlayerHealth.A_DamagePlayerCalled = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PlayerHealth.A_DamagePlayerCalled = null;
            }
        }
        // RVA: 0x3BBF30 VA: 0x1803BBF30
        public void OnDamagePlayer()
        {
            if (this.hasBeenCalled)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                object obj2;
                if (myPlayer1.inventory == null)
                {
                    obj2 = myPlayer1.inventory;
                }
                else
                {
                    PlayerStatusEffects playerStatusEffects1 = myPlayer1.inventory.statusEffects;
                    if (playerStatusEffects1 == null)
                    {
                        obj2 = myPlayer1.inventory;
                    }
                    else
                    {
                        if (playerStatusEffects1.HasStatusEffect(EStatusEffect.Shield))
                        {
                            return;
                        }
                        MyPlayer myPlayer2 = MyPlayer.Instance;
                        if (myPlayer2 != null)
                        {
                            if (myPlayer2.inventory == null)
                            {
                                obj2 = myPlayer2.inventory;
                            }
                            else
                            {
                                PlayerStatusEffects playerStatusEffects2 = myPlayer2.inventory.statusEffects;
                                if (playerStatusEffects2 == null)
                                {
                                    obj2 = myPlayer2.inventory;
                                }
                                else
                                {
                                    if (playerStatusEffects2.HasStatusEffect(EStatusEffect.TimeFreeze))
                                    {
                                        return;
                                    }
                                    MyPlayer myPlayer3 = MyPlayer.Instance;
                                    if (myPlayer3 != null)
                                    {
                                        if (myPlayer3.inventory == null)
                                        {
                                            obj2 = myPlayer3.inventory;
                                        }
                                        else
                                        {
                                            PlayerStatusEffects playerStatusEffects3 = myPlayer3.inventory.statusEffects;
                                            if (playerStatusEffects3 == null)
                                            {
                                                obj2 = myPlayer3.inventory;
                                            }
                                            else
                                            {
                                                if (playerStatusEffects3.HasStatusEffect(EStatusEffect.Invulnerability))
                                                {
                                                    return;
                                                }
                                                this.hasBeenCalled = true;
                                                return;
                                            }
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
        // RVA: 0x3BC090 VA: 0x1803BC090 Slot: 6
        public override void Tick()
        {
            if (!this.hasBeenCalled)
            {
                return;
            }
            if (this.hasBeenKilled)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                object obj2;
                if (myPlayer1.inventory == null)
                {
                    obj2 = myPlayer1.inventory;
                }
                else
                {
                    PlayerHealth playerHealth1 = myPlayer1.inventory.playerHealth;
                    if (playerHealth1 == null)
                    {
                        obj2 = myPlayer1.inventory;
                    }
                    else
                    {
                        playerHealth1.KillPlayer(); return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3BB1D0 VA: 0x1803BB1D0
        public ChallengeModifierNoDamage() : base()
        {
        }
    }
}
