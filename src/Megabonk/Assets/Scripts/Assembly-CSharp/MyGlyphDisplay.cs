using Assets.Scripts.Actors.Player;
using Assets.Scripts.Player.Movement;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Assets.Scripts.UI;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5133

using Rewired;
using System;
using System.Linq;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static __SharedBodyStubs;

public partial class MyGlyphDisplay : MonoBehaviour
{
    public Image i_glyph; // 0x20
    public TextMeshProUGUI t_text; // 0x28
    [global::System.NonSerialized] public RectTransform rectTransform; // 0x30
    public GameObject hoverOverlay; // 0x38
    public bool autoHeight; // 0x40
    public bool autoWidth; // 0x41
    [global::System.NonSerialized] public ActionElementMap elementMap; // 0x48
    // RVA: 0x370AA0 VA: 0x180370AA0
    public void Hover(bool isHovering)
    {
        if (this.hoverOverlay == null)
        {
            throw new NullReferenceException();
        }
        this.hoverOverlay.SetActive(isHovering); return;
    }
    // RVA: 0x370CE0 VA: 0x180370CE0
    public void SetAction(string action)
    {
        ActionElementMap elementMap = null;
        Player player = MyInputManager.GetPlayer();
        Controller controller = MyInputManager.GetLastActiveController();
        if (player != null && controller != null && player.controllers != null && player.controllers.maps != null)
        {
            ControllerMap controllerMap = player.controllers.maps.GetMap(controller, "Default", "Default");
            if (controllerMap != null)
            {
                ActionElementMap[] maps = controllerMap.GetElementMapsWithAction(action);
                if (maps != null && maps.Length > 0) elementMap = maps[0]; // Enumerable.FirstOrDefault
            }
        }
        this.Set(elementMap);
    }
    // RVA: 0x370DD0 VA: 0x180370DD0
    public void Set(ActionElementMap elementMap)
    {
        if (this.rectTransform == null) this.rectTransform = this.GetComponent<RectTransform>();
        this.elementMap = elementMap;
        if (elementMap == null)
        {
            if (this.i_glyph != null) this.i_glyph.enabled = false;
            if (this.t_text != null) this.t_text.enabled = false;
            return;
        }
        if (this.i_glyph == null || this.t_text == null) return;
        this.RefreshGlyphSize();
    }
    // RVA: 0x370AC0 VA: 0x180370AC0
    public void RefreshGlyphSize()
    {
        if (this.elementMap == null) return;
        Sprite sprite = this.elementMap.elementIdentifierGlyph as Sprite;
        this.t_text.enabled = sprite == null;
        this.i_glyph.enabled = sprite != null;
        if (sprite == null) { this.t_text.text = this.elementMap.elementIdentifierName; return; }
        this.i_glyph.sprite = sprite;
        Vector2 size = this.i_glyph.rectTransform.sizeDelta;
        Vector2 result = size;
        if (this.autoHeight && size.y > 60f) result = new Vector2(60f / size.y * size.x, 60f);
        if (this.autoWidth && size.x > 245f) result = new Vector2(245f, 245f / size.x * size.y);
        this.i_glyph.rectTransform.sizeDelta = result;
    }
    // RVA: 0x370EC0 VA: 0x180370EC0
    public MyGlyphDisplay() : base()
    {
        this.autoHeight = true;
        this.autoWidth = true;
        {} return;
    }
}
