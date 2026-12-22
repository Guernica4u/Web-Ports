using System;
using UnityEngine;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Utility;

// Hand-ported stage-progression members. Bodies were recovered from the decompiled output and the
// machine code (python tools/disasm.py), which is where the lost constants come from.
public partial class InteractableCrypt
{
    public override bool Interact()
    {
        if (this.isDone) return false;

        MyPlayer player = MyPlayer.Instance;
        if (player.inventory.itemInventory.GetAmount(EItem.CryptKey) >= 4)
        {
            this.isDone = true;
            MyPlayer.Instance.isTeleporting = true;
            TransitionUI.Instance.StartTransition(new Action(this.Teleport), 0.25f, 0f);
            AudioManager.Instance.PlayDungeonDoorEnter();
            MyPlayer.Instance.minimapCameraScript.RemoveArrow(this.transform);
            return true;
        }

        // RVA 0x4C8F56: the decompiler had turned the popup's 0.75f scale into (long)(0.75f) == 0,
        // which made the "need 4 crypt keys" popup invisible.
        AlwaysUi.Instance.UiTextPopup.SetText(
            this.stringFailed.GetLocalizedString(),
            new Vector3(Screen.width * 0.55f, Screen.height * 0.55f, 0f),
            MyColorUtility.interactDisabledOutlineColor, 0.75f);
        return false;
    }
}

public partial class InteractableBossSpawner
{
    public void OnInteractable(BaseInteractable interactable, bool success)
    {
        // RVA 0x4C5DF0: the raw type-depth/type-hierarchy sequence is the `is` check below.
        if (!success || interactable == null) return;
        if (!(interactable is InteractableShrineCursed)) return;
        this.bossCurseFx.SetActive(true);
    }
}
