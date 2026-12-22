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
}

public partial class HoverHighlight
{
}

public partial class DynamicWindows
{
}

public partial class SelectionGroupToggleSingleButtonChallenge
{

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
