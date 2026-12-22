using System.Text;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5287

using Rewired;
using Rewired.Components;
using Rewired.UI;
using Rewired.Utils;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Rewired.Integration.UnityUI
{

    public sealed partial class RewiredStandaloneInputModule : RewiredPointerInputModule
    {
        public const string DEFAULT_ACTION_MOVE_HORIZONTAL = "UIHorizontal";
        public const string DEFAULT_ACTION_MOVE_VERTICAL = "UIVertical";
        public const string DEFAULT_ACTION_SUBMIT = "UISubmit";
        public const string DEFAULT_ACTION_CANCEL = "UICancel";
        public InputManager_Base rewiredInputManager; // 0x80
        public bool useAllRewiredGamePlayers; // 0x88
        public bool useRewiredSystemPlayer; // 0x89
        public int[] rewiredPlayerIds; // 0x90
        public bool usePlayingPlayersOnly; // 0x98
        public List<Rewired.Components.PlayerMouse> playerMice; // 0xa0
        public bool moveOneElementPerAxisPress; // 0xa8
        public bool setActionsById; // 0xa9
        public int horizontalActionId; // 0xac
        public int verticalActionId; // 0xb0
        public int submitActionId; // 0xb4
        public int cancelActionId; // 0xb8
        public string m_HorizontalAxis; // 0xc0
        public string m_VerticalAxis; // 0xc8
        public string m_SubmitButton; // 0xd0
        public string m_CancelButton; // 0xd8
        public float m_InputActionsPerSecond; // 0xe0
        public float m_RepeatDelay; // 0xe4
        public bool m_allowMouseInput; // 0xe8
        public bool m_allowMouseInputIfTouchSupported; // 0xe9
        public bool m_allowTouchInput; // 0xea
        public bool m_deselectIfBackgroundClicked; // 0xeb
        public bool m_deselectBeforeSelecting; // 0xec
        public bool m_ForceModuleActive; // 0xed
        [global::System.NonSerialized] public int[] playerIds; // 0xf0
        [global::System.NonSerialized] public bool recompiling; // 0xf8
        [global::System.NonSerialized] public bool isTouchSupported; // 0xf9
        [global::System.NonSerialized] public double m_PrevActionTime; // 0x100
        [global::System.NonSerialized] public Vector2 m_LastMoveVector; // 0x108
        [global::System.NonSerialized] public int m_ConsecutiveMoveCount; // 0x110
        [global::System.NonSerialized] public bool m_HasFocus; // 0x114
        public InputManager_Base RewiredInputManager
        {
            // RVA: 0x3AE370 VA: 0x1803AE370
            get
            {
                return this.rewiredInputManager;
            }
            // RVA: 0x3AE980 VA: 0x1803AE980
            set
            {
                this.rewiredInputManager = value;
            }
        }
        public bool UseAllRewiredGamePlayers
        {
            // RVA: 0x3AE420 VA: 0x1803AE420
            get
            {
                return this.useAllRewiredGamePlayers;
            }
            // RVA: 0x3AEBB0 VA: 0x1803AEBB0
            set
            {
                bool flag1 = this.useAllRewiredGamePlayers;
                this.useAllRewiredGamePlayers = value;
                if (value == flag1)
                {
                    return;
                }
                this.SetupRewiredVars(); return;
            }
        }
        public bool UseRewiredSystemPlayer
        {
            // RVA: 0x3AE440 VA: 0x1803AE440
            get
            {
                return this.useRewiredSystemPlayer;
            }
            // RVA: 0x3AEBE0 VA: 0x1803AEBE0
            set
            {
                bool flag1 = this.useRewiredSystemPlayer;
                this.useRewiredSystemPlayer = value;
                if (value == flag1)
                {
                    return;
                }
                this.SetupRewiredVars(); return;
            }
        }
        public int[] RewiredPlayerIds
        {
            // RVA: 0x3AE380 VA: 0x1803AE380
            get
{ global::WebPort.NotPorted.Hit("Rewired.Integration.UnityUI.RewiredStandaloneInputModule.get_RewiredPlayerIds"); return default; }
            // RVA: 0x3AE990 VA: 0x1803AE990
            set
{ global::WebPort.NotPorted.Hit("Rewired.Integration.UnityUI.RewiredStandaloneInputModule.set_RewiredPlayerIds"); }
        }
        public bool UsePlayingPlayersOnly
        {
            // RVA: 0x3AE430 VA: 0x1803AE430
            get
            {
                return this.usePlayingPlayersOnly;
            }
            // RVA: 0x3AEBD0 VA: 0x1803AEBD0
            set
            {
                this.usePlayingPlayersOnly = value;
            }
        }
        public List<Rewired.Components.PlayerMouse> PlayerMice
        {
            // RVA: 0x3AE300 VA: 0x1803AE300
            get
            {
                List<Rewired.Components.PlayerMouse> list11 = this.playerMice;
                List<Rewired.Components.PlayerMouse> list12 = new List<Rewired.Components.PlayerMouse>(list11);
                return list12;
            }
            // RVA: 0x3AE8D0 VA: 0x1803AE8D0
            set
{ global::WebPort.NotPorted.Hit("Rewired.Integration.UnityUI.RewiredStandaloneInputModule.set_PlayerMice"); }
        }
        public bool MoveOneElementPerAxisPress
        {
            // RVA: 0x3AE2F0 VA: 0x1803AE2F0
            get
            {
                return this.moveOneElementPerAxisPress;
            }
            // RVA: 0x3AE8C0 VA: 0x1803AE8C0
            set
            {
                this.moveOneElementPerAxisPress = value;
            }
        }
        public bool allowMouseInput
        {
            // RVA: 0x3AE480 VA: 0x1803AE480
            get
            {
                return this.m_allowMouseInput;
            }
            // RVA: 0x3AED60 VA: 0x1803AED60
            set
            {
                this.m_allowMouseInput = value;
            }
        }
        public bool allowMouseInputIfTouchSupported
        {
            // RVA: 0x3AE470 VA: 0x1803AE470
            get
            {
                return this.m_allowMouseInputIfTouchSupported;
            }
            // RVA: 0x3AED50 VA: 0x1803AED50
            set
            {
                this.m_allowMouseInputIfTouchSupported = value;
            }
        }
        public bool allowTouchInput
        {
            // RVA: 0x3AE490 VA: 0x1803AE490
            get
            {
                return this.m_allowTouchInput;
            }
            // RVA: 0x3AED70 VA: 0x1803AED70
            set
            {
                this.m_allowTouchInput = value;
            }
        }
        public bool deselectIfBackgroundClicked
        {
            // RVA: 0x3AE4C0 VA: 0x1803AE4C0
            get
            {
                return this.m_deselectIfBackgroundClicked;
            }
            // RVA: 0x3AEE90 VA: 0x1803AEE90
            set
            {
                this.m_deselectIfBackgroundClicked = value;
            }
        }
        public bool deselectBeforeSelecting
        {
            // RVA: 0x3AE4B0 VA: 0x1803AE4B0
            get
            {
                return this.m_deselectBeforeSelecting;
            }
            // RVA: 0x3AEE80 VA: 0x1803AEE80
            set
            {
                this.m_deselectBeforeSelecting = value;
            }
        }
        public bool SetActionsById
        {
            // RVA: 0x3AE400 VA: 0x1803AE400
            get
            {
                return this.setActionsById;
            }
            // RVA: 0x3AEA50 VA: 0x1803AEA50
            set
            {
                if (this.setActionsById == value)
                {
                    return;
                }
                this.setActionsById = value;
                this.SetupRewiredVars(); return;
            }
        }
        public int HorizontalActionId
        {
            // RVA: 0x3AE2E0 VA: 0x1803AE2E0
            get
            {
                return this.horizontalActionId;
            }
            // RVA: 0x3AE780 VA: 0x1803AE780
            set
{ global::WebPort.NotPorted.Hit("Rewired.Integration.UnityUI.RewiredStandaloneInputModule.set_HorizontalActionId"); }
        }
        public int VerticalActionId
        {
            // RVA: 0x3AE450 VA: 0x1803AE450
            get
            {
                return this.verticalActionId;
            }
            // RVA: 0x3AEC00 VA: 0x1803AEC00
            set
{ global::WebPort.NotPorted.Hit("Rewired.Integration.UnityUI.RewiredStandaloneInputModule.set_VerticalActionId"); }
        }
        public int SubmitActionId
        {
            // RVA: 0x3AE410 VA: 0x1803AE410
            get
            {
                return this.submitActionId;
            }
            // RVA: 0x3AEA70 VA: 0x1803AEA70
            set
{ global::WebPort.NotPorted.Hit("Rewired.Integration.UnityUI.RewiredStandaloneInputModule.set_SubmitActionId"); }
        }
        public int CancelActionId
        {
            // RVA: 0x3AE2D0 VA: 0x1803AE2D0
            get
            {
                return this.cancelActionId;
            }
            // RVA: 0x3AE640 VA: 0x1803AE640
            set
{ global::WebPort.NotPorted.Hit("Rewired.Integration.UnityUI.RewiredStandaloneInputModule.set_CancelActionId"); }
        }
        public override bool isMouseSupported
        {
            // RVA: 0x3AE4F0 VA: 0x1803AE4F0
            get
{ global::WebPort.NotPorted.Hit("Rewired.Integration.UnityUI.RewiredStandaloneInputModule.get_isMouseSupported"); return default; }
        }
        public bool isTouchAllowed
        {
            // RVA: 0x3AE490 VA: 0x1803AE490
            get
            {
                return this.m_allowTouchInput;
            }
        }
        public bool allowActivationOnMobileDevice
        {
            // RVA: 0x3AE460 VA: 0x1803AE460
            get
            {
                return this.m_ForceModuleActive;
            }
            // RVA: 0x3AED40 VA: 0x1803AED40
            set
            {
                this.m_ForceModuleActive = value;
            }
        }
        public bool forceModuleActive
        {
            // RVA: 0x3AE460 VA: 0x1803AE460
            get
            {
                return this.m_ForceModuleActive;
            }
            // RVA: 0x3AED40 VA: 0x1803AED40
            set
            {
                this.m_ForceModuleActive = value;
            }
        }
        public float inputActionsPerSecond
        {
            // RVA: 0x3AE4E0 VA: 0x1803AE4E0
            get
            {
                return this.m_InputActionsPerSecond;
            }
            // RVA: 0x3AEFA0 VA: 0x1803AEFA0
            set
            {
                this.m_InputActionsPerSecond = value;
            }
        }
        public float repeatDelay
        {
            // RVA: 0x3AE610 VA: 0x1803AE610
            get
            {
                return this.m_RepeatDelay;
            }
            // RVA: 0x3AEFB0 VA: 0x1803AEFB0
            set
            {
                this.m_RepeatDelay = value;
            }
        }
        public string horizontalAxis
        {
            // RVA: 0x3AE4D0 VA: 0x1803AE4D0
            get
            {
                return this.m_HorizontalAxis;
            }
            // RVA: 0x3AEEA0 VA: 0x1803AEEA0
            set
            {
                if (this.m_HorizontalAxis == value)
                {
                    return;
                }
                this.m_HorizontalAxis = value;
                RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                if (!ReInput.isReady)
                {
                    return;
                }
                ReInput.MappingHelper mappingHelper1 = ReInput.mapping;
                if (mappingHelper1 == null)
                {
                    throw new NullReferenceException();
                }
                int num1 = mappingHelper1.GetActionId(value);
                this.horizontalActionId = num1;
            }
        }
        public string verticalAxis
        {
            // RVA: 0x3AE630 VA: 0x1803AE630
            get
            {
                return this.m_VerticalAxis;
            }
            // RVA: 0x3AF0C0 VA: 0x1803AF0C0
            set
            {
                if (this.m_VerticalAxis == value)
                {
                    return;
                }
                this.m_VerticalAxis = value;
                RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                if (!ReInput.isReady)
                {
                    return;
                }
                ReInput.MappingHelper mappingHelper1 = ReInput.mapping;
                if (mappingHelper1 == null)
                {
                    throw new NullReferenceException();
                }
                int num1 = mappingHelper1.GetActionId(value);
                this.verticalActionId = num1;
            }
        }
        public string submitButton
        {
            // RVA: 0x3AE620 VA: 0x1803AE620
            get
            {
                return this.m_SubmitButton;
            }
            // RVA: 0x3AEFC0 VA: 0x1803AEFC0
            set
            {
                if (this.m_SubmitButton == value)
                {
                    return;
                }
                this.m_SubmitButton = value;
                RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                if (!ReInput.isReady)
                {
                    return;
                }
                ReInput.MappingHelper mappingHelper1 = ReInput.mapping;
                if (mappingHelper1 == null)
                {
                    throw new NullReferenceException();
                }
                int num1 = mappingHelper1.GetActionId(value);
                this.submitActionId = num1;
            }
        }
        public string cancelButton
        {
            // RVA: 0x3AE4A0 VA: 0x1803AE4A0
            get
            {
                return this.m_CancelButton;
            }
            // RVA: 0x3AED80 VA: 0x1803AED80
            set
            {
                if (this.m_CancelButton == value)
                {
                    return;
                }
                this.m_CancelButton = value;
                RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                if (!ReInput.isReady)
                {
                    return;
                }
                ReInput.MappingHelper mappingHelper1 = ReInput.mapping;
                if (mappingHelper1 == null)
                {
                    throw new NullReferenceException();
                }
                int num1 = mappingHelper1.GetActionId(value);
                this.cancelActionId = num1;
            }
        }
        // RVA: 0x3AE000 VA: 0x1803AE000
        public RewiredStandaloneInputModule() : base()
        {
            this.rewiredPlayerIds = new int[1];
            this.playerMice = new List<Rewired.Components.PlayerMouse>();
            this.horizontalActionId = -1;
            this.verticalActionId = -1;
            this.submitActionId = -1;
            this.cancelActionId = -1;
            this.m_HorizontalAxis = DEFAULT_ACTION_MOVE_HORIZONTAL;
            this.m_VerticalAxis = DEFAULT_ACTION_MOVE_VERTICAL;
            this.m_SubmitButton = DEFAULT_ACTION_SUBMIT;
            this.m_CancelButton = DEFAULT_ACTION_CANCEL;
            this.m_InputActionsPerSecond = 10f;
            this.m_allowMouseInput = true;
            this.m_allowMouseInputIfTouchSupported = true;
            this.m_allowTouchInput = true;
            this.m_deselectIfBackgroundClicked = true;
            this.m_deselectBeforeSelecting = true;
            this.m_HasFocus = true;
        }
        // RVA: 0x3A9080 VA: 0x1803A9080 Slot: 4
        protected override void Awake()
        {
            base.Awake();
            this.isTouchSupported = ((ITouchInputSource)this.DefaultSource()).touchSupported;
            ReInput.InitializedEvent += new Action(this.OnRewiredInitialized);
            this.InitializeRewired();
        }
        // RVA: 0x3ADEC0 VA: 0x1803ADEC0 Slot: 24
        public override void UpdateModule()
        {
            if (this.recompiling)
            {
                RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                if (ReInput.isReady)
                {
                    this.recompiling = false;
                    this.InitializeRewired();
                }
                if (this.recompiling)
                {
                    return;
                }
            }
            RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
            if (!ReInput.isReady)
            {
                return;
            }
            if (this.m_HasFocus)
            {
                return;
            }
            this.ShouldIgnoreEventsOnNoFocus(); return;
        }
        // RVA: 0x383DB0 VA: 0x180383DB0 Slot: 25
        public override bool IsModuleSupported()
        {
            return true;
        }
        // RVA: 0x3AD630 VA: 0x1803AD630 Slot: 21
        public override bool ShouldActivateModule()
        {
            if (!base.ShouldActivateModule() || this.recompiling || !ReInput.isReady) return false;
            bool active = this.m_ForceModuleActive;
            for (int i = 0; i < this.playerIds.Length; i++)
            {
                Player player = ReInput.players.GetPlayer(this.playerIds[i]);
                if (player == null || (this.usePlayingPlayersOnly && !player.isPlaying)) continue;
                active |= this.GetButtonDown(player, this.submitActionId);
                active |= this.GetButtonDown(player, this.cancelActionId);
                if (this.moveOneElementPerAxisPress)
                {
                    active |= this.GetButtonDown(player, this.horizontalActionId) || this.GetNegativeButtonDown(player, this.horizontalActionId);
                    active |= this.GetButtonDown(player, this.verticalActionId) || this.GetNegativeButtonDown(player, this.verticalActionId);
                }
                else
                {
                    active |= !Mathf.Approximately(this.GetAxis(player, this.horizontalActionId), 0f);
                    active |= !Mathf.Approximately(this.GetAxis(player, this.verticalActionId), 0f);
                }
            }
            if (this.MouseSupported())
            {
                active |= this.DidAnyMouseMove();
                active |= this.GetMouseButtonDownOnAnyMouse(0);
            }
            if (this.m_allowTouchInput)
            {
                ITouchInputSource touches = this.DefaultSource();
                for (int i = 0; i < touches.touchCount; i++)
                {
                    TouchPhase phase = touches.GetTouch(i).phase;
                    active |= phase == TouchPhase.Began || phase == TouchPhase.Moved || phase == TouchPhase.Stationary;
                }
            }
            return active;
        }
        // RVA: 0x3A8FA0 VA: 0x1803A8FA0 Slot: 23
        public override void ActivateModule()
        {
            if (!this.m_HasFocus && this.ShouldIgnoreEventsOnNoFocus()) return;
            base.ActivateModule();
            GameObject go = this.eventSystem.currentSelectedGameObject;
            if (go == null) go = this.eventSystem.firstSelectedGameObject;
            this.eventSystem.SetSelectedGameObject(go, this.GetBaseEventData());
        }
        // RVA: 0x3A9440 VA: 0x1803A9440 Slot: 22
        public override void DeactivateModule()
        {
            base.DeactivateModule() /* shared implementation */;
            this.ClearSelection(); return;
        }
        // RVA: 0x3AC000 VA: 0x1803AC000 Slot: 17
        public override void Process()
        {
            if (!ReInput.isReady) return;
            if (!this.m_HasFocus && this.ShouldIgnoreEventsOnNoFocus()) return;
            if (!this.enabled || !this.gameObject.activeInHierarchy) return;
            bool used = this.SendUpdateEventToSelectedObject();
            if (this.eventSystem.sendNavigationEvents)
            {
                if (!used) used |= this.SendMoveEventToSelectedObject();
                if (!used) this.SendSubmitEventToSelectedObject();
            }
            if (!this.ProcessTouchEvents() && this.MouseSupported()) this.ProcessMouseEvents();
        }
        // RVA: 0x3AAEF0 VA: 0x1803AAEF0
        public bool ProcessTouchEvents()
        {
            if (!this.m_allowTouchInput) return false;
            ITouchInputSource source = this.DefaultSource();
            for (int i = 0; i < source.touchCount; i++)
            {
                Touch touch = source.GetTouch(i);
                if (touch.type == TouchType.Indirect) continue;
                bool pressed, released;
                PlayerPointerEventData data = this.GetTouchPointerEventData(0, 0, touch, out pressed, out released);
                this.ProcessTouchPress(data, pressed, released);
                if (!released)
                {
                    this.ProcessMove(data);
                    this.ProcessDrag(data);
                }
                else this.RemovePointerData(data);
            }
            return source.touchCount > 0;
        }
        // RVA: 0x3AB870 VA: 0x1803AB870
        public void ProcessTouchPress(PointerEventData pointerEvent, bool pressed, bool released)
        {
            GameObject over = pointerEvent.pointerCurrentRaycast.gameObject;
            if (pressed)
            {
                StartPressState(pointerEvent);
                this.HandleMouseTouchDeselectionOnSelectionChanged(over, pointerEvent);
                if (pointerEvent.pointerEnter != over)
                {
                    this.HandlePointerExitAndEnter(pointerEvent, over);
                    pointerEvent.pointerEnter = over;
                }
                this.BeginPress(pointerEvent, over);
            }
            if (released)
            {
                EndPress(pointerEvent, over);
                ExecuteEvents.ExecuteHierarchy<IPointerExitHandler>(pointerEvent.pointerEnter, pointerEvent, ExecuteEvents.pointerExitHandler);
                pointerEvent.pointerEnter = null;
            }
        }
        // RVA: 0x3AC730 VA: 0x1803AC730
        public bool SendSubmitEventToSelectedObject()
        {
            if (this.eventSystem.currentSelectedGameObject == null || this.recompiling) return false;
            BaseEventData data = this.GetBaseEventData();
            for (int i = 0; i < this.playerIds.Length; i++)
            {
                Player player = ReInput.players.GetPlayer(this.playerIds[i]);
                if (player == null || (this.usePlayingPlayersOnly && !player.isPlaying)) continue;
                if (this.GetButtonDown(player, this.submitActionId))
                {
                    ExecuteEvents.Execute<ISubmitHandler>(this.eventSystem.currentSelectedGameObject, data, ExecuteEvents.submitHandler);
                    break;
                }
                if (this.GetButtonDown(player, this.cancelActionId))
                {
                    ExecuteEvents.Execute<ICancelHandler>(this.eventSystem.currentSelectedGameObject, data, ExecuteEvents.cancelHandler);
                    break;
                }
            }
            return data.used;
        }
        // RVA: 0x3A98B0 VA: 0x1803A98B0
        public Vector2 GetRawMoveVector()
        {
            Vector2 move = Vector2.zero;
            if (this.recompiling) return move;
            for (int i = 0; i < this.playerIds.Length; i++)
            {
                Player player = ReInput.players.GetPlayer(this.playerIds[i]);
                if (player == null || (this.usePlayingPlayersOnly && !player.isPlaying)) continue;
                float h = this.GetAxis(player, this.horizontalActionId);
                float v = this.GetAxis(player, this.verticalActionId);
                if (Mathf.Approximately(h, 0f)) h = 0f;
                if (Mathf.Approximately(v, 0f)) v = 0f;
                if (this.moveOneElementPerAxisPress)
                {
                    if (this.GetButtonDown(player, this.horizontalActionId) && h > 0f) move.x += 1f;
                    if (this.GetNegativeButtonDown(player, this.horizontalActionId) && h < 0f) move.x -= 1f;
                    if (this.GetButtonDown(player, this.verticalActionId) && v > 0f) move.y += 1f;
                    if (this.GetNegativeButtonDown(player, this.verticalActionId) && v < 0f) move.y -= 1f;
                }
                else
                {
                    if (this.GetButton(player, this.horizontalActionId) && h > 0f) move.x += 1f;
                    if (this.GetNegativeButton(player, this.horizontalActionId) && h < 0f) move.x -= 1f;
                    if (this.GetButton(player, this.verticalActionId) && v > 0f) move.y += 1f;
                    if (this.GetNegativeButton(player, this.verticalActionId) && v < 0f) move.y -= 1f;
                }
            }
            return move;
        }
        // RVA: 0x3AC3A0 VA: 0x1803AC3A0
        public bool SendMoveEventToSelectedObject()
        {
            if (this.recompiling) return false;
            double time = ReInput.time.unscaledTime;
            Vector2 move = this.GetRawMoveVector();
            if (Mathf.Approximately(move.x, 0f) && Mathf.Approximately(move.y, 0f))
            {
                this.m_ConsecutiveMoveCount = 0;
                return false;
            }
            bool similarDir = Vector2.Dot(move, this.m_LastMoveVector) > 0f;
            bool downH, downV;
            this.CheckButtonOrKeyMovement(out downH, out downV);
            AxisEventData axis = null;
            bool allow = downH || downV;
            if (allow)
            {
                axis = this.GetAxisEventData(move.x, move.y, 0f);
                MoveDirection dir = axis.moveDir;
                allow = ((dir == MoveDirection.Up || dir == MoveDirection.Down) && downV) || ((dir == MoveDirection.Left || dir == MoveDirection.Right) && downH);
            }
            if (!allow)
            {
                // the first repeat waits repeatDelay, later ones follow the repeat rate
                float wait = this.m_RepeatDelay > 0f && similarDir && this.m_ConsecutiveMoveCount == 1 ? this.m_RepeatDelay : 1f / this.m_InputActionsPerSecond;
                if (!(time > this.m_PrevActionTime + wait)) return false;
            }
            if (axis == null) axis = this.GetAxisEventData(move.x, move.y, 0f);
            if (axis.moveDir != MoveDirection.None)
            {
                ExecuteEvents.Execute<IMoveHandler>(this.eventSystem.currentSelectedGameObject, axis, ExecuteEvents.moveHandler);
                if (!similarDir) this.m_ConsecutiveMoveCount = 0;
                if (this.m_ConsecutiveMoveCount == 0 || !(downH || downV)) this.m_ConsecutiveMoveCount++;
                this.m_PrevActionTime = time;
                this.m_LastMoveVector = move;
            }
            else this.m_ConsecutiveMoveCount = 0;
            return axis.used;
        }
        // RVA: 0x3A9160 VA: 0x1803A9160
        public void CheckButtonOrKeyMovement(out bool downHorizontal, out bool downVertical)
        {
            downHorizontal = false;
            downVertical = false;
            if (this.playerIds != null)
            {
                goto L_1803a92f5;
            }
            var obj7 = this.playerIds;
            L_1803a92ee:
            throw new NullReferenceException();
            L_1803a92f5:
            int num1 = 0;
            while (!(num1 >= this.playerIds.Length))
            {
                object obj9;
                RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                ReInput.PlayerHelper playerHelper1 = ReInput.players;
                if (this.playerIds == null)
                {
                    throw new NullReferenceException();
                }
                if (unchecked((uint)(num1)) >= unchecked((uint)(this.playerIds.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                if (playerHelper1 == null)
                {
                    throw new NullReferenceException();
                }
                int num2 = this.playerIds[unchecked((long)(int)(num1))];
                Player player1 = playerHelper1.GetPlayer(num2);
                if (player1 != null)
                {
                    bool flag1;
                    object obj11;
                    bool flag2;
                    bool flag7;
                    object obj12;
                    bool flag8;
                    if (this.usePlayingPlayersOnly)
                    {
                        goto L_1803a92f7;
                    }
                    L_1803a9240:
                    int num3 = this.horizontalActionId;
                    if (num3 < 0)
                    {
                        flag1 = downHorizontal;
                        int num4 = this.horizontalActionId;
                        if (num4 < 0)
                        {
                            obj11 = 0;
                            flag2 = flag1;
                        }
                        else
                        {
                            bool flag3 = player1.GetNegativeButtonDown(num4);
                            obj11 = flag3;
                            flag2 = flag1;
                        }
                    }
                    else
                    {
                        bool flag4 = downHorizontal;
                        if (!(player1.GetButtonDown(num3)))
                        {
                            flag1 = flag4;
                            int num5 = this.horizontalActionId;
                            if (num5 < 0)
                            {
                                obj11 = 0;
                                flag2 = flag4;
                            }
                            else
                            {
                                bool flag6 = player1.GetNegativeButtonDown(num5);
                                obj11 = flag6;
                                flag2 = flag4;
                            }
                        }
                        else
                        {
                            obj11 = 1;
                            flag2 = flag4;
                        }
                    }
                    downHorizontal = unchecked((((byte)((flag2 ? 1 : 0) | unchecked((byte)(obj11)))) != 0));
                    int num6 = this.verticalActionId;
                    if (num6 < 0)
                    {
                        flag7 = downVertical;
                        int num7 = this.verticalActionId;
                        if (num7 < 0)
                        {
                            obj12 = 0;
                            flag8 = flag7;
                        }
                        else
                        {
                            bool flag9 = player1.GetNegativeButtonDown(num7);
                            obj12 = flag9;
                            flag8 = flag7;
                        }
                    }
                    else
                    {
                        bool flag10 = downVertical;
                        if (!(player1.GetButtonDown(num6)))
                        {
                            flag7 = flag10;
                            int num8 = this.verticalActionId;
                            if (num8 < 0)
                            {
                                obj12 = 0;
                                flag8 = flag10;
                            }
                            else
                            {
                                bool flag12 = player1.GetNegativeButtonDown(num8);
                                obj12 = flag12;
                                flag8 = flag10;
                            }
                        }
                        else
                        {
                            obj12 = 1;
                            flag8 = flag10;
                        }
                    }
                    int num9 = unchecked((byte)((flag8 ? 1 : 0) | unchecked((byte)(obj12))));
                    downVertical = ((num9) != 0);
                    goto L_1803a92f8;
                    L_1803a92f7:
                    if (player1.isPlaying)
                    {
                        goto L_1803a9240;
                    }
                    L_1803a92f8: ;
                }
                if (this.playerIds == null)
                {
                    throw new NullReferenceException();
                }
                num1 += 1;
            }
            return;
            L_1803a92f4:
            throw new IndexOutOfRangeException();
        }
        // RVA: 0x3AA700 VA: 0x1803AA700
        public void ProcessMouseEvents()
        {
            if (this.playerIds != null)
            {
                goto L_1803aa84d;
            }
            var obj7 = this.playerIds;
            L_1803aa846:
            throw new NullReferenceException();
            L_1803aa84d:
            int num1 = 0;
            while (!(num1 >= this.playerIds.Length))
            {
                object obj9;
                RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                ReInput.PlayerHelper playerHelper1 = ReInput.players;
                if (this.playerIds == null)
                {
                    throw new NullReferenceException();
                }
                if (unchecked((uint)(num1)) >= unchecked((uint)(this.playerIds.Length)))
                {
                    int[] intArray1 = this.playerIds;
                    throw new IndexOutOfRangeException();
                }
                if (playerHelper1 == null)
                {
                    throw new NullReferenceException();
                }
                int num2 = this.playerIds[unchecked((long)(int)(num1))];
                Player player1 = playerHelper1.GetPlayer(num2);
                if (player1 != null)
                {
                    goto L_1803aa84f;
                }
                int num3 = num1;
                L_1803aa81c:
                if (this.playerIds == null)
                {
                    throw new NullReferenceException();
                }
                num1 = num3 + 1;
                goto L_1803aa850;
                L_1803aa84f:
                if (this.usePlayingPlayersOnly)
                {
                    if (!(player1.isPlaying))
                    {
                        num3 = num1;
                        goto L_1803aa81c;
                    }
                }
                if (this.playerIds == null)
                {
                    throw new NullReferenceException();
                }
                if (unchecked((uint)(num1)) >= unchecked((uint)(this.playerIds.Length)))
                {
                    var obj12 = this.playerIds;
                    throw new IndexOutOfRangeException();
                }
                int num4 = this.playerIds[unchecked((long)(int)(num1))];
                int num5 = this.GetMouseInputSourceCount(num4);
                if (num5 <= 0)
                {
                    num3 = num1;
                    goto L_1803aa81c;
                }
                int num6 = num5;
                int num7 = num1;
                int num8 = 0;
                while (this.playerIds != null)
                {
                    if (unchecked((uint)(num1)) >= unchecked((uint)(this.playerIds.Length)))
                    {
                        int[] intArray2 = this.playerIds;
                        throw new IndexOutOfRangeException();
                    }
                    int num9 = this.playerIds[unchecked((long)(int)(num7))];
                    this.ProcessMouseEvent(num9, num8);
                    if (!(num8 + 1 < num6))
                    {
                        num3 = num7;
                        goto L_1803aa81c;
                    }
                    num8 += 1;
                }
                int[] intArray3 = this.playerIds;
                throw new NullReferenceException();
                L_1803aa850: ;
            }
            return;
            L_1803aa84c:
            throw new IndexOutOfRangeException();
        }
        // RVA: 0x3AA330 VA: 0x1803AA330
        public void ProcessMouseEvent(int playerId, int pointerIndex)
        {
            RewiredPointerInputModule.MouseState state = this.GetMousePointerEventData(playerId, pointerIndex);
            if (state == null) return;
            RewiredPointerInputModule.MouseButtonEventData left = state.GetButtonState(0).m_EventData;
            this.ProcessMousePress(left);
            this.ProcessMove(left.buttonData);
            this.ProcessDrag(left.buttonData);
            this.ProcessMousePress(state.GetButtonState(1).m_EventData);
            this.ProcessDrag(state.GetButtonState(1).m_EventData.buttonData);
            this.ProcessMousePress(state.GetButtonState(2).m_EventData);
            this.ProcessDrag(state.GetButtonState(2).m_EventData.buttonData);
            IMouseInputSource mouse = this.GetMouseInputSource(playerId, pointerIndex);
            if (mouse == null) return;
            for (int i = 3; i < mouse.buttonCount; i++)
            {
                this.ProcessMousePress(state.GetButtonState(i).m_EventData);
                this.ProcessDrag(state.GetButtonState(i).m_EventData.buttonData);
            }
            if (!Mathf.Approximately(left.buttonData.scrollDelta.sqrMagnitude, 0f))
            {
                GameObject target = ExecuteEvents.GetEventHandler<IScrollHandler>(left.buttonData.pointerCurrentRaycast.gameObject);
                ExecuteEvents.ExecuteHierarchy<IScrollHandler>(target, left.buttonData, ExecuteEvents.scrollHandler);
            }
        }
        // RVA: 0x3AC980 VA: 0x1803AC980
        public bool SendUpdateEventToSelectedObject()
        {
            if (this.eventSystem.currentSelectedGameObject == null) return false;
            BaseEventData data = this.GetBaseEventData();
            ExecuteEvents.Execute<IUpdateSelectedHandler>(this.eventSystem.currentSelectedGameObject, data, ExecuteEvents.updateSelectedHandler);
            return data.used;
        }
        // RVA: 0x3AA860 VA: 0x1803AA860
        public void ProcessMousePress(RewiredPointerInputModule.MouseButtonEventData data)
        {
            PlayerPointerEventData e = data.buttonData;
            if (this.GetMouseInputSource(e.__field_playerId, e.__field_inputSourceIndex) == null) return;
            GameObject over = e.pointerCurrentRaycast.gameObject;
            if (data.PressedThisFrame())
            {
                StartPressState(e);
                this.HandleMouseTouchDeselectionOnSelectionChanged(over, e);
                this.BeginPress(e, over);
            }
            if (data.ReleasedThisFrame())
            {
                EndPress(e, over);
                if (over != e.pointerEnter)
                {
                    this.HandlePointerExitAndEnter(e, null);
                    this.HandlePointerExitAndEnter(e, over);
                }
            }
        }
        // RVA: 0x3A9C30 VA: 0x1803A9C30
        public void HandleMouseTouchDeselectionOnSelectionChanged(GameObject currentOverGo, BaseEventData pointerEvent)
        {
            GameObject handler = ExecuteEvents.GetEventHandler<ISelectHandler>(currentOverGo);
            GameObject selected = this.eventSystem.currentSelectedGameObject;
            if (handler == selected) return;
            bool bg = this.m_deselectIfBackgroundClicked, before = this.m_deselectBeforeSelecting;
            bool deselect = (bg && before) || ((bg || before) && handler != null);
            if (deselect) this.eventSystem.SetSelectedGameObject(null, pointerEvent);
        }
        // RVA: 0x3AA1E0 VA: 0x1803AA1E0
        public void OnApplicationFocus(bool hasFocus)
        {
            this.m_HasFocus = hasFocus;
        }
        // RVA: 0x3ADE00 VA: 0x1803ADE00
        public bool ShouldIgnoreEventsOnNoFocus()
        {
            RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
            if (!ReInput.isReady)
            {
                return true;
            }
            ReInput.ConfigHelper configHelper1 = ReInput.configuration;
            if (configHelper1 == null)
            {
                throw new NullReferenceException();
            }
            return configHelper1.ignoreInputWhenAppNotInFocus; /* tail */
        }
        // RVA: 0x3AA1F0 VA: 0x1803AA1F0 Slot: 8
        protected override void OnDestroy()
        {
            object obj3 = null;
            Action action1 = new Action(this.OnRewiredInitialized);
            RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
            ReInput.InitializedEvent -= action1;
            Action action2 = new Action(this.OnRewiredShutDown);
            ReInput.ShutDownEvent -= action2;
            Action action3 = new Action(this.OnEditorRecompile);
            ReInput.EditorRecompileEvent -= action3; return;
        }
        // RVA: 0x3AA020 VA: 0x1803AA020 Slot: 28
        public override bool IsDefaultPlayer(int playerId)
        {
            int num3;
            int num4;
            object obj11;
            if (this.playerIds != null)
            {
                goto L_1803aa1da;
            }
            L_1803aa198:
            long num1 = 0;
            return unchecked((byte)(num1)) != 0;
            L_1803aa1da:
            RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
            if (ReInput.isReady)
            {
                goto L_1803aa1dc;
            }
            goto L_1803aa198;
            L_1803aa1dc:
            int num2 = 0;
            L_1803aa0d0:
            do
            {
                num3 = num2;
                num4 = 0;
                while (true)
                {
                    if (this.playerIds == null)
                    {
                        var obj9 = this.playerIds;
                        break;
                    }
                    if (num4 >= this.playerIds.Length)
                    {
                        goto L_1803aa18d;
                    }
                    ReInput.PlayerHelper playerHelper1 = ReInput.players;
                    if (this.playerIds == null)
                    {
                        obj11 = this.playerIds;
                        break;
                    }
                    if (unchecked((uint)(num4)) >= unchecked((uint)(this.playerIds.Length)))
                    {
                        throw new IndexOutOfRangeException();
                    }
                    if (playerHelper1 == null)
                    {
                        obj11 = this.playerIds;
                        break;
                    }
                    int num5 = this.playerIds[unchecked((long)(int)(num4))];
                    Player player1 = playerHelper1.GetPlayer(num5);
                    if (player1 == null)
                    {
                        num4 += 1;
                    }
                    else
                    {
                        if (!(unchecked((uint)(num3)) >= 1))
                        {
                            goto L_1803aa1de;
                        }
                        L_1803aa16d:
                        if (unchecked((uint)(num3)) >= 2)
                        {
                            goto L_1803aa1b5;
                        }
                        L_1803aa172:
                        if (player1.controllers == null)
                        {
                            obj11 = player1.controllers;
                            break;
                        }
                        if (player1.controllers.hasMouse)
                        {
                            goto L_1803aa1b5;
                        }
                        num4 += 1;
                        goto L_1803aa1df;
                        L_1803aa1de:
                        if (!this.usePlayingPlayersOnly)
                        {
                            goto L_1803aa172;
                        }
                        if (!(player1.isPlaying))
                        {
                            num4 += 1;
                        }
                        else
                        {
                            goto L_1803aa16d;
                        }
                        L_1803aa1df: ;
                    }
                }
                throw new NullReferenceException();
            }
            while (true);
            L_1803aa1b5:
            if (this.playerIds != null)
            {
                goto L_1803aa1e0;
            }
            obj11 = this.playerIds;
            L_1803aa1d3:
            throw new NullReferenceException();
            L_1803aa1e0:
            if (!(unchecked((uint)(num4)) >= unchecked((uint)(this.playerIds.Length))))
            {
                goto L_1803aa1e2;
            }
            L_1803aa1d9:
            throw new IndexOutOfRangeException();
            L_1803aa1e2:
            int num6 = this.playerIds[unchecked((long)(int)(num4))];
            num1 = (((unchecked((long)(int)(num4))) & -256) | unchecked((byte)((num6 == playerId ? 1 : 0))));
            int[] intArray1 = this.playerIds;
            return unchecked((byte)(num1)) != 0;
            L_1803aa18d:
            if (num3 + 1 < 3)
            {
                var obj14 = this.playerIds;
                num2 = num3 + 1;
                goto L_1803aa0d0;
            }
            var obj15 = this.playerIds;
            goto L_1803aa198;
        }
        // RVA: 0x3A9E50 VA: 0x1803A9E50
        public void InitializeRewired()
        {
            RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
            if (!ReInput.isReady)
            {
                RuntimeHelpers.RunClassConstructor(typeof(Debug).TypeHandle);
                Debug.LogError("Rewired is not initialized! Are you missing a Rewired Input Manager in your scene?"); return;
            }
            else
            {
                Action action1 = new Action(this.OnRewiredShutDown);
                ReInput.ShutDownEvent -= action1;
                Action action2 = new Action(this.OnRewiredShutDown);
                ReInput.ShutDownEvent += action2;
                Action action3 = new Action(this.OnEditorRecompile);
                ReInput.EditorRecompileEvent -= action3;
                Action action4 = new Action(this.OnEditorRecompile);
                ReInput.EditorRecompileEvent += action4;
                this.SetupRewiredVars(); return;
            }
        }
        // RVA: 0x3ACFD0 VA: 0x1803ACFD0
        public void SetupRewiredVars()
        {
            if (!ReInput.isReady) return;
            this.SetUpRewiredActions();
            var ids = new List<int>();
            if (this.useAllRewiredGamePlayers)
            {
                foreach (Player p in this.useRewiredSystemPlayer ? ReInput.players.AllPlayers : ReInput.players.Players) ids.Add(p.id);
            }
            else
            {
                bool foundSystem = false;
                foreach (int id in this.rewiredPlayerIds)
                {
                    Player p = ReInput.players.GetPlayer(id);
                    if (p == null || ids.Contains(p.id)) continue;
                    ids.Add(p.id);
                    if (p.id == 9999999) foundSystem = true;
                }
                if (this.useRewiredSystemPlayer && !foundSystem) ids.Insert(0, ReInput.players.GetSystemPlayer().id);
            }
            this.playerIds = ids.ToArray();
            this.SetUpRewiredPlayerMice();
        }
        // RVA: 0x3ACE30 VA: 0x1803ACE30
        public void SetUpRewiredPlayerMice()
        {
            RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
            if (!ReInput.isReady)
            {
                return;
            }
            List<IMouseInputSource> list11 = this.m_MouseInputSourcesList;
            if (list11 != null)
            {
                object obj6;
                int num1 = global::WebPort.Raw.L(list11)._size;
                global::WebPort.Raw.L(list11)._version += 1;
                global::WebPort.Raw.L(list11)._size = 0;
                if (!(num1 <= 0))
                {
                    Array.Clear(global::WebPort.Raw.L(list11)._items, 0, num1);
                }
                if (this.playerMice == null)
                {
                    obj6 = this.playerMice;
                }
                else
                {
                    int num2 = 0;
                    while (true)
                    {
                        if (num2 >= global::WebPort.Raw.L(this.playerMice)._size)
                        {
                            var obj7 = this.playerMice;
                            return;
                        }
                        if (this.playerMice == null)
                        {
                            obj6 = this.playerMice;
                            var obj8 = this.playerMice;
                            break;
                        }
                        Rewired.Components.PlayerMouse playerMouse1 = this.playerMice[num2];
                        RuntimeHelpers.RunClassConstructor(typeof(UnityTools).TypeHandle);
                        if (!(UnityTools.IsNullOrDestroyed<Rewired.Components.PlayerMouse>(playerMouse1)))
                        {
                            this.AddMouseInputSource(playerMouse1);
                        }
                        if (this.playerMice == null)
                        {
                            obj6 = this.playerMice;
                            break;
                        }
                        num2 += 1;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3ACAD0 VA: 0x1803ACAD0
        public void SetUpRewiredActions()
        {
            RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
            if (!ReInput.isReady)
            {
                return;
            }
            if (!this.setActionsById)
            {
                ReInput.MappingHelper mappingHelper1 = ReInput.mapping;
                if (mappingHelper1 != null)
                {
                    int num1 = mappingHelper1.GetActionId(this.m_HorizontalAxis);
                    this.horizontalActionId = num1;
                    ReInput.MappingHelper mappingHelper2 = ReInput.mapping;
                    if (mappingHelper2 != null)
                    {
                        int num2 = mappingHelper2.GetActionId(this.m_VerticalAxis);
                        this.verticalActionId = num2;
                        ReInput.MappingHelper mappingHelper3 = ReInput.mapping;
                        if (mappingHelper3 != null)
                        {
                            int num3 = mappingHelper3.GetActionId(this.m_SubmitButton);
                            this.submitActionId = num3;
                            ReInput.MappingHelper mappingHelper4 = ReInput.mapping;
                            if (mappingHelper4 != null)
                            {
                                int num4 = mappingHelper4.GetActionId(this.m_CancelButton);
                                this.cancelActionId = num4;
                                return;
                            }
                        }
                    }
                }
            }
            else
            {
                ReInput.MappingHelper mappingHelper5 = ReInput.mapping;
                if (mappingHelper5 != null)
                {
                    int num5 = this.horizontalActionId;
                    InputAction inputAction1 = mappingHelper5.GetAction(num5);
                    if (inputAction1 == null)
                    {
                        this.m_HorizontalAxis = string.Empty;
                        this.horizontalActionId = -1;
                    }
                    else
                    {
                        this.m_HorizontalAxis = inputAction1.name;
                    }
                    ReInput.MappingHelper mappingHelper6 = ReInput.mapping;
                    if (mappingHelper6 != null)
                    {
                        int num6 = this.verticalActionId;
                        InputAction inputAction2 = mappingHelper6.GetAction(num6);
                        if (inputAction2 == null)
                        {
                            this.m_VerticalAxis = string.Empty;
                            this.verticalActionId = -1;
                        }
                        else
                        {
                            this.m_VerticalAxis = inputAction2.name;
                        }
                        ReInput.MappingHelper mappingHelper7 = ReInput.mapping;
                        if (mappingHelper7 != null)
                        {
                            int num7 = this.submitActionId;
                            InputAction inputAction3 = mappingHelper7.GetAction(num7);
                            if (inputAction3 == null)
                            {
                                this.m_SubmitButton = string.Empty;
                                this.submitActionId = -1;
                            }
                            else
                            {
                                this.m_SubmitButton = inputAction3.name;
                            }
                            ReInput.MappingHelper mappingHelper8 = ReInput.mapping;
                            if (mappingHelper8 != null)
                            {
                                int num8 = this.cancelActionId;
                                InputAction inputAction4 = mappingHelper8.GetAction(num8);
                                if (inputAction4 == null)
                                {
                                    this.m_CancelButton = string.Empty;
                                    this.cancelActionId = -1;
                                    return;
                                }
                                this.m_CancelButton = inputAction4.name;
                                return;
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3A9680 VA: 0x1803A9680
        public bool GetButton(Player player, int actionId)
        {
            if (actionId < 0)
            {
                return false;
            }
            if (player == null)
            {
                throw new NullReferenceException();
            }
            return player.GetButton(actionId); /* tail */
        }
        // RVA: 0x3A9640 VA: 0x1803A9640
        public bool GetButtonDown(Player player, int actionId)
        {
            if (actionId < 0)
            {
                return false;
            }
            if (player == null)
            {
                throw new NullReferenceException();
            }
            return player.GetButtonDown(actionId); /* tail */
        }
        // RVA: 0x3A9870 VA: 0x1803A9870
        public bool GetNegativeButton(Player player, int actionId)
        {
            if (actionId < 0)
            {
                return false;
            }
            if (player == null)
            {
                throw new NullReferenceException();
            }
            return player.GetNegativeButton(actionId); /* tail */
        }
        // RVA: 0x3A9830 VA: 0x1803A9830
        public bool GetNegativeButtonDown(Player player, int actionId)
        {
            if (actionId < 0)
            {
                return false;
            }
            if (player == null)
            {
                throw new NullReferenceException();
            }
            return player.GetNegativeButtonDown(actionId); /* tail */
        }
        // RVA: 0x3A9600 VA: 0x1803A9600
        public float GetAxis(Player player, int actionId)
        {
            if (actionId < 0)
            {
                return 0f;
            }
            if (player == null)
            {
                throw new NullReferenceException();
            }
            return player.GetAxis(actionId); /* tail */
        }
        // RVA: 0x3A9300 VA: 0x1803A9300
        public void CheckEditorRecompile()
        {
            if (!this.recompiling)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
            if (!ReInput.isReady)
            {
                return;
            }
            this.recompiling = false;
            this.InitializeRewired(); return;
        }
        // RVA: 0x3AA300 VA: 0x1803AA300
        public void OnEditorRecompile()
        {
            this.recompiling = true;
            this.ClearRewiredVars(); return;
        }
        // RVA: 0x3A93B0 VA: 0x1803A93B0
        public void ClearRewiredVars()
        {
            if (this.playerIds == null)
            {
                int[] intArray1 = this.playerIds;
            }
            else
            {
                int num1 = this.playerIds.Length;
                Array.Clear(this.playerIds, 0, num1);
                List<IMouseInputSource> list11 = this.m_MouseInputSourcesList;
                if (list11 != null)
                {
                    int num2 = global::WebPort.Raw.L(list11)._size;
                    global::WebPort.Raw.L(list11)._version += 1;
                    global::WebPort.Raw.L(list11)._size = 0;
                    if (num2 <= 0)
                    {
                        return;
                    }
                    Array.Clear(global::WebPort.Raw.L(list11)._items, 0, num2); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3A9460 VA: 0x1803A9460
        public bool DidAnyMouseMove()
        {
            for (int i = 0; i < this.playerIds.Length; i++)
            {
                int id = this.playerIds[i];
                Player player = ReInput.players.GetPlayer(id);
                if (player == null || (this.usePlayingPlayersOnly && !player.isPlaying)) continue;
                int count = this.GetMouseInputSourceCount(id);
                for (int j = 0; j < count; j++)
                {
                    IMouseInputSource mouse = this.GetMouseInputSource(id, j);
                    if (mouse != null && ScreenPosDelta(mouse).sqrMagnitude > 0f) return true;
                }
            }
            return false;
        }
        // RVA: 0x3A96C0 VA: 0x1803A96C0
        public bool GetMouseButtonDownOnAnyMouse(int buttonIndex)
        {
            int num8;
            if (this.playerIds != null)
            {
                goto L_1803a9821;
            }
            var obj7 = this.playerIds;
            L_1803a981a:
            throw new NullReferenceException();
            L_1803a9821:
            int num1 = 0;
            while (!(num1 >= this.playerIds.Length))
            {
                if (this.playerIds == null)
                {
                    throw new NullReferenceException();
                }
                if (unchecked((uint)(num1)) >= unchecked((uint)(this.playerIds.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                int num2 = this.playerIds[unchecked((long)(int)(num1))];
                RuntimeHelpers.RunClassConstructor(typeof(ReInput).TypeHandle);
                ReInput.PlayerHelper playerHelper1 = ReInput.players;
                if (playerHelper1 == null)
                {
                    throw new NullReferenceException();
                }
                Player player1 = playerHelper1.GetPlayer(num2);
                if (player1 != null)
                {
                    goto L_1803a9823;
                }
                int num3 = num1;
                L_1803a97e7:
                if (this.playerIds == null)
                {
                    throw new NullReferenceException();
                }
                num1 = num3 + 1;
                goto L_1803a9824;
                L_1803a9823:
                if (this.usePlayingPlayersOnly)
                {
                    if (!(player1.isPlaying))
                    {
                        num3 = num1;
                        goto L_1803a97e7;
                    }
                }
                int num4 = this.GetMouseInputSourceCount(num2);
                if (num4 <= 0)
                {
                    num3 = num1;
                    goto L_1803a97e7;
                }
                int num5 = num1;
                int num6 = 0;
                int num7 = num4;
                while (true)
                {
                    IMouseInputSource mouseInputSource1 = this.GetMouseInputSource(num2, num6);
                    if (mouseInputSource1 != null)
                    {
                        if (mouseInputSource1.GetButtonDown(buttonIndex))
                        {
                            break;
                        }
                    }
                    if (!(num6 + 1 < num7))
                    {
                        num3 = num5;
                        goto L_1803a97e7;
                    }
                    num6 += 1;
                }
                num8 = 1;
                return unchecked((byte)(num8)) != 0;
                L_1803a9824: ;
            }
            num8 = 0;
            return unchecked((byte)(num8)) != 0;
            L_1803a9820:
            throw new IndexOutOfRangeException();
        }
        // RVA: 0x3AA310 VA: 0x1803AA310
        public void OnRewiredInitialized()
        {
            this.InitializeRewired(); return;
        }
        // RVA: 0x3AA320 VA: 0x1803AA320
        public void OnRewiredShutDown()
        {
            this.ClearRewiredVars(); return;
        }

        [Serializable]
        public partial class PlayerSetting
        {
            public int playerId; // 0x10
            public List<Rewired.Components.PlayerMouse> playerMice; // 0x18
            // RVA: 0x3A5990 VA: 0x1803A5990
            public PlayerSetting() : base()
            {
                List<Rewired.Components.PlayerMouse> list11 = new List<Rewired.Components.PlayerMouse>();
                this.playerMice = list11;
            }
            // RVA: 0x3A5A10 VA: 0x1803A5A10
            public PlayerSetting(RewiredStandaloneInputModule.PlayerSetting other) : base()
            {
                if (other == null) throw new ArgumentNullException("other");
                this.playerId = other.playerId;
                this.playerMice = new List<Rewired.Components.PlayerMouse>();
                if (other.playerMice != null) foreach (Rewired.Components.PlayerMouse m in other.playerMice) this.playerMice.Add(m);
            }
            // RVA: 0x3A5930 VA: 0x1803A5930
            public RewiredStandaloneInputModule.PlayerSetting Clone()
            {
                RewiredStandaloneInputModule.PlayerSetting playerSetting1 = new RewiredStandaloneInputModule.PlayerSetting(this);
                return playerSetting1;
            }
        }
    }
}
