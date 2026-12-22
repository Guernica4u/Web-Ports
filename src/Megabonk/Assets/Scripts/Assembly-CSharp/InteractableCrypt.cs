// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4762

using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Camera;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

using static __SharedBodyStubs;

public partial class InteractableCrypt : BaseInteractable
{
    public LocalizedString stringOpen; // 0x58
    public LocalizedString stringFailed; // 0x60
    [global::System.NonSerialized] public Enemy bossEnemy; // 0x68
    [global::System.NonSerialized] public bool isDone; // 0x70
    // RVA: 0x4C8D20 VA: 0x1804C8D20 Slot: 4
    public override bool Interact()
    {
        if (this.isDone)
        {
            return false;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            object obj10;
            if (myPlayer1.inventory == null)
            {
                obj10 = myPlayer1.inventory;
            }
            else
            {
                ItemInventory itemInventory1 = myPlayer1.inventory.itemInventory;
                if (itemInventory1 == null)
                {
                    obj10 = myPlayer1.inventory;
                }
                else
                {
                    object obj12;
                    int num7;
                    int num1 = itemInventory1.GetAmount(EItem.CryptKey);
                    if (!(num1 < 4))
                    {
                        this.isDone = true;
                        MyPlayer myPlayer2 = MyPlayer.Instance;
                        if (myPlayer2 != null)
                        {
                            myPlayer2.isTeleporting = true;
                            TransitionUI transitionUi1 = TransitionUI.Instance;
                            Action action1 = new Action(this.Teleport);
                            if (transitionUi1 != null)
                            {
                                transitionUi1.StartTransition(action1, 0.25f, 0f);
                                if (AudioManager.Instance == null)
                                {
                                    obj12 = AudioManager.Instance;
                                }
                                else
                                {
                                    AudioManager.Instance.PlayDungeonDoorEnter();
                                    MyPlayer myPlayer3 = MyPlayer.Instance;
                                    if (myPlayer3 != null)
                                    {
                                        MinimapCamera minimapCamera1 = myPlayer3.minimapCameraScript;
                                        Transform transform1 = this.transform;
                                        if (minimapCamera1 != null)
                                        {
                                            minimapCamera1.RemoveArrow(transform1);
                                            num7 = 1;
                                            return unchecked((byte)(num7)) != 0;
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else if (AlwaysUi.Instance == null)
                    {
                        obj10 = AlwaysUi.Instance;
                    }
                    else if (this.stringFailed == null)
                    {
                        obj10 = AlwaysUi.Instance;
                        obj12 = this.stringFailed;
                    }
                    else
                    {
                        UiTextPopup uiTextPopup1 = AlwaysUi.Instance.UiTextPopup;
                        string text1 = this.stringFailed.GetLocalizedString();
                        int num2 = Screen.width;
                        int num3 = Screen.height;
                        float real1 = (float)(num2) * 0.55f;
                        float real2 = (float)(num3) * 0.55f;
                        RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
                        if (uiTextPopup1 != null)
                        {
                            Color color1 = MyColorUtility.interactDisabledOutlineColor;
                            long num6 = ((long)(0.75f));
                            uiTextPopup1.SetText(text1, new Vector3 { x = (float)(num2) * 0.55f, y = (float)(num3) * 0.55f, z = 0.0f }, color1, num6);
                            float real5 = (float)(num3) * 0.55f;
                            float real6 = (float)(num2) * 0.55f;
                            num7 = 0;
                            return unchecked((byte)(num7)) != 0;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4C90E0 VA: 0x1804C90E0
    public void Teleport()
    {
        object obj9;
        float num1 = default;
        int num2 = MapGenerationController.mapSeed;
        RuntimeHelpers.RunClassConstructor(typeof(RsgController).TypeHandle);
        if (RsgController.Instance == null)
        {
            obj9 = RsgController.Instance;
        }
        else
        {
            object obj10;
            long num3 = 0;
            RsgController.Instance.Generate((num2 + 0x1), RsgController.EDungeonType.BossDungeon, out num1);
            if (RsgController.Instance == null)
            {
                obj10 = RsgController.Instance;
            }
            else
            {
                GraveyardBossRoom graveyardBossRoom1 = RsgController.Instance.roomBoss;
                if (graveyardBossRoom1 != null)
                {
                    Transform transform1 = graveyardBossRoom1.playerTeleportTransform;
                    if (transform1 != null)
                    {
                        float real11;
                        float real12;
                        float real13;
                        InteractableCryptLeave interactableCryptLeave1 = RsgController.Instance.__field_rsgEnd;
                        Vector3 vector31 = transform1.position;
                        float real1 = vector31.z;
                        float real2 = vector31.x;
                        float real3 = vector31.y;
                        float real4 = vector31.x;
                        float real5 = vector31.y;
                        vector31 = transform1.forward;
                        float real6 = vector31.z;
                        float real7 = vector31.x;
                        float real8 = vector31.y;
                        float real9 = vector31.x;
                        float real10 = vector31.y;
                        vector31 = transform1.forward;
                        if (interactableCryptLeave1 == null)
                        {
                            real11 = vector31.z;
                            real12 = vector31.y;
                            real13 = vector31.x;
                        }
                        else
                        {
                            float real14 = vector31.x;
                            float real15 = vector31.x;
                            float real16 = vector31.y;
                            float real17 = vector31.y;
                            interactableCryptLeave1.teleportPosition.x = real2;
                            interactableCryptLeave1.teleportPosition.y = real3;
                            float real18 = vector31.z;
                            interactableCryptLeave1.teleportPosition.z = real1;
                            interactableCryptLeave1.teleportDir.x = real7;
                            interactableCryptLeave1.teleportDir.y = real8;
                            interactableCryptLeave1.teleportDir.z = real6;
                            interactableCryptLeave1.teleportDirCamera.x = real15;
                            interactableCryptLeave1.teleportDirCamera.y = real17;
                            interactableCryptLeave1.teleportDirCamera.z = real18;
                            if (GameManager.Instance == null)
                            {
                                obj9 = GameManager.Instance;
                            }
                            else
                            {
                                GameManager.Instance.StartDungeon(num1);
                                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                                MyPlayer myPlayer1 = MyPlayer.Instance;
                                if (myPlayer1 != null)
                                {
                                    myPlayer1.isTeleporting = false;
                                    if (RsgController.Instance == null)
                                    {
                                        obj10 = RsgController.Instance;
                                    }
                                    else
                                    {
                                        RsgStart rsgStart1 = RsgController.Instance.__field_rsgStart;
                                        if (rsgStart1 != null)
                                        {
                                            object obj17;
                                            if (rsgStart1.spawnTransform == null)
                                            {
                                                obj17 = rsgStart1.spawnTransform;
                                            }
                                            else
                                            {
                                                vector31 = rsgStart1.spawnTransform.forward;
                                                if (RsgController.Instance == null)
                                                {
                                                    real11 = vector31.z;
                                                    real12 = vector31.y;
                                                    real13 = vector31.x;
                                                    obj9 = RsgController.Instance;
                                                }
                                                else
                                                {
                                                    RsgStart rsgStart2 = RsgController.Instance.__field_rsgStart;
                                                    if (rsgStart2 == null)
                                                    {
                                                        real11 = vector31.z;
                                                        real12 = vector31.y;
                                                        real13 = vector31.x;
                                                    }
                                                    else if (rsgStart2.spawnTransform == null)
                                                    {
                                                        real11 = vector31.z;
                                                        real12 = vector31.y;
                                                        real13 = vector31.x;
                                                        obj17 = rsgStart2.spawnTransform;
                                                    }
                                                    else
                                                    {
                                                        float real19 = vector31.z;
                                                        float real20 = vector31.y;
                                                        float real21 = vector31.x;
                                                        MyPlayer myPlayer2 = MyPlayer.Instance;
                                                        float real22 = vector31.x;
                                                        float real23 = vector31.y;
                                                        Vector3 vector32 = rsgStart2.spawnTransform.position;
                                                        if (myPlayer2 == null)
                                                        {
                                                            float real24 = vector32.z;
                                                            float real25 = vector32.y;
                                                            float real26 = vector32.x;
                                                        }
                                                        else
                                                        {
                                                            float real29 = vector32.z;
                                                            num3 = ((long)(20.0f));
                                                            float real30 = vector32.z;
                                                            float real31 = vector32.y;
                                                            float real32 = vector32.x;
                                                            float real33 = vector32.x;
                                                            float real34 = vector32.y;
                                                            (myPlayer2).TeleportPlayerImmediate(new Vector3 { x = real32, y = real31, z = real30 }, new Vector3 { x = real22, y = real23, z = real19 }, new Vector3 { x = real22, y = real23, z = real19 }, num3);
                                                            RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
                                                            EnemyManager enemyManager1 = EnemyManager.Instance;
                                                            if (enemyManager1 != null)
                                                            {
                                                                if (enemyManager1.enemies == null)
                                                                {
                                                                    obj17 = enemyManager1.enemies;
                                                                }
                                                                else
                                                                {
                                                                    Dictionary<uint, Enemy>.Enumerator dictionary21 = enemyManager1.enemies.GetEnumerator();
                                                                    Dictionary<uint, Enemy>.Enumerator dictionary22 = dictionary21;
                                                                    long num4 = 0;
                                                                    object obj29 = null;
                                                                    try
                                                                    {
                                                                        while (true)
                                                                        {
                                                                            if (!(dictionary22.MoveNext()))
                                                                            {
                                                                                break;
                                                                            }
                                                                            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                                                                            if (!(dictionary22.Current.Value == null))
                                                                            {
                                                                                if (dictionary22.Current.Value == null)
                                                                                {
                                                                                    throw new NullReferenceException();
                                                                                }
                                                                                if (!(dictionary22.Current.Value.IsDead()))
                                                                                {
                                                                                    dictionary22.Current.Value.ReleaseToPoolNextFrame();
                                                                                }
                                                                            }
                                                                        }
                                                                    }
                                                                    catch (System.Exception __ex)
                                                                    {
                                                                        ;
                                                                        throw;
                                                                    }
                                                                    dictionary22.Dispose();
                                                                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                                                                    MyTime.finalSwarmTimer = 0.0f;
                                                                    MyTime.stageTimer = 0.0f;
                                                                    RuntimeHelpers.RunClassConstructor(typeof(EnemyManager).TypeHandle);
                                                                    EnemyManager enemyManager2 = EnemyManager.Instance;
                                                                    if (enemyManager2 != null)
                                                                    {
                                                                        SummonerController summonerController1 = enemyManager2.summonerController;
                                                                        if (summonerController1 != null)
                                                                        {
                                                                            summonerController1.StopFinalSwarm();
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
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
        L_1804c95e9:
        throw new NullReferenceException();
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void Update()
    {
    }
    // RVA: 0x4C5070 VA: 0x1804C5070 Slot: 5
    public override string GetInteractString()
    {
        if (this.stringOpen == null)
        {
            throw new NullReferenceException();
        }
        return this.stringOpen.GetLocalizedString(); /* tail */
    }
    // RVA: 0x4C9050 VA: 0x1804C9050
    public bool IsOpen()
    {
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
                ItemInventory itemInventory1 = myPlayer1.inventory.itemInventory;
                if (itemInventory1 == null)
                {
                    obj2 = myPlayer1.inventory;
                }
                else
                {
                    int num1 = itemInventory1.GetAmount(EItem.CryptKey);
                    return num1 >= 4;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4C8D10 VA: 0x1804C8D10 Slot: 7
    public override bool CanInteract()
    {
        return !this.isDone;
    }
    // RVA: 0x4C0120 VA: 0x1804C0120
    public InteractableCrypt() : base()
    {
        this.showOutline = true;
        {} return;
    }
}
