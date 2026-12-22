using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts._Data;
using Assets.Scripts._Data.MapsAndStages;
using Utility;
using Assets.Scripts._Data.Tomes;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Inventory__Items__Pickups.Xp_and_Levels;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4634

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Player.Movement;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSaves;
using Assets.Scripts.UI.Debug;
using Assets.Scripts.Utility;
using Rewired;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class PlayerInput : MonoBehaviour
{
    public DetectInteractables detectInteractables; // 0x20
    [global::System.NonSerialized] public float moveHorizontal; // 0x28
    [global::System.NonSerialized] public float moveVertical; // 0x2c
    [global::System.NonSerialized] public bool jumping; // 0x30
    [global::System.NonSerialized] public bool interacting; // 0x31
    [global::System.NonSerialized] public bool sliding; // 0x32
    [global::System.NonSerialized] public bool aiming; // 0x33
    [global::System.NonSerialized] public bool holdingJump; // 0x34
    [global::System.NonSerialized] public bool holdingWallrun; // 0x35
    public Vector3 cameraRotation; // 0x38
    [global::System.NonSerialized] public Vector3 desiredCameraRotation; // 0x44
    [global::System.NonSerialized] public float cameraSmoothingMin; // 0x50
    [global::System.NonSerialized] public float cameraSmoothingMax; // 0x54
    [global::System.NonSerialized] public bool hasWallrunActionBound; // 0x58
    [global::System.NonSerialized] public string stringMouseX; // 0x60
    [global::System.NonSerialized] public string stringMouseY; // 0x68
    [global::System.NonSerialized] public int jumpBufferTicks; // 0x70
    [global::System.NonSerialized] public int currentJumpBufferTick; // 0x74
    // RVA: 0x3392A0 VA: 0x1803392A0
    public void Awake()
    {
        RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
        Action action1 = PlayerHealth.A_Died;
        Action action2 = new Action(this.OnPlayerDied);
        Delegate delegate1 = Delegate.Combine(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            PlayerHealth.A_Died = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerHealth.A_Died = null;
        }
        Action action4 = KeyListener.A_MapChanged;
        Action action5 = new Action(this.OnInputMappingChanged);
        Delegate delegate2 = Delegate.Combine(action4, action5);
        if (delegate2 != null)
        {
            Action action6 = delegate2 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            KeyListener.A_MapChanged = action6;
            Action action7 = delegate2 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            KeyListener.A_MapChanged = null;
        }
    }
    // RVA: 0x33A820 VA: 0x18033A820
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
        Action action1 = PlayerHealth.A_Died;
        Action action2 = new Action(this.OnPlayerDied);
        Delegate delegate1 = Delegate.Remove(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            PlayerHealth.A_Died = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerHealth.A_Died = null;
        }
        Action action4 = KeyListener.A_MapChanged;
        Action action5 = new Action(this.OnInputMappingChanged);
        Delegate delegate2 = Delegate.Remove(action4, action5);
        if (delegate2 != null)
        {
            Action action6 = delegate2 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            KeyListener.A_MapChanged = action6;
            Action action7 = delegate2 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            KeyListener.A_MapChanged = null;
        }
    }
    // RVA: 0x33ACC0 VA: 0x18033ACC0
    public void Start()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
        bool flag1 = MyInputManager.IsActionBound(MyInputManager.Wallrun);
        this.hasWallrunActionBound = flag1;
    }
    // RVA: 0x33AD20 VA: 0x18033AD20
    public void Update()
    {
        unsafe
        {
            if (GameManager.Instance != null)
            {
                goto L_18033afa8;
            }
            var obj3 = GameManager.Instance;
            L_18033afa7:
            throw new NullReferenceException();
            L_18033afa8:
            MyPlayer myPlayer1 = GameManager.Instance.GetPlayer();
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (myPlayer1 == null)
            {
                return;
            }
            PlayerCamera playerCamera1 = PlayerCamera.Instance;
            if (playerCamera1 == null)
            {
                return;
            }
            if (PlayerCamera.Instance == null)
            {
                throw new NullReferenceException();
            }
            if (PlayerCamera.Instance.cameraState != PlayerCamera.ECameraState.Player3rd)
            {
                var obj7 = PlayerCamera.Instance;
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if (MyTime.paused)
            {
                return;
            }
            int num1 = MyTime.tick;
            if (MyTime.unpauseTick >= num1)
            {
                return;
            }
            DebugConsole debugConsole1 = DebugConsole.Instance;
            if (debugConsole1 != null)
            {
                DebugConsole debugConsole2 = DebugConsole.Instance;
                if (debugConsole2 == null)
                {
                    throw new NullReferenceException();
                }
                if (debugConsole2.IsActive())
                {
                    return;
                }
            }
            this.MovementInput();
            CursorLockMode cursorLockMode1 = Cursor.lockState;
            if (unchecked((int)(cursorLockMode1)) == 0)
            {
                if (PlayerCamera.Instance == null)
                {
                    throw new NullReferenceException();
                }
                PlayerCamera.Instance.MovePositionOnly(); return;
            }
            else
            {
                this.ManualRotation();
                if (PlayerCamera.Instance == null)
                {
                    throw new NullReferenceException();
                }
                var obj11 = this.cameraRotation.x;
                float real1 = this.cameraRotation.z;
                float real2 = this.cameraRotation.x;
                float real3 = this.cameraRotation.y;
                float real4 = this.cameraRotation.x;
                float real5 = this.cameraRotation.y;
                PlayerCamera.Instance.CameraInput(new Vector3 { x = real2, y = real3, z = real1 });
                return;
            }
        }
    }
    // RVA: 0x339BF0 VA: 0x180339BF0
    public static bool IsConsoleOpen()
    {
        DebugConsole debugConsole1 = DebugConsole.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        bool flag1 = (debugConsole1 != null);
        if (flag1)
        {
            DebugConsole debugConsole2 = DebugConsole.Instance;
            if (debugConsole2 == null)
            {
                throw new NullReferenceException();
            }
            return debugConsole2.IsActive(); /* tail */
        }
        return flag1;
    }
    // RVA: 0x339A30 VA: 0x180339A30
    public Vector3 GetWishDir()
    {
        Vector3 __ret = default;
        float real1 = this.cameraRotation.y * 0.017453292f;
        float num1 = 0;
        float num2 = 0;
        Quaternion quaternion1 = global::WebPort.Raw.FromEulerRad(new Vector3 { x = 0.0f, y = real1, z = 0.0f });
        Vector3 vector31 = Vector3.forward;
        num1 = vector31.x;
        num2 = vector31.z;
        float real3 = quaternion1.x;
        float real4 = quaternion1.y;
        float real5 = quaternion1.z;
        float real6 = quaternion1.w;
        float real7 = quaternion1.x;
        float real8 = quaternion1.y;
        float real9 = quaternion1.z;
        float real10 = quaternion1.w;
        float real11 = Vector3.forward.x;
        float real12 = Vector3.forward.y;
        Vector3 vector32 = Vector3.forward;
        Vector3 vector33 = new Quaternion { x = real7, y = real8, z = real9, w = real10 } * new Vector3 { x = real11, y = real12, z = num2 };
        Vector3 vector34 = Vector3.right;
        num1 = vector34.x;
        num2 = vector34.z;
        float real13 = vector33.y;
        float real14 = vector33.x;
        float real15 = vector33.z;
        float real16 = Vector3.right.x;
        float real17 = Vector3.right.y;
        Vector3 vector35 = Vector3.right;
        vector33 = new Quaternion { x = real3, y = real4, z = real5, w = real6 } * new Vector3 { x = real16, y = real17, z = num2 };
        float real18 = this.moveHorizontal * vector33.x;
        float real19 = this.moveHorizontal * vector33.y + real13 * this.moveVertical;
        float real20 = this.moveHorizontal * vector33.z + real15 * this.moveVertical;
        num1 = real14 * this.moveVertical + real18;
        num2 = real20;
        float real21 = real14 * this.moveVertical + this.moveHorizontal * vector33.x;
        float real22 = real13 * this.moveVertical;
        float real23 = real15 * this.moveVertical;
        float real24 = vector33.x;
        float real25 = vector33.y;
        float real26 = vector33.z;
        Vector3 vector36 = new Vector3 { x = num1, y = real19, z = num2 };
        vector33 = vector36.normalized;
        float real27 = vector33.x;
        float real28 = vector33.x;
        float real29 = vector33.y;
        float real30 = vector33.y;
        __ret.x = real28;
        __ret.y = real30;
        float real31 = vector33.z;
        __ret.z = real31;
        return __ret;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void TestInput()
    {
    }
    // RVA: 0x33A360 VA: 0x18033A360
    public void MovementInput()
    {
        this.moveHorizontal = MyInputManager.GetAxis(MyInputManager.MoveHorizontal);
        this.moveVertical = MyInputManager.GetAxis(MyInputManager.MoveVertical);
        if (ChallengesTracker.HasChallengeModifier("inverted_controls")) { this.moveHorizontal *= -1f; this.moveVertical *= -1f; }
        if (MyInputManager.GetButtonDown(MyInputManager.Jump) || (MyInputManager.GetButtonDown(MyInputManager.JumpBhop) && MyPlayer.Instance.playerMovement.CanJump(true)))
        {
            this.jumping = true;
            this.currentJumpBufferTick = 0;
        }
        this.holdingJump = MyInputManager.GetButton(MyInputManager.Jump);
        var cfg = SaveManager.__field_Instance.config.cfControlSettings;
        if (cfg.hold_crouch == 1) this.sliding = MyInputManager.GetButton(MyInputManager.Slide);
        else if (MyInputManager.GetButtonDown(MyInputManager.Slide)) this.sliding = !this.sliding;
        if (MyInputManager.GetButtonDown(MyInputManager.Interact)) this.interacting = true;
        if (!MyPlayer.Instance.inventory.weaponInventory.hasAimableWeapon) this.aiming = false;
        else if (cfg.hold_aim == 1) this.aiming = MyInputManager.GetButton(MyInputManager.Aim);
        else if (MyInputManager.GetButtonDown(MyInputManager.Aim)) this.aiming = !this.aiming;
        this.holdingWallrun = !this.hasWallrunActionBound || MyInputManager.GetButton(MyInputManager.Wallrun);
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void AbilityInput()
    {
    }
    // RVA: 0x33ABF0 VA: 0x18033ABF0
    public void SetSpawnDirection(Vector3 direction, float pitch = 0f)
    {
        this.cameraRotation = this.desiredCameraRotation = new Vector3(pitch, Quaternion.LookRotation(direction).eulerAngles.y, 0f);
    }
    // RVA: 0x339C90 VA: 0x180339C90
    public bool IsHoldingJump()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
        return MyInputManager.GetButton(MyInputManager.Jump); /* tail */
    }
    // RVA: 0x33AB50 VA: 0x18033AB50
    public void RotationInput()
    {
        unsafe
        {
            PlayerCamera playerCamera1;
            CursorLockMode cursorLockMode1 = Cursor.lockState;
            if (unchecked((int)(cursorLockMode1)) != 0)
            {
                this.ManualRotation();
                if (PlayerCamera.Instance == null)
                {
                    playerCamera1 = PlayerCamera.Instance;
                }
                else
                {
                    var obj3 = this.cameraRotation.x;
                    float real1 = this.cameraRotation.z;
                    float real2 = this.cameraRotation.x;
                    float real3 = this.cameraRotation.y;
                    float real4 = this.cameraRotation.x;
                    float real5 = this.cameraRotation.y;
                    PlayerCamera.Instance.CameraInput(new Vector3 { x = real2, y = real3, z = real1 });
                    return;
                }
            }
            else if (PlayerCamera.Instance == null)
            {
                playerCamera1 = PlayerCamera.Instance;
            }
            else
            {
                PlayerCamera.Instance.MovePositionOnly(); return;
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void AutoRotation()
    {
    }
    // RVA: 0x339D50 VA: 0x180339D50
    public void ManualRotation()
    {
        var controls = SaveManager.__field_Instance.config.cfControlSettings;
        float sensitivity = controls.sensitivity;
        float yaw = Input.GetAxis(this.stringMouseX) * sensitivity;
        float pitch = -Input.GetAxis(this.stringMouseY) * sensitivity;
        Rewired.Player pad = MyInputManager.GetPlayer();
        if (pad != null)
        {
            float padScale = controls.controller_sensitivity * Time.deltaTime * 50f;
            yaw += pad.GetAxis(MyInputManager.LookHorizontal) * padScale;
            pitch += pad.GetAxis(MyInputManager.LookVertical) * padScale;
        }
        if (controls.rotate_camera_with_arrow_keys == 1)
        {
            yaw += Input.GetKey(KeyCode.LeftArrow) ? -3f : Input.GetKey(KeyCode.RightArrow) ? 3f : 0f;
            pitch += Input.GetKey(KeyCode.UpArrow) ? 3f : Input.GetKey(KeyCode.DownArrow) ? -3f : 0f;
        }
        if (controls.inverted_horizontal_axis == 1) yaw = -yaw;
        if (controls.inverted_vertical_axis == 1) pitch = -pitch;
        if (ChallengesTracker.HasChallengeModifier("inverted_controls")) { yaw = -yaw; pitch = -pitch; }
        this.desiredCameraRotation = new Vector3(Mathf.Clamp(this.desiredCameraRotation.x + pitch, -40f, 75f), this.desiredCameraRotation.y + yaw, 0f);
        float smoothing = this.GetCameraSmoothing();
        if (smoothing <= 0f) { this.cameraRotation = this.desiredCameraRotation; return; }
        float speed = this.cameraSmoothingMin + (this.cameraSmoothingMax - this.cameraSmoothingMin) * (1f - smoothing);
        this.cameraRotation = Vector3.Lerp(this.cameraRotation, this.desiredCameraRotation, Time.deltaTime * speed * 20f);
    }
    // RVA: 0x339920 VA: 0x180339920
    public float GetCameraSmoothing()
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
                    return cfControlSettings1.look_smoothing;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3395D0 VA: 0x1803395D0
    public void FixedUpdate()
    {
        if (!GameManager.Instance.isPlaying || MyPlayer.Instance == null || MyPlayer.Instance.playerMovement == null || MyTime.paused) return;
        if (!MyPlayer.Instance.IsDead() && !ChallengesTracker.HasChallengeModifier("no_movement")) SetMovement(MyPlayer.Instance.playerMovement, this.GetInputState());
        MyPlayer.Instance.playerMovement.MovementTick();
        if (this.interacting) this.detectInteractables.TryInteract();
        if (this.currentJumpBufferTick < this.jumpBufferTicks)
        {
            this.currentJumpBufferTick++;
            if (this.currentJumpBufferTick >= this.jumpBufferTicks) this.jumping = false;
        }
        this.interacting = false;
    }
    // RVA: 0x33AAB0 VA: 0x18033AAB0
    public void OnPlayerDied() { SetMovement(MyPlayer.Instance.playerMovement, default(InputState)); }
    // RVA: 0x3399C0 VA: 0x1803399C0
    public InputState GetInputState()
    {
        return new InputState(this.moveHorizontal, this.moveVertical, this.cameraRotation.y, this.cameraRotation.x, this.jumping, this.sliding, this.holdingJump, this.holdingWallrun);
    }
    // RVA: 0x3394D0 VA: 0x1803394D0
    public bool CanInput()
    {
        if (GameManager.Instance == null)
        {
            var obj3 = GameManager.Instance;
        }
        else
        {
            MyPlayer myPlayer1 = GameManager.Instance.GetPlayer();
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (myPlayer1 == null)
            {
                return false;
            }
            PlayerCamera playerCamera1 = PlayerCamera.Instance;
            if (playerCamera1 == null)
            {
                return false;
            }
            if (PlayerCamera.Instance == null)
            {
                var obj6 = PlayerCamera.Instance;
            }
            else
            {
                if (PlayerCamera.Instance.cameraState != PlayerCamera.ECameraState.Player3rd)
                {
                    var obj7 = PlayerCamera.Instance;
                    return false;
                }
                return true;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x339CF0 VA: 0x180339CF0
    public bool IsMovementDisabled()
    {
        RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
        return ChallengesTracker.HasChallengeModifier("no_movement"); /* tail */
    }
    // RVA: 0x339BE0 VA: 0x180339BE0
    public bool IsAiming()
    {
        return this.aiming;
    }
    // RVA: 0x33AA50 VA: 0x18033AA50
    public void OnInputMappingChanged()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
        bool flag1 = MyInputManager.IsActionBound(MyInputManager.Wallrun);
        this.hasWallrunActionBound = flag1;
    }
    // RVA: 0x33AFB0 VA: 0x18033AFB0
    public PlayerInput() : base()
    {
        this.cameraSmoothingMin = 0.25f;
        this.cameraSmoothingMax = 0.75f;
        this.stringMouseX = "Mouse X";
        this.stringMouseY = "Mouse Y";
        this.jumpBufferTicks = 4;
        {} return;
    }
}
