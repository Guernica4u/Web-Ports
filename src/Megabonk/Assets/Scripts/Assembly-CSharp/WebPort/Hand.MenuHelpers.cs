using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Progression;

// Hand-ported from the recovered bodies and the machine code (constants read from the disassembly).
public partial class AlertIcon
{
}

public partial class ButtonTextWrapper
{
}

public partial class ToolTip
{
}

public partial class UiTextPopup
{
}

public partial class UiFocusManager
{
}

public partial class ResolutionListener
{
}

public partial class LeaderboardResetTimer
{
}

public partial class ItemPurchasedUI
{
}

public partial class SkinData
{
}

public partial class ChallengeData
{
}

public partial class MyButtonQuest
{
}

public partial class UnlockContainer
{
}

public partial class UnlocksFooter
{
}

namespace Assets.Scripts.Inventory__Items__Pickups
{
    using Assets.Scripts.Inventory__Items__Pickups.Items;

    public partial class Rarity
    {

        static int Roll(float[] w)
        {
            float r = UnityEngine.Random.Range(0f, 1f), acc = 0f;
            for (int i = 0; i < w.Length; i++) { acc += w[i]; if (acc >= r) return i; }
            return -1;
        }

        static readonly ERarity[] offerRarities = { ERarity.Common, ERarity.Uncommon, ERarity.Rare, ERarity.Epic, ERarity.Legendary };
    }
}

namespace Assets.Scripts.Saves___Serialization.Progression
{
    public partial class MapProgress
    {
    }
}

namespace MilkShake
{
    public partial class ShakeParameters
    {
    }

    public partial class ShakeInstance
    {
    }

    public partial class Shaker
    {
    }
}

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks
{
    public partial class WeaponAttack
    {
    }
}
