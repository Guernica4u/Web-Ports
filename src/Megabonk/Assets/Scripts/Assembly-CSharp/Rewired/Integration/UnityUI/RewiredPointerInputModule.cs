using Rewired;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5284

using Rewired.UI;
using Rewired.Utils;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Rewired.Integration.UnityUI
{

    public abstract partial class RewiredPointerInputModule : BaseInputModule
    {
        public const int kMouseLeftId = -1;
        public const int kMouseRightId = -2;
        public const int kMouseMiddleId = -3;
        public const int kFakeTouchesId = -4;
        public const int customButtonsStartingId = -2147483520;
        public const int customButtonsMaxCount = 128;
        public const int customButtonsLastId = -2147483392;
        [global::System.NonSerialized] public List<IMouseInputSource> m_MouseInputSourcesList; // 0x58
        [global::System.NonSerialized] public Dictionary<int, Dictionary<int, PlayerPointerEventData>[]> m_PlayerPointerData; // 0x60
        [global::System.NonSerialized] public ITouchInputSource m_UserDefaultTouchInputSource; // 0x68
        [global::System.NonSerialized] public RewiredPointerInputModule.UnityInputSource __m_DefaultInputSource; // 0x70
        [global::System.NonSerialized] public RewiredPointerInputModule.MouseState m_MouseState; // 0x78
        public RewiredPointerInputModule.UnityInputSource defaultInputSource
        {
            // RVA: 0x3A8E10 VA: 0x1803A8E10
            get
{ global::WebPort.NotPorted.Hit("Rewired.Integration.UnityUI.RewiredPointerInputModule.get_defaultInputSource"); return default; }
        }
        public IMouseInputSource defaultMouseInputSource
        {
            // RVA: 0x3A8E90 VA: 0x1803A8E90
            get
            {
                return this.defaultInputSource; /* tail */
            }
        }
        public ITouchInputSource defaultTouchInputSource
        {
            // RVA: 0x3A8E90 VA: 0x1803A8E90
            get
            {
                return this.defaultInputSource; /* tail */
            }
        }
        public virtual bool isMouseSupported
        {
            // RVA: 0x3A8EA0 VA: 0x1803A8EA0
            get
            {
                List<IMouseInputSource> list11 = this.m_MouseInputSourcesList;
                if (list11 != null)
                {
                    int num1 = global::WebPort.Raw.L(list11)._size;
                    if (num1 == 0)
                    {
                        RewiredPointerInputModule.UnityInputSource unityInputSource1 = this.defaultInputSource;
                        if (unityInputSource1 != null)
                        {
                            return (bool)sub_180002470(1, typeof(IMouseInputSource), unityInputSource1);
                        }
                    }
                    else
                    {
                        if (num1 <= 0)
                        {
                            return false;
                        }
                        int num2 = 0;
                        int num3 = num1;
                        while (true)
                        {
                            List<IMouseInputSource> list12 = this.m_MouseInputSourcesList;
                            if (list12 == null)
                            {
                                break;
                            }
                            IMouseInputSource mouseInputSource1 = list12[num2];
                            if (mouseInputSource1 == null)
                            {
                                break;
                            }
                            if (mouseInputSource1.enabled)
                            {
                                return true;
                            }
                            if (!(num2 + 1 < num3))
                            {
                                return false;
                            }
                            num2 += 1;
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x3A7EB0 VA: 0x1803A7EB0
        public bool IsDefaultMouse(IMouseInputSource mouse) => (object)this.DefaultSource() == (object)mouse;
        // RVA: 0x3A6A10 VA: 0x1803A6A10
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
        // RVA: 0x3A8500 VA: 0x1803A8500
        public void RemoveMouseInputSource(IMouseInputSource source)
        {
            if (source == null)
            {
                ArgumentNullException argumentNullException1 = new ArgumentNullException("source");
                throw argumentNullException1;
            }
            List<IMouseInputSource> list11 = this.m_MouseInputSourcesList;
            if (list11 == null)
            {
                throw new NullReferenceException();
            }
            list11.Remove(source); return;
        }
        // RVA: 0x3A5E00 VA: 0x1803A5E00
        public void AddMouseInputSource(IMouseInputSource source)
        {
            RuntimeHelpers.RunClassConstructor(typeof(UnityTools).TypeHandle);
            if (UnityTools.IsNullOrDestroyed<IMouseInputSource>(source))
            {
                ArgumentNullException argumentNullException1 = new ArgumentNullException("source");
                throw argumentNullException1;
            }
            List<IMouseInputSource> list11 = this.m_MouseInputSourcesList;
            if (list11 != null)
            {
                object obj5 = null;
                global::WebPort.Raw.L(list11)._version += 1;
                if (global::WebPort.Raw.L(list11)._items == null)
                {
                    object[] objectArray1 = global::WebPort.Raw.L(list11)._items;
                }
                else
                {
                    int num1 = global::WebPort.Raw.L(list11)._size;
                    long num2 = unchecked((long)(int)(num1));
                    if (unchecked((uint)(unchecked((int)(num2)))) < unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                    {
                        global::WebPort.Raw.L(list11)._size = unchecked((int)(num2)) + 0x1;
                        if (unchecked((uint)(unchecked((int)(num2)))) >= unchecked((uint)(global::WebPort.Raw.L(list11)._items.Length)))
                        {
                            throw new IndexOutOfRangeException();
                        }
                        global::WebPort.Raw.L(list11)._items[num2] = source;
                        return;
                    }
                    list11.Add(source); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3A68C0 VA: 0x1803A68C0
        public int GetMouseInputSourceCount(int playerId)
        {
            List<IMouseInputSource> list11 = this.m_MouseInputSourcesList;
            if (list11 != null)
            {
                int num1;
                if (global::WebPort.Raw.L(this.m_MouseInputSourcesList)._size == 0)
                {
                    if (this.IsDefaultPlayer(playerId))
                    {
                        num1 = 1;
                        return num1;
                    }
                }
                List<IMouseInputSource> list12 = this.m_MouseInputSourcesList;
                if (list12 != null)
                {
                    int num3;
                    int num2 = global::WebPort.Raw.L(list12)._size;
                    if (num2 <= 0)
                    {
                        num3 = 0;
                        num1 = num3;
                        return num3;
                    }
                    int num4 = num2;
                    int num5 = 0;
                    int num6 = 0;
                    while (true)
                    {
                        int num7;
                        List<IMouseInputSource> list13 = this.m_MouseInputSourcesList;
                        if (list13 == null)
                        {
                            break;
                        }
                        IMouseInputSource mouseInputSource1 = list13[num5];
                        RuntimeHelpers.RunClassConstructor(typeof(UnityTools).TypeHandle);
                        if (UnityTools.IsNullOrDestroyed<IMouseInputSource>(mouseInputSource1))
                        {
                            num7 = num6;
                        }
                        else
                        {
                            if (mouseInputSource1 == null)
                            {
                                break;
                            }
                            int num8 = mouseInputSource1.playerId;
                            num7 = num8 != playerId ? num6 : num6 + 1;
                        }
                        if (!(num5 + 1 < num4))
                        {
                            num3 = num7;
                            num1 = num7;
                            return num7;
                        }
                        num5 += 1;
                        num6 = num7;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3A7B60 VA: 0x1803A7B60
        public ITouchInputSource GetTouchInputSource(int playerId, int sourceIndex)
        {
            if (!UnityTools.IsNullOrDestroyed<ITouchInputSource>(this.m_UserDefaultTouchInputSource)) return this.m_UserDefaultTouchInputSource;
            return this.DefaultSource();
        }
        // RVA: 0x3A8670 VA: 0x1803A8670
        public void RemoveTouchInputSource(ITouchInputSource source)
        {
            if (source == null)
            {
                ArgumentNullException argumentNullException1 = new ArgumentNullException("source");
                throw argumentNullException1;
            }
            if (this.m_UserDefaultTouchInputSource != source)
            {
                return;
            }
            this.m_UserDefaultTouchInputSource = null;
        }
        // RVA: 0x3A5F40 VA: 0x1803A5F40
        public void AddTouchInputSource(ITouchInputSource source)
        {
            RuntimeHelpers.RunClassConstructor(typeof(UnityTools).TypeHandle);
            if (UnityTools.IsNullOrDestroyed<ITouchInputSource>(source))
            {
                ArgumentNullException argumentNullException1 = new ArgumentNullException("source");
                throw argumentNullException1;
            }
            this.m_UserDefaultTouchInputSource = source;
        }
        // RVA: 0x3A7B30 VA: 0x1803A7B30
        public int GetTouchInputSourceCount(int playerId)
        {
            bool flag1 = this.IsDefaultPlayer(playerId);
            return (flag1 ? 1 : 0);
        }
        // RVA: 0x3A6010 VA: 0x1803A6010
        public void ClearMouseInputSources()
        {
            List<IMouseInputSource> list11 = this.m_MouseInputSourcesList;
            if (list11 == null)
            {
                throw new NullReferenceException();
            }
            int num1 = global::WebPort.Raw.L(list11)._size;
            global::WebPort.Raw.L(list11)._version += 1;
            global::WebPort.Raw.L(list11)._size = 0;
            if (num1 <= 0)
            {
                return;
            }
            Array.Clear(global::WebPort.Raw.L(list11)._items, 0, num1); return;
        }
        public abstract bool IsDefaultPlayer(int playerId);
        // RVA: 0x3A7590 VA: 0x1803A7590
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
        // RVA: 0x3A6490 VA: 0x1803A6490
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
        // RVA: 0x3A85B0 VA: 0x1803A85B0
        public void RemovePointerData(PlayerPointerEventData data)
        {
            Dictionary<int, PlayerPointerEventData>[] byIndex;
            if (this.m_PlayerPointerData.TryGetValue(data.__field_playerId, out byIndex) && data.__field_inputSourceIndex < byIndex.Length)
                byIndex[data.__field_inputSourceIndex].Remove(data.pointerId);
        }
        // RVA: 0x3A7BF0 VA: 0x1803A7BF0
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
        // RVA: 0x3A6BD0 VA: 0x1803A6BD0 Slot: 29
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
        // RVA: 0x3A66C0 VA: 0x1803A66C0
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
        // RVA: 0x3A86F0 VA: 0x1803A86F0
        public static bool ShouldStartDrag(Vector2 pressPos, Vector2 currentPos, float threshold, bool useDragThreshold)
        {
            Vector2 vector21 = currentPos;
            Vector2 vector22 = pressPos;
            if (!useDragThreshold)
            {
                return true;
            }
            return ((vector22.y - vector21.y) * (vector22.y - vector21.y) + ((pressPos - currentPos) * (pressPos - currentPos)).x >= threshold * threshold) == true;
        }
        // RVA: 0x3A83E0 VA: 0x1803A83E0 Slot: 30
        public virtual void ProcessMove(PlayerPointerEventData pointerEvent)
        {
            GameObject gameObject2;
            if (pointerEvent == null)
            {
                throw new NullReferenceException();
            }
            if (pointerEvent.__field_sourceType == PointerEventType.Mouse)
            {
                int num1 = pointerEvent.__field_inputSourceIndex;
                int num2 = pointerEvent.__field_playerId;
                IMouseInputSource mouseInputSource1 = this.GetMouseInputSource(num2, num1);
                GameObject gameObject1 = mouseInputSource1 == null ? null : !(mouseInputSource1.enabled) ? null : mouseInputSource1.locked ? null : pointerEvent.pointerCurrentRaycast.gameObject;
                gameObject2 = gameObject1;
            }
            else
            {
                if (pointerEvent.__field_sourceType != PointerEventType.Touch)
                {
                    NotImplementedException notImplementedException1 = new NotImplementedException();
                    throw notImplementedException1;
                }
                gameObject2 = pointerEvent.pointerCurrentRaycast.gameObject;
            }
            this.HandlePointerExitAndEnter(pointerEvent, gameObject2); return;
        }
        // RVA: 0x3A80D0 VA: 0x1803A80D0 Slot: 31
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
        // RVA: 0x3A7ED0 VA: 0x1803A7ED0 Slot: 20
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
        // RVA: 0x3A6070 VA: 0x1803A6070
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
        // RVA: 0x3A8810 VA: 0x1803A8810 Slot: 3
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
        // RVA: 0x3A65F0 VA: 0x1803A65F0
        public void DeselectIfSelectionChanged(GameObject currentOverGo, BaseEventData pointerEvent)
        {
            if (ExecuteEvents.GetEventHandler<ISelectHandler>(currentOverGo) != this.eventSystem.currentSelectedGameObject)
                this.eventSystem.SetSelectedGameObject(null, pointerEvent);
        }
        // RVA: 0x3A63A0 VA: 0x1803A63A0
        public void CopyFromTo(PointerEventData from, PointerEventData to)
        {
            to.position = from.position;
            to.delta = from.delta;
            to.scrollDelta = from.scrollDelta;
            to.pointerCurrentRaycast = from.pointerCurrentRaycast;
            to.pointerEnter = from.pointerEnter;
        }
        // RVA: 0x3A8740 VA: 0x1803A8740
        public PointerEventData.FramePressState StateForMouseButton(int playerId, int mouseIndex, int buttonId)
        {
            IMouseInputSource mouseInputSource1 = this.GetMouseInputSource(playerId, mouseIndex);
            if (mouseInputSource1 == null)
            {
                return unchecked((PointerEventData.FramePressState)(3));
            }
            bool flag1 = mouseInputSource1.GetButtonDown(buttonId);
            bool flag2 = mouseInputSource1.GetButtonUp(buttonId);
            if ((flag2 & flag1) != false)
            {
                return unchecked((PointerEventData.FramePressState)(2));
            }
            if (flag1)
            {
                return 0;
            }
            return unchecked((PointerEventData.FramePressState)(((!(flag2)) ? 3 : 1)));
        }
        // RVA: 0x3A8CB0 VA: 0x1803A8CB0
        public RewiredPointerInputModule() : base()
        {
            this.m_MouseInputSourcesList = new List<IMouseInputSource>();
            this.m_PlayerPointerData = new Dictionary<int, Dictionary<int, PlayerPointerEventData>[]>();
            this.m_MouseState = new RewiredPointerInputModule.MouseState();
        }

        public partial class MouseState
        {
            [global::System.NonSerialized] public List<RewiredPointerInputModule.ButtonState> m_TrackedButtons; // 0x10
            // RVA: 0x3A50F0 VA: 0x1803A50F0
            public bool AnyPressesThisFrame()
            {
                object obj3;
                if (this.m_TrackedButtons == null)
                {
                    obj3 = this.m_TrackedButtons;
                }
                else
                {
                    List<RewiredPointerInputModule.ButtonState> list11 = this.m_TrackedButtons;
                    int num1 = 0;
                    while (true)
                    {
                        if (num1 >= global::WebPort.Raw.L(list11)._size)
                        {
                            return false;
                        }
                        if (this.m_TrackedButtons == null)
                        {
                            var obj5 = this.m_TrackedButtons;
                            break;
                        }
                        RewiredPointerInputModule.ButtonState buttonState1 = this.m_TrackedButtons[num1];
                        if (buttonState1 == null)
                        {
                            break;
                        }
                        if (buttonState1.m_EventData == null)
                        {
                            obj3 = buttonState1.m_EventData;
                            break;
                        }
                        if (buttonState1.m_EventData.buttonState == PointerEventData.FramePressState.Pressed)
                        {
                            return true;
                        }
                        if (buttonState1.m_EventData.buttonState == PointerEventData.FramePressState.PressedAndReleased)
                        {
                            return true;
                        }
                        if (this.m_TrackedButtons == null)
                        {
                            obj3 = this.m_TrackedButtons;
                            break;
                        }
                        list11 = this.m_TrackedButtons;
                        num1 += 1;
                    }
                }
                throw new NullReferenceException();
            }
            // RVA: 0x3A51A0 VA: 0x1803A51A0
            public bool AnyReleasesThisFrame()
            {
                object obj3;
                if (this.m_TrackedButtons == null)
                {
                    obj3 = this.m_TrackedButtons;
                }
                else
                {
                    List<RewiredPointerInputModule.ButtonState> list11 = this.m_TrackedButtons;
                    int num1 = 0;
                    while (true)
                    {
                        if (num1 >= global::WebPort.Raw.L(list11)._size)
                        {
                            return false;
                        }
                        if (this.m_TrackedButtons == null)
                        {
                            var obj5 = this.m_TrackedButtons;
                            break;
                        }
                        RewiredPointerInputModule.ButtonState buttonState1 = this.m_TrackedButtons[num1];
                        if (buttonState1 == null)
                        {
                            break;
                        }
                        if (buttonState1.m_EventData == null)
                        {
                            obj3 = buttonState1.m_EventData;
                            break;
                        }
                        if (buttonState1.m_EventData.buttonState == PointerEventData.FramePressState.Released)
                        {
                            return true;
                        }
                        if (buttonState1.m_EventData.buttonState == PointerEventData.FramePressState.PressedAndReleased)
                        {
                            return true;
                        }
                        if (this.m_TrackedButtons == null)
                        {
                            obj3 = this.m_TrackedButtons;
                            break;
                        }
                        list11 = this.m_TrackedButtons;
                        num1 += 1;
                    }
                }
                throw new NullReferenceException();
            }
            // RVA: 0x3A5250 VA: 0x1803A5250
            public RewiredPointerInputModule.ButtonState GetButtonState(int button)
            {
                foreach (RewiredPointerInputModule.ButtonState b in this.m_TrackedButtons) if (b.m_Button == button) return b;
                var added = new RewiredPointerInputModule.ButtonState();
                added.m_Button = button;
                added.m_EventData = new RewiredPointerInputModule.MouseButtonEventData();
                this.m_TrackedButtons.Add(added);
                return added;
            }
            // RVA: 0x3A5400 VA: 0x1803A5400
            public void SetButtonState(int button, PointerEventData.FramePressState stateForMouseButton, PlayerPointerEventData data)
            {
                RewiredPointerInputModule.ButtonState buttonState1 = this.GetButtonState(button);
                if (buttonState1 != null)
                {
                    RewiredPointerInputModule.MouseButtonEventData mouseButtonEventData1;
                    if (buttonState1.m_EventData == null)
                    {
                        mouseButtonEventData1 = buttonState1.m_EventData;
                    }
                    else
                    {
                        buttonState1.m_EventData.buttonState = stateForMouseButton;
                        if (buttonState1.m_EventData == null)
                        {
                            mouseButtonEventData1 = buttonState1.m_EventData;
                        }
                        else
                        {
                            buttonState1.m_EventData.buttonData = data;
                            return;
                        }
                    }
                }
                throw new NullReferenceException();
            }
            // RVA: 0x3A5460 VA: 0x1803A5460
            public MouseState() : base()
            {
                List<RewiredPointerInputModule.ButtonState> list11 = new List<RewiredPointerInputModule.ButtonState>();
                this.m_TrackedButtons = list11;
            }
        }

        public partial class MouseButtonEventData
        {
            public PointerEventData.FramePressState buttonState; // 0x10
            public PlayerPointerEventData buttonData; // 0x18
            // RVA: 0x3A50B0 VA: 0x1803A50B0
            public bool PressedThisFrame()
            {
                if (this.buttonState != PointerEventData.FramePressState.Pressed)
                {
                    return this.buttonState == PointerEventData.FramePressState.PressedAndReleased;
                }
                return true;
            }
            // RVA: 0x3A50D0 VA: 0x1803A50D0
            public bool ReleasedThisFrame()
            {
                if (this.buttonState != PointerEventData.FramePressState.Released)
                {
                    return this.buttonState == PointerEventData.FramePressState.PressedAndReleased;
                }
                return true;
            }
            // RVA: 0x34A570 VA: 0x18034A570
            public MouseButtonEventData() : base()
            {
            }
        }

        public partial class ButtonState
        {
            [global::System.NonSerialized] public int m_Button; // 0x10
            [global::System.NonSerialized] public RewiredPointerInputModule.MouseButtonEventData m_EventData; // 0x18
            public RewiredPointerInputModule.MouseButtonEventData eventData
            {
                // RVA: 0x3622C0 VA: 0x1803622C0
                get
                {
                    return this.m_EventData;
                }
                // RVA: 0x39F390 VA: 0x18039F390
                set
                {
                    this.m_EventData = value;
                }
            }
            public int button
            {
                // RVA: 0x363740 VA: 0x180363740
                get
                {
                    return this.m_Button;
                }
                // RVA: 0x39F380 VA: 0x18039F380
                set
                {
                    this.m_Button = value;
                }
            }
            // RVA: 0x34A570 VA: 0x18034A570
            public ButtonState() : base()
            {
            }
        }

        public sealed partial class UnityInputSource : IMouseInputSource, ITouchInputSource
        {
            [global::System.NonSerialized] public Vector2 m_MousePosition; // 0x10
            [global::System.NonSerialized] public Vector2 m_MousePositionPrev; // 0x18
            [global::System.NonSerialized] public int m_LastUpdatedFrame = -1; // 0x20
            int IMouseInputSource.playerId
            {
                // RVA: 0x3AFF80 VA: 0x1803AFF80
                get
                {
                    unsafe
                    {
                        int num1 = Time.frameCount;
                        if (num1 != this.m_LastUpdatedFrame)
                        {
                            int num2 = Time.frameCount;
                            this.m_LastUpdatedFrame = num2;
                            this.m_MousePositionPrev = this.m_MousePosition;
                            float real1 = this.m_MousePosition.y;
                            this.m_MousePositionPrev.y = real1;
                            Vector3 vector31 = Input.mousePosition;
                            this.m_MousePosition.y = vector31.y;
                            this.m_MousePosition.x = vector31.x;
                            float real2 = vector31.z;
                            float real3 = vector31.y;
                            float real4 = vector31.x;
                            var obj2 = vector31.x;
                        }
                        return 0;
                    }
                }
            }
            int ITouchInputSource.playerId
            {
                // RVA: 0x3AFF80 VA: 0x1803AFF80
                get
                {
                    unsafe
                    {
                        int num1 = Time.frameCount;
                        if (num1 != this.m_LastUpdatedFrame)
                        {
                            int num2 = Time.frameCount;
                            this.m_LastUpdatedFrame = num2;
                            this.m_MousePositionPrev = this.m_MousePosition;
                            float real1 = this.m_MousePosition.y;
                            this.m_MousePositionPrev.y = real1;
                            Vector3 vector31 = Input.mousePosition;
                            this.m_MousePosition.y = vector31.y;
                            this.m_MousePosition.x = vector31.x;
                            float real2 = vector31.z;
                            float real3 = vector31.y;
                            float real4 = vector31.x;
                            var obj2 = vector31.x;
                        }
                        return 0;
                    }
                }
            }
            bool IMouseInputSource.enabled
            {
                // RVA: 0x3AFEC0 VA: 0x1803AFEC0
                get
                {
                    unsafe
                    {
                        int num1 = Time.frameCount;
                        if (num1 != this.m_LastUpdatedFrame)
                        {
                            int num2 = Time.frameCount;
                            this.m_LastUpdatedFrame = num2;
                            this.m_MousePositionPrev = this.m_MousePosition;
                            float real1 = this.m_MousePosition.y;
                            this.m_MousePositionPrev.y = real1;
                            Vector3 vector31 = Input.mousePosition;
                            this.m_MousePosition.y = vector31.y;
                            this.m_MousePosition.x = vector31.x;
                            float real2 = vector31.z;
                            float real3 = vector31.y;
                            float real4 = vector31.x;
                            var obj2 = vector31.x;
                        }
                        return Input.mousePresent; /* tail */
                    }
                }
            }
            bool IMouseInputSource.locked
            {
                // RVA: 0x3AFF20 VA: 0x1803AFF20
                get
                {
                    unsafe
                    {
                        int num1 = Time.frameCount;
                        if (num1 != this.m_LastUpdatedFrame)
                        {
                            int num2 = Time.frameCount;
                            this.m_LastUpdatedFrame = num2;
                            this.m_MousePositionPrev = this.m_MousePosition;
                            float real1 = this.m_MousePosition.y;
                            this.m_MousePositionPrev.y = real1;
                            Vector3 vector31 = Input.mousePosition;
                            this.m_MousePosition.y = vector31.y;
                            this.m_MousePosition.x = vector31.x;
                            float real2 = vector31.z;
                            float real3 = vector31.y;
                            float real4 = vector31.x;
                            var obj2 = vector31.x;
                        }
                        CursorLockMode cursorLockMode1 = Cursor.lockState;
                        return cursorLockMode1 == CursorLockMode.Locked;
                    }
                }
            }
            int IMouseInputSource.buttonCount
            {
                // RVA: 0x3AFE60 VA: 0x1803AFE60
                get
                {
                    unsafe
                    {
                        int num1 = Time.frameCount;
                        if (num1 != this.m_LastUpdatedFrame)
                        {
                            int num2 = Time.frameCount;
                            this.m_LastUpdatedFrame = num2;
                            this.m_MousePositionPrev = this.m_MousePosition;
                            float real1 = this.m_MousePosition.y;
                            this.m_MousePositionPrev.y = real1;
                            Vector3 vector31 = Input.mousePosition;
                            this.m_MousePosition.y = vector31.y;
                            this.m_MousePosition.x = vector31.x;
                            float real2 = vector31.z;
                            float real3 = vector31.y;
                            float real4 = vector31.x;
                            var obj2 = vector31.x;
                        }
                        return 3;
                    }
                }
            }
            Vector2 IMouseInputSource.screenPosition
            {
                // RVA: 0x3B0040 VA: 0x1803B0040
                get
                {
                    unsafe
                    {
                        int num1 = Time.frameCount;
                        if (num1 != this.m_LastUpdatedFrame)
                        {
                            int num2 = Time.frameCount;
                            this.m_LastUpdatedFrame = num2;
                            this.m_MousePositionPrev = this.m_MousePosition;
                            float real1 = this.m_MousePosition.y;
                            this.m_MousePositionPrev.y = real1;
                            Vector3 vector31 = Input.mousePosition;
                            this.m_MousePosition.y = vector31.y;
                            this.m_MousePosition.x = vector31.x;
                            float real2 = vector31.z;
                            float real3 = vector31.y;
                            float real4 = vector31.x;
                            var obj2 = vector31.x;
                        }
                        Vector3 vector32 = Input.mousePosition;
                        return this.m_MousePosition;
                    }
                }
            }
            Vector2 IMouseInputSource.screenPositionDelta
            {
                // RVA: 0x3AFFD0 VA: 0x1803AFFD0
                get
                {
                    unsafe
                    {
                        int num1 = Time.frameCount;
                        if (num1 != this.m_LastUpdatedFrame)
                        {
                            int num2 = Time.frameCount;
                            this.m_LastUpdatedFrame = num2;
                            this.m_MousePositionPrev = this.m_MousePosition;
                            float real1 = this.m_MousePosition.y;
                            this.m_MousePositionPrev.y = real1;
                            Vector3 vector31 = Input.mousePosition;
                            this.m_MousePosition.y = vector31.y;
                            this.m_MousePosition.x = vector31.x;
                            float real2 = vector31.z;
                            float real3 = vector31.y;
                            float real4 = vector31.x;
                            var obj2 = vector31.x;
                        }
                        return this.m_MousePosition - this.m_MousePositionPrev;
                    }
                }
            }
            Vector2 IMouseInputSource.wheelDelta
            {
                // RVA: 0x3B00B0 VA: 0x1803B00B0
                get
                {
                    unsafe
                    {
                        int num1 = Time.frameCount;
                        if (num1 != this.m_LastUpdatedFrame)
                        {
                            int num2 = Time.frameCount;
                            this.m_LastUpdatedFrame = num2;
                            this.m_MousePositionPrev = this.m_MousePosition;
                            float real1 = this.m_MousePosition.y;
                            this.m_MousePositionPrev.y = real1;
                            Vector3 vector31 = Input.mousePosition;
                            this.m_MousePosition.y = vector31.y;
                            this.m_MousePosition.x = vector31.x;
                            float real2 = vector31.z;
                            float real3 = vector31.y;
                            float real4 = vector31.x;
                            var obj2 = vector31.x;
                        }
                        return Input.mouseScrollDelta; /* tail */
                    }
                }
            }
            bool ITouchInputSource.touchSupported
            {
                // RVA: 0x3B0220 VA: 0x1803B0220
                get
                {
                    unsafe
                    {
                        int num1 = Time.frameCount;
                        if (num1 != this.m_LastUpdatedFrame)
                        {
                            int num2 = Time.frameCount;
                            this.m_LastUpdatedFrame = num2;
                            this.m_MousePositionPrev = this.m_MousePosition;
                            float real1 = this.m_MousePosition.y;
                            this.m_MousePositionPrev.y = real1;
                            Vector3 vector31 = Input.mousePosition;
                            this.m_MousePosition.y = vector31.y;
                            this.m_MousePosition.x = vector31.x;
                            float real2 = vector31.z;
                            float real3 = vector31.y;
                            float real4 = vector31.x;
                            var obj2 = vector31.x;
                        }
                        return Input.touchSupported; /* tail */
                    }
                }
            }
            int ITouchInputSource.touchCount
            {
                // RVA: 0x3B01C0 VA: 0x1803B01C0
                get
                {
                    unsafe
                    {
                        int num1 = Time.frameCount;
                        if (num1 != this.m_LastUpdatedFrame)
                        {
                            int num2 = Time.frameCount;
                            this.m_LastUpdatedFrame = num2;
                            this.m_MousePositionPrev = this.m_MousePosition;
                            float real1 = this.m_MousePosition.y;
                            this.m_MousePositionPrev.y = real1;
                            Vector3 vector31 = Input.mousePosition;
                            this.m_MousePosition.y = vector31.y;
                            this.m_MousePosition.x = vector31.x;
                            float real2 = vector31.z;
                            float real3 = vector31.y;
                            float real4 = vector31.x;
                            var obj2 = vector31.x;
                        }
                        return Input.touchCount; /* tail */
                    }
                }
            }
            // RVA: 0x3AFD40 VA: 0x1803AFD40 Slot: 8
            bool IMouseInputSource.GetButtonDown(int button)
            {
                unsafe
                {
                    int num1 = Time.frameCount;
                    if (num1 != this.m_LastUpdatedFrame)
                    {
                        int num2 = Time.frameCount;
                        this.m_LastUpdatedFrame = num2;
                        this.m_MousePositionPrev = this.m_MousePosition;
                        float real1 = this.m_MousePosition.y;
                        this.m_MousePositionPrev.y = real1;
                        Vector3 vector31 = Input.mousePosition;
                        this.m_MousePosition.y = vector31.y;
                        this.m_MousePosition.x = vector31.x;
                        float real2 = vector31.z;
                        float real3 = vector31.y;
                        float real4 = vector31.x;
                        var obj4 = vector31.x;
                    }
                    return Input.GetMouseButtonDown(button); /* tail */
                }
            }
            // RVA: 0x3AFDA0 VA: 0x1803AFDA0 Slot: 9
            bool IMouseInputSource.GetButtonUp(int button)
            {
                unsafe
                {
                    int num1 = Time.frameCount;
                    if (num1 != this.m_LastUpdatedFrame)
                    {
                        int num2 = Time.frameCount;
                        this.m_LastUpdatedFrame = num2;
                        this.m_MousePositionPrev = this.m_MousePosition;
                        float real1 = this.m_MousePosition.y;
                        this.m_MousePositionPrev.y = real1;
                        Vector3 vector31 = Input.mousePosition;
                        this.m_MousePosition.y = vector31.y;
                        this.m_MousePosition.x = vector31.x;
                        float real2 = vector31.z;
                        float real3 = vector31.y;
                        float real4 = vector31.x;
                        var obj4 = vector31.x;
                    }
                    return Input.GetMouseButtonUp(button); /* tail */
                }
            }
            // RVA: 0x3AFE00 VA: 0x1803AFE00 Slot: 10
            bool IMouseInputSource.GetButton(int button)
            {
                unsafe
                {
                    int num1 = Time.frameCount;
                    if (num1 != this.m_LastUpdatedFrame)
                    {
                        int num2 = Time.frameCount;
                        this.m_LastUpdatedFrame = num2;
                        this.m_MousePositionPrev = this.m_MousePosition;
                        float real1 = this.m_MousePosition.y;
                        this.m_MousePositionPrev.y = real1;
                        Vector3 vector31 = Input.mousePosition;
                        this.m_MousePosition.y = vector31.y;
                        this.m_MousePosition.x = vector31.x;
                        float real2 = vector31.z;
                        float real3 = vector31.y;
                        float real4 = vector31.x;
                        var obj4 = vector31.x;
                    }
                    return Input.GetMouseButton(button); /* tail */
                }
            }
            // RVA: 0x3B0110 VA: 0x1803B0110 Slot: 17
            Touch ITouchInputSource.GetTouch(int index)
            {
                this.TryUpdate();
                return Input.GetTouch(index);
            }
            // RVA: 0x3B0280 VA: 0x1803B0280
            public void TryUpdate()
            {
                unsafe
                {
                    int num1 = Time.frameCount;
                    if (num1 != this.m_LastUpdatedFrame)
                    {
                        int num2 = Time.frameCount;
                        this.m_LastUpdatedFrame = num2;
                        this.m_MousePositionPrev = this.m_MousePosition;
                        float real1 = this.m_MousePosition.y;
                        this.m_MousePositionPrev.y = real1;
                        Vector3 vector31 = Input.mousePosition;
                        this.m_MousePosition.y = vector31.y;
                        this.m_MousePosition.x = vector31.x;
                        float real2 = vector31.z;
                        float real3 = vector31.y;
                        float real4 = vector31.x;
                        var obj2 = vector31.x;
                    }
                    return;
                }
            }
            // RVA: 0x3B02D0 VA: 0x1803B02D0
            public UnityInputSource() : base()
            {
            }
        }
    }
}
