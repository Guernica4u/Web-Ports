using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Utility;

// Hand-ported menu hot paths: the members that run every frame (or on every hover /
// selection change) and whose recovered bodies still threw on ordinary menu states.
// Reconstructed from the native disassembly; throw paths that only exist because the
// decompiler lost a value are replaced by early returns, everything else follows the asm.
public partial class SelectionArrow
{
    // RVA: 0x5787F0 VA: 0x1805787F0
    public void OnButtonHover(RectTransform button)
    {
        if (button == null) return;
        this.selectedRect = button;
        this.UpdatePosition();
        if (this.rectTransform == null) return;
        this.rectTransform.sizeDelta = this.newSize;
    }

    // RVA: 0x578C40 VA: 0x180578C40
    public void UpdatePosition()
    {
        if (this.selectedRect == null) return;
        Vector2 size = this.selectedRect.sizeDelta;
        Vector3 scale = this.selectedRect.localScale;
        // the asm writes newSize.y first, then newSize.x, both scaled by localScale.x
        this.newSize.y = scale.x * size.y + this.sizeOffset;
        this.newSize.x = scale.x * size.x + this.sizeOffset;
        Rect rect = this.selectedRect.rect;
        Vector3 center = new Vector3(rect.xMin + rect.width * 0.5f, rect.yMin + rect.height * 0.5f, 0f);
        Vector3 world = this.selectedRect.TransformPoint(center);
        if (this.rectTransform == null) return;
        this.rectTransform.position = world;
    }

    // RVA: 0x578370 VA: 0x180578370
    public void CheckVisibility()
    {
        if (this.renderer == null) return;
        if (this.selectedRect == null)
        {
            if (this.renderer.enabled) this.renderer.enabled = false;
            return;
        }
        if (!this.renderer.enabled) this.renderer.enabled = true;
    }

    // RVA: 0x578BE0 VA: 0x180578BE0
    public void Refresh()
    {
        this.OnButtonHover(this.selectedRect);
    }

    // RVA: 0x578520 VA: 0x180578520
    public void Hide()
    {
        this.selectedRect = null;
        this.CheckVisibility();
    }

    // RVA: 0x578BE0 VA: 0x180578BE0
    public void OnResolutionChanged(int i)
    {
        this.OnButtonHover(this.selectedRect);
    }

    // RVA: 0x578BE0 VA: 0x180578BE0
    public void OnWindowOpened(Window window)
    {
        this.OnButtonHover(this.selectedRect);
    }
}

public partial class AutoScrollRect
{
    // RVA: 0x363AA0 VA: 0x180363AA0
    public void ManualRefresh()
    {
        if (this.lastSelected == null) return;
        this.EnsureVisible(this.lastSelected.GetComponent<RectTransform>(), 20f);
    }
}

public partial class HoverAnimations
{
    // RVA: 0x3562A0 VA: 0x1803562A0
    public void Update()
    {
        MyPlayer player = MyPlayer.Instance;
        if (player == null) return;
        PlayerMovement movement = player.playerMovement;
        if (movement == null) return;

        // pitch follows horizontal speed: target = clamp01(speed / 60) * 6 + 1
        float speedFactor = Mathf.Clamp01(movement.GetSpeedHorizontal() / 60f);
        this.currentPitch = Mathf.Lerp(this.currentPitch, speedFactor * 6f + 1f, Mathf.Clamp01(MyTime.deltaTime * 2f));

        // 0.6 Hz triangle wave over a 0.3 s period drives the hover-loop pitch
        float t = MyTime.time * 0.6f;
        t -= Mathf.Floor(t / 0.3f) * 0.3f;
        if (this.audioHoverLoop == null) return;
        this.audioHoverLoop.pitch = 0.15f - Mathf.Abs(t - 0.15f) + this.currentPitch;

        player = MyPlayer.Instance;
        if (player == null || player.playerMovement == null) return;
        if (this.audioSpin == null) return;
        float target = !player.playerMovement.grounded && !player.playerMovement.IsCrouching() ? 0.09f : 0f;
        this.audioSpin.volume = Mathf.Lerp(this.audioSpin.volume, target, Mathf.Clamp01(MyTime.deltaTime * 7f));
    }

    // RVA: 0x355B70 VA: 0x180355B70
    public void LateUpdate()
    {
        float sin = Mathf.Sin(MyTime.time * this.sinSpeed);
        float bob = (sin * 0.5f + 0.5f) * this.height;
        if (this.player == null) return;
        Transform t = this.player.transform;
        if (t == null) return;
        t.localPosition = this.defaultPos + Vector3.up * bob + Vector3.down * this.currentLandingOffset;
        this.landingOffset = Mathf.Lerp(this.landingOffset, 0f, Mathf.Clamp01(MyTime.deltaTime * this.landingResetSpeed));
        this.currentLandingOffset = Mathf.Lerp(this.currentLandingOffset, this.landingOffset, Mathf.Clamp01(MyTime.deltaTime * this.landingSpeed));
        this.LeanRotation();
    }

    // RVA: 0x355900 VA: 0x180355900
    public void FixedUpdate()
    {
        MyPlayer player = MyPlayer.Instance;
        if (player == null || player.playerMovement == null) return;
        Vector3 velocity = player.playerMovement.GetVelocity();
        float fallSpeed = velocity.y - this.lastVelY;
        if (fallSpeed > this.minLandingSpeed || fallSpeed < -this.minLandingSpeed)
        {
            if (this.nextLandingReadyTime <= MyTime.time)
            {
                this.nextLandingReadyTime = MyTime.time + this.landingInterval;
                // only a hard landing (positive speed) squashes the character
                if (fallSpeed >= this.minLandingSpeed)
                {
                    float amount = Mathf.Clamp01((fallSpeed - this.minLandingSpeed) / (this.maxLandingSpeed - this.minLandingSpeed));
                    this.landingOffset = Mathf.Lerp(this.minLandingOffset, this.maxLandingOffset, amount);
                    this.currentPitch -= Mathf.Max(amount * 0.5f, 0.2f);
                }
            }
        }
        this.lastVelY = velocity.y;
    }
}

namespace Assets.Scripts.Managers
{
    public partial class ButtonManager
    {
        // RVA: 0x419230 VA: 0x180419230
        public static void Refresh()
        {
            ButtonManager.ForceHoverButton(ButtonManager.selectedButton2);
        }

        // RVA: 0x419290 VA: 0x180419290
        public static void SetFirstButton(MyButton button)
        {
            if (EventSystem.current == null) return;
            if (button == null || button.gameObject == null) return;
            ButtonManager.ForceHoverButton(button);
        }

        // RVA: 0x418FA0 VA: 0x180418FA0
        public static void ForceHoverButton(MyButton btn)
        {
            if (!ButtonManager.enabled) return;
            if (btn == null) return;
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(btn.gameObject);
            if (ButtonManager.selectedButton2 != null) ButtonManager.selectedButton2.StopHover();
            ButtonManager.selectedButton2 = btn;
            btn.StartHover();
            if (ButtonManager.A_ButtonHover != null) ButtonManager.A_ButtonHover(btn);
        }

        // RVA: 0x419430 VA: 0x180419430
        public static void StartedHoveringButton(MyButton button)
        {
            if (ButtonManager.selectedButton2 != null) ButtonManager.selectedButton2.StopHover();
            ButtonManager.selectedButton2 = button;
            if (button == null) return;
            button.StartHover();
            if (ButtonManager.A_ButtonHover != null) ButtonManager.A_ButtonHover(button);
        }

        // RVA: 0x419380 VA: 0x180419380
        public static void SetNull()
        {
            ButtonManager.selectedButton2 = null;
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        }

        // RVA: 0x4191E0 VA: 0x1804191E0
        public static MyButton GetCurrentButton()
        {
            return ButtonManager.selectedButton2;
        }
    }
}

public partial class SelectionGroupToggleSingleButton
{
    // RVA: 0x372BB0 VA: 0x180372BB0
    public void Select()
    {
        this.__field_isSelected = true;
        if (this.enableOnSelect == null) return;
        foreach (GameObject go in this.enableOnSelect)
            if (go != null) go.SetActive(true);
    }

    // RVA: 0x372B50 VA: 0x180372B50
    public void Deselect()
    {
        this.__field_isSelected = false;
        if (this.enableOnSelect == null) return;
        foreach (GameObject go in this.enableOnSelect)
            if (go != null) go.SetActive(false);
    }

    // RVA: 0x372AC0 VA: 0x180372AC0
    public void CanSelect(bool b)
    {
        this.__field_canSelect = b;
        if (this.unselectableOverlay == null) return;
        this.unselectableOverlay.SetActive(!b);
    }
}

public partial class SelectionGroupToggleSingleButtonTier
{
    // RVA: 0x372700 VA: 0x180372700 Slot: 7
    public override void OnClick()
    {
        if (this.alert == null || !this.alert.activeSelf) return;
        MapProgress progress;
        SaveManager save = SaveManager.__field_Instance;
        if (save != null && save.progression != null && save.progression.menuMeta != null && this.runConfig != null && this.runConfig.mapData != null
            && save.progression.menuMeta.mapsProgress.TryGetValue(this.runConfig.mapData.eMap, out progress)
            && progress != null && progress.tierNotifications != null)
        {
            progress.tierNotifications.Remove(this.transform.GetSiblingIndex());
        }
        this.alert.SetActive(false);
    }
}

public partial class SelectionGroupToggleSingle
{
    // RVA: 0x579060 VA: 0x180579060
    public void FindButtons()
    {
        this.buttons = this.GetComponentsInChildren<SelectionGroupToggleSingleButton>().ToList();
        if (this.registeredButtons == null) this.registeredButtons = new HashSet<SelectionGroupToggleSingleButton>();
        foreach (SelectionGroupToggleSingleButton b in this.buttons)
        {
            if (this.registeredButtons.Contains(b)) continue;
            this.registeredButtons.Add(b);
            Button button = b.GetComponent<Button>();
            if (button != null && button.onClick != null) button.onClick.AddListener(() => this.OnButtonSelect(b));
            if (b != this.lastButton) b.Deselect();
        }
    }

    // RVA: 0x579680 VA: 0x180579680
    public void SelectButton(SelectionGroupToggleSingleButton btn)
    {
        if (btn == null) return;
        btn.Select();
        if (this.__field_selectedButtons == null) return;
        this.__field_selectedButtons.Add(btn);
        this.lastButton = btn;
    }

    // RVA: 0x578FC0 VA: 0x180578FC0
    public void DeselectButton(SelectionGroupToggleSingleButton btn)
    {
        if (btn == null) return;
        btn.Deselect();
        if (this.__field_selectedButtons != null) this.__field_selectedButtons.Remove(btn);
    }

    // RVA: 0x579750 VA: 0x180579750
    public void SetNone()
    {
        if (this.__field_selectedButtons == null) return;
        foreach (SelectionGroupToggleSingleButton b in this.__field_selectedButtons)
            if (b != null) b.Deselect();
        this.__field_selectedButtons = new List<SelectionGroupToggleSingleButton>();
    }

    // RVA: 0x5795B0 VA: 0x1805795B0
    public void OnButtonSelect(SelectionGroupToggleSingleButton newBtn)
    {
        if (newBtn == null || !newBtn.__field_canSelect) return;
        if (this.canSelectMultiple)
        {
            if (!newBtn.__field_isSelected) this.SelectButton(newBtn);
            else if (this.canSelectNothing) this.DeselectButton(newBtn);
            else if (this.__field_selectedButtons != null && this.__field_selectedButtons.Count > 1) this.DeselectButton(newBtn);
        }
        else if (!newBtn.__field_isSelected)
        {
            this.DeselectButton(this.lastButton);
            this.SelectButton(newBtn);
        }
        else if (this.canSelectNothing)
        {
            this.DeselectButton(newBtn);
        }
        if (this.A_ButtonSelected != null) this.A_ButtonSelected(newBtn);
    }

    // RVA: 0x579450 VA: 0x180579450
    public SelectionGroupToggleSingleButton GetButton(int index)
    {
        if (index < 0 || this.buttons == null) return null;
        if (index >= this.buttons.Count) return null;
        return this.buttons[index];
    }

    // RVA: 0x579350 VA: 0x180579350
    public void ForceSelect(int index)
    {
        if (this.buttons == null) return;
        if (index < 0 || index >= this.buttons.Count) return;
        SelectionGroupToggleSingleButton btn = this.buttons[index];
        if (btn == null || !btn.__field_canSelect) return;
        if (this.canSelectMultiple)
        {
            if (!btn.__field_isSelected) this.SelectButton(btn);
            else if (this.canSelectNothing) this.DeselectButton(btn);
            else if (this.__field_selectedButtons != null && this.__field_selectedButtons.Count > 1) this.DeselectButton(btn);
        }
        else if (!btn.__field_isSelected)
        {
            this.DeselectButton(this.lastButton);
            this.SelectButton(btn);
        }
        else if (this.canSelectNothing)
        {
            this.DeselectButton(btn);
        }
        if (this.A_ButtonSelected != null) this.A_ButtonSelected(btn);
    }

    // RVA: 0x5794D0 VA: 0x1805794D0
    public int GetSelectedIndex()
    {
        if (this.buttons == null) return 0;
        for (int i = 0; i < this.buttons.Count; i++)
            if (this.lastButton == this.buttons[i]) return i;
        return 0;
    }
}
