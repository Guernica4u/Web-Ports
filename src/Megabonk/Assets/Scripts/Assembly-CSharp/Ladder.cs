// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4629

using Assets.Scripts.Actors.Player;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;
[RequireComponent(typeof(Collider))] 
public partial class Ladder : MonoBehaviour
{
    // RVA: 0x337740 VA: 0x180337740
    public void OnTriggerStay(Collider other)
    {
        unsafe
        {
            if (other != null)
            {
                GameObject gameObject1 = other.gameObject;
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 != null)
                {
                    GameObject gameObject2 = myPlayer1.gameObject;
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    if (gameObject1 != gameObject2)
                    {
                        return;
                    }
                    MyPlayer myPlayer2 = MyPlayer.Instance;
                    if (myPlayer2 != null)
                    {
                        PlayerMovement playerMovement1 = myPlayer2.playerMovement;
                        Transform transform1 = this.transform;
                        if (playerMovement1 != null)
                        {
                            playerMovement1.onLadder = true;
                            if (transform1 != null)
                            {
                                object obj18;
                                Vector3 vector31 = transform1.forward;
                                float real1 = vector31.x;
                                float real2 = vector31.x;
                                float real3 = vector31.y;
                                float real4 = vector31.y;
                                playerMovement1.ladderNormal.x = real2;
                                playerMovement1.ladderNormal.y = real4;
                                float real5 = vector31.z;
                                playerMovement1.ladderNormal.z = real5;
                                playerMovement1.ladder = transform1;
                                if (playerMovement1.orientation == null)
                                {
                                    obj18 = playerMovement1.orientation;
                                }
                                else
                                {
                                    vector31 = playerMovement1.orientation.right;
                                    if (playerMovement1.orientation == null)
                                    {
                                        float real6 = vector31.z;
                                        float real7 = vector31.y;
                                        float real8 = vector31.x;
                                        obj18 = playerMovement1.orientation;
                                        float real9 = playerMovement1.x * vector31.z;
                                        float real10 = playerMovement1.x * vector31.x;
                                        float real11 = playerMovement1.x * vector31.y;
                                    }
                                    else
                                    {
                                        float real12 = vector31.z;
                                        float real13 = vector31.y;
                                        float real14 = vector31.x;
                                        float real15 = playerMovement1.x * vector31.z;
                                        float real16 = playerMovement1.x * vector31.x;
                                        float real17 = playerMovement1.x * vector31.y;
                                        vector31 = playerMovement1.orientation.forward;
                                        float real18 = vector31.x;
                                        float real19 = playerMovement1.y * vector31.x + real16;
                                        float real20 = vector31.y;
                                        float real21 = playerMovement1.y * vector31.z + real15;
                                        float real22 = playerMovement1.y * vector31.y + real17;
                                        playerMovement1.ladderWishDir.x = real19;
                                        playerMovement1.ladderWishDir.y = real22;
                                        float real23 = vector31.z;
                                        playerMovement1.ladderWishDir.z = real21;
                                        if (playerMovement1.feet == null)
                                        {
                                            obj18 = playerMovement1.feet;
                                        }
                                        else
                                        {
                                            float real27;
                                            float real28;
                                            float real29;
                                            float real30;
                                            vector31 = playerMovement1.feet.position;
                                            float real24 = vector31.y;
                                            float real25 = vector31.x;
                                            float real26 = vector31.z;
                                            vector31 = transform1.position;
                                            if ((vector31.y > real24) == false)
                                            {
                                                real27 = vector31.z;
                                                real28 = vector31.y;
                                                real29 = vector31.x;
                                                real30 = vector31.y;
                                                if (!(playerMovement1.resetJumpCounter < 2))
                                                {
                                                    playerMovement1.ladderRefreshCount = 0;
                                                    return;
                                                }
                                            }
                                            else if (!playerMovement1.grounded)
                                            {
                                                real27 = vector31.z;
                                                real28 = vector31.y;
                                                real29 = vector31.x;
                                                real30 = vector31.y;
                                                if (!(playerMovement1.resetJumpCounter < 2))
                                                {
                                                    playerMovement1.ladderRefreshCount = 0;
                                                    return;
                                                }
                                            }
                                            else
                                            {
                                                var obj19 = playerMovement1.ladderNormal.x;
                                                float real31 = playerMovement1.ladderNormal.z;
                                                var obj20 = playerMovement1.ladderWishDir.x;
                                                float real32 = playerMovement1.ladderWishDir.z;
                                                float real33 = playerMovement1.ladderNormal.x;
                                                float real34 = playerMovement1.ladderNormal.y;
                                                float real35 = playerMovement1.ladderWishDir.x;
                                                float real36 = playerMovement1.ladderWishDir.y;
                                                float real37 = playerMovement1.ladderNormal.x;
                                                float real38 = playerMovement1.ladderNormal.y;
                                                float real39 = playerMovement1.ladderWishDir.x;
                                                float real40 = playerMovement1.ladderWishDir.y;
                                                float real41 = Vector3.Angle(new Vector3 { x = real35, y = real36, z = real32 }, new Vector3 { x = real33, y = real34, z = real31 });
                                                if ((50.0f > real41) != true)
                                                {
                                                    if (!(playerMovement1.resetJumpCounter < 2))
                                                    {
                                                        playerMovement1.ladderRefreshCount = 0;
                                                        return;
                                                    }
                                                }
                                            }
                                            playerMovement1.onLadder = false;
                                            playerMovement1.onLadderLastFrame = false;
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
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public Ladder() : base()
    {
        {} return;
    }
}
