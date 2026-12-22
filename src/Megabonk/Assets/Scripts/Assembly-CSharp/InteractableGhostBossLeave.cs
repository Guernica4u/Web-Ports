// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4787

using Assets.Scripts.Actors.Player;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class InteractableGhostBossLeave : BaseInteractable
{
    public LocalizedString stringLeave; // 0x58
    [global::System.NonSerialized] public bool hasInteracted; // 0x60
    [global::System.NonSerialized] public bool isBossDead; // 0x61
    [global::System.NonSerialized] public Vector3 teleportPosition; // 0x64
    [global::System.NonSerialized] public Vector3 teleportDir; // 0x70
    // RVA: 0x4CB560 VA: 0x1804CB560
    public void OpenDoor()
    {
        this.isBossDead = true;
    }
    // RVA: 0x4CB460 VA: 0x1804CB460 Slot: 4
    public override bool Interact()
    {
        this.hasInteracted = true;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            myPlayer1.isTeleporting = true;
            TransitionUI transitionUi1 = TransitionUI.Instance;
            Action action1 = new Action(this.Teleport);
            if (transitionUi1 != null)
            {
                transitionUi1.StartTransition(action1, 0.25f, 0f);
                return true;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4CB5B0 VA: 0x1804CB5B0
    public void Teleport()
    {
        unsafe
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                myPlayer1.isTeleporting = false;
                MyPlayer myPlayer2 = MyPlayer.Instance;
                if (myPlayer2 != null)
                {
                    object obj3;
                    if (myPlayer2.playerMovement == null)
                    {
                        obj3 = myPlayer2.playerMovement;
                    }
                    else
                    {
                        object obj4 = this.teleportPosition.x;
                        float real1 = this.teleportPosition.z;
                        float real2 = this.teleportPosition.x;
                        float real3 = this.teleportPosition.y;
                        float real4 = this.teleportPosition.x;
                        float real5 = this.teleportPosition.y;
                        myPlayer2.playerMovement.TeleportPlayerBackToBounds(new Vector3 { x = real2, y = real3, z = real1 });
                        MyPlayer myPlayer3 = MyPlayer.Instance;
                        if (myPlayer3 != null)
                        {
                            if (myPlayer3.playerInput == null)
                            {
                                obj3 = myPlayer3.playerInput;
                            }
                            else
                            {
                                obj4 = this.teleportDir.x;
                                real1 = this.teleportDir.z;
                                float real6 = this.teleportDir.x;
                                float real7 = this.teleportDir.y;
                                float real8 = this.teleportDir.x;
                                float real9 = this.teleportDir.y;
                                myPlayer3.playerInput.SetSpawnDirection(new Vector3 { x = real6, y = real7, z = real1 }, 0f);
                                RuntimeHelpers.RunClassConstructor(typeof(RsgController).TypeHandle);
                                if (RsgController.Instance == null)
                                {
                                    obj3 = RsgController.Instance;
                                }
                                else
                                {
                                    RsgController.Instance.ClearMap();
                                    if (RsgController.Instance == null)
                                    {
                                        obj3 = RsgController.Instance;
                                    }
                                    else
                                    {
                                        GraveyardBossRoom graveyardBossRoom1 = RsgController.Instance.roomBoss;
                                        if (graveyardBossRoom1 != null)
                                        {
                                            GameObject gameObject1 = graveyardBossRoom1.gameObject;
                                            if (gameObject1 != null)
                                            {
                                                gameObject1.SetActive(false); return;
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
    }
    // RVA: 0x4C5070 VA: 0x1804C5070 Slot: 5
    public override string GetInteractString()
    {
        if (this.stringLeave == null)
        {
            throw new NullReferenceException();
        }
        return this.stringLeave.GetLocalizedString(); /* tail */
    }
    // RVA: 0x4CB450 VA: 0x1804CB450 Slot: 7
    public override bool CanInteract()
    {
        if (!this.hasInteracted)
        {
            return this.isBossDead;
        }
        return false;
    }
    // RVA: 0x4CB570 VA: 0x1804CB570
    public void SetTeleportTransform(Vector3 pos, Vector3 dir)
    {
        float real1 = pos.x;
        float real2 = pos.y;
        this.teleportPosition.x = real1;
        this.teleportPosition.y = real2;
        float real3 = pos.z;
        this.teleportPosition.z = real3;
        float real4 = (-(dir.x));
        float real5 = (-(dir.y));
        this.teleportDir.x = real4;
        this.teleportDir.y = real5;
        float real6 = (-(dir.z));
        this.teleportDir.z = real6;
    }
    // RVA: 0x4C0120 VA: 0x1804C0120
    public InteractableGhostBossLeave() : base()
    {
        this.showOutline = true;
        {} return;
    }
}
