using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;
using Assets.Scripts._Data.Tomes;
using Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Mouse;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5422

using System;
using System.Runtime.CompilerServices;
using System.Threading;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.UI.Mouse
{

    public partial class ToolTipsText : MonoBehaviour
    {
        [global::System.NonSerialized] public TMP_Text tmpTextBox; // 0x20
        [global::System.NonSerialized] public Canvas canvas; // 0x28
        [global::System.NonSerialized] public UnityEngine.Camera camera; // 0x30
        [global::System.NonSerialized] public RectTransform textBoxRectTransform; // 0x38
        [global::System.NonSerialized] public int currentlyActiveLinkedElement; // 0x40
        public static ToolTipsText.HoverOnLinkEvent __field_OnHoverOnLinkEvent; // static @0x0
        public static ToolTipsText.CloseTooltipEvent __field_OnCloseTooltipEvent; // static @0x8
        public static Action<string, Vector2> A_OpenTooltip; // static @0x10
        public static Action<string> A_CloseTooltip; // static @0x18
        [global::System.NonSerialized] public float readyTime; // 0x44
        [global::System.NonSerialized] public Vector3 lastPos; // 0x48
        [global::System.NonSerialized] public bool hasVisibleMouse; // 0x54
        public static event ToolTipsText.HoverOnLinkEvent OnHoverOnLinkEvent
        {
            // RVA: 0x3F2EF0 VA: 0x1803F2EF0
            add
{ global::WebPort.NotPorted.Hit("Assets.Scripts.UI.Mouse.ToolTipsText.add_OnHoverOnLinkEvent"); }
            // RVA: 0x3F3070 VA: 0x1803F3070
            remove
{ global::WebPort.NotPorted.Hit("Assets.Scripts.UI.Mouse.ToolTipsText.remove_OnHoverOnLinkEvent"); }
        }
        public static event ToolTipsText.CloseTooltipEvent OnCloseTooltipEvent
        {
            // RVA: 0x3F2E30 VA: 0x1803F2E30
            add
            {
                ToolTipsText.CloseTooltipEvent closeTooltipEvent1 = ToolTipsText.__field_OnCloseTooltipEvent;
                while (true)
                {
                    ToolTipsText.CloseTooltipEvent closeTooltipEvent2;
                    Delegate delegate1 = Delegate.Combine(closeTooltipEvent1, value);
                    if (delegate1 == null)
                    {
                        closeTooltipEvent2 = null;
                    }
                    else
                    {
                        ToolTipsText.CloseTooltipEvent closeTooltipEvent = delegate1 as ToolTipsText.CloseTooltipEvent;
                        if (closeTooltipEvent == null)
                        {
                            break;
                        }
                        closeTooltipEvent2 = closeTooltipEvent;
                    }
                    ToolTipsText.CloseTooltipEvent closeTooltipEvent3 = Interlocked.CompareExchange(ref ToolTipsText.__field_OnCloseTooltipEvent, closeTooltipEvent2, closeTooltipEvent1);
                    if (closeTooltipEvent3 == closeTooltipEvent1)
                    {
                        return;
                    }
                    closeTooltipEvent1 = closeTooltipEvent3;
                }
                throw new InvalidCastException();
            }
            // RVA: 0x3F2FB0 VA: 0x1803F2FB0
            remove
            {
                ToolTipsText.CloseTooltipEvent closeTooltipEvent1 = ToolTipsText.__field_OnCloseTooltipEvent;
                while (true)
                {
                    ToolTipsText.CloseTooltipEvent closeTooltipEvent2;
                    Delegate delegate1 = Delegate.Remove(closeTooltipEvent1, value);
                    if (delegate1 == null)
                    {
                        closeTooltipEvent2 = null;
                    }
                    else
                    {
                        ToolTipsText.CloseTooltipEvent closeTooltipEvent = delegate1 as ToolTipsText.CloseTooltipEvent;
                        if (closeTooltipEvent == null)
                        {
                            break;
                        }
                        closeTooltipEvent2 = closeTooltipEvent;
                    }
                    ToolTipsText.CloseTooltipEvent closeTooltipEvent3 = Interlocked.CompareExchange(ref ToolTipsText.__field_OnCloseTooltipEvent, closeTooltipEvent2, closeTooltipEvent1);
                    if (closeTooltipEvent3 == closeTooltipEvent1)
                    {
                        return;
                    }
                    closeTooltipEvent1 = closeTooltipEvent3;
                }
                throw new InvalidCastException();
            }
        }
        // RVA: 0x3F2450 VA: 0x1803F2450
        public void Awake()
        {
            TMP_Text tmpText1 = (((Component)this)).GetComponent<TMP_Text>();
            this.tmpTextBox = tmpText1;
            Canvas canvas1 = (((Component)this)).GetComponentInParent<Canvas>();
            this.canvas = canvas1;
            RectTransform rectTransform1 = (((Component)this)).GetComponent<RectTransform>();
            this.textBoxRectTransform = rectTransform1;
            if (this.canvas != null)
            {
                RenderMode renderMode1 = this.canvas.renderMode;
                if (unchecked((int)(renderMode1)) == 0)
                {
                    this.camera = null;
                    return;
                }
                if (this.canvas != null)
                {
                    UnityEngine.Camera camera1 = this.canvas.worldCamera;
                    this.camera = camera1;
                    return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3F2D80 VA: 0x1803F2D80
        public void OnEnable()
        {
            float real1 = Time.time;
            this.readyTime = real1 + 1.0f;
        }
        // RVA: 0x3F2DB0 VA: 0x1803F2DB0
        public void Update()
        {
            float real1 = Time.time;
            if ((this.readyTime > real1) == true)
            {
                Vector3 vector31 = Input.mousePosition;
                float real2 = vector31.x;
                float real3 = vector31.y;
                float real4 = vector31.z;
                vector31 = Input.mousePosition;
                float real5 = vector31.x;
                this.lastPos.x = real2;
                float real6 = vector31.y;
                this.lastPos.y = real6;
                float real7 = vector31.z;
                this.lastPos.z = 0.0f;
                return;
            }
            this.CheckForLinkAtMousePosition(); return;
        }
        // RVA: 0x3F2550 VA: 0x1803F2550
        public void CheckForLinkAtMousePosition()
        {
            Vector3 mouse = new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0f);
            if ((this.lastPos - mouse).sqrMagnitude < 0.1f) return;
            if (!TMP_TextUtilities.IsIntersectingRectTransform(this.textBoxRectTransform, mouse, this.camera)) { this.CloseActive(); return; }
            int link = TMP_TextUtilities.FindIntersectingLink(this.tmpTextBox, mouse, this.camera);
            if (link != this.currentlyActiveLinkedElement) this.CloseActive();
            if (link == -1) return;
            TMP_LinkInfo info = this.tmpTextBox.textInfo.linkInfo[link];
            this.lastPos = mouse;
            this.currentlyActiveLinkedElement = link;
            if (A_OpenTooltip != null) A_OpenTooltip(info.GetLinkID(), this.GetLinkPosition(info, 10f));
        }
        // RVA: 0x3F28D0 VA: 0x1803F28D0
        public Vector3 GetLinkPosition(TMP_LinkInfo linkInfo, float verticalOffset = 10.0f)
        {
            // middle of the link's top edge
            TMP_TextInfo text = this.tmpTextBox.textInfo;
            TMP_CharacterInfo first = text.characterInfo[linkInfo.linkTextfirstCharacterIndex];
            TMP_CharacterInfo last = text.characterInfo[linkInfo.linkTextfirstCharacterIndex + linkInfo.linkTextLength - 1];
            Vector3 a = text.meshInfo[first.materialReferenceIndex].vertices[first.vertexIndex + 1];
            Vector3 b = text.meshInfo[last.materialReferenceIndex].vertices[last.vertexIndex + 2];
            Vector3 middle = (a + b) * 0.5f + Vector3.up * verticalOffset;
            return RectTransformUtility.WorldToScreenPoint(this.camera, this.textBoxRectTransform.TransformPoint(middle));
        }
        // RVA: 0x3F2CD0 VA: 0x1803F2CD0
        public void OnDisable() { this.CloseActive(); }
        // RVA: 0x3F2E20 VA: 0x1803F2E20
        public ToolTipsText() : base()
        {
            this.currentlyActiveLinkedElement = -1;
            {} return;
        }

        public delegate void HoverOnLinkEvent(string keyword, Vector3 mousePos);

        public delegate void CloseTooltipEvent();
    }
}
