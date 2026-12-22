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

        public partial class MouseState
        {
        }

        public sealed partial class UnityInputSource
        {
        }
    }

    public partial class PlayerPointerEventData
    {
    }

    public partial class RewiredEventSystem
    {
    }

    public sealed partial class RewiredStandaloneInputModule
    {

        private bool MouseSupported()
        {
            if (!this.m_allowMouseInput || !this.AnyMouseEnabled()) return false;
            return !this.isTouchSupported || this.m_allowMouseInputIfTouchSupported;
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

        public partial class PlayerSetting
        {
        }
    }
}
