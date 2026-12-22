// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5390

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Assets.Scripts._Data.Progression.Achievements.Challenges.ChallengeModifiers
{

    public partial class ChallengeModifierCryptEscape : ChallengeModifier
    {
        [global::System.NonSerialized] public ChallengeData challengeData; // 0x28
        [global::System.NonSerialized] public float timeLimit; // 0x30
        // RVA: 0x3BB1E0 VA: 0x1803BB1E0 Slot: 4
        public override void Init(ChallengeData challengeData)
        {
            this.challengeData = challengeData;
            if (challengeData == null)
            {
                throw new NullReferenceException();
            }
            this.timeLimit = (float)(challengeData.targetValue);
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        public override void Cleanup()
        {
        }
        // RVA: 0x3BB220 VA: 0x1803BB220 Slot: 6
        public override void Tick()
        {
            object obj4;
            GameManager gameManager1 = GameManager.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(gameManager1 != null))
            {
                return;
            }
            if (GameManager.Instance == null)
            {
                obj4 = GameManager.Instance;
            }
            else
            {
                if (GameManager.Instance.__field_cryptIndex != 0)
                {
                    var obj5 = GameManager.Instance;
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real1 = MyTime.cryptTimer;
                if (((real1) >= (this.timeLimit)) == false)
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 != null)
                {
                    if (myPlayer1.inventory == null)
                    {
                        obj4 = myPlayer1.inventory;
                    }
                    else
                    {
                        PlayerHealth playerHealth1 = myPlayer1.inventory.playerHealth;
                        if (playerHealth1 == null)
                        {
                            obj4 = myPlayer1.inventory;
                        }
                        else
                        {
                            playerHealth1.KillPlayer();
                            return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3BB1D0 VA: 0x1803BB1D0
        public ChallengeModifierCryptEscape() : base()
        {
        }
    }
}
