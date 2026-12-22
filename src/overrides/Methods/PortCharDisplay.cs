using UnityEngine;

// Hand-ported from the native body. The machine code builds a Vector3 (0, PI, 0) and calls the
// RADIAN Euler (Quaternion.Internal_FromEulerRad) - PI radians around Y - then stores the result as
// the preview root's LOCAL rotation (Transform.set_localRotation). Quaternion.Euler(0, 180, 0) is the
// same rotation expressed in degrees, which is what the menu camera needs: it sits on the -Z side of
// the character (MainMenu camera target 241.4, 20.96, 31.46 vs character 241.76, 16.93, 43.83), so the
// model has to be turned half a turn to face it.
public partial class CharacterDisplay
{
    public void OnCharacterSelected(CharacterData characterData)
    {
        if (characterData == null || this.currentCharacter == characterData) return;
        CharacterData c = characterData.isEnabled ? characterData : null;
        this.currentCharacter = c;
        this.playerRenderer.SetCharacter(c, null, Vector3.zero);
        this.playerRenderer.SetIdle();
        this.playerRenderer.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        if (!MyAchievements.IsUnlocked(c, out string requirement)) this.playerRenderer.SetMaterial(this.lockedMaterial);
    }
}
