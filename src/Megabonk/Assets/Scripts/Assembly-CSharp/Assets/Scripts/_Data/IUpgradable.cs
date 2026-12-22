// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5381

using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts._Data
{

    public partial interface IUpgradable
    {
        string GetName();
        string GetUpgradeDescription(int level, List<StatModifier> upgradeOffer, ERarity rarity);
        Texture GetIcon();
        int GetLevel();
        int GetMaxLevel();
        List<StatModifier> GetUpgradeOffer(ERarity rarity);
    }
}
