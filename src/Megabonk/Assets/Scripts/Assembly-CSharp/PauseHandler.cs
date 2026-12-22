using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Assets.Scripts.Audio.Music;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Steam;
using Assets.Scripts.Steam.LeaderboardsNew;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5003

using Assets.Scripts.Settings___Saves.SaveFiles;
using Rewired;
using Steamworks;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class PauseHandler : MonoBehaviour
{
    [global::System.NonSerialized] public Callback<GameOverlayActivated_t> m_GameOverlayActivated; // 0x20
    public PauseUi pauseUi; // 0x28
    // RVA: 0x5566C0 VA: 0x1805566C0
    public void Start()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SteamManager).TypeHandle);
        if (SteamManager.initialized)
        {
            Callback<GameOverlayActivated_t>.DispatchDelegate callback11 = new Callback<GameOverlayActivated_t>.DispatchDelegate(this.OnGameOverlayActivated);
            Callback<GameOverlayActivated_t> callback12 = Callback<GameOverlayActivated_t>.Create(callback11);
            this.m_GameOverlayActivated = callback12;
        }
        Action<ControllerStatusChangedEventArgs> action11 = new Action<ControllerStatusChangedEventArgs>(this.OnControllerDisconnected);
        RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
        ReInput.ControllerDisconnectedEvent += action11; return;
    }
    // RVA: 0x5565E0 VA: 0x1805565E0
    public void OnDestroy()
    {
        Callback<GameOverlayActivated_t> callback11 = this.m_GameOverlayActivated;
        callback11?.Dispose();
        Action<ControllerStatusChangedEventArgs> action11 = new Action<ControllerStatusChangedEventArgs>(this.OnControllerDisconnected);
        RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
        ReInput.ControllerDisconnectedEvent -= action11; return;
    }
    // RVA: 0x556510 VA: 0x180556510
    public void OnControllerDisconnected(ControllerStatusChangedEventArgs args)
    {
        if (SaveManager.__field_Instance.config.cfControlSettings.pause_on_controller_disconnect == 0) return;
        if (args.controllerType != ControllerType.Joystick) return;
        this.pauseUi.Pause();
    }
    // RVA: 0x556690 VA: 0x180556690
    public void OnGameOverlayActivated(GameOverlayActivated_t pCallback)
    {
        if (unchecked((sbyte)(pCallback.m_bActive)) == 0)
        {
            return;
        }
        if (this.pauseUi == null)
        {
            throw new NullReferenceException();
        }
        this.pauseUi.Pause(); return;
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public PauseHandler() : base()
    {
        {} return;
    }
}
