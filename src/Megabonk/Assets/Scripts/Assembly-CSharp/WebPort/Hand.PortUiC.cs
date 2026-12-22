using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;

// Hand-ported UI members. Lost constants were recovered from the machine code.
public partial class CharacterStatsUI
{
}

public partial class ChestOpening
{
    // iterator state machine for AnimateEffects: reveal the chest fx tier by tier, then the
    // item-shine / audio buildup, with a short wait between tiers.
    public sealed partial class _AnimateEffects_d__54
    {

        private bool UiC_Buildup(ChestOpening chest)
        {
            AudioClip clip;
            switch (this.itemData.rarity)
            {
                case EItemRarity.Common: clip = chest.buildupCommon; break;
                case EItemRarity.Rare: clip = chest.buildupRare; break;
                case EItemRarity.Epic: clip = chest.buildupEpic; break;
                default: clip = chest.buildupLegendary; break;
            }
            chest.sfxBuildup.clip = clip;
            if (this.itemData.rarity == EItemRarity.Corrupted)
            {
                chest.sfxBuildup.clip = chest.buildupLegendary;
            }
            chest.sfxBuildup.Play();
            chest.backgroundParticles.SetActive(true);
            chest.spinning = true;
            chest.opened = true;
            chest.backgroundGlow.enableEmission = true;
            this.__2__current = null;
            this.__1__state = 5;
            return true;
        }
    }

    // iterator state machine for AnimateOpening: run the effects, then shake and wait while the
    // chest spins (skippable), then freeze on the final item and notify listeners.
    public sealed partial class _AnimateOpening_d__48
    {
    }
}

public partial class ItemsHud
{
}

public partial class KillsAndGoldCounter
{
}

public partial class MicrowaveUi
{
}

public partial class MinimapArrow
{
}

public partial class MinimapPlayerIcon
{
}

public partial class NewRecordUI
{
}

public partial class ObjectiveArrow
{
}

public partial class TimeFreezeUi
{
}

public partial class StonksText
{
}

public partial class ZapBar
{
}

public partial class EncounterButton
{
}
