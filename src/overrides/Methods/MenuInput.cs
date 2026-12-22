using System;
using System.Collections.Generic;
using System.Text;
using Rewired;
using Rewired.UI;
using Rewired.Utils;
using UnityEngine;
using UnityEngine.EventSystems;

// Hand-ported Rewired UI input modules (recovered bodies + disassembly).
// The hand-port pipeline replaces methods only, not property accessors, so the accessors that are still stubs
// (defaultInputSource, isMouseSupported, UnityInputSource.screenPosition/screenPositionDelta) are bypassed by private helpers here.
namespace Rewired.Integration.UnityUI
{
    public abstract partial class RewiredPointerInputModule
    {
        protected RewiredPointerInputModule.UnityInputSource DefaultSource()
        {
            if (this.__m_DefaultInputSource == null) this.__m_DefaultInputSource = new RewiredPointerInputModule.UnityInputSource();
            return this.__m_DefaultInputSource;
        }

        private static Vector2 ScreenPos(IMouseInputSource s)
        {
            if (s is RewiredPointerInputModule.UnityInputSource u) { u.TryUpdate(); return u.m_MousePosition; }
            return s.screenPosition;
        }

        protected static Vector2 ScreenPosDelta(IMouseInputSource s)
        {
            if (s is RewiredPointerInputModule.UnityInputSource u) { u.TryUpdate(); return u.m_MousePosition - u.m_MousePositionPrev; }
            return s.screenPositionDelta;
        }

        protected bool AnyMouseEnabled()
        {
            if (this.m_MouseInputSourcesList.Count == 0) return ((IMouseInputSource)this.DefaultSource()).enabled;
            foreach (IMouseInputSource s in this.m_MouseInputSourcesList) if (s.enabled) return true;
            return false;
        }

        public RewiredPointerInputModule() : base()
        {
            this.m_MouseInputSourcesList = new List<IMouseInputSource>();
            this.m_PlayerPointerData = new Dictionary<int, Dictionary<int, PlayerPointerEventData>[]>();
            this.m_MouseState = new RewiredPointerInputModule.MouseState();
        }

        public bool IsDefaultMouse(IMouseInputSource mouse) => (object)this.DefaultSource() == (object)mouse;

        public IMouseInputSource GetMouseInputSource(int playerId, int mouseIndex)
        {
            if (mouseIndex < 0) throw new ArgumentOutOfRangeException("mouseIndex");
            if (this.m_MouseInputSourcesList.Count == 0 && this.IsDefaultPlayer(playerId)) return this.DefaultSource();
            int found = 0;
            foreach (IMouseInputSource s in this.m_MouseInputSourcesList)
            {
                if (UnityTools.IsNullOrDestroyed<IMouseInputSource>(s) || s.playerId != playerId) continue;
                if (found == mouseIndex) return s;
                found++;
            }
            return null;
        }

        public ITouchInputSource GetTouchInputSource(int playerId, int sourceIndex)
        {
            if (!UnityTools.IsNullOrDestroyed<ITouchInputSource>(this.m_UserDefaultTouchInputSource)) return this.m_UserDefaultTouchInputSource;
            return this.DefaultSource();
        }

        public PlayerPointerEventData CreatePointerEventData(int playerId, int pointerIndex, int pointerTypeId, PointerEventType pointerEventType)
        {
            var data = new PlayerPointerEventData(this.eventSystem);
            data.__field_playerId = playerId;
            data.__field_inputSourceIndex = pointerIndex;
            data.pointerId = pointerTypeId;
            data.__field_sourceType = pointerEventType;
            if (pointerEventType == PointerEventType.Mouse) data.__field_mouseSource = this.GetMouseInputSource(playerId, pointerIndex);
            else if (pointerEventType == PointerEventType.Touch) data.__field_touchSource = this.GetTouchInputSource(playerId, pointerIndex);
            if (pointerTypeId == kMouseLeftId) data.__field_buttonIndex = 0;
            else if (pointerTypeId == kMouseRightId) data.__field_buttonIndex = 1;
            else if (pointerTypeId == kMouseMiddleId) data.__field_buttonIndex = 2;
            else if (pointerTypeId >= customButtonsStartingId && pointerTypeId <= customButtonsLastId) data.__field_buttonIndex = pointerTypeId - customButtonsStartingId;
            return data;
        }

        public bool GetPointerData(int playerId, int pointerIndex, int pointerTypeId, out PlayerPointerEventData data, bool create, PointerEventType pointerEventType)
        {
            Dictionary<int, PlayerPointerEventData>[] byIndex;
            if (!this.m_PlayerPointerData.TryGetValue(playerId, out byIndex))
            {
                byIndex = new Dictionary<int, PlayerPointerEventData>[pointerIndex + 1];
                for (int i = 0; i < byIndex.Length; i++) byIndex[i] = new Dictionary<int, PlayerPointerEventData>();
                this.m_PlayerPointerData.Add(playerId, byIndex);
            }
            if (pointerIndex >= byIndex.Length)
            {
                var bigger = new Dictionary<int, PlayerPointerEventData>[pointerIndex + 1];
                for (int i = 0; i < bigger.Length; i++) bigger[i] = i < byIndex.Length ? byIndex[i] : new Dictionary<int, PlayerPointerEventData>();
                byIndex = bigger;
                this.m_PlayerPointerData[playerId] = byIndex;
            }
            Dictionary<int, PlayerPointerEventData> byType = byIndex[pointerIndex];
            if (!byType.TryGetValue(pointerTypeId, out data))
            {
                if (!create) return false;
                data = this.CreatePointerEventData(playerId, pointerIndex, pointerTypeId, pointerEventType);
                byType.Add(pointerTypeId, data);
                return true;
            }
            data.__field_mouseSource = pointerEventType == PointerEventType.Mouse ? this.GetMouseInputSource(playerId, pointerIndex) : null;
            data.__field_touchSource = pointerEventType == PointerEventType.Touch ? this.GetTouchInputSource(playerId, pointerIndex) : null;
            return false;
        }

        public void RemovePointerData(PlayerPointerEventData data)
        {
            Dictionary<int, PlayerPointerEventData>[] byIndex;
            if (this.m_PlayerPointerData.TryGetValue(data.__field_playerId, out byIndex) && data.__field_inputSourceIndex < byIndex.Length)
                byIndex[data.__field_inputSourceIndex].Remove(data.pointerId);
        }

        public PlayerPointerEventData GetTouchPointerEventData(int playerId, int touchDeviceIndex, Touch input, out bool pressed, out bool released)
        {
            PlayerPointerEventData data;
            bool created = this.GetPointerData(playerId, touchDeviceIndex, input.fingerId, out data, true, PointerEventType.Touch);
            data.Reset();
            pressed = created || input.phase == TouchPhase.Began;
            released = input.phase == TouchPhase.Canceled || input.phase == TouchPhase.Ended;
            if (created) data.position = input.position;
            data.delta = pressed ? Vector2.zero : input.position - data.position;
            data.position = input.position;
            data.button = PointerEventData.InputButton.Left;
            this.eventSystem.RaycastAll(data, this.m_RaycastResultCache);
            data.pointerCurrentRaycast = BaseInputModule.FindFirstRaycast(this.m_RaycastResultCache);
            this.m_RaycastResultCache.Clear();
            return data;
        }

        public virtual RewiredPointerInputModule.MouseState GetMousePointerEventData(int playerId, int mouseIndex)
        {
            IMouseInputSource mouse = this.GetMouseInputSource(playerId, mouseIndex);
            if (mouse == null) return null;

            PlayerPointerEventData left;
            bool created = this.GetPointerData(playerId, mouseIndex, kMouseLeftId, out left, true, PointerEventType.Mouse);
            left.Reset();
            Vector2 pos = ScreenPos(mouse);
            if (created) left.position = pos;
            if (mouse.locked || !mouse.enabled)
            {
                // no pointer events while the cursor is locked
                left.position = new Vector2(-1f, -1f);
                left.delta = Vector2.zero;
            }
            else
            {
                left.delta = pos - left.position;
                left.position = pos;
            }
            left.scrollDelta = mouse.wheelDelta;
            left.button = PointerEventData.InputButton.Left;
            this.eventSystem.RaycastAll(left, this.m_RaycastResultCache);
            left.pointerCurrentRaycast = BaseInputModule.FindFirstRaycast(this.m_RaycastResultCache);
            this.m_RaycastResultCache.Clear();

            PlayerPointerEventData right;
            this.GetPointerData(playerId, mouseIndex, kMouseRightId, out right, true, PointerEventType.Mouse);
            this.CopyFromTo(left, right);
            right.button = PointerEventData.InputButton.Right;
            PlayerPointerEventData middle;
            this.GetPointerData(playerId, mouseIndex, kMouseMiddleId, out middle, true, PointerEventType.Mouse);
            this.CopyFromTo(left, middle);
            middle.button = PointerEventData.InputButton.Middle;

            this.m_MouseState.SetButtonState(0, this.StateForMouseButton(playerId, mouseIndex, 0), left);
            this.m_MouseState.SetButtonState(1, this.StateForMouseButton(playerId, mouseIndex, 1), right);
            this.m_MouseState.SetButtonState(2, this.StateForMouseButton(playerId, mouseIndex, 2), middle);
            for (int i = 3; i < mouse.buttonCount; i++)
            {
                PlayerPointerEventData other;
                this.GetPointerData(playerId, mouseIndex, customButtonsStartingId + i, out other, true, PointerEventType.Mouse);
                this.CopyFromTo(left, other);
                other.button = (PointerEventData.InputButton)(-1);
                this.m_MouseState.SetButtonState(i, this.StateForMouseButton(playerId, mouseIndex, i), other);
            }
            return this.m_MouseState;
        }

        public PlayerPointerEventData GetLastPointerEventData(int playerId, int pointerIndex, int pointerTypeId, bool ignorePointerTypeId, PointerEventType pointerEventType)
        {
            if (!ignorePointerTypeId)
            {
                PlayerPointerEventData data;
                this.GetPointerData(playerId, pointerIndex, pointerTypeId, out data, false, pointerEventType);
                return data;
            }
            Dictionary<int, PlayerPointerEventData>[] byIndex;
            if (!this.m_PlayerPointerData.TryGetValue(playerId, out byIndex) || (uint)pointerIndex >= (uint)byIndex.Length) return null;
            foreach (KeyValuePair<int, PlayerPointerEventData> kv in byIndex[pointerIndex]) return kv.Value;
            return null;
        }

        public virtual void ProcessDrag(PlayerPointerEventData pointerEvent)
        {
            if (!pointerEvent.IsPointerMoving() || pointerEvent.pointerDrag == null) return;
            if (pointerEvent.__field_sourceType == PointerEventType.Mouse)
            {
                IMouseInputSource mouse = this.GetMouseInputSource(pointerEvent.__field_playerId, pointerEvent.__field_inputSourceIndex);
                if (mouse == null || mouse.locked || !mouse.enabled) return;
            }
            if (!pointerEvent.dragging)
            {
                float threshold = this.eventSystem.pixelDragThreshold;
                if (!pointerEvent.useDragThreshold || (pointerEvent.pressPosition - pointerEvent.position).sqrMagnitude >= threshold * threshold)
                {
                    ExecuteEvents.Execute<IBeginDragHandler>(pointerEvent.pointerDrag, pointerEvent, ExecuteEvents.beginDragHandler);
                    pointerEvent.dragging = true;
                }
            }
            if (!pointerEvent.dragging) return;
            if (pointerEvent.pointerPress != pointerEvent.pointerDrag)
            {
                ExecuteEvents.Execute<IPointerUpHandler>(pointerEvent.pointerPress, pointerEvent, ExecuteEvents.pointerUpHandler);
                pointerEvent.eligibleForClick = false;
                pointerEvent.pointerPress = null;
                pointerEvent.rawPointerPress = null;
            }
            ExecuteEvents.Execute<IDragHandler>(pointerEvent.pointerDrag, pointerEvent, ExecuteEvents.dragHandler);
        }

        public override bool IsPointerOverGameObject(int pointerTypeId)
        {
            foreach (KeyValuePair<int, Dictionary<int, PlayerPointerEventData>[]> player in this.m_PlayerPointerData)
                foreach (Dictionary<int, PlayerPointerEventData> byType in player.Value)
                {
                    PlayerPointerEventData data;
                    if (byType.TryGetValue(pointerTypeId, out data) && data.pointerEnter != null) return true;
                }
            return false;
        }

        public void ClearSelection()
        {
            BaseEventData e = this.GetBaseEventData();
            foreach (KeyValuePair<int, Dictionary<int, PlayerPointerEventData>[]> player in this.m_PlayerPointerData)
                foreach (Dictionary<int, PlayerPointerEventData> byType in player.Value)
                {
                    foreach (KeyValuePair<int, PlayerPointerEventData> kv in byType) this.HandlePointerExitAndEnter(kv.Value, null);
                    byType.Clear();
                }
            this.eventSystem.SetSelectedGameObject(null, e);
        }

        public override string ToString()
        {
            var sb = new StringBuilder("<b>Pointer Input Module of type: </b>" + this.GetType());
            sb.AppendLine();
            foreach (KeyValuePair<int, Dictionary<int, PlayerPointerEventData>[]> player in this.m_PlayerPointerData)
            {
                sb.AppendLine("<B>Player Id:</b> " + player.Key);
                for (int i = 0; i < player.Value.Length; i++)
                {
                    sb.AppendLine("<B>Pointer Index:</b> " + i);
                    foreach (KeyValuePair<int, PlayerPointerEventData> kv in player.Value[i])
                    {
                        sb.AppendLine("<B>Button Id:</b> " + kv.Key);
                        sb.AppendLine(kv.Value.ToString());
                    }
                }
            }
            return sb.ToString();
        }

        public void DeselectIfSelectionChanged(GameObject currentOverGo, BaseEventData pointerEvent)
        {
            if (ExecuteEvents.GetEventHandler<ISelectHandler>(currentOverGo) != this.eventSystem.currentSelectedGameObject)
                this.eventSystem.SetSelectedGameObject(null, pointerEvent);
        }

        public void CopyFromTo(PointerEventData from, PointerEventData to)
        {
            to.position = from.position;
            to.delta = from.delta;
            to.scrollDelta = from.scrollDelta;
            to.pointerCurrentRaycast = from.pointerCurrentRaycast;
            to.pointerEnter = from.pointerEnter;
        }

        public partial class MouseState
        {
            public RewiredPointerInputModule.ButtonState GetButtonState(int button)
            {
                foreach (RewiredPointerInputModule.ButtonState b in this.m_TrackedButtons) if (b.m_Button == button) return b;
                var added = new RewiredPointerInputModule.ButtonState();
                added.m_Button = button;
                added.m_EventData = new RewiredPointerInputModule.MouseButtonEventData();
                this.m_TrackedButtons.Add(added);
                return added;
            }
        }

        public sealed partial class UnityInputSource
        {
            Touch ITouchInputSource.GetTouch(int index)
            {
                this.TryUpdate();
                return Input.GetTouch(index);
            }
        }
    }

    public partial class PlayerPointerEventData
    {
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.AppendLine("<b>Player Id</b>: " + this.__field_playerId);
            sb.AppendLine("<b>Mouse Source</b>: " + this.__field_mouseSource);
            sb.AppendLine("<b>Input Source Index</b>: " + this.__field_inputSourceIndex);
            sb.AppendLine("<b>Touch Source/b>: " + this.__field_touchSource);
            sb.AppendLine("<b>Source Type</b>: " + this.__field_sourceType);
            sb.AppendLine("<b>Button Index</b>: " + this.__field_buttonIndex);
            sb.Append(base.ToString());
            return sb.ToString();
        }
    }

    public partial class RewiredEventSystem
    {
        protected override void Update()
        {
            if (!this._alwaysUpdate) { base.Update(); return; }
            EventSystem current = EventSystem.current;
            if (current != this) EventSystem.current = this;
            try { base.Update(); }
            finally { if (current != this) EventSystem.current = current; }
        }
    }

    public sealed partial class RewiredStandaloneInputModule
    {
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

        private bool MouseSupported()
        {
            if (!this.m_allowMouseInput || !this.AnyMouseEnabled()) return false;
            return !this.isTouchSupported || this.m_allowMouseInputIfTouchSupported;
        }

        protected override void Awake()
        {
            base.Awake();
            this.isTouchSupported = ((ITouchInputSource)this.DefaultSource()).touchSupported;
            ReInput.InitializedEvent += new Action(this.OnRewiredInitialized);
            this.InitializeRewired();
        }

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

        public override void ActivateModule()
        {
            if (!this.m_HasFocus && this.ShouldIgnoreEventsOnNoFocus()) return;
            base.ActivateModule();
            GameObject go = this.eventSystem.currentSelectedGameObject;
            if (go == null) go = this.eventSystem.firstSelectedGameObject;
            this.eventSystem.SetSelectedGameObject(go, this.GetBaseEventData());
        }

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

        // the part of a press shared by mouse and touch, after the selection / enter handling
        private void BeginPress(PointerEventData e, GameObject over)
        {
            GameObject newPressed = ExecuteEvents.ExecuteHierarchy<IPointerDownHandler>(over, e, ExecuteEvents.pointerDownHandler);
            if (newPressed == null) newPressed = ExecuteEvents.GetEventHandler<IPointerClickHandler>(over);
            double time = ReInput.time.unscaledTime;
            if (newPressed == e.lastPress && time - e.clickTime < 0.3f) e.clickCount++;
            else e.clickCount = 1;
            e.pointerPress = newPressed;
            e.rawPointerPress = over;
            e.clickTime = (float)time;
            e.pointerDrag = ExecuteEvents.GetEventHandler<IDragHandler>(over);
            if (e.pointerDrag != null) ExecuteEvents.Execute<IInitializePotentialDragHandler>(e.pointerDrag, e, ExecuteEvents.initializePotentialDrag);
        }

        private static void StartPressState(PointerEventData e)
        {
            e.eligibleForClick = true;
            e.delta = Vector2.zero;
            e.dragging = false;
            e.useDragThreshold = true;
            e.pressPosition = e.position;
            e.pointerPressRaycast = e.pointerCurrentRaycast;
        }

        private static void EndPress(PointerEventData e, GameObject over)
        {
            ExecuteEvents.Execute<IPointerUpHandler>(e.pointerPress, e, ExecuteEvents.pointerUpHandler);
            GameObject clickHandler = ExecuteEvents.GetEventHandler<IPointerClickHandler>(over);
            if (e.pointerPress == clickHandler && e.eligibleForClick)
                ExecuteEvents.Execute<IPointerClickHandler>(e.pointerPress, e, ExecuteEvents.pointerClickHandler);
            else if (e.pointerDrag != null && e.dragging)
                ExecuteEvents.ExecuteHierarchy<IDropHandler>(over, e, ExecuteEvents.dropHandler);
            e.eligibleForClick = false;
            e.pointerPress = null;
            e.rawPointerPress = null;
            if (e.pointerDrag != null && e.dragging) ExecuteEvents.Execute<IEndDragHandler>(e.pointerDrag, e, ExecuteEvents.endDragHandler);
            e.dragging = false;
            e.pointerDrag = null;
        }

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

        public bool SendUpdateEventToSelectedObject()
        {
            if (this.eventSystem.currentSelectedGameObject == null) return false;
            BaseEventData data = this.GetBaseEventData();
            ExecuteEvents.Execute<IUpdateSelectedHandler>(this.eventSystem.currentSelectedGameObject, data, ExecuteEvents.updateSelectedHandler);
            return data.used;
        }

        public void HandleMouseTouchDeselectionOnSelectionChanged(GameObject currentOverGo, BaseEventData pointerEvent)
        {
            GameObject handler = ExecuteEvents.GetEventHandler<ISelectHandler>(currentOverGo);
            GameObject selected = this.eventSystem.currentSelectedGameObject;
            if (handler == selected) return;
            bool bg = this.m_deselectIfBackgroundClicked, before = this.m_deselectBeforeSelecting;
            bool deselect = (bg && before) || ((bg || before) && handler != null);
            if (deselect) this.eventSystem.SetSelectedGameObject(null, pointerEvent);
        }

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

        public partial class PlayerSetting
        {
            public PlayerSetting(RewiredStandaloneInputModule.PlayerSetting other) : base()
            {
                if (other == null) throw new ArgumentNullException("other");
                this.playerId = other.playerId;
                this.playerMice = new List<Rewired.Components.PlayerMouse>();
                if (other.playerMice != null) foreach (Rewired.Components.PlayerMouse m in other.playerMice) this.playerMice.Add(m);
            }
        }
    }
}
