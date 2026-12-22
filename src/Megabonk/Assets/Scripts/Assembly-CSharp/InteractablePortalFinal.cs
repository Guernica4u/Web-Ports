// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4770

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.Steam;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class InteractablePortalFinal : BaseInteractable
{
    [global::System.NonSerialized] public bool done; // 0x58
    public GameObject cameraCircling; // 0x60
    // RVA: 0x4CCA20 VA: 0x1804CCA20 Slot: 4
    public override bool Interact()
    {
        if (this.done)
        {
            return false;
        }
        this.done = true;
        InteractablePortalFinal._DoFinishGame_d__3 obj3 = (global::InteractablePortalFinal._DoFinishGame_d__3)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::InteractablePortalFinal._DoFinishGame_d__3));
        obj3.__1__state = 0;
        obj3.__4__this = this;
        Coroutine coroutine1 = (Coroutine)(((MonoBehaviour)(object)(this)).StartCoroutine((System.Collections.IEnumerator)(object)(obj3)));
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        gameObject1.tag = "Untagged";
        return true;
    }
    // RVA: 0x4CC960 VA: 0x1804CC960
    public IEnumerator DoFinishGame()
    {
        InteractablePortalFinal._DoFinishGame_d__3 obj3 = (global::InteractablePortalFinal._DoFinishGame_d__3)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::InteractablePortalFinal._DoFinishGame_d__3));
        obj3.__1__state = 0;
        obj3.__4__this = this;
        return obj3;
    }
    // RVA: 0x4CC9D0 VA: 0x1804CC9D0 Slot: 5
    public override string GetInteractString()
    {
        return LocalizationUtility.GetLocalizedString("Game_Interactables", "FINAL_PORTAL"); /* tail */
    }
    // RVA: 0x4C0120 VA: 0x1804C0120
    public InteractablePortalFinal() : base()
    {
        this.showOutline = true;
        {} return;
    }
    // RVA: 0x4CCAF0 VA: 0x1804CCAF0
    public void _DoFinishGame_b__3_0()
    {
        object obj1;
        if (PlayerCamera.Instance == null)
        {
            obj1 = PlayerCamera.Instance;
        }
        else
        {
            GameObject gameObject1 = PlayerCamera.Instance.gameObject;
            if (gameObject1 != null)
            {
                gameObject1.SetActive(false);
                if (this.cameraCircling == null)
                {
                    obj1 = this.cameraCircling;
                }
                else
                {
                    GameObject gameObject2 = this.cameraCircling.gameObject;
                    if (gameObject2 != null)
                    {
                        gameObject2.SetActive(true);
                        if (UiManager.Instance == null)
                        {
                            obj1 = UiManager.Instance;
                        }
                        else if (UiManager.Instance.hud == null)
                        {
                            obj1 = UiManager.Instance.hud;
                        }
                        else
                        {
                            UiManager.Instance.hud.SetActive(false); return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }

    // iterator state machine for DoFinishGame (compiler-generated; MoveNext drives the inlined original body)
    public sealed partial class _DoFinishGame_d__3 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state; // 0x10
        public object __2__current; // 0x18
        public InteractablePortalFinal __4__this; // 0x20
        object IEnumerator<object>.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        object IEnumerator.Current
        {
            // RVA: 0x3622C0 VA: 0x1803622C0
            get
            {
                return this.__2__current;
            }
        }
        // RVA: 0x362310 VA: 0x180362310
        public _DoFinishGame_d__3(int __1__state) : base()
        {
            this.__1__state = __1__state;
        }
        // RVA: 0x3321E0 VA: 0x1803321E0 Slot: 5
        void IDisposable.Dispose()
        {
        }
        // RVA: 0x4D8D60 VA: 0x1804D8D60 Slot: 6
        bool IEnumerator.MoveNext()
        {
            object obj9;
            int num6;
            int num1 = this.__1__state;
            if (num1 != 0)
            {
                goto L_1804d926e;
            }
            this.__1__state = -1;
            if (GameManager.Instance != null)
            {
                goto L_1804d9270;
            }
            var obj7 = GameManager.Instance;
            L_1804d926d:
            throw new NullReferenceException();
            L_1804d9270:
            GameManager.Instance.cutscene = true;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                throw new NullReferenceException();
            }
            myPlayer1.TeleportPlayerNextStage();
            if (GameManager.Instance == null)
            {
                throw new NullReferenceException();
            }
            GameManager.Instance.OnTeleportAway();
            WaitForSeconds waitForSeconds1 = new WaitForSeconds(2.0f);
            this.__2__current = waitForSeconds1;
            this.__1__state = 1;
            goto L_1804d926f;
            L_1804d926e:
            if (num1 == 1)
            {
                this.__1__state = -1;
                InteractablePortalFinal interactablePortalFinal1 = this.__4__this;
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                MyTime.Pause();
                TransitionUI transitionUi1 = TransitionUI.Instance;
                Action action1 = new Action(interactablePortalFinal1._DoFinishGame_b__3_0);
                if (transitionUi1 == null)
                {
                    throw new NullReferenceException();
                }
                transitionUi1.StartTransition(action1, 0.5f, 0.5f);
                RuntimeHelpers.RunClassConstructor(typeof(RunStats).TypeHandle);
                int num3 = RunStats.GetStat(EMyStat.kills);
                RuntimeHelpers.RunClassConstructor(typeof(Leaderboards).TypeHandle);
                Leaderboards.UploadScore(num3);
                RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
                SaveManager saveManager1 = SaveManager.__field_Instance;
                if (saveManager1 == null)
                {
                    throw new NullReferenceException();
                }
                if (saveManager1.progression == null)
                {
                    throw new NullReferenceException();
                }
                MenuMeta obj16;
                if (1 != 0)
                {
                    ProgressionSaveFile progressionSaveFile1 = saveManager1.progression;
                    obj16 = saveManager1.progression.menuMeta;
                }
                else
                {
                    MenuMeta menuMeta1 = saveManager1.progression.menuMeta;
                    RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                    obj16 = menuMeta1;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                MapData mapData1 = MapController.__field_currentMap;
                if (mapData1 == null)
                {
                    throw new NullReferenceException();
                }
                if (obj16 == null)
                {
                    throw new NullReferenceException();
                }
                MapProgress mapProgress1 = obj16.GetMapProgress(mapData1.eMap);
                int num4 = RunStats.GetStat(EMyStat.kills);
                if (mapProgress1 == null)
                {
                    throw new NullReferenceException();
                }
                mapProgress1.SetKills(num4);
                SaveManager saveManager2 = SaveManager.__field_Instance;
                if (saveManager2 == null)
                {
                    throw new NullReferenceException();
                }
                if (saveManager2.progression == null)
                {
                    throw new NullReferenceException();
                }
                MenuMeta obj21;
                if (1 != 0)
                {
                    obj21 = saveManager2.progression.menuMeta;
                }
                else
                {
                    MenuMeta menuMeta2 = saveManager2.progression.menuMeta;
                    RuntimeHelpers.RunClassConstructor(typeof(MapController).TypeHandle);
                    obj21 = menuMeta2;
                }
                MapData mapData2 = MapController.__field_currentMap;
                if (mapData2 == null)
                {
                    throw new NullReferenceException();
                }
                if (obj21 == null)
                {
                    throw new NullReferenceException();
                }
                MapProgress mapProgress2 = obj21.GetMapProgress(mapData2.eMap);
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer2 = MyPlayer.Instance;
                if (myPlayer2 == null)
                {
                    throw new NullReferenceException();
                }
                RunConfig runConfig1 = MapController.runConfig;
                if (runConfig1 == null)
                {
                    throw new NullReferenceException();
                }
                if (mapProgress2 == null)
                {
                    throw new NullReferenceException();
                }
                int num5 = runConfig1.mapTierIndex;
                mapProgress2.OnRunFinished(myPlayer2.character, true, num5);
                WaitForSeconds waitForSeconds2 = new WaitForSeconds(3.0f);
                this.__2__current = waitForSeconds2;
                this.__1__state = 2;
            }
            else
            {
                if (num1 == 2)
                {
                    this.__1__state = -1;
                    if (UiManager.Instance == null)
                    {
                        throw new NullReferenceException();
                    }
                    DeathScreen deathScreen1 = UiManager.Instance.deathScreen;
                    if (deathScreen1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    deathScreen1.ShowStats();
                }
                num6 = 0;
                return unchecked((byte)(num6)) != 0;
            }
            L_1804d926f:
            num6 = 1;
            return unchecked((byte)(num6)) != 0;
        }
        // RVA: 0x4D9280 VA: 0x1804D9280 Slot: 8
        void IEnumerator.Reset()
        {
            NotSupportedException notSupportedException1 = new NotSupportedException();
            throw notSupportedException1;
        }
    }
}
