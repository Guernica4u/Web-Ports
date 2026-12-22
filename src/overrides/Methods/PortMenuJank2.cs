using UnityEngine;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;

// Hand-ported menu hot paths, round 2: per-frame UI members whose recovered bodies still
// threw on ordinary menu states, plus the challenge-button refresh that runs on every
// selection change. Reconstructed from the native disassembly.
// Where the original binary dereferenced a serialized/scene reference that can genuinely
// be null (missing icon/label/overlay on a prefab) the guard returns early instead of
// throwing; the comment on each guard marks the spot where the binary would have thrown.

public abstract partial class SelectionButton
{
    // RVA: 0x557F90 VA: 0x180557F90
    public void Update()
    {
        if (this.i_icon == null) return;               // binary: NRE on missing icon
        Transform icon = this.i_icon.transform;
        if (icon == null) return;
        bool big = this.selected || this.clicked;
        // icon: target 1.1 while selected/clicked, else 0.9, at 6x speed
        icon.localScale = Vector3.Lerp(icon.localScale, big ? Vector3.one * 1.1f : Vector3.one * 0.9f, Mathf.Clamp01(Time.deltaTime * 6f));
        if (this.t_name == null) return;               // binary: NRE on missing name label
        Transform name = this.t_name.transform;
        if (name == null) return;
        // name: target 1.1 while selected/clicked, else 1.0, at 10x speed
        name.localScale = Vector3.Lerp(name.localScale, big ? Vector3.one * 1.1f : Vector3.one, Mathf.Clamp01(Time.deltaTime * 10f));
    }
}

public partial class HoverHighlight
{
    // RVA: 0x5688A0 VA: 0x1805688A0
    public void Update()
    {
        if (this.rectTransform == null) return;        // binary: NRE on missing RectTransform
        Rect rect = this.rectTransform.rect;
        Vector3 local = this.rectTransform.InverseTransformPoint(Input.mousePosition);
        // inside the rect: [xMin, xMin+width) x [yMin, yMin+height)
        bool inside = local.x >= rect.xMin && local.x < rect.xMin + rect.width
                   && local.y >= rect.yMin && local.y < rect.yMin + rect.height;
        if (inside)
        {
            if (this.mouseOver) return;
            this.mouseOver = true;
            if (this.graphic == null) return;          // binary: NRE on missing graphic
            this.graphic.color = this.highlightColor;
        }
        else
        {
            if (!this.mouseOver) return;
            this.mouseOver = false;
            if (this.graphic == null) return;          // binary: NRE on missing graphic
            this.graphic.color = this.defaultColor;
        }
    }
}

public partial class DynamicWindows
{
    // RVA: 0x517930 VA: 0x180517930
    public void Update()
    {
        if (this.contentParent == null) return;        // binary: NRE on missing content parent
        int childCount = this.contentParent.childCount;
        if (this.overlay == null) return;              // binary: NRE on missing overlay
        // more than the base child means there is a window: show the overlay, otherwise hide it
        if (childCount > 1)
        {
            if (!this.overlay.gameObject.activeSelf) this.overlay.gameObject.SetActive(true);
        }
        else
        {
            if (this.overlay.gameObject.activeSelf) this.overlay.gameObject.SetActive(false);
        }
    }
}

public partial class SelectionGroupToggleSingleButtonChallenge
{
    // RVA: 0x372370 VA: 0x180372370
    public void Set(ChallengeData challengeData)
    {
        this.__field_challengeData = challengeData;
        if (challengeData == null) return;             // binary: NRE on null challenge data
        if (challengeData.CanShow()) this.Mj2_Show();
        else this.Mj2_Hide();
    }

    // RVA: 0x3721F0 VA: 0x1803721F0
    public void SetVisible()
    {
        this.Mj2_Show();
    }

    // RVA: 0x3720C0 VA: 0x1803720C0
    public void SetHidden()
    {
        this.Mj2_Hide();
    }

    // shared tail of Set/SetVisible: fill the labels and overlays for a showable challenge
    private void Mj2_Show()
    {
        if (this.__field_challengeData == null) return; // binary: NRE on null challenge data
        string displayName = this.__field_challengeData.GetDisplayName();
        if (this.t_name == null) return;                // binary: NRE on missing name label
        this.t_name.text = displayName;
        string silver = string.Concat("<sprite name=silver> ", this.__field_challengeData.GetSilverMultiplier(), "x");
        if (this.t_silver == null) return;              // binary: NRE on missing silver label
        this.t_silver.text = silver;
        bool unlocked = MyAchievements.IsUnlocked(this.__field_challengeData);
        if (this.completedIcon == null) return;         // binary: NRE on missing completed icon
        this.completedIcon.SetActive(unlocked);
        unlocked = MyAchievements.IsUnlocked(this.__field_challengeData);
        if (this.completedOverlay == null) return;      // binary: NRE on missing completed overlay
        this.completedOverlay.SetActive(unlocked);
        if (this.disabledOverlay == null) return;       // binary: NRE on missing disabled overlay
        this.disabledOverlay.SetActive(false);
        this.__field_canSelect = true;
    }

    // shared tail of Set/SetHidden: fill the labels and overlays for a hidden challenge
    private void Mj2_Hide()
    {
        if (this.t_name == null) return;                // binary: NRE on missing name label
        this.t_name.text = "??";
        if (this.t_silver == null) return;              // binary: NRE on missing silver label
        this.t_silver.text = "";
        bool unlocked = MyAchievements.IsUnlocked(this.__field_challengeData);
        if (this.completedIcon == null) return;         // binary: NRE on missing completed icon
        this.completedIcon.SetActive(unlocked);
        unlocked = MyAchievements.IsUnlocked(this.__field_challengeData);
        if (this.completedOverlay == null) return;      // binary: NRE on missing completed overlay
        this.completedOverlay.SetActive(unlocked);
        if (this.disabledOverlay == null) return;       // binary: NRE on missing disabled overlay
        this.disabledOverlay.SetActive(true);
        this.__field_canSelect = false;
    }
}
