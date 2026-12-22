using System.Collections;
using System.Collections.Generic;
using MsPlayer = Assets.Scripts.Actors.Player.MyPlayer;
using MsEnemy = Assets.Scripts.Actors.Enemies.Enemy;
using MsEnemyState = Assets.Scripts.Actors.Enemies.EEnemyState;
using MsEnemyFlag = Assets.Scripts.Actors.Enemies.EEnemyFlag;
using MsEnemyManager = Assets.Scripts.Managers.EnemyManager;
using MsEEnemy = Actors.Enemies.EEnemy;
using MsTime = Assets.Scripts.Utility.MyTime;
using MsLogger = Assets.Scripts.Utility.MyLogger;
using MsMoney = Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney.MoneyUtility;
using MsRandom = Utility.MyRandom;
using MsXp = Inventory__Items__Pickups.XpUtility;
using MsRarity = Assets.Scripts.Inventory__Items__Pickups.Rarity;
using MsItemRarity = Assets.Scripts.Inventory__Items__Pickups.Items.EItemRarity;
using MsItem = Assets.Scripts.Inventory__Items__Pickups.Items.EItem;
using MsPickup = Assets.Scripts.Inventory__Items__Pickups.Pickups.EPickup;
using MsPool = Assets.Scripts.Objects.Pooling.PoolManager;
using MsSpawnPositions = Assets.Scripts.Game.Spawning.SpawnPositions;
using MsMapInfo = Assets.Scripts.MapGeneration.MapInfo;
using MsAchievements = Assets.Scripts.Saves___Serialization.Progression.Unlocks.MyAchievements;
using MsChallengeSummoner = Assets.Scripts.Game.Spawning.New.Summoners.ChallengeSummoner;
using MsRaycastUtility = Utility.RaycastUtility;
using MsChallengesTracker = Assets.Scripts.Saves___Serialization.Progression.Challenges.ChallengesTracker;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4750

using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Rewired;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class ControllerShaker : MonoBehaviour
{
    // RVA: 0x4C3470 VA: 0x1804C3470
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
        Action<PlayerHealth, DamageContainer, bool> action31 = PlayerHealth.A_TakeDamage;
        Action<PlayerHealth, DamageContainer, bool> action32 = new Action<PlayerHealth, DamageContainer, bool>(this.OnPlayerTakeDamage);
        Delegate delegate1 = Delegate.Combine(action31, action32);
        if (delegate1 != null)
        {
            Action<PlayerHealth, DamageContainer, bool> action33 = delegate1 as Action<PlayerHealth, DamageContainer, bool>;
            if (action33 == null)
            {
                throw new InvalidCastException();
            }
            PlayerHealth.A_TakeDamage = action33;
            Action<PlayerHealth, DamageContainer, bool> action34 = delegate1 as Action<PlayerHealth, DamageContainer, bool>;
            if (action34 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerHealth.A_TakeDamage = null;
        }
        Action<float> action11 = PlayerMovement.A_Landed;
        Action<float> action12 = new Action<float>(this.OnPlayerLanded);
        Delegate delegate2 = Delegate.Combine(action11, action12);
        if (delegate2 != null)
        {
            Action<float> action13 = delegate2 as Action<float>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            PlayerMovement.A_Landed = action13;
            Action<float> action14 = delegate2 as Action<float>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerMovement.A_Landed = null;
        }
    }
    // RVA: 0x4C38D0 VA: 0x1804C38D0
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
        Action<PlayerHealth, DamageContainer, bool> action31 = PlayerHealth.A_TakeDamage;
        Action<PlayerHealth, DamageContainer, bool> action32 = new Action<PlayerHealth, DamageContainer, bool>(this.OnPlayerTakeDamage);
        Delegate delegate1 = Delegate.Remove(action31, action32);
        if (delegate1 != null)
        {
            Action<PlayerHealth, DamageContainer, bool> action33 = delegate1 as Action<PlayerHealth, DamageContainer, bool>;
            if (action33 == null)
            {
                throw new InvalidCastException();
            }
            PlayerHealth.A_TakeDamage = action33;
            Action<PlayerHealth, DamageContainer, bool> action34 = delegate1 as Action<PlayerHealth, DamageContainer, bool>;
            if (action34 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerHealth.A_TakeDamage = null;
        }
        Action<float> action11 = PlayerMovement.A_Landed;
        Action<float> action12 = new Action<float>(this.OnPlayerLanded);
        Delegate delegate2 = Delegate.Remove(action11, action12);
        if (delegate2 != null)
        {
            Action<float> action13 = delegate2 as Action<float>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            PlayerMovement.A_Landed = action13;
            Action<float> action14 = delegate2 as Action<float>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerMovement.A_Landed = null;
        }
    }
    // RVA: 0x4C3B50 VA: 0x1804C3B50
    public void OnPlayerTakeDamage(PlayerHealth ph, DamageContainer dc, bool isShield)
    {
        if (ph == null)
        {
            throw new NullReferenceException();
        }
        if (ph.IsDead())
        {
            ControllerShaker.Shake(1, 0.8f, 1.0f); return;
        }
        else
        {
            ControllerShaker.Shake(2, 0.2f, 0.15f); return;
        }
    }
    // RVA: 0x4C3B20 VA: 0x1804C3B20
    public void OnPlayerLanded(float speed)
    {
        if (((speed) > (25.0f)) == false)
        {
            return;
        }
        ControllerShaker.Shake(1, 0.08f, 0.15f); return;
    }
    // RVA: 0x4C3BB0 VA: 0x1804C3BB0
    public static void Shake(int motor, float intensity, float duration)
    {
        if (!ControllerShaker.CanShake())
        {
            return;
        }
        Rewired.Controller controller = MyInputManager.GetLastActiveController();
        if (controller == null)
        {
            return;
        }
        Rewired.Joystick joystick = controller as Rewired.Joystick;
        if (joystick == null)
        {
            return;
        }
        if (joystick.vibrationMotorCount <= 0)
        {
            return;
        }
        int motorIndex = motor;
        if (motor > 0)
        {
            motorIndex = joystick.vibrationMotorCount > 1 ? motor : 0;
        }
        MyInputManager.GetPlayer().SetVibration(motorIndex, intensity, duration);
    }
    // RVA: 0x4C3CE0 VA: 0x1804C3CE0
    public static void StopShakes()
    {
        if (!(ControllerShaker.CanShake()))
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
        Player player1 = MyInputManager.GetPlayer();
        if (player1 == null)
        {
            throw new NullReferenceException();
        }
        player1.StopVibration(); return;
    }
    // RVA: 0x4C36C0 VA: 0x1804C36C0
    public static bool CanShake()
    {
        if (SaveManager.__field_Instance.config.cfControlSettings.controller_vibration <= 0f)
        {
            return false;
        }
        Rewired.Controller controller = MyInputManager.GetLastActiveController();
        if (controller == null)
        {
            return false;
        }
        if (controller.type != Rewired.ControllerType.Joystick)
        {
            return false;
        }
        Rewired.Joystick joystick = controller as Rewired.Joystick;
        if (joystick == null)
        {
            return false;
        }
        return joystick.supportsVibration;
    }
    // RVA: 0x4C3820 VA: 0x1804C3820
    public static float GetGlobalIntensity()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            if (saveManager1.config == null)
            {
                var obj2 = saveManager1.config;
            }
            else
            {
                CFControlSettings cfControlSettings1 = saveManager1.config.cfControlSettings;
                if (cfControlSettings1 != null)
                {
                    return cfControlSettings1.controller_vibration;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public ControllerShaker() : base()
    {
        {} return;
    }
}
