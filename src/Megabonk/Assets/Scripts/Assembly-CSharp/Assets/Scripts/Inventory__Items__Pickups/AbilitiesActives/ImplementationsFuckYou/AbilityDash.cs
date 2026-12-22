// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5724

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesActives;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesActives.ImplementationsFuckYou
{

    public partial class AbilityDash : ActiveAbility
    {
        [global::System.NonSerialized] public float dashDuration; // 0x18
        [global::System.NonSerialized] public float dashOverAtTime; // 0x1c
        [global::System.NonSerialized] public bool isDashing; // 0x20
        [global::System.NonSerialized] public Vector3 dashDir; // 0x24
        [global::System.NonSerialized] public Vector3 preDashVel; // 0x30
        [global::System.NonSerialized] public float dashSpeed; // 0x3c
        [global::System.NonSerialized] public float dashSpeedToUse; // 0x40
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        public override void Init()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 6
        public override void Cleanup()
        {
        }
        // RVA: 0x46BE50 VA: 0x18046BE50 Slot: 7
        public override void UseImplementation()
        {
            object obj2;
            object obj4;
            PlayerMovement playerMovement1;
            this.isDashing = true;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            this.dashOverAtTime = MyTime.time + this.dashDuration;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                goto L_18046c26e;
            }
            L_18046c26d:
            throw new NullReferenceException();
            L_18046c26e:
            if (myPlayer1.playerMovement == null)
            {
                throw new NullReferenceException();
            }
            myPlayer1.playerMovement.isDashing = true;
            MyPlayer myPlayer2 = MyPlayer.Instance;
            if (myPlayer2 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer2.playerMovement == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer2.playerMovement.rb == null)
            {
                throw new NullReferenceException();
            }
            myPlayer2.playerMovement.rb.useGravity = false;
            MyPlayer myPlayer3 = MyPlayer.Instance;
            if (myPlayer3 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer3.playerMovement == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector31 = myPlayer3.playerMovement.GetWishDir();
            float real1 = vector31.x;
            float real2 = vector31.x;
            float real3 = vector31.y;
            float real4 = vector31.y;
            this.dashDir.x = real2;
            this.dashDir.y = real4;
            float real5 = vector31.z;
            this.dashDir.z = real5;
            MyPlayer myPlayer4 = MyPlayer.Instance;
            if (myPlayer4 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer4.playerMovement == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer4.playerMovement.IsTouchingGround())
            {
                float real11;
                float real12;
                MyPlayer myPlayer5 = MyPlayer.Instance;
                if (myPlayer5 == null)
                {
                    throw new NullReferenceException();
                }
                if (myPlayer5.playerMovement == null)
                {
                    throw new NullReferenceException();
                }
                Vector3 vector32 = myPlayer5.playerMovement.normalVector;
                float real6 = vector32.y;
                float real7 = myPlayer5.playerMovement.normalVector.z;
                float real8 = myPlayer5.playerMovement.normalVector.z * myPlayer5.playerMovement.normalVector.z;
                float real9 = myPlayer5.playerMovement.normalVector.y * myPlayer5.playerMovement.normalVector.y + (myPlayer5.playerMovement.normalVector.x * myPlayer5.playerMovement.normalVector).x + real8;
                float real10 = Mathf.Epsilon;
                float real13;
                if ((real10 > real6 * real6 + (vector32.x * vector32).x + vector32.z * vector32.z) == true)
                {
                    real11 = this.dashDir.x;
                    real12 = this.dashDir.y;
                    real13 = this.dashDir.z;
                }
                else
                {
                    float real14 = this.dashDir.y * myPlayer5.playerMovement.normalVector.y + this.dashDir.x * vector32.x + this.dashDir.z * myPlayer5.playerMovement.normalVector.z;
                    float real15 = ((this.dashDir.y * myPlayer5.playerMovement.normalVector.y + this.dashDir.x * vector32.x + this.dashDir.z * myPlayer5.playerMovement.normalVector.z) * vector32 / real9).x;
                    float real16 = real14 * myPlayer5.playerMovement.normalVector.y / real9;
                    float real17 = real14 * myPlayer5.playerMovement.normalVector.z / real9;
                    real11 = this.dashDir.x - ((this.dashDir.y * myPlayer5.playerMovement.normalVector.y + this.dashDir.x * vector32.x + this.dashDir.z * myPlayer5.playerMovement.normalVector.z) * vector32 / real9).x;
                    real12 = this.dashDir.y - real14 * myPlayer5.playerMovement.normalVector.y / real9;
                    real13 = this.dashDir.z - real14 * myPlayer5.playerMovement.normalVector.z / real9;
                }
                Vector3 vector33 = new Vector3 { x = real11, y = real12, z = real13 };
                Vector3 vector34 = vector33.normalized;
                float real21 = vector34.x;
                float real22 = vector34.x;
                float real23 = vector34.y;
                float real24 = vector34.y;
                this.dashDir.x = real22;
                this.dashDir.y = real24;
                float real25 = vector34.z;
                this.dashDir.z = real25;
            }
            MyPlayer myPlayer6 = MyPlayer.Instance;
            if (myPlayer6 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer6.playerMovement == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector35 = myPlayer6.playerMovement.GetVelocity();
            float real26 = vector35.x;
            float real27 = vector35.x;
            float real28 = vector35.y;
            float real29 = vector35.y;
            this.preDashVel.x = real27;
            this.preDashVel.y = real29;
            float real30 = vector35.z;
            this.preDashVel.z = real30;
            this.preDashVel.y = 0.0f;
            this.dashSpeedToUse = this.dashSpeed;
            float real31 = this.preDashVel.magnitude;
            if (((real31) > (this.dashSpeed)) != false)
            {
                float real32 = this.preDashVel.magnitude;
                float real33 = this.dashSpeed * 0.5f + real32;
                this.dashSpeedToUse = real33;
            }
            int num1 = LayerMask.NameToLayer("Player");
            int num2 = LayerMask.NameToLayer("Enemy");
            RuntimeHelpers.RunClassConstructor(typeof(Physics).TypeHandle);
            Physics.IgnoreLayerCollision(num1, num2, true); return;
        }
        // RVA: 0x46BA00 VA: 0x18046BA00
        public void DashFinished()
        {
            this.isDashing = false;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                object obj2;
                if (myPlayer1.playerMovement == null)
                {
                    obj2 = myPlayer1.playerMovement;
                }
                else
                {
                    myPlayer1.playerMovement.isDashing = false;
                    MyPlayer myPlayer2 = MyPlayer.Instance;
                    if (myPlayer2 != null)
                    {
                        object obj4;
                        if (myPlayer2.playerMovement == null)
                        {
                            obj2 = myPlayer2.playerMovement;
                        }
                        else if (myPlayer2.playerMovement.rb == null)
                        {
                            obj2 = myPlayer2.playerMovement;
                            obj4 = myPlayer2.playerMovement.rb;
                        }
                        else
                        {
                            myPlayer2.playerMovement.rb.useGravity = false;
                            float real1 = this.preDashVel.magnitude;
                            MyPlayer myPlayer3 = MyPlayer.Instance;
                            if (myPlayer3 != null)
                            {
                                if (myPlayer3.playerMovement == null)
                                {
                                    obj2 = myPlayer3.playerMovement;
                                }
                                else if (myPlayer3.playerMovement.rb == null)
                                {
                                    obj2 = myPlayer3.playerMovement;
                                    obj4 = myPlayer3.playerMovement.rb;
                                    float real2 = real1 * this.dashDir.z;
                                    float real3 = real1 * this.dashDir.x;
                                    float real4 = real1 * this.dashDir.y;
                                }
                                else
                                {
                                    float real5 = real1 * this.dashDir.x;
                                    float real6 = real1 * this.dashDir.y;
                                    float real7 = real1 * this.dashDir.z;
                                    myPlayer3.playerMovement.rb.velocity = new Vector3 { x = real5, y = real6, z = real7 };
                                    int num1 = LayerMask.NameToLayer("Player");
                                    int num2 = LayerMask.NameToLayer("Enemy");
                                    RuntimeHelpers.RunClassConstructor(typeof(Physics).TypeHandle);
                                    Physics.IgnoreLayerCollision(num1, num2, false); return;
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x46BBB0 VA: 0x18046BBB0 Slot: 4
        public override void Tick()
        {
            if (!this.isDashing)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                object obj2;
                if (myPlayer1.playerMovement == null)
                {
                    obj2 = myPlayer1.playerMovement;
                }
                else
                {
                    object obj3;
                    float real1 = this.dashSpeedToUse * this.dashDir.z;
                    float real2 = this.dashSpeedToUse * this.dashDir.x;
                    float real3 = this.dashSpeedToUse * this.dashDir.y;
                    if (myPlayer1.playerMovement.rb == null)
                    {
                        obj2 = myPlayer1.playerMovement;
                        obj3 = myPlayer1.playerMovement.rb;
                    }
                    else
                    {
                        float real4 = real2;
                        float real5 = real3;
                        float real6 = real1;
                        myPlayer1.playerMovement.rb.velocity = new Vector3 { x = real2, y = real3, z = real1 };
                        if (!this.isDashing)
                        {
                            return;
                        }
                        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                        float real7 = MyTime.time;
                        if (((real7) >= (this.dashOverAtTime)) == false)
                        {
                            return;
                        }
                        this.isDashing = false;
                        MyPlayer myPlayer2 = MyPlayer.Instance;
                        if (myPlayer2 != null)
                        {
                            if (myPlayer2.playerMovement == null)
                            {
                                obj2 = myPlayer2.playerMovement;
                            }
                            else
                            {
                                myPlayer2.playerMovement.isDashing = false;
                                MyPlayer myPlayer3 = MyPlayer.Instance;
                                if (myPlayer3 != null)
                                {
                                    if (myPlayer3.playerMovement == null)
                                    {
                                        obj2 = myPlayer3.playerMovement;
                                    }
                                    else if (myPlayer3.playerMovement.rb == null)
                                    {
                                        obj2 = myPlayer3.playerMovement;
                                        obj3 = myPlayer3.playerMovement.rb;
                                    }
                                    else
                                    {
                                        myPlayer3.playerMovement.rb.useGravity = false;
                                        float real8 = this.preDashVel.magnitude;
                                        MyPlayer myPlayer4 = MyPlayer.Instance;
                                        if (myPlayer4 != null)
                                        {
                                            if (myPlayer4.playerMovement == null)
                                            {
                                                obj2 = myPlayer4.playerMovement;
                                            }
                                            else if (myPlayer4.playerMovement.rb == null)
                                            {
                                                obj2 = myPlayer4.playerMovement;
                                                obj3 = myPlayer4.playerMovement.rb;
                                                float real9 = real8 * this.dashDir.z;
                                                float real10 = real8 * this.dashDir.x;
                                                float real11 = real8 * this.dashDir.y;
                                            }
                                            else
                                            {
                                                real4 = real8 * this.dashDir.x;
                                                real5 = real8 * this.dashDir.y;
                                                real6 = real8 * this.dashDir.z;
                                                myPlayer4.playerMovement.rb.velocity = new Vector3 { x = real4, y = real5, z = real6 };
                                                int num1 = LayerMask.NameToLayer("Player");
                                                int num2 = LayerMask.NameToLayer("Enemy");
                                                RuntimeHelpers.RunClassConstructor(typeof(Physics).TypeHandle);
                                                Physics.IgnoreLayerCollision(num1, num2, false);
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
        // RVA: 0x46BBA0 VA: 0x18046BBA0 Slot: 8
        public override float GetCooldown()
        {
            return 1.5f;
        }
        // RVA: 0x46C280 VA: 0x18046C280
        public AbilityDash() : base()
        {
            this.dashDuration = 0.2f;
            this.dashSpeed = 40.0f;
        }
    }
}
