using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;
using Assets.Scripts.Audio.Music;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Steam;
using Assets.Scripts.Steam.LeaderboardsNew;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using Rewired;
using Steamworks;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4937

using System;

public partial class DebugCommand<T> : DebugCommandBase
{
    [global::System.NonSerialized] public Action<T> command;
    public DebugCommand(string id, string description, string format, Type commandType, Action<T> command) : base(id, description, format, commandType)
    {
        this.command = command;
    }
    public void Invoke(T value)
    {
        this.command.Invoke(value);
    }
}
