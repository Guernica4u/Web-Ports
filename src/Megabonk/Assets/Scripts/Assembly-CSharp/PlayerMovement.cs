
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4631

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Movement;
using Assets.Scripts.Player.Movement;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class PlayerMovement : MonoBehaviour
{
    public Transform playerCam; // 0x20
    public Transform orientation; // 0x28
    public Transform feet; // 0x30
    public Transform head; // 0x38
    public LayerMask whatIsGround; // 0x40
    public LayerMask whatIsGroundOnly; // 0x44
    [global::System.NonSerialized] public Rigidbody rb; // 0x48
    [global::System.NonSerialized] public float currentMoveSpeed; // 0x50
    [global::System.NonSerialized] public float currentMaxSpeed; // 0x54
    [global::System.NonSerialized] public float counterMovement; // 0x58
    [global::System.NonSerialized] public float defaultCounterMovement; // 0x5c
    [global::System.NonSerialized] public float threshold; // 0x60
    [global::System.NonSerialized] public int readyToCounterX; // 0x64
    [global::System.NonSerialized] public int readyToCounterY; // 0x68
    [global::System.NonSerialized] public float slowDownSpeed; // 0x6c
    [global::System.NonSerialized] public float pushMultiplier; // 0x70
    [global::System.NonSerialized] public float pushResetSpeed; // 0x74
    [global::System.NonSerialized] public float resetPushCounter; // 0x78
    [global::System.NonSerialized] public float resetPushCounterValue; // 0x7c
    [global::System.NonSerialized] public float maxSlopeAngle; // 0x80
    [global::System.NonSerialized] public float slideAngle; // 0x84
    [global::System.NonSerialized] public float minBreakFallAngle; // 0x88
    [global::System.NonSerialized] public float maxBreakFallAngle; // 0x8c
    [global::System.NonSerialized] public int surfaceDelay; // 0x90
    [global::System.NonSerialized] public int groundCancel; // 0x94
    [global::System.NonSerialized] public int surfCancel; // 0x98
    [global::System.NonSerialized] public int climbCancel; // 0x9c
    [global::System.NonSerialized] public Vector3 ladderNormal; // 0xa0
    [global::System.NonSerialized] public Transform ladder; // 0xb0
    [global::System.NonSerialized] public float ladderSpeed; // 0xb8
    [global::System.NonSerialized] public bool onLadderLastFrame; // 0xbc
    [global::System.NonSerialized] public float ladderRefreshTime; // 0xc0
    [global::System.NonSerialized] public Vector3 ladderWishDir; // 0xc4
    [global::System.NonSerialized] public Vector3 ladderWallVec; // 0xd0
    public bool onRamp; // 0xdc
    public bool onLadder; // 0xdd
    [global::System.NonSerialized] public bool pushed; // 0xde
    public bool grounded; // 0xdf
    [global::System.NonSerialized] public bool isUnderwater; // 0xe0
    [global::System.NonSerialized] public bool onGround; // 0xe1
    [global::System.NonSerialized] public bool surfing; // 0xe2
    [global::System.NonSerialized] public bool cancellingGrounded; // 0xe3
    [global::System.NonSerialized] public bool cancellingSurf; // 0xe4
    [global::System.NonSerialized] public Vector3 playerScale; // 0xe8
    [global::System.NonSerialized] public Vector3 crouchScale; // 0xf4
    [global::System.NonSerialized] public float slideCounterMovement; // 0x100
    public const float crouchRatio = 1.0f;
    [global::System.NonSerialized] public float playerHeight; // 0x104
    [global::System.NonSerialized] public float slideThresholdSpeed; // 0x108
    [global::System.NonSerialized] public bool readyToCrouch; // 0x10c
    [global::System.NonSerialized] public bool readyToSlide; // 0x10d
    [global::System.NonSerialized] public bool justLanded; // 0x10e
    [global::System.NonSerialized] public bool justUncrouched; // 0x10f
    [global::System.NonSerialized] public bool readyToJump; // 0x110
    [global::System.NonSerialized] public int aerialJumps; // 0x114
    [global::System.NonSerialized] public float x; // 0x118
    [global::System.NonSerialized] public float y; // 0x11c
    [global::System.NonSerialized] public float mouseDeltaX; // 0x120
    [global::System.NonSerialized] public float mouseDeltaY; // 0x124
    [global::System.NonSerialized] public bool jumping; // 0x128
    [global::System.NonSerialized] public bool crouching; // 0x129
    [global::System.NonSerialized] public PlayerMovement.CrouchState __field_crouchState; // 0x12c
    [global::System.NonSerialized] public Vector3 normalVector; // 0x130
    [global::System.NonSerialized] public CapsuleCollider playerCollider; // 0x140
    [global::System.NonSerialized] public float __field_playerRadius; // 0x148
    [global::System.NonSerialized] public float fallSpeed; // 0x14c
    [global::System.NonSerialized] public Vector3 lastVelocity; // 0x150
    [global::System.NonSerialized] public int ladderRefreshCount; // 0x15c
    [global::System.NonSerialized] public int ladderRefreshCountMax; // 0x160
    [global::System.NonSerialized] public int resetJumpCounter; // 0x164
    [global::System.NonSerialized] public int jumpCounterResetTime; // 0x168
    [global::System.NonSerialized] public int crouchCooldownCounter; // 0x16c
    [global::System.NonSerialized] public int crouchCooldownCounterMax; // 0x170
    [global::System.NonSerialized] public int slideCooldownCounter; // 0x174
    [global::System.NonSerialized] public int slideCooldownCounterMax; // 0x178
    [global::System.NonSerialized] public int justLandedCounter; // 0x17c
    [global::System.NonSerialized] public int justLandedCounterMax; // 0x180
    [global::System.NonSerialized] public int justUncrouchedCounter; // 0x184
    [global::System.NonSerialized] public int justUncrouchedCounterMax; // 0x188
    [global::System.NonSerialized] public Vector3 headHeight; // 0x18c
    [global::System.NonSerialized] public Vector3 crouchHeadHeight; // 0x198
    [global::System.NonSerialized] public Vector3 feetHeight; // 0x1a4
    public static Action<PlayerMovement> A_Jumped; // static @0x0
    public static Action<PlayerMovement> A_Crouched; // static @0x8
    public static Action<PlayerMovement> A_MovementState; // static @0x10
    public static PlayerMovement Instance; // static @0x18
    public PlayerMovementValues movementValues; // 0x1b0
    [global::System.NonSerialized] public ECharacter currentCharacter; // 0x1b8
    [global::System.NonSerialized] public EMovementState lastMovementState; // 0x1bc
    public InputState inputState; // 0x1c0
    [global::System.NonSerialized] public bool frozen; // 0x1d4
    public bool isDashing; // 0x1d5
    [global::System.NonSerialized] public float leftGroundAtTime; // 0x1d8
    [global::System.NonSerialized] public Rail rail; // 0x1e0
    [global::System.NonSerialized] public float railSpeed; // 0x1e8
    [global::System.NonSerialized] public float progress; // 0x1ec
    [global::System.NonSerialized] public float railDirectionMultiplier; // 0x1f0
    [global::System.NonSerialized] public float canJumpOffRailTime; // 0x1f4
    [global::System.NonSerialized] public float canJumpOffRailAtTime; // 0x1f8
    [global::System.NonSerialized] public Vector3 railOffsetPosition; // 0x1fc
    [global::System.NonSerialized] public Vector3 railOffsetPositionStart; // 0x208
    [global::System.NonSerialized] public float railOffsetPositionTimer; // 0x214
    [global::System.NonSerialized] public float railLerpTime; // 0x218
    public static Action<bool> A_ToggleGrind; // static @0x20
    public PlayerSfxs playerSfx; // 0x220
    public static Action A_StartedWallClimb; // static @0x28
    [global::System.NonSerialized] public float minWallClimbSpeed; // 0x228
    [global::System.NonSerialized] public float wallClimbCooldown; // 0x22c
    [global::System.NonSerialized] public float canWallClimbAtTime; // 0x230
    [global::System.NonSerialized] public float wallrunAttachAngle; // 0x234
    [global::System.NonSerialized] public Vector3 __field_wallNormal; // 0x238
    [global::System.NonSerialized] public Vector3 __field_lastGroundedPosition; // 0x244
    [global::System.NonSerialized] public bool isNoclipping; // 0x250
    [global::System.NonSerialized] public FrictionModifier.EFrictionSurface surface; // 0x254
    [global::System.NonSerialized] public GameObject groundedObject; // 0x258
    [global::System.NonSerialized] public float unstuckForce; // 0x260
    [global::System.NonSerialized] public float stuckTimer; // 0x264
    [global::System.NonSerialized] public float stuckTimerMax; // 0x268
    [global::System.NonSerialized] public float lastFallSpeed; // 0x26c
    [global::System.NonSerialized] public float lastTouchedWallTime; // 0x270
    public static Action<Vector3> CameraBob; // static @0x30
    public static Action<float> A_Landed; // static @0x38
    public static Action<Vector3, float> A_LandedSmoke; // static @0x40
    public static Action<float> Shake; // static @0x48
    [global::System.NonSerialized] public bool wallClimbing; // 0x274
    public static Action<bool> A_Grounded; // static @0x50
    public static Action<PlayerMovement> A_SlideStart; // static @0x58
    public static Action<PlayerMovement> A_Wallrun; // static @0x60
    [global::System.NonSerialized] public float jumpAnimationCooldownSlide; // 0x278
    [global::System.NonSerialized] public int usedJumps; // 0x27c
    [global::System.NonSerialized] public float jumpedTime; // 0x280
    [global::System.NonSerialized] public float landedAtTime; // 0x284
    [global::System.NonSerialized] public float landingJumpCooldownPegeMode; // 0x288
    [global::System.NonSerialized] public int climbCancelTicks; // 0x28c
    [global::System.NonSerialized] public float avgVelocity; // 0x290
    [global::System.NonSerialized] public Vector3 standingFeetOffset; // 0x294
    [global::System.NonSerialized] public Vector3 crouchingFeetOffset; // 0x2a0
    [global::System.NonSerialized] public float lastTouchedTornadoTime; // 0x2ac
    [global::System.NonSerialized] public bool __field_isTouchingTornado; // 0x2b0
    public PlayerMovement.CrouchState crouchState
    {
        // RVA: 0x344AC0 VA: 0x180344AC0
        get
        {
            return this.__field_crouchState;
        }
        // RVA: 0x344B20 VA: 0x180344B20
        set
        {
            this.__field_crouchState = value;
        }
    }
    public float playerRadius
    {
        // RVA: 0x33D4E0 VA: 0x18033D4E0
        get
        {
            return this.__field_playerRadius;
        }
        // RVA: 0x344B60 VA: 0x180344B60
        set
        {
            this.__field_playerRadius = value;
        }
    }
    public Vector3 wallNormal
    {
        // RVA: 0x344B00 VA: 0x180344B00
        get
        {
            return this.__field_wallNormal;
        }
        // RVA: 0x344B70 VA: 0x180344B70
        set
        {
            float real1 = value.x;
            float real2 = value.y;
            this.__field_wallNormal.x = real1;
            this.__field_wallNormal.y = real2;
            float real3 = value.z;
            this.__field_wallNormal.z = real3;
        }
    }
    public Vector3 lastGroundedPosition
    {
        // RVA: 0x344AE0 VA: 0x180344AE0
        get
        {
            return this.__field_lastGroundedPosition;
        }
        // RVA: 0x344B40 VA: 0x180344B40
        set
        {
            float real1 = value.x;
            float real2 = value.y;
            this.__field_lastGroundedPosition.x = real1;
            this.__field_lastGroundedPosition.y = real2;
            float real3 = value.z;
            this.__field_lastGroundedPosition.z = real3;
        }
    }
    public bool isTouchingTornado
    {
        // RVA: 0x344AD0 VA: 0x180344AD0
        get
        {
            return this.__field_isTouchingTornado;
        }
        // RVA: 0x344B30 VA: 0x180344B30
        set
        {
            this.__field_isTouchingTornado = value;
        }
    }
    // RVA: 0x3440C0 VA: 0x1803440C0
    public void UpdateTickRate(int tickRate) => SetTickCounters(tickRate * 0.02f);
    // RVA: 0x33B220 VA: 0x18033B220
    public void Awake()
    {
        Action<Water> action11 = Water.A_PlayerEnterWater;
        Action<Water> action12 = new Action<Water>(this.OnWaterEnter);
        Delegate delegate1 = Delegate.Combine(action11, action12);
        if (delegate1 != null)
        {
            Action<Water> action13 = delegate1 as Action<Water>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            Water.A_PlayerEnterWater = action13;
            Action<Water> action14 = delegate1 as Action<Water>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Water.A_PlayerEnterWater = null;
        }
        Action<Water> action15 = Water.A_PlayerExitWater;
        Action<Water> action16 = new Action<Water>(this.OnWaterExit);
        Delegate delegate2 = Delegate.Combine(action15, action16);
        if (delegate2 != null)
        {
            Action<Water> action17 = delegate2 as Action<Water>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            Water.A_PlayerExitWater = action17;
            Action<Water> action18 = delegate2 as Action<Water>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Water.A_PlayerExitWater = null;
        }
        Action action1 = Lava.A_PlayerEnterWater;
        Action action2 = new Action(this.OnLavaEnter);
        Delegate delegate3 = Delegate.Combine(action1, action2);
        if (delegate3 != null)
        {
            Action action = delegate3 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            Lava.A_PlayerEnterWater = action;
            Action action3 = delegate3 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Lava.A_PlayerEnterWater = null;
        }
        Action action4 = Lava.A_PlayerExitWater;
        Action action5 = new Action(this.OnLavaExit);
        Delegate delegate4 = Delegate.Combine(action4, action5);
        if (delegate4 != null)
        {
            Action action6 = delegate4 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            Lava.A_PlayerExitWater = action6;
            Action action7 = delegate4 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Lava.A_PlayerExitWater = null;
        }
    }
    // RVA: 0x341270 VA: 0x180341270
    public void OnDestroy()
    {
        Action<Water> action11 = Water.A_PlayerEnterWater;
        Action<Water> action12 = new Action<Water>(this.OnWaterEnter);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<Water> action13 = delegate1 as Action<Water>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            Water.A_PlayerEnterWater = action13;
            Action<Water> action14 = delegate1 as Action<Water>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Water.A_PlayerEnterWater = null;
        }
        Action<Water> action15 = Water.A_PlayerExitWater;
        Action<Water> action16 = new Action<Water>(this.OnWaterExit);
        Delegate delegate2 = Delegate.Remove(action15, action16);
        if (delegate2 != null)
        {
            Action<Water> action17 = delegate2 as Action<Water>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            Water.A_PlayerExitWater = action17;
            Action<Water> action18 = delegate2 as Action<Water>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Water.A_PlayerExitWater = null;
        }
        Action action1 = Lava.A_PlayerEnterWater;
        Action action2 = new Action(this.OnLavaEnter);
        Delegate delegate3 = Delegate.Remove(action1, action2);
        if (delegate3 != null)
        {
            Action action = delegate3 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            Lava.A_PlayerEnterWater = action;
            Action action3 = delegate3 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Lava.A_PlayerEnterWater = null;
        }
        Action action4 = Lava.A_PlayerExitWater;
        Action action5 = new Action(this.OnLavaExit);
        Delegate delegate4 = Delegate.Remove(action4, action5);
        if (delegate4 != null)
        {
            Action action6 = delegate4 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            Lava.A_PlayerExitWater = action6;
            Action action7 = delegate4 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            Lava.A_PlayerExitWater = null;
        }
    }
    // RVA: 0x341660 VA: 0x180341660
    public void OnLavaEnter()
    {
        this.isUnderwater = true;
        if (this.rb != null)
        {
            float real4;
            float real5;
            float real6;
            Vector3 vector31 = this.rb.velocity;
            if ((0f > vector31.y) == false)
            {
                float real1 = vector31.z;
                float real2 = vector31.y;
                float real3 = vector31.x;
                return;
            }
            if (this.rb == null)
            {
                real4 = vector31.z;
                real5 = vector31.y;
                real6 = vector31.x;
            }
            else
            {
                float real7 = vector31.z;
                float real8 = vector31.y;
                float real9 = vector31.x;
                Rigidbody rigidbody1 = this.rb;
                vector31 = rigidbody1.velocity;
                if (this.rb == null)
                {
                    real4 = vector31.z;
                    real5 = vector31.y;
                    real6 = vector31.x;
                }
                else
                {
                    float real10 = vector31.z;
                    float real11 = vector31.y;
                    float real12 = vector31.x;
                    vector31 = this.rb.velocity;
                    if (this.rb == null)
                    {
                        real4 = vector31.z;
                        real5 = vector31.y;
                        real6 = vector31.x;
                    }
                    else
                    {
                        float real14 = vector31.y * 0.9f;
                        float real15 = vector31.z;
                        Vector3 vector32 = this.rb.velocity;
                        float real16 = vector32.z;
                        float real17 = vector32.x;
                        float real18 = vector32.y;
                        float real19 = vector32.z;
                        rigidbody1.velocity = new Vector3 { x = real12, y = real14, z = real19 };
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x341740 VA: 0x180341740
    public void OnLavaExit()
    {
        this.isUnderwater = false;
    }
    // RVA: 0x341750 VA: 0x180341750
    public void OnWaterEnter(Water water)
    {
        this.isUnderwater = true;
        if (this.rb != null)
        {
            float real4;
            float real5;
            float real6;
            Vector3 vector31 = this.rb.velocity;
            if ((0f > vector31.y) == false)
            {
                float real1 = vector31.z;
                float real2 = vector31.y;
                float real3 = vector31.x;
                return;
            }
            if (this.rb == null)
            {
                real4 = vector31.z;
                real5 = vector31.y;
                real6 = vector31.x;
            }
            else
            {
                float real7 = vector31.z;
                float real8 = vector31.y;
                float real9 = vector31.x;
                Rigidbody rigidbody1 = this.rb;
                vector31 = rigidbody1.velocity;
                if (this.rb == null)
                {
                    real4 = vector31.z;
                    real5 = vector31.y;
                    real6 = vector31.x;
                }
                else
                {
                    float real10 = vector31.z;
                    float real11 = vector31.y;
                    float real12 = vector31.x;
                    vector31 = this.rb.velocity;
                    if (this.rb == null)
                    {
                        real4 = vector31.z;
                        real5 = vector31.y;
                        real6 = vector31.x;
                    }
                    else
                    {
                        float real14 = vector31.y * 0.75f;
                        float real15 = vector31.z;
                        Vector3 vector32 = this.rb.velocity;
                        float real16 = vector32.z;
                        float real17 = vector32.x;
                        float real18 = vector32.y;
                        float real19 = vector32.z;
                        rigidbody1.velocity = new Vector3 { x = real12, y = real14, z = real19 };
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x341740 VA: 0x180341740
    public void OnWaterExit(Water water)
    {
        this.isUnderwater = false;
    }
    // RVA: 0x33E3A0 VA: 0x18033E3A0
    public bool IsInitialized()
    {
        PlayerMovement playerMovement1 = PlayerMovement.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        return (playerMovement1 != null); /* tail */
    }
    // RVA: 0x33DBD0 VA: 0x18033DBD0
    public void Initialize()
    {
        if (PlayerMovement.Instance != null) return;
        PlayerMovement.Instance = this;
        this.movementValues = new PlayerMovementValues();
        this.UpdateTickRate(Mathf.RoundToInt(1f / Time.fixedDeltaTime));
        this.rb = GetComponent<Rigidbody>();
        this.playerScale = this.transform.localScale;
        this.crouchScale = this.playerScale;
        this.playerCollider = GetComponent<CapsuleCollider>();
        this.playerHeight = this.playerCollider.height;
        this.__field_playerRadius = this.playerCollider.radius;
        this.rb.sleepThreshold = 0f;
        this.inputState = default;
        this.headHeight = this.head.position - this.rb.position;
        this.crouchHeadHeight = this.headHeight;
        this.feetHeight = this.rb.position - this.feet.position;
        this.standingFeetOffset = this.rb.position - this.feet.position;
        this.crouchingFeetOffset = this.standingFeetOffset;
    }
    // RVA: 0x342540 VA: 0x180342540
    public void ResetState(ECharacter character, Vector3 dir)
    {
        this.Initialize();
        this.surface = FrictionModifier.EFrictionSurface.Normal;
        this.isUnderwater = false;
        this.currentCharacter = character;
        this.rb.velocity = Vector3.zero;
        this.rb.angularVelocity = Vector3.zero;
        this.__field_crouchState = CrouchState.None;
        this.transform.localScale = this.playerScale;
        this.resetJumpCounter = this.jumpCounterResetTime;
        this.resetPushCounter = this.resetPushCounterValue;
        this.slideCooldownCounter = this.slideCooldownCounterMax;
        this.crouchCooldownCounter = this.crouchCooldownCounterMax;
        this.justLandedCounter = this.justLandedCounterMax;
        this.justUncrouchedCounter = this.justUncrouchedCounterMax;
        this.climbCancel = this.climbCancelTicks;
        this.fallSpeed = 0f;
        this.justUncrouched = false;
        this.readyToJump = true;
        this.pushMultiplier = 1f;
        this.onLadder = false;
        this.pushed = false;
        this.readyToCrouch = true;
        this.readyToSlide = true;
        this.justLanded = false;
        this.onLadderLastFrame = false;
        this.SetBetterInput(default);
        this.movementValues.CreateMovement(this.rb, character);
        this.orientation.rotation = Quaternion.LookRotation(dir);
    }
    // RVA: 0x3427B0 VA: 0x1803427B0
    public void SetBetterInput(InputState input)
    {
        this.inputState = input;
        this.x = input.moveHorizontal;
        this.y = input.moveVertical;
        this.jumping = input.jumping;
        this.crouching = input.crouching;
    }
    // RVA: 0x33D0B0 VA: 0x18033D0B0
    public void Freeze(bool b)
    {
        this.frozen = b;
        if (this.rb == null)
        {
            throw new NullReferenceException();
        }
        this.rb.isKinematic = b; return;
    }
    // RVA: 0x33F770 VA: 0x18033F770
    public void MovementTick()
    {
        if (MyTime.paused) return;
        if (this.frozen) { this.x = 0f; this.y = 0f; this.jumping = false; return; }
        this.orientation.localRotation = Quaternion.Euler(0f, this.inputState.rotationHorizontal, 0f);
        if (this.isNoclipping) { this.NoclipMovement(); return; }
        this.UpdateCooldowns();
        this.CheckInput();
        this.fallSpeed = this.rb.velocity.y;
        this.lastVelocity = this.rb.velocity;
        this.currentMoveSpeed = this.movementValues.GetMoveSpeed(this.surface, this.grounded) * this.pushMultiplier;
        Vector2 mag = this.GetLocalVelocity();
        if (this.isDashing) return;
        if (this.IsGrinding()) { this.RailMovement(); return; }

        if (this.isUnderwater) this.rb.AddForce(Vector3.up * this.rb.mass * -Physics.gravity.y * (this.inputState.holdingJump ? 1.9125f : 0.85f));
        if (this.rb.drag > 0f) this.rb.drag = 0f;
        if (!this.grounded && !this.rb.isKinematic && !this.isUnderwater) this.rb.AddForce(Vector3.down * this.movementValues.__field_extraGravity);
        this.CounterMovement(this.x, this.y, mag);
        this.UpdateCrouchState();
        this.RampMovement(mag);
        if (this.jumping) this.Jump();

        if (!this.onLadder && this.onLadderLastFrame) this.onLadder = true;
        if (this.onLadder)
        {
            if (this.IsTouchingGround() && this.feet.position.y > this.ladder.position.y && Mathf.Abs(this.rb.velocity.y) < 0.1f) this.onLadderLastFrame = true;
            else
            {
                this.LadderMovementTick(this.x, this.y);
                this.onLadderLastFrame = false;
                return;
            }
        }
        if (this.__field_crouchState == CrouchState.Sliding && this.grounded && this.readyToJump && this.rb.velocity.y < 0f)
            this.rb.AddForce(Vector3.down * 50f * this.rb.mass);

        float ix = Limit(this.x, mag.x, this.currentMaxSpeed), iy = Limit(this.y, mag.y, this.currentMaxSpeed);
        float mulForward, mulSide;
        bool against = this.IsHoldingAgainstVerticalVel(mag);
        if (!this.grounded) { mulSide = 0.45f; mulForward = against ? Mathf.Max(0.5f, Mathf.Abs(mag.y * 0.025f)) : 0.45f; }
        else if (this.__field_crouchState == CrouchState.Sliding) { mulSide = 0.15f; mulForward = against ? 0.25f : 0f; }
        else mulForward = mulSide = 1f;

        float step = this.currentMoveSpeed * 0.02f;
        Vector3 forward = this.orientation.forward, right = this.orientation.right;
        this.rb.AddForce(forward * iy * step * mulForward);
        this.rb.AddForce(right * ix * step * mulSide);
        if (!this.grounded)
        {
            float decel = this.GetAirDeceleration();
            if (decel > 0f)
            {
                if (ix != 0f) this.rb.AddForce(-forward * mag.y * step * decel);
                if (iy != 0f) this.rb.AddForce(-right * mag.x * step * decel);
            }
        }

        var state = this.GetMovementState();
        if (state != this.lastMovementState) { this.lastMovementState = state; PlayerMovement.A_MovementState?.Invoke(this); }
        this.avgVelocity = (this.GetSpeed() + this.avgVelocity) * 0.5f;
        this.VerifyPosition();
        this.CheckStuck();
        this.CountWallhug();
        this.lastFallSpeed = this.fallSpeed;
    }
    // RVA: 0x33D0E0 VA: 0x18033D0E0
    public float GetAirDeceleration()
    {
        object obj4;
        GameManager gameManager1 = GameManager.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (gameManager1 != null)
        {
            if (GameManager.Instance == null)
            {
                obj4 = GameManager.Instance;
            }
            else if (!(GameManager.Instance.__field_isCrypt))
            {
                var obj5 = GameManager.Instance;
                if (this.movementValues == null)
                {
                    obj4 = this.movementValues;
                }
                else
                {
                    return this.movementValues.__field_airDeceleration;
                }
            }
            else
            {
                return 0f;
            }
        }
        else if (this.movementValues == null)
        {
            obj4 = this.movementValues;
        }
        else
        {
            return this.movementValues.__field_airDeceleration;
        }
        throw new NullReferenceException();
    }
    // RVA: 0x342AA0 VA: 0x180342AA0
    public void StartRail(Rail rail)
    {
        this.rail = rail;
        this.canJumpOffRailTime = Time.fixedDeltaTime + MyTime.time;
        this.railSpeed = Mathf.Max(this.rb.velocity.magnitude, this.currentMaxSpeed * 1.5f);
        this.progress = this.FindClosestPointOnSpline(rail.splineContainer, this.transform.position);
        Vector3 tangent = rail.splineContainer.EvaluateTangent(this.progress);
        this.railDirectionMultiplier = Vector3.Dot(tangent, this.rb.velocity) >= 0f ? 1f : -1f;
        this.railOffsetPosition = this.rb.position - this.GetRailPosition();
        this.railOffsetPositionTimer = 0f;
        this.railOffsetPositionStart = this.railOffsetPosition;
        this.rb.isKinematic = true;
        this.playerSfx.StartGrind();
        PlayerMovement.A_ToggleGrind?.Invoke(true);
    }
    // RVA: 0x3434E0 VA: 0x1803434E0
    public void StopRail()
    {
        if (this.rail == null) return;
        this.rb.isKinematic = false;
        this.rail.Cooldown(this.playerCollider);
        this.StopGrounded();
        float at = this.progress >= 1f ? 0.99f : this.progress <= 0f ? 0.01f : this.progress;
        Vector3 dir = (Vector3)this.rail.splineContainer.EvaluateTangent(at) * this.railDirectionMultiplier;
        this.rb.velocity = dir.normalized * this.railSpeed;
        this.rb.velocity += Vector3.up * 5f;
        this.rail = null;
        this.playerSfx.StopGrind();
        PlayerMovement.A_ToggleGrind?.Invoke(false);
    }
    // RVA: 0x341950 VA: 0x180341950
    public void RailMovement()
    {
        if (this.rail != null)
        {
            goto L_180341c2c;
        }
        var obj9 = this.rail;
        L_180341c2b:
        throw new NullReferenceException();
        L_180341c2c:
        SplineContainer splineContainer1 = this.rail.splineContainer;
        if (splineContainer1 == null)
        {
            throw new NullReferenceException();
        }
        float real1 = this.railDirectionMultiplier;
        float real2 = this.railSpeed;
        float real3 = this.progress;
        float real4 = splineContainer1.CalculateLength();
        float real5 = Time.fixedDeltaTime;
        float real6 = real5 * (real2 / real4 * real1) + real3;
        float real7 = (0f > real6) == true ? 0f : ((real6) > (1.0f)) == false ? real6 : 1.0f;
        this.progress = real7;
        if ((real7 >= 1.0f) != false)
        {
            goto L_180341c2e;
        }
        L_180341a24:
        if (((0f) >= (real7)) != false)
        {
            goto L_180341c30;
        }
        L_180341a5b:
        if (((1.0f) > (this.railOffsetPositionTimer)) == false)
        {
            float real8 = real2 / real4 * real1;
        }
        else
        {
            float real9 = this.railOffsetPositionTimer;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real10 = MyTime.fixedDeltaTime / this.railLerpTime + real9;
            float real11 = (0f > real10) == true ? 0f : ((real10) > (1.0f)) == false ? real10 : 1.0f;
            float real12 = this.railOffsetPositionStart.x;
            float real13 = this.railOffsetPositionStart.y;
            float real14 = this.railOffsetPositionStart.z;
            this.railOffsetPositionTimer = real11;
            float real15 = this.railOffsetPositionTimer;
            float real16 = (0f > real15) == true ? 0.0f : ((real15) > (1.0f)) == false ? real15 : 1.0f;
            float real17 = (Vector3.zero.x - this.railOffsetPositionStart.x) * real16 + real12;
            float real18 = (Vector3.zero.y - this.railOffsetPositionStart.y) * real16 + this.railOffsetPositionStart.y;
            float real19 = Vector3.zero.y;
            this.railOffsetPosition.x = real17;
            this.railOffsetPosition.y = real18;
            float real20 = (Vector3.zero.z - this.railOffsetPositionStart.z) * real16 + this.railOffsetPositionStart.z;
            this.railOffsetPosition.z = real20;
        }
        Vector3 vector31 = this.GetRailPosition();
        float real21 = vector31.x + this.railOffsetPosition.x;
        float real22 = this.railOffsetPosition.y + vector31.y;
        float real23 = this.railOffsetPosition.z + vector31.z;
        if (this.rb == null)
        {
            throw new NullReferenceException();
        }
        this.rb.MovePosition(new Vector3 { x = real21, y = real22, z = real23 });
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real30 = MyTime.time;
        if (((real30) > (this.canJumpOffRailTime)) != false)
        {
            if (this.jumping)
            {
                this.Jump();
            }
        }
        return;
        goto L_180341c31;
        L_180341c30:
        if (((0f) > (this.railDirectionMultiplier)) == false)
        {
            goto L_180341a5b;
        }
        L_180341c31:
        goto L_180341c2f;
        L_180341c2e:
        float real31 = this.railDirectionMultiplier;
        if ((real31 > 0f) != true)
        {
            goto L_180341a24;
        }
        L_180341c2f:
        this.StopRail();
        float real32 = real2 / real4 * real1;
    }
    // RVA: 0x33D4F0 VA: 0x18033D4F0
    public Vector3 GetRailPosition() => (Vector3)this.rail.splineContainer.EvaluatePosition(this.progress) + Vector3.up * this.feetHeight.y;
    // RVA: 0x33B8A0 VA: 0x18033B8A0
    public bool CanStartGrind()
    {
        Rail rail1 = this.rail;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        bool flag1 = (rail1 != null);
        return !(flag1);
    }
    // RVA: 0x33E280 VA: 0x18033E280
    public bool IsGrinding()
    {
        Rail rail1 = this.rail;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        return (rail1 != null); /* tail */
    }
    // RVA: 0x33D270 VA: 0x18033D270
    public Vector3 GetGrindNormal() => this.rail.splineContainer.EvaluateUpVector(this.progress);
    // RVA: 0x33D1D0 VA: 0x18033D1D0
    public Vector3 GetGrindDirection() => (Vector3)this.rail.splineContainer.EvaluateTangent(this.progress) * this.railDirectionMultiplier;
    // RVA: 0x33CEE0 VA: 0x18033CEE0
    public float FindClosestPointOnSpline(SplineContainer spline, Vector3 position)
    {
        float best = float.MaxValue, at = 0f;
        for (int i = 0; i <= 100; i++)
        {
            float t = i / 100f, d = Vector3.Distance(position, spline.EvaluatePosition(t));
            if (d < best) { best = d; at = t; }
        }
        return at;
    }
    // RVA: 0x3444F0 VA: 0x1803444F0
    public void WallClimbing()
    {
        unsafe
        {
            int num1 = this.climbCancelTicks;
            if (!(this.climbCancel < num1))
            {
                Action action1 = PlayerMovement.A_StartedWallClimb;
                if (action1 != null)
                {
                    action1.Invoke();
                }
            }
            this.climbCancel = 0;
            if (this.rb != null)
            {
                goto L_1803446d1;
            }
            L_1803446d0:
            throw new NullReferenceException();
            L_1803446d1:
            Vector3 vector31 = this.rb.velocity;
            float real1 = this.minWallClimbSpeed;
            float real2 = this.currentMaxSpeed * 1.5f;
            float real3 = (real1 > real2 ? real1 : real2);
            if ((real3 > vector31.y) == false)
            {
                float real4 = vector31.z;
                float real5 = vector31.y;
                float real6 = vector31.x;
            }
            else
            {
                float real7;
                float real8;
                float real9;
                if (this.rb == null)
                {
                    throw new NullReferenceException();
                }
                float real10 = vector31.z;
                float real11 = vector31.y;
                float real12 = vector31.x;
                Rigidbody rigidbody1 = this.rb;
                vector31 = this.rb.velocity;
                if (this.rb == null)
                {
                    throw new NullReferenceException();
                }
                float real13 = this.minWallClimbSpeed;
                float real14 = this.currentMaxSpeed * 1.5f;
                float real15 = vector31.z;
                float real16 = vector31.y;
                float real17 = vector31.x;
                Vector3 vector32 = this.rb.velocity;
                float real18 = ((-(this.__field_wallNormal.z))) * 4.0f + vector32.z;
                float real19 = ((-(this.__field_wallNormal.x))) * 4.0f + real17;
                float real21 = ((-(this.__field_wallNormal.y))) * 4.0f + (real13 > real14 ? real13 : real14);
                float real23 = vector32.x;
                float real24 = vector32.y;
                float real25 = vector32.z;
                rigidbody1.velocity = new Vector3 { x = real19, y = real21, z = real18 };
            }
            if (!(this.inputState.holdingWallrun))
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real26 = MyTime.time + this.wallClimbCooldown;
                this.canWallClimbAtTime = real26;
            }
            return;
        }
    }
    // RVA: 0x33BC90 VA: 0x18033BC90
    public bool CanWallClimb(Vector3 normal, Collision other)
    {
        unsafe
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            if ((this.canWallClimbAtTime > MyTime.time) == true)
            {
                float real1 = this.canWallClimbAtTime;
                return false;
            }
            if (other == null)
            {
                float real2 = this.canWallClimbAtTime;
            }
            else
            {
                GameObject gameObject1 = other.gameObject;
                if (gameObject1 != null)
                {
                    if (gameObject1.CompareTag("Ignore"))
                    {
                        return false;
                    }
                    float real3 = normal.x;
                    float real4 = normal.y;
                    this.__field_wallNormal.x = real3;
                    this.__field_wallNormal.y = real4;
                    float real5 = normal.z;
                    this.__field_wallNormal.z = real5;
                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                    MyPlayer myPlayer1 = MyPlayer.Instance;
                    if (myPlayer1 == null)
                    {
                        return false;
                    }
                    if (MyPlayer.Instance.inventory == null)
                    {
                        return false;
                    }
                    MyPlayer myPlayer2 = MyPlayer.Instance;
                    if (myPlayer2 != null)
                    {
                        if (myPlayer2.inventory == null)
                        {
                            var obj8 = myPlayer2.inventory;
                        }
                        else
                        {
                            if (!(myPlayer2.inventory.HasPassive(EPassive.WallClimb)))
                            {
                                return false;
                            }
                            var obj9 = normal.x;
                            float real6 = normal.z;
                            float real7 = normal.x;
                            float real8 = normal.y;
                            float real9 = normal.x;
                            float real10 = normal.y;
                            float real11 = this.RelativeToLook(new Vector3 { x = real7, y = real8, z = real6 });
                            float real12 = global::WebPort.Raw.Abs(real11);
                            if (((real12) > (this.wallrunAttachAngle)) == false)
                            {
                                return false;
                            }
                            return this.inputState.holdingWallrun;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x343800 VA: 0x180343800
    public void StopWallClimbing()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        this.canWallClimbAtTime = MyTime.time + this.wallClimbCooldown;
    }
    // RVA: 0x33E880 VA: 0x18033E880
    public bool IsWallClimbing()
    {
        int num1 = this.climbCancelTicks;
        return this.climbCancel < num1;
    }
    // RVA: 0x33BFE0 VA: 0x18033BFE0
    public bool CheckIfPlayerWantsToWallClimb(Vector3 normal)
    {
        unsafe
        {
            var obj1 = normal.x;
            float real1 = normal.z;
            float real2 = normal.x;
            float real3 = normal.y;
            float real4 = normal.x;
            float real5 = normal.y;
            float real6 = this.RelativeToLook(new Vector3 { x = real2, y = real3, z = real1 });
            if (((global::WebPort.Raw.Abs(real6)) > this.wallrunAttachAngle) == true)
            {
                return this.inputState.holdingWallrun;
            }
            return false;
        }
    }
    // RVA: 0x3420D0 VA: 0x1803420D0
    public float RelativeToLook(Vector3 normal)
    {
        Vector3 wish = WishVector(), vel = this.rb.velocity; vel.y = 0f;
        if (wish.magnitude > 0.1f && vel.magnitude > 3f) wish += vel.normalized * 0.2f;
        return Vector3.SignedAngle(wish, normal, Vector3.up);
    }
    // RVA: 0x33E040 VA: 0x18033E040
    public Vector3 InputVectorRelativeToLook()
    {
        Vector3 __ret = default;
        Transform transform1;
        if (this.orientation == null)
        {
            transform1 = this.orientation;
        }
        else
        {
            Transform transform2 = this.orientation.transform;
            if (transform2 != null)
            {
                Vector3 vector31 = transform2.forward;
                if (this.orientation == null)
                {
                    float real1 = vector31.z;
                    float real2 = vector31.y;
                    float real3 = vector31.x;
                    transform1 = this.orientation;
                    float real4 = this.y * vector31.z;
                    float real5 = this.y * vector31.x;
                    float real6 = this.y * vector31.y;
                }
                else
                {
                    float real7 = vector31.z;
                    float real8 = vector31.y;
                    float real9 = vector31.x;
                    float real10 = this.y * vector31.z;
                    float real11 = this.y * vector31.x;
                    float real12 = this.y * vector31.y;
                    Transform transform3 = this.orientation.transform;
                    if (transform3 != null)
                    {
                        vector31 = transform3.right;
                        float real13 = vector31.x;
                        float real14 = this.x * vector31.z + real10;
                        float real15 = this.x * vector31.x + real11;
                        float real16 = this.x * vector31.y + real12;
                        __ret.x = real15;
                        float real17 = vector31.y;
                        __ret.y = real16;
                        float real18 = vector31.z;
                        __ret.z = real14;
                        return __ret;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x33D9A0 VA: 0x18033D9A0
    public float GetWallClimbSpeed()
    {
        float real1 = this.minWallClimbSpeed;
        float real2 = this.currentMaxSpeed * 1.5f;
        return (real1 > real2 ? real1 : real2);
    }
    // RVA: 0x344220 VA: 0x180344220
    public void VerifyPosition()
    {
        if (this.grounded)
        {
            if (this.groundedObject != null && !this.groundedObject.CompareTag("Ignore")) this.__field_lastGroundedPosition = this.rb.position;
            return;
        }
        if (this.rb.position.y >= MapInfo.mapBoundsLower.y - 10f) return;
        this.rb.MovePosition(this.__field_lastGroundedPosition);
        this.rb.velocity = Vector3.zero;
        this.CheckLanding(this.__field_lastGroundedPosition - Vector3.up * this.playerHeight, Vector3.up);
    }
    // RVA: 0x343870 VA: 0x180343870
    public void TeleportPlayerBackToBounds(Vector3 pos)
    {
        this.rb.MovePosition(pos + Vector3.up * 4f);
        this.rb.velocity = Vector3.zero;
        this.CheckLanding(pos - Vector3.up * this.playerHeight, Vector3.up);
        this.ResetAerialJumps();
    }
    // RVA: 0x343A80 VA: 0x180343A80
    public void TeleportPlayer(Vector3 pos)
    {
        float real1 = this.playerHeight * 0.5f;
        float real2 = real1 * Vector3.up.z + pos.z;
        float real3 = (this.playerHeight * 0.5f * Vector3.up).x + pos.x;
        float real4 = real1 * Vector3.up.y + pos.y;
        if (this.rb == null)
        {
            Rigidbody rigidbody1 = this.rb;
        }
        else
        {
            float real7 = real2;
            Rigidbody rigidbody2 = this.rb;
            this.rb.MovePosition(new Vector3 { x = real3, y = real4, z = real2 });
            if (this.rb == null)
            {
                var obj7 = this.rb;
            }
            else
            {
                Vector3 vector31 = Vector3.zero;
                real7 = vector31.z;
                Rigidbody rigidbody3 = this.rb;
                float real8 = Vector3.zero.x;
                float real9 = Vector3.zero.y;
                Vector3 vector32 = Vector3.zero;
                this.rb.velocity = new Vector3 { x = real8, y = real9, z = real7 };
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void Update()
    {
    }
    // RVA: 0x340740 VA: 0x180340740
    public void NoclipMovement()
    {
        object obj11;
        if (PlayerCamera.Instance == null)
        {
            obj11 = PlayerCamera.Instance;
        }
        else
        {
            Transform transform1 = PlayerCamera.Instance.transform;
            if (transform1 != null)
            {
                float real2;
                float real3;
                float real4;
                Vector3 vector31 = transform1.forward;
                float real1 = this.jumping ? 1.0f : 0f;
                if (PlayerCamera.Instance == null)
                {
                    real2 = vector31.z;
                    real3 = vector31.y;
                    real4 = vector31.x;
                    obj11 = PlayerCamera.Instance;
                }
                else
                {
                    float real5 = vector31.z;
                    float real6 = vector31.y;
                    float real7 = vector31.x;
                    Rigidbody rigidbody1 = this.rb;
                    Transform transform2 = PlayerCamera.Instance.transform;
                    if (transform2 != null)
                    {
                        vector31 = transform2.right;
                        float real8 = (real1 * Vector3.up).x + this.x * vector31.x + this.y * real7;
                        float real9 = real1 * Vector3.up.y + this.x * vector31.y + this.y * real6;
                        float real10 = real1 * Vector3.up.z + this.x * vector31.z + this.y * real5;
                        if (rigidbody1 == null)
                        {
                            real2 = vector31.z;
                            real3 = vector31.y;
                            real4 = vector31.x;
                            float real11 = this.y * real6;
                            float real12 = this.y * real5;
                        }
                        else
                        {
                            float real13 = real8;
                            float real14 = real9;
                            float real15 = real10;
                            float real16 = real1 * Vector3.up.z + this.x * vector31.z + this.y * real5;
                            rigidbody1.velocity = new Vector3 { x = real8, y = real9, z = real10 };
                            if (this.rb == null)
                            {
                                var obj22 = this.rb;
                            }
                            else
                            {
                                Rigidbody rigidbody2 = this.rb;
                                Vector3 vector32 = rigidbody2.velocity;
                                real13 = vector32.x * 100.0f;
                                real15 = vector32.z * 100.0f;
                                real14 = vector32.y * 100.0f;
                                float real17 = vector32.x;
                                float real18 = vector32.y;
                                float real19 = vector32.z;
                                rigidbody2.velocity = new Vector3 { x = real13, y = real14, z = real15 };
                                return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x33D370 VA: 0x18033D370
    public Vector2 GetLocalVelocity() { Vector3 v = this.orientation.InverseTransformVector(this.rb.velocity); return new Vector2(v.x, v.z); }
    // RVA: 0x33B040 VA: 0x18033B040
    public static Vector3 AirAccelerate(Vector3 velocity, Vector3 wishdir, float wishspeed, float accel, float airCap, float deltaTime, float gainMultiplier = 1.0f)
    {
        Vector3 __ret = default;
        float real1 = (wishspeed > airCap) == true ? airCap : wishspeed;
        float real2 = (real1 - (velocity.y * wishdir.y + wishdir.x * velocity.x + velocity.z * wishdir.z)) * gainMultiplier;
        if ((0f >= real2) == true)
        {
            float real3 = velocity.y * wishdir.y + wishdir.x * velocity.x + velocity.z * wishdir.z;
            __ret.x = Vector3.zero.x;
            __ret.y = Vector3.zero.y;
            float real4 = Vector3.zero.z;
            Vector3 vector31 = Vector3.zero;
            float real5 = velocity.z * wishdir.z;
            __ret.z = real4;
            return __ret;
        }
        float real6 = (real2 < wishspeed * accel * deltaTime ? real2 : wishspeed * accel * deltaTime);
        float real7 = (real2 < wishspeed * accel * deltaTime ? real2 : wishspeed * accel * deltaTime) * wishdir.x;
        float real8 = velocity.y * wishdir.y + wishdir.x * velocity.x + velocity.z * wishdir.z;
        __ret.x = real7;
        float real9 = real6 * wishdir.y;
        __ret.y = real9;
        float real10 = real6 * wishdir.z;
        __ret.z = real10;
        return __ret;
    }
    // RVA: 0x33D9C0 VA: 0x18033D9C0
    public Vector3 GetWishDir() => WishVector().normalized;
    // RVA: 0x33D370 VA: 0x18033D370
    public Vector2 VelRelativeToLook() { Vector3 v = this.orientation.InverseTransformVector(this.rb.velocity); return new Vector2(v.x, v.z); }
    // RVA: 0x3409B0 VA: 0x1803409B0
    public void OnCollisionEnter(Collision other)
    {
        Vector3 normal = other.contacts[0].normal;
        if (!InGroundMask(other.gameObject) || Vector3.Angle(Vector3.up, normal) >= this.maxSlopeAngle) return;
        var friction = other.gameObject.GetComponent<FrictionModifier>();
        this.surface = friction != null ? friction.frictionSurface : default;
        if (!this.grounded)
        {
            Ground(other, normal);
            if (this.__field_crouchState != CrouchState.None && this.onRamp && this.GetSpeedHorizontal() > this.slideThresholdSpeed && this.__field_crouchState != CrouchState.Sliding) this.StartSlide();
            this.justLanded = true;
            this.justLandedCounter = 0;
            this.landedAtTime = MyTime.time;
        }
        this.CheckLanding(other.contacts[0].point, other.contacts[0].normal);
        this.fallSpeed = 0f;
    }
    // RVA: 0x33C240 VA: 0x18033C240
    public void CheckLanding(Vector3 point, Vector3 normal)
    {
        float impact = Vector3.Dot(this.lastVelocity, normal);
        if (this.leftGroundAtTime + 0.55f > MyTime.time) return;
        if (impact < -3f)
        {
            PlayerMovement.A_Landed?.Invoke(Mathf.Abs(this.fallSpeed));
            PlayerMovement.CameraBob?.Invoke(new Vector3(0f, this.fallSpeed, 0f));
        }
        if (impact < -12f) PlayerMovement.A_LandedSmoke?.Invoke(point, this.fallSpeed);
    }
    // RVA: 0x33C3F0 VA: 0x18033C3F0
    public void CheckStuck()
    {
        if (this.rb.velocity.magnitude > 0.5f || this.IsTouchingGround() || this.rb.isKinematic || !this.rb.useGravity) { this.stuckTimer = 0f; return; }
        this.stuckTimer += MyTime.fixedDeltaTime;
        if (this.stuckTimer <= this.stuckTimerMax) return;
        this.stuckTimer = 0f;
        this.rb.AddForce(Vector3.up * this.unstuckForce * this.rb.mass);
    }
    // RVA: 0x33BE40 VA: 0x18033BE40
    public void CheckFallDamageBug()
    {
        if ((-25.0f > this.lastFallSpeed) != false)
        {
            if (((this.fallSpeed) > (-5.0f)) == false)
            {
                float real1 = this.fallSpeed;
            }
            else
            {
                bool flag1 = this.onRamp;
                PlayerMovement.CrouchState crouchState1 = this.__field_crouchState;
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                int num1 = (unchecked((int)(crouchState1)) != 0 ? 1 : 0) & (flag1 ? 1 : 0) ^ 1;
                float real2 = MyTime.time - this.lastTouchedWallTime;
                int num2 = (((0.1f > real2) == true) ? num1 : 0);
                if (num2 != 0)
                {
                    object obj9;
                    float real3 = MyTime.time;
                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                    MyPlayer myPlayer1 = MyPlayer.Instance;
                    if (myPlayer1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    if (myPlayer1.inventory == null)
                    {
                        throw new NullReferenceException();
                    }
                    PlayerHealth playerHealth1 = myPlayer1.inventory.playerHealth;
                    if (playerHealth1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    float real4 = real3 - playerHealth1.fallDamageTakenAtTime;
                    if (((real4) > (0.15f)) == false)
                    {
                        var obj11 = myPlayer1.inventory;
                    }
                    else
                    {
                        float real5 = real3 - playerHealth1.fallDamageTakenAtTime;
                        RuntimeHelpers.RunClassConstructor(typeof(MyStats).TypeHandle);
                        MyStats.AddValue(EMyStat.wallhugs, 1.0f);
                    }
                }
            }
        }
        this.lastFallSpeed = this.fallSpeed;
    }
    // RVA: 0x33BBE0 VA: 0x18033BBE0
    public bool CanTakeFallDamage(Vector3 normal) => !this.IsBreakingFall(normal) && !this.surfing;
    // RVA: 0x340D40 VA: 0x180340D40
    public void OnCollisionStay(Collision other)
    {
        if (!InGroundMask(other.gameObject)) return;
        var contacts = other.contacts;
        for (int i = 0; i < contacts.Length; i++)
        {
            Vector3 n = contacts[i].normal; n.y = Mathf.Abs(n.y);
            if (IsWall(n)) this.lastTouchedWallTime = MyTime.time;
            if (this.IsFloor(n))
            {
                if (contacts[i].point.y > this.transform.position.y) continue;
                Ground(other, n);
                if (this.__field_crouchState != CrouchState.None && this.GetSpeedHorizontal() > this.slideThresholdSpeed && this.__field_crouchState != CrouchState.Sliding) this.StartSlide();
                continue;
            }
            bool surf = this.IsSurf(n);
            if (this.CanWallClimb(n, other) && (this.IsWall(n) || surf)) { this.WallClimbing(); continue; }
            if (!surf) continue;
            if (this.__field_crouchState != CrouchState.None && Mathf.Abs(this.fallSpeed) > 4f && this.__field_crouchState != CrouchState.Sliding) this.StartSlide();
            this.normalVector = n;
            this.surfing = true;
            this.cancellingSurf = false;
            this.surfCancel = 0;
        }
    }
    // RVA: 0x342A20 VA: 0x180342A20
    public void StartGrounded()
    {
        unsafe
        {
            this.grounded = true;
            this.groundCancel = 0;
            this.cancellingGrounded = false;
            this.ResetAerialJumps();
            Action<bool> action11 = PlayerMovement.A_Grounded;
            if (action11 == null)
            {
                return;
            }
            action11.Invoke(true);
            return;
        }
    }
    // RVA: 0x343DE0 VA: 0x180343DE0
    public void UpdateCooldowns()
    {
        if (!(this.readyToJump))
        {
            int num1 = this.resetJumpCounter;
            this.resetJumpCounter = num1 + 1;
            int num2 = this.jumpCounterResetTime;
            if (!(num1 + 1 < num2))
            {
                this.readyToJump = true;
            }
        }
        if (((1.0f) > (this.pushMultiplier)) != false)
        {
            float real1 = this.pushResetSpeed * 0.02f + this.pushMultiplier;
            this.pushMultiplier = real1;
            if ((real1 > 1.0f) != false)
            {
                this.pushMultiplier = 1.0f;
            }
        }
        if (this.pushed)
        {
            float real2 = this.resetPushCounter + 1.0f;
            float real3 = this.resetPushCounterValue;
            this.resetPushCounter = real2;
            if ((real2 >= real3) != false)
            {
                this.pushed = false;
            }
        }
        if (this.onLadder)
        {
            int num3 = this.ladderRefreshCount;
            this.ladderRefreshCount = num3 + 1;
            if (!(num3 + 1 < this.ladderRefreshCountMax))
            {
                this.onLadder = false;
                this.onLadderLastFrame = false;
            }
        }
        else if (!this.onLadderLastFrame)
        {
        }
        else
        {
            int num4 = this.ladderRefreshCount;
            this.ladderRefreshCount = num4 + 1;
            if (!(num4 + 1 < this.ladderRefreshCountMax))
            {
                this.onLadder = false;
                this.onLadderLastFrame = false;
            }
        }
        if (!(this.readyToSlide))
        {
            int num5 = this.slideCooldownCounter;
            this.slideCooldownCounter = num5 + 1;
            if (!(num5 + 1 < this.slideCooldownCounterMax))
            {
                this.readyToSlide = true;
            }
        }
        if (!(this.readyToCrouch))
        {
            int num6 = this.crouchCooldownCounter;
            this.crouchCooldownCounter = num6 + 1;
            if (!(num6 + 1 < this.crouchCooldownCounterMax))
            {
                this.readyToCrouch = true;
            }
        }
        if (this.justLanded)
        {
            int num7 = this.justLandedCounter;
            this.justLandedCounter = num7 + 1;
            if (!(num7 + 1 < this.justLandedCounterMax))
            {
                this.justLanded = false;
            }
        }
        if (this.justUncrouched)
        {
            int num8 = this.justUncrouchedCounter;
            this.justUncrouchedCounter = num8 + 1;
            if (!(num8 + 1 < this.justUncrouchedCounterMax))
            {
                this.justUncrouched = false;
            }
        }
        if (this.__field_isTouchingTornado)
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real4 = MyTime.time;
            float real5 = this.lastTouchedTornadoTime + 3.0f;
            if (((real4) >= (real5)) != false)
            {
                this.__field_isTouchingTornado = false;
            }
        }
        if (!this.cancellingGrounded)
        {
            this.cancellingGrounded = true;
        }
        else
        {
            int num9 = this.groundCancel;
            this.groundCancel = num9 + 1;
            if (!(num9 + 1 <= this.surfaceDelay))
            {
                this.StopGrounded();
            }
        }
        int num10 = this.climbCancelTicks;
        if (!(this.climbCancel >= num10))
        {
            this.climbCancel += 1;
        }
        if (!this.cancellingSurf)
        {
            this.cancellingSurf = true;
            this.surfCancel = 1;
            return;
        }
        int num11 = this.surfCancel;
        this.surfCancel = num11 + 1;
        if (num11 + 1 <= this.surfaceDelay)
        {
            return;
        }
        this.surfing = false;
    }
    // RVA: 0x33C030 VA: 0x18033C030
    public void CheckInput()
    {
        if (this.crouching) { if (this.__field_crouchState == CrouchState.None) this.StartCrouch(); }
        else if (this.__field_crouchState != CrouchState.None && this.CanStopCrouching())
        {
            if (this.__field_crouchState == CrouchState.Sliding) { this.readyToSlide = false; this.slideCooldownCounter = 0; }
            this.__field_crouchState = CrouchState.None;
            this.justUncrouched = true;
            this.justUncrouchedCounter = 0;
        }
        this.currentMaxSpeed = this.movementValues.GetMaxSpeed();
        if (this.__field_crouchState == CrouchState.Crouching) this.currentMaxSpeed *= 0.5f;
    }
    // RVA: 0x342890 VA: 0x180342890
    public void StartCrouch()
    {
        if (this.UseLimitedMovement() || this.__field_crouchState != CrouchState.None || !this.readyToCrouch) return;
        this.readyToCrouch = false;
        this.crouchCooldownCounter = 0;
        this.__field_crouchState = CrouchState.Crouching;
        PlayerMovement.A_Crouched?.Invoke(this);
        if (this.GetSpeed() <= this.slideThresholdSpeed && Vector3.Angle(Vector3.up, this.normalVector) <= this.slideAngle) return;
        if (this.grounded || this.surfing) this.StartSlide();
    }
    // RVA: 0x343320 VA: 0x180343320
    public void StopCrouch()
    {
        if (this.CanStopCrouching())
        {
            if (this.__field_crouchState == PlayerMovement.CrouchState.Sliding)
            {
                this.readyToSlide = false;
                this.slideCooldownCounter = 0;
            }
            this.__field_crouchState = PlayerMovement.CrouchState.None;
            this.justUncrouched = true;
            this.justUncrouchedCounter = 0;
        }
    }
    // RVA: 0x33B900 VA: 0x18033B900
    public bool CanStopCrouching()
    {
        var ray = new Ray(this.GetRbHeadPosition(), Vector3.up);
        float radius = this.playerCollider.bounds.size.x * 0.5f * 0.9f;
        foreach (var hit in Physics.SphereCastAll(ray, radius, this.headHeight.y - this.crouchHeadHeight.y, this.whatIsGround))
            if (!hit.transform.root.CompareTag("Water") && !hit.transform.CompareTag("MainCamera")) return false;
        return true;
    }
    // RVA: 0x33E1E0 VA: 0x18033E1E0
    public bool IsCrouching()
    {
        return unchecked((uint)(unchecked((int)(this.__field_crouchState)))) > 0;
    }
    // RVA: 0x344170 VA: 0x180344170
    public bool UseLimitedMovement()
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            object obj2;
            if (saveManager1.config == null)
            {
                obj2 = saveManager1.config;
            }
            else
            {
                CFGameSettings cfGameSettings1 = saveManager1.config.cfGameSettings;
                if (cfGameSettings1 == null)
                {
                    obj2 = saveManager1.config;
                }
                else
                {
                    int num1 = saveManager1.config.cfGameSettings.pege_mode;
                    return num1 == 1;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x342F50 VA: 0x180342F50
    public void StartSlide()
    {
        if (this.UseLimitedMovement() || !this.readyToSlide) return;
        float bonus = Mathf.Clamp(Mathf.Abs(this.fallSpeed) - 10f, 0f, 2147483647f) * 1000f;
        if (this.rb.velocity.y > 0f) bonus *= 0.5f;
        // landing on flat ground gives no push
        if (!(this.justLanded && Vector3.Angle(Vector3.up, this.normalVector) < 2f))
        {
            Vector3 vel = this.rb.velocity; vel.y = 0f;
            Vector3 dir = vel.normalized;
            if (Mathf.Abs(this.x) >= 0.05f || Mathf.Abs(this.y) >= 0.05f) dir += WishVector().normalized;
            this.rb.AddForce(dir.normalized * (bonus + this.movementValues.__field_slideForce));
        }
        this.__field_crouchState = CrouchState.Sliding;
        this.readyToSlide = false;
        PlayerMovement.A_SlideStart?.Invoke(this);
    }
    // RVA: 0x3437D0 VA: 0x1803437D0
    public void StopSlide()
    {
        this.readyToSlide = false;
        this.slideCooldownCounter = 0;
    }
    // RVA: 0x33E5A0 VA: 0x18033E5A0
    public bool IsSliding()
    {
        return this.__field_crouchState == PlayerMovement.CrouchState.Sliding;
    }
    // RVA: 0x33E510 VA: 0x18033E510
    public bool IsSlidingAnimation()
    {
        if (unchecked((uint)(unchecked((int)(this.__field_crouchState)))) <= 0)
        {
            return false;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        float real1 = MyTime.time;
        float real2 = this.jumpedTime + this.jumpAnimationCooldownSlide;
        if ((real1 > real2) == true)
        {
            int num1 = this.resetJumpCounter;
            return num1 >= 4;
        }
        return false;
    }
    // RVA: 0x344030 VA: 0x180344030
    public void UpdateCrouchState()
    {
        if (this.__field_crouchState == CrouchState.None || this.GetSpeed() >= this.slideThresholdSpeed) return;
        if (this.__field_crouchState == CrouchState.Sliding) { this.readyToSlide = false; this.slideCooldownCounter = 0; }
        this.__field_crouchState = CrouchState.Crouching;
    }
    // RVA: 0x3446E0 VA: 0x1803446E0
    public void WaterMovement()
    {
        this.rb.AddForce(Vector3.up * this.rb.mass * -Physics.gravity.y * (this.inputState.holdingJump ? 2f : 1f));
        this.rb.AddForce(this.playerCam.transform.forward * this.y * this.movementValues.__field_swimSpeed);
        this.rb.AddForce(this.orientation.transform.right * this.x * this.movementValues.__field_swimSpeed);
    }
    // RVA: 0x33E870 VA: 0x18033E870
    public bool IsUnderwater()
    {
        return this.isUnderwater;
    }
    // RVA: 0x341C40 VA: 0x180341C40
    public void RampMovement(Vector2 mag)
    {
        if (!this.grounded || !this.onRamp || this.surfing || this.crouching || this.jumping || this.resetJumpCounter < this.jumpCounterResetTime
            || Mathf.Abs(this.x) >= 0.05f || Mathf.Abs(this.y) >= 0.05f || this.pushed || !this.HasFooting())
        {
            this.rb.useGravity = true;
            return;
        }
        this.rb.useGravity = false;
        Vector3 v = this.rb.velocity;
        if (v.y > 0f) this.rb.velocity = new Vector3(v.x, 0f, v.z);
        else if (v.y <= 0f && mag.magnitude < 1f) this.rb.velocity = Vector3.zero;
    }
    // RVA: 0x343C00 VA: 0x180343C00
    public bool TryLadderMovement()
    {
        if (!this.onLadder)
        {
            return false;
        }
        Transform transform1 = this.ladder;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (transform1 == null)
        {
            return false;
        }
        if (this.IsTouchingGround())
        {
            float real1;
            float real2;
            float real3;
            object obj7;
            float real7;
            float real8;
            float real9;
            if (this.feet == null)
            {
                throw new NullReferenceException();
            }
            Transform transform3 = this.feet.transform;
            if (transform3 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector31 = transform3.position;
            if (this.ladder == null)
            {
                throw new NullReferenceException();
            }
            float real4 = vector31.z;
            float real5 = vector31.y;
            float real6 = vector31.x;
            vector31 = this.ladder.position;
            if ((real5 > vector31.y) == false)
            {
                real7 = vector31.z;
                real8 = vector31.y;
                real9 = vector31.x;
            }
            else
            {
                if (this.rb == null)
                {
                    throw new NullReferenceException();
                }
                float real10 = vector31.z;
                float real11 = vector31.y;
                float real12 = vector31.x;
                vector31 = this.rb.velocity;
                float real13 = global::WebPort.Raw.Abs(vector31.y);
                if (((0.1f) > (real13)) == false)
                {
                    real7 = vector31.z;
                    real8 = vector31.y;
                    real9 = vector31.x;
                }
                else
                {
                    this.onLadderLastFrame = true;
                    float real14 = vector31.z;
                    float real15 = vector31.y;
                    float real16 = vector31.x;
                    return false;
                }
            }
        }
        this.LadderMovementTick(this.x, this.y);
        this.onLadderLastFrame = false;
        return true;
    }
    // RVA: 0x341F00 VA: 0x180341F00
    public void RefreshLadder(Transform ladder)
    {
        unsafe
        {
            this.onLadder = true;
            if (ladder != null)
            {
                Transform transform1;
                Vector3 vector31 = ladder.forward;
                float real1 = vector31.x;
                float real2 = vector31.x;
                float real3 = vector31.y;
                float real4 = vector31.y;
                this.ladderNormal.x = real2;
                this.ladderNormal.y = real4;
                float real5 = vector31.z;
                this.ladderNormal.z = real5;
                this.ladder = ladder;
                if (this.orientation == null)
                {
                    transform1 = this.orientation;
                }
                else
                {
                    vector31 = this.orientation.right;
                    if (this.orientation == null)
                    {
                        float real6 = vector31.z;
                        float real7 = vector31.y;
                        float real8 = vector31.x;
                        transform1 = this.orientation;
                        float real9 = this.x * vector31.z;
                        float real10 = this.x * vector31.x;
                        float real11 = this.x * vector31.y;
                    }
                    else
                    {
                        float real12 = vector31.z;
                        float real13 = vector31.y;
                        float real14 = vector31.x;
                        float real15 = this.x * vector31.z;
                        float real16 = this.x * vector31.x;
                        float real17 = this.x * vector31.y;
                        vector31 = this.orientation.forward;
                        float real18 = vector31.x;
                        float real19 = this.y * vector31.x + real16;
                        float real20 = vector31.y;
                        float real21 = this.y * vector31.z + real15;
                        float real22 = this.y * vector31.y + real17;
                        this.ladderWishDir.x = real19;
                        this.ladderWishDir.y = real22;
                        float real23 = vector31.z;
                        this.ladderWishDir.z = real21;
                        if (this.feet == null)
                        {
                            transform1 = this.feet;
                        }
                        else
                        {
                            float real27;
                            float real28;
                            float real29;
                            float real30;
                            vector31 = this.feet.position;
                            float real24 = vector31.y;
                            float real25 = vector31.x;
                            float real26 = vector31.z;
                            vector31 = ladder.position;
                            if ((vector31.y > real24) == false)
                            {
                                real27 = vector31.z;
                                real28 = vector31.y;
                                real29 = vector31.x;
                                real30 = vector31.y;
                                if (this.resetJumpCounter < 2)
                                {
                                    this.onLadder = false;
                                    this.onLadderLastFrame = false;
                                }
                                else
                                {
                                    this.ladderRefreshCount = 0;
                                }
                            }
                            else if (!this.grounded)
                            {
                                real27 = vector31.z;
                                real28 = vector31.y;
                                real29 = vector31.x;
                                real30 = vector31.y;
                                if (this.resetJumpCounter < 2)
                                {
                                    this.onLadder = false;
                                    this.onLadderLastFrame = false;
                                }
                                else
                                {
                                    this.ladderRefreshCount = 0;
                                }
                            }
                            else
                            {
                                var obj11 = this.ladderNormal.x;
                                float real31 = this.ladderNormal.z;
                                var obj12 = this.ladderWishDir.x;
                                float real32 = this.ladderWishDir.z;
                                float real33 = this.ladderNormal.x;
                                float real34 = this.ladderNormal.y;
                                float real35 = this.ladderWishDir.x;
                                float real36 = this.ladderWishDir.y;
                                float real37 = this.ladderNormal.x;
                                float real38 = this.ladderNormal.y;
                                float real39 = this.ladderWishDir.x;
                                float real40 = this.ladderWishDir.y;
                                float real41 = Vector3.Angle(new Vector3 { x = real35, y = real36, z = real32 }, new Vector3 { x = real33, y = real34, z = real31 });
                                if ((50.0f > real41) == true)
                                {
                                    this.onLadder = false;
                                    this.onLadderLastFrame = false;
                                }
                                else if (this.resetJumpCounter < 2)
                                {
                                    this.onLadder = false;
                                    this.onLadderLastFrame = false;
                                }
                                else
                                {
                                    this.ladderRefreshCount = 0;
                                }
                            }
                            return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x3434D0 VA: 0x1803434D0
    public void StopLadder()
    {
        this.onLadder = false;
        this.onLadderLastFrame = false;
    }
    // RVA: 0x33F530 VA: 0x18033F530
    public void LadderMovementTick(float x, float y)
    {
        this.ladderWishDir = this.orientation.right * x + this.orientation.forward * y;
        this.ladderWallVec = Quaternion.AngleAxis(90f, this.ladder.right) * this.ladderWishDir;
        this.rb.velocity = this.ladderWallVec * this.ladderSpeed * (this.__field_crouchState == CrouchState.None ? 1f : 0.5f);
        if (this.grounded && Vector3.Angle(this.ladderWishDir, this.ladderNormal) < 50f) this.onLadder = false;
    }
    // RVA: 0x33E960 VA: 0x18033E960
    public void JumpPad(JumpPad pad)
    {
        object obj10;
        float real8;
        float real9;
        float real10;
        float real11;
        float real12;
        this.pushed = true;
        this.resetPushCounter = 0.0f;
        if (this.rb != null)
        {
            goto L_18033eb03;
        }
        Rigidbody rigidbody1 = this.rb;
        L_18033eb02:
        throw new NullReferenceException();
        L_18033eb03:
        this.rb.useGravity = true;
        if (this.rb == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = this.rb.velocity;
        if (pad == null)
        {
            throw new NullReferenceException();
        }
        float real4 = vector31.z;
        float real5 = vector31.y;
        float real6 = vector31.x;
        Transform transform1 = pad.direction;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (transform1 == null)
        {
            Vector3 vector32 = Vector3.up;
            real8 = Vector3.up.y;
            real9 = Vector3.up.x;
            real10 = pad.force * Vector3.up.y;
            real11 = pad.force * Vector3.up.z;
            real12 = (pad.force * vector32).x;
        }
        else
        {
            if (pad.direction == null)
            {
                throw new NullReferenceException();
            }
            vector31 = pad.direction.forward;
            float real13 = vector31.z;
            real8 = vector31.y;
            real9 = vector31.x;
            real10 = pad.force * vector31.y;
            real11 = pad.force * vector31.z;
            real12 = pad.force * vector31.x;
        }
        float real14 = (0f > real5 ? 0f : real5) + real10;
        if (this.rb == null)
        {
            throw new NullReferenceException();
        }
        this.rb.velocity = new Vector3 { x = real6 + real12, y = real14, z = real4 + real11 };
    }
    // RVA: 0x341860 VA: 0x180341860
    public void RocketJump(Vector3 pushForce) => this.PushPlayer(pushForce);
    // RVA: 0x341860 VA: 0x180341860
    public void PushPlayer(Vector3 pushForce)
    {
        this.rb.velocity += pushForce;
        this.pushed = true;
        this.resetPushCounter = 0f;
        this.rb.useGravity = true;
        this.pushMultiplier = 0f;
        PlayerMovement.Shake?.Invoke(1f);
    }
    // RVA: 0x341830 VA: 0x180341830
    public void PushPlayerButKeepMovement()
    {
        this.pushed = true;
        this.resetPushCounter = 0.0f;
        if (this.rb == null)
        {
            throw new NullReferenceException();
        }
        this.rb.useGravity = true; return;
    }
    // RVA: 0x33B610 VA: 0x18033B610
    public void BouncePlayer(Vector3 pushForce)
    {
        this.rb.velocity = Vector3.zero;
        this.rb.velocity += pushForce;
        this.rb.useGravity = true;
        PlayerMovement.Shake?.Invoke(1f);
    }
    // RVA: 0x341EF0 VA: 0x180341EF0
    public bool RecentlyJumped()
    {
        return this.resetJumpCounter < 4;
    }
    // RVA: 0x33E650 VA: 0x18033E650
    public bool IsTouchingGround()
    {
        var ray = new Ray(this.transform.position, Vector3.down);
        float reach = this.__field_playerRadius + this.playerHeight * 0.5f;
        return Physics.SphereCast(ray, this.__field_playerRadius, out _, reach + 0.1f, this.whatIsGroundOnly) || Physics.Raycast(ray, reach, this.whatIsGround);
    }
    // RVA: 0x33DAC0 VA: 0x18033DAC0
    public bool HasFooting()
    {
        if (this.feet == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = this.feet.position;
        float real1 = vector31.z;
        float real2 = vector31.y;
        float real3 = vector31.x;
        float real4 = Vector3.down.z;
        float real5 = vector31.x;
        float real6 = vector31.y;
        Vector3 vector32 = Vector3.down;
        int num1 = ((int)(this.whatIsGround));
        RuntimeHelpers.RunClassConstructor(typeof(Physics).TypeHandle);
        float real9 = vector32.x;
        float real10 = vector32.y;
        bool flag1 = Physics.Raycast(new Vector3 { x = real5, y = real6, z = real1 }, new Vector3 { x = real9, y = real10, z = real4 }, 1.0f, num1);
        return flag1;
    }
    // RVA: 0x33B110 VA: 0x18033B110
    public bool AreFeetTouchingFloor()
    {
        if (this.feet == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = this.feet.position;
        float real1 = vector31.z;
        float real2 = vector31.y;
        float real3 = vector31.x;
        float real4 = Vector3.down.z;
        float real5 = vector31.x;
        float real6 = vector31.y;
        Vector3 vector32 = Vector3.down;
        int num1 = ((int)(this.whatIsGround));
        RuntimeHelpers.RunClassConstructor(typeof(Physics).TypeHandle);
        float real9 = vector32.x;
        float real10 = vector32.y;
        bool flag1 = Physics.Raycast(new Vector3 { x = real5, y = real6, z = real1 }, new Vector3 { x = real9, y = real10, z = real4 }, 0.1f, num1);
        return flag1;
    }
    // RVA: 0x3427F0 VA: 0x1803427F0
    public void SetKinematic(bool b)
    {
        object obj5;
        if (!b)
        {
            if (this.rb == null)
            {
                obj5 = this.rb;
            }
            else
            {
                this.rb.useGravity = !(b); return;
            }
        }
        else
        {
            if (this.rb == null)
            {
                Rigidbody rigidbody1 = this.rb;
            }
            else
            {
                Vector3 vector31 = Vector3.zero;
                float real1 = vector31.z;
                Rigidbody rigidbody2 = this.rb;
                float real2 = Vector3.zero.x;
                float real3 = Vector3.zero.y;
                Vector3 vector32 = Vector3.zero;
                this.rb.velocity = new Vector3 { x = real2, y = real3, z = real1 };
                if (this.rb == null)
                {
                    obj5 = this.rb;
                }
                else
                {
                    this.rb.useGravity = !(b); return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x33E130 VA: 0x18033E130
    public bool IsBreakingFall(Vector3 normal)
    {
        float angle = Vector3.Angle(Vector3.up, normal);
        return this.__field_crouchState != CrouchState.None && angle > this.minBreakFallAngle && angle < this.maxBreakFallAngle;
    }
    // RVA: 0x33B7C0 VA: 0x18033B7C0
    public bool CanJump(bool ignoreAerialJumps = false)
    {
        if (this.UseLimitedMovement() && this.landingJumpCooldownPegeMode + this.landedAtTime > MyTime.time) return false;
        if (!this.readyToJump) return false;
        return (!ignoreAerialJumps && this.aerialJumps > 0) || this.grounded || this.IsGrinding() || this.climbCancel < this.climbCancelTicks || this.onLadder;
    }
    // RVA: 0x3424A0 VA: 0x1803424A0
    public void ResetAerialJumps()
    {
        this.usedJumps = 0;
        if (!(PlayerStats.HasStats()))
        {
            this.aerialJumps = 0;
            return;
        }
        float real1 = PlayerStats.GetStat(EStat.ExtraJumps);
        RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
        double real2 = Math.Floor((double)(real1));
        this.aerialJumps = (real2 >= -2147483648d && real2 < 2147483648d ? unchecked((int)real2) : int.MinValue);
    }
    // RVA: 0x33B750 VA: 0x18033B750
    public bool CanBhopJump()
    {
        return this.CanJump(true); /* tail */
    }
    // RVA: 0x33EB10 VA: 0x18033EB10
    public void Jump()
    {
        if (!this.CanJump(false)) return;
        this.rb.useGravity = true;
        this.usedJumps += 1;
        this.readyToJump = false;
        this.resetJumpCounter = 0;
        if ((!this.grounded || this.surfing) && this.rail == null && this.climbCancel >= this.climbCancelTicks) this.aerialJumps -= 1;

        float force = this.rb.mass * PlayerStats.GetStat(EStat.JumpHeight) * (this.isUnderwater ? 1.4f : 1f);
        if (this.onLadder)
        {
            this.rb.AddForce(this.ladderNormal * force * 2f, ForceMode.Impulse);
            this.onLadder = false;
        }
        else if (this.onRamp && !this.IsGrinding())
        {
            if (force > 0f)
            {
                this.rb.AddForce(Vector3.up * force * 1.5f, ForceMode.Impulse);
                float along = Vector3.Dot(Vector3.Cross(Vector3.right, this.normalVector).normalized, this.rb.velocity.normalized);
                if (along > 0f) this.rb.AddForce(Vector3.up * force * 0.25f, ForceMode.Impulse);
                else if (along < 0f) this.rb.AddForce(this.normalVector * force * 0.5f, ForceMode.Impulse);
            }
        }
        else
        {
            if (this.rail != null) this.StopRail();
            Vector3 v = this.rb.velocity;
            if (v.y < 0f) this.rb.velocity = new Vector3(v.x, 0f, v.z);
            this.rb.AddForce(Vector3.up * force * 1.5f, ForceMode.Impulse);
            this.rb.AddForce(this.normalVector * force * 0.5f, ForceMode.Impulse);
        }
        if (this.climbCancel < this.climbCancelTicks)
        {
            this.StopWallClimbing();
            this.rb.AddForce(this.__field_wallNormal * force * 1.5f, ForceMode.Impulse);
        }

        // two characters steer in the air: jumping against the current velocity turns it around
        if (this.currentCharacter == ECharacter.Monke || this.currentCharacter == ECharacter.Ninja)
        {
            Vector2 rel = this.VelRelativeToLook();
            if (this.IsHoldingAgainstHorizontalVel(rel) || this.IsHoldingAgainstVerticalVel(rel)) this.rb.velocity = this.GetWishDir() * this.rb.velocity.magnitude;
            else if (this.currentCharacter == ECharacter.Monke)
            {
                float over = Mathf.Max(0f, this.GetSpeedHorizontal() - this.movementValues.GetMaxSpeed());
                Vector3 wish = this.GetWishDir(); wish.y = 0f;
                this.rb.velocity += wish.normalized * Mathf.Max(5f, 10f - over);
            }
        }
        this.jumpedTime = MyTime.time;
        PlayerMovement.A_Jumped?.Invoke(this);
    }
    // RVA: 0x33D2F0 VA: 0x18033D2F0
    public float GetJumpForce()
    {
        bool flag1 = this.isUnderwater;
        float real1 = !flag1 ? 1.0f : 1.4f;
        float real2 = PlayerStats.GetStat(EStat.JumpHeight);
        if (this.rb == null)
        {
            throw new NullReferenceException();
        }
        float real3 = this.rb.mass;
        return real3 * real2 * real1;
    }
    // RVA: 0x33C5E0 VA: 0x18033C5E0
    public void CounterMovement(float x, float y, Vector2 mag)
    {
        bool idleX = Mathf.Abs(x) < 0.05f, idleY = Mathf.Abs(y) < 0.05f;
        if (idleX && idleY && this.GetSpeed() < 1f && this.grounded && !this.jumping && !this.pushed && this.resetJumpCounter > 2 && this.HasFooting())
        {
            if (!this.rb.isKinematic) this.rb.velocity = Vector3.zero;
            this.groundCancel = 0;
            if (!this.rb.isKinematic) this.SetKinematic(true);
            return;
        }
        if (this.rb.isKinematic) this.rb.useGravity = true;
        if (!this.grounded || !this.readyToJump || this.pushed) return;
        this.counterMovement = this.movementValues.GetCounterMovementMultiplier(this.surface) * this.defaultCounterMovement;
        float step = this.currentMoveSpeed * 0.02f;
        if (this.__field_crouchState == CrouchState.Sliding) { this.rb.AddForce(-this.rb.velocity.normalized * step * this.slideCounterMovement); return; }
        if (this.justLandedCounter <= 2) return;

        float speed = this.GetSpeedHorizontal();
        if (speed > this.currentMaxSpeed)
        {
            this.slowDownSpeed = this.pushMultiplier >= 1f ? 0.1f : 0.01f;
            float slow = Mathf.Clamp((speed - this.currentMaxSpeed) / Time.fixedDeltaTime * this.rb.mass, 0f, this.slowDownSpeed * this.currentMoveSpeed);
            slow *= PlayerMovementValues.GetSlowdownMultiplier(this.surface, this.currentCharacter);
            Vector3 n = this.rb.velocity.normalized;
            this.rb.AddForce(new Vector3(-n.x * slow, 0f, -n.z * slow));
        }
        Vector3 right = this.orientation.right, forward = this.orientation.forward;
        if (Mathf.Abs(mag.x) > this.threshold && idleX && this.readyToCounterX > 1) this.rb.AddForce(right * step * -mag.x * this.counterMovement);
        if (Mathf.Abs(mag.y) > this.threshold && idleY && this.readyToCounterY > 1) this.rb.AddForce(forward * step * -mag.y * this.counterMovement);
        if (this.IsHoldingAgainstHorizontalVel(mag)) this.rb.AddForce(right * step * -mag.x * this.counterMovement * 2f);
        if (this.IsHoldingAgainstVerticalVel(mag)) this.rb.AddForce(forward * step * -mag.y * this.counterMovement * 2f);
        this.readyToCounterX = idleX ? this.readyToCounterX + 1 : 0;
        this.readyToCounterY = idleY ? this.readyToCounterY + 1 : 0;
    }
    // RVA: 0x33E2E0 VA: 0x18033E2E0
    public bool IsHoldingAgainstHorizontalVel(Vector2 vel) => (vel.x < -this.threshold && this.x > 0f) || (vel.x > this.threshold && this.x < 0f);
    // RVA: 0x33E320 VA: 0x18033E320
    public bool IsHoldingAgainstVerticalVel(Vector2 vel) => (vel.y < -this.threshold && this.y > 0f) || (vel.y > this.threshold && this.y < 0f);
    // RVA: 0x33E1F0 VA: 0x18033E1F0
    public bool IsFloor(Vector3 v)
    {
        unsafe
        {
            float real1 = v.z;
            var obj3 = v.x;
            Vector3 vector31 = Vector3.up;
            float real2 = vector31.z;
            float real3 = v.x;
            float real4 = v.y;
            float real5 = Vector3.up.x;
            float real6 = Vector3.up.y;
            float real7 = v.x;
            float real8 = v.y;
            Vector3 vector32 = Vector3.up;
            float real9 = Vector3.Angle(new Vector3 { x = real5, y = real6, z = real2 }, new Vector3 { x = real3, y = real4, z = real1 });
            return (this.maxSlopeAngle > real9) == true;
        }
    }
    // RVA: 0x33E480 VA: 0x18033E480
    public bool IsSlideable(Vector3 v)
    {
        unsafe
        {
            float real1 = v.z;
            var obj3 = v.x;
            Vector3 vector31 = Vector3.up;
            float real2 = vector31.z;
            float real3 = v.x;
            float real4 = v.y;
            float real5 = Vector3.up.x;
            float real6 = Vector3.up.y;
            float real7 = v.x;
            float real8 = v.y;
            Vector3 vector32 = Vector3.up;
            float real9 = Vector3.Angle(new Vector3 { x = real5, y = real6, z = real2 }, new Vector3 { x = real3, y = real4, z = real1 });
            return (real9 > this.slideAngle) == true;
        }
    }
    // RVA: 0x33E5B0 VA: 0x18033E5B0
    public bool IsSurf(Vector3 v)
    {
        unsafe
        {
            float real1 = v.z;
            var obj3 = v.x;
            Vector3 vector31 = Vector3.up;
            float real2 = vector31.z;
            float real3 = v.x;
            float real4 = v.y;
            float real5 = Vector3.up.x;
            float real6 = Vector3.up.y;
            float real7 = v.x;
            float real8 = v.y;
            Vector3 vector32 = Vector3.up;
            float real9 = Vector3.Angle(new Vector3 { x = real5, y = real6, z = real2 }, new Vector3 { x = real3, y = real4, z = real1 });
            if ((89.0f > real9) == true)
            {
                return (real9 > this.maxSlopeAngle) == true;
            }
            return false;
        }
    }
    // RVA: 0x33E890 VA: 0x18033E890
    public bool IsWall(Vector3 v) => Mathf.Abs(90f - Vector3.Angle(Vector3.up, v)) < 0.1f;
    // RVA: 0x33E410 VA: 0x18033E410
    public bool IsRoof(Vector3 v)
    {
        float real1 = v.y;
        RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
        return (0.075f > (global::WebPort.Raw.Abs(real1 - -1.0f))) == true;
    }
    // RVA: 0x343D50 VA: 0x180343D50
    public void UpdateCollisionChecks()
    {
        if (!(this.cancellingGrounded))
        {
            this.cancellingGrounded = true;
        }
        else
        {
            int num1 = this.groundCancel;
            this.groundCancel = num1 + 1;
            if (!(num1 + 1 <= this.surfaceDelay))
            {
                this.StopGrounded();
            }
        }
        int num2 = this.climbCancelTicks;
        if (!(this.climbCancel >= num2))
        {
            this.climbCancel += 1;
        }
        if (!this.cancellingSurf)
        {
            this.cancellingSurf = true;
            this.surfCancel = 1;
            return;
        }
        int num3 = this.surfCancel;
        this.surfCancel = num3 + 1;
        if (num3 + 1 <= this.surfaceDelay)
        {
            return;
        }
        this.surfing = false;
    }
    // RVA: 0x343410 VA: 0x180343410
    public void StopGrounded()
    {
        unsafe
        {
            if (this.grounded)
            {
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real1 = MyTime.time;
                this.leftGroundAtTime = real1;
            }
            this.grounded = false;
            this.groundedObject = null;
            Action<bool> action11 = PlayerMovement.A_Grounded;
            if (action11 == null)
            {
                return;
            }
            action11.Invoke(false);
            return;
        }
    }
    // RVA: 0x3437F0 VA: 0x1803437F0
    public void StopSurf()
    {
        this.surfing = false;
    }
    // RVA: 0x33D960 VA: 0x18033D960
    public Vector3 GetVelocity()
    {
        if (this.rb == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = this.rb.velocity;
        return vector31;
    }
    // RVA: 0x33D1A0 VA: 0x18033D1A0
    public float GetAverageVelocity()
    {
        return this.avgVelocity;
    }
    // RVA: 0x33D840 VA: 0x18033D840
    public float GetSpeedHorizontal()
    {
        if (this.rb != null)
        {
            Vector3 vector31 = this.rb.velocity;
            if (this.rb == null)
            {
                float real1 = vector31.z;
                float real2 = vector31.y;
                float real3 = vector31.x;
            }
            else
            {
                float real4 = vector31.z;
                float real5 = vector31.y;
                float real6 = vector31.x;
                vector31 = this.rb.velocity;
                float real7 = vector31.z;
                float real8 = vector31.y;
                float real9 = vector31.x;
                RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
                double real10 = (double)(real7 * real7 + real6 * real6);
                if ((0f > real10) == true)
                {
                    return (float)(Math.Sqrt(real10));
                }
                return (float)(Math.Sqrt(real10));
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x33D910 VA: 0x18033D910
    public float GetSpeed() => this.rb.velocity.magnitude;
    // RVA: 0x33D1B0 VA: 0x18033D1B0
    public float GetFallSpeed()
    {
        return this.fallSpeed;
    }
    // RVA: 0x33D4D0 VA: 0x18033D4D0
    public Collider GetPlayerCollider()
    {
        return this.playerCollider;
    }
    // RVA: 0x33D4B0 VA: 0x18033D4B0
    public Transform GetPlayerCamTransform()
    {
        if (this.playerCam == null)
        {
            throw new NullReferenceException();
        }
        return this.playerCam.transform; /* tail */
    }
    // RVA: 0x33D830 VA: 0x18033D830
    public Rigidbody GetRb()
    {
        return this.rb;
    }
    // RVA: 0x343370 VA: 0x180343370
    public void StopFallVelocity()
    {
        if (this.rb != null)
        {
            float real3;
            float real4;
            float real5;
            Vector3 vector31 = this.rb.velocity;
            if ((0f > vector31.y) == false)
            {
                float real1 = vector31.z;
                var obj4 = vector31.y;
                float real2 = vector31.x;
                return;
            }
            if (this.rb == null)
            {
                real3 = vector31.z;
                real4 = vector31.y;
                real5 = vector31.x;
            }
            else
            {
                float real6 = vector31.z;
                float real7 = vector31.y;
                float real8 = vector31.x;
                Rigidbody rigidbody1 = this.rb;
                vector31 = rigidbody1.velocity;
                if (this.rb == null)
                {
                    real3 = vector31.z;
                    real4 = vector31.y;
                    real5 = vector31.x;
                }
                else
                {
                    float real9 = vector31.x;
                    float real10 = vector31.z;
                    float real11 = vector31.x;
                    Vector3 vector32 = this.rb.velocity;
                    float real12 = vector32.z;
                    float real13 = vector32.x;
                    float real14 = vector32.y;
                    float real15 = vector32.z;
                    rigidbody1.velocity = new Vector3 { x = real11, y = 0.0f, z = real15 };
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x33D660 VA: 0x18033D660
    public Vector3 GetRbFeetPosition()
    {
        Vector3 __ret = default;
        float real4;
        float real5;
        float real6;
        if (this.rb != null)
        {
            goto L_18033d770;
        }
        Rigidbody rigidbody1 = this.rb;
        L_18033d76f:
        throw new NullReferenceException();
        L_18033d770:
        Vector3 vector31 = this.rb.position;
        float real1 = vector31.x;
        float real2 = vector31.y;
        float real3 = vector31.z;
        GameObject gameObject1 = this.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        if (gameObject1.activeInHierarchy)
        {
            real4 = real1;
            real5 = real2;
            real6 = real3;
        }
        else
        {
            Transform transform1 = this.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            vector31 = transform1.position;
            float real7 = vector31.z;
            float real8 = vector31.y;
            float real9 = vector31.x;
            real4 = vector31.x;
            real5 = vector31.y;
            real6 = vector31.z;
        }
        float real12;
        if (this.__field_crouchState == PlayerMovement.CrouchState.None)
        {
            float real10 = real4 - this.standingFeetOffset.x;
            __ret.x = real10;
            float real11 = real5 - this.standingFeetOffset.y;
            __ret.y = real11;
            real12 = real6 - this.standingFeetOffset.z;
        }
        else
        {
            float real13 = real4 - this.crouchingFeetOffset.x;
            __ret.x = real13;
            float real14 = real5 - this.crouchingFeetOffset.y;
            __ret.y = real14;
            real12 = real6 - this.crouchingFeetOffset.z;
        }
        __ret.z = real12;
        return __ret;
    }
    // RVA: 0x33D780 VA: 0x18033D780
    public Vector3 GetRbHeadPosition() => this.rb.position + (this.__field_crouchState == CrouchState.None ? this.headHeight : this.crouchHeadHeight);
    // RVA: 0x33CE90 VA: 0x18033CE90
    public Vector3 FeetPositionToRb(Vector3 feetPos, bool wasCrouching = false)
    {
        Vector3 __ret = default;
        float real1 = this.feetHeight.x + feetPos.x;
        float real2 = feetPos.x;
        __ret.x = real1;
        float real3 = this.feetHeight.y + feetPos.y;
        float real4 = feetPos.y;
        __ret.y = real3;
        float real5 = this.feetHeight.z + feetPos.z;
        float real6 = feetPos.z;
        __ret.z = real5;
        return __ret;
    }
    // RVA: 0x33B760 VA: 0x18033B760
    public bool CanFloat()
    {
        float real1;
        float real2;
        float real3;
        if (this.IsTouchingGround())
        {
            return false;
        }
        if (this.rb == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = this.rb.velocity;
        if ((-0.5f > vector31.y) == false)
        {
            real1 = vector31.z;
            real2 = vector31.y;
            real3 = vector31.x;
            return false;
        }
        if (this.resetJumpCounter < 4)
        {
            real1 = vector31.z;
            real2 = vector31.y;
            real3 = vector31.x;
            return false;
        }
        bool flag2 = this.jumping;
        return !flag2;
    }
    // RVA: 0x33D1C0 VA: 0x18033D1C0
    public float GetFeetOffset()
    {
        return this.feetHeight.y;
    }
    // RVA: 0x33D3E0 VA: 0x18033D3E0
    public EMovementState GetMovementState()
    {
        bool flag1 = this.grounded;
        PlayerMovement.CrouchState crouchState1 = this.__field_crouchState;
        if (!flag1)
        {
            if (crouchState1 == PlayerMovement.CrouchState.Crouching)
            {
                return unchecked((EMovementState)(20));
            }
            return unchecked((EMovementState)(((this.__field_crouchState != PlayerMovement.CrouchState.Sliding) ? 16 : 24)));
        }
        if (crouchState1 != PlayerMovement.CrouchState.Crouching)
        {
            if (crouchState1 != PlayerMovement.CrouchState.Sliding)
            {
                float real1 = this.inputState.moveHorizontal;
                if (float.IsNaN(real1))
                {
                    return unchecked((EMovementState)(2));
                }
                if (!(this.inputState.moveHorizontal == 0f || float.IsNaN(this.inputState.moveHorizontal)))
                {
                    return unchecked((EMovementState)(2));
                }
                float real2 = this.inputState.moveVertical;
                if (float.IsNaN(real2))
                {
                    return unchecked((EMovementState)(2));
                }
                if (!(this.inputState.moveVertical == 0f || float.IsNaN(this.inputState.moveVertical)))
                {
                    return unchecked((EMovementState)(2));
                }
                float real3 = this.GetSpeedHorizontal();
                return unchecked((EMovementState)(((3.0f > real3) == false ? 1 : 0) + 1));
            }
            return unchecked((EMovementState)(8));
        }
        return unchecked((EMovementState)(4));
    }
    // RVA: 0x33D4E0 VA: 0x18033D4E0
    public float GetPlayerRadius()
    {
        return this.__field_playerRadius;
    }
    // RVA: 0x33D490 VA: 0x18033D490
    public Vector3 GetNormal()
    {
        Vector3 __ret = default;
        float real1 = this.normalVector.x;
        float real2 = this.normalVector.y;
        __ret.x = real1;
        __ret.y = real2;
        float real3 = this.normalVector.z;
        __ret.z = real3;
        return __ret;
    }
    // RVA: 0x33E370 VA: 0x18033E370
    public bool IsHoldingMovement()
    {
        float real1;
        if (float.IsNaN(this.x))
        {
            real1 = this.x;
            return true;
        }
        if (!(this.x == 0f || float.IsNaN(this.x)))
        {
            real1 = this.x;
            return true;
        }
        if (float.IsNaN(this.y))
        {
            real1 = this.y;
            return true;
        }
        if (!(this.y == 0f || float.IsNaN(this.y)))
        {
            real1 = this.y;
            return true;
        }
        return false;
    }
    // RVA: 0x343B90 VA: 0x180343B90
    public void TouchingTornado()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        this.lastTouchedTornadoTime = MyTime.time;
        this.__field_isTouchingTornado = true;
    }
    // RVA: 0x344970 VA: 0x180344970
    public PlayerMovement() : base()
    {
        this.counterMovement = 0.25f;
        this.defaultCounterMovement = 0.25f;
        this.threshold = 0.01f;
        this.slowDownSpeed = 0.01f;
        this.pushMultiplier = 1.0f;
        this.pushResetSpeed = 1.0f;
        this.resetPushCounterValue = 25.0f;
        this.maxSlopeAngle = 45.0f;
        this.slideAngle = 30.0f;
        this.minBreakFallAngle = 12.0f;
        this.maxBreakFallAngle = 85.0f;
        this.surfaceDelay = 5;
        this.ladderSpeed = 11.0f;
        this.ladderRefreshTime = 0.1f;
        this.slideCounterMovement = 0.1f;
        this.slideThresholdSpeed = 8.0f;
        this.readyToCrouch = true;
        this.readyToSlide = true;
        this.readyToJump = true;
        this.aerialJumps = 1;
        this.ladderRefreshCountMax = 5;
        this.resetJumpCounter = 12;
        this.jumpCounterResetTime = 12;
        this.crouchCooldownCounterMax = 20;
        this.slideCooldownCounterMax = 25;
        this.justLandedCounterMax = 15;
        this.justUncrouchedCounterMax = 5;
        this.railLerpTime = 0.15f;
        this.minWallClimbSpeed = 10.0f;
        this.wallClimbCooldown = 0.4f;
        this.wallrunAttachAngle = 60.0f;
        this.unstuckForce = 2000.0f;
        this.stuckTimerMax = 1.0f;
        this.jumpAnimationCooldownSlide = 0.4f;
        this.landingJumpCooldownPegeMode = 0.15f;
        this.climbCancelTicks = 5;
        {} return;
    }

    public enum CrouchState
    {
        None = 0,
        Crouching = 1,
        Sliding = 2,
    }
}
