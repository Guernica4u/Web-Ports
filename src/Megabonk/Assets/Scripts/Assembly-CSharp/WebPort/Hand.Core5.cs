using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Easing = UnityEngine.UIElements.Experimental.Easing;
using Actors.Enemies;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Menu.Windows;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;

// Hand-ported: level-up and encounter windows, HUD, minimap, charge shrine and coffin.
namespace Assets.Scripts.Camera
{
    public partial class MinimapCamera
    {
        private static Quaternion Flat() => Quaternion.Euler(90f, MyPlayer.Instance.playerInput.cameraRotation.y, 0f);
    }
}

namespace Assets.Scripts.UI.HUD
{
    public partial class ObjectiveUi
    {
    }

    public partial class ScoreUi
    {
    }
}

namespace Assets.Scripts.UI.InGame.Rewards
{
    public partial class EncounterData
    {
    }

    public partial class EncounterOffer
    {
    }
}

public partial class ChargeShrine
{
    private float ChargeTimeNow()
        => MyPlayer.Instance != null && MyPlayer.Instance.inventory.itemInventory.GetItem(EItem.Wrench) is ItemWrench w
            ? Mathf.Clamp(this.chargeTime - w.GetChargeSpeedIncrease() * this.chargeTime, 0.2f, this.chargeTime) : this.chargeTime;
}

public partial class EncounterUi
{

    private static int NumberKey()
    {
        for (int i = 4; i >= 0; i--) if (Input.GetKeyDown(KeyCode.Alpha1 + i)) return i;
        return -1;
    }
}

public partial class InteractableCoffin
{
    private void Storm(bool on)
    {
        foreach (ParticleSystem p in this.stormParticles) { ParticleSystem.EmissionModule e = p.emission; e.enabled = on; }
    }
}

public partial class LevelupScreen
{
}

public partial class PlayerFx
{
    private GameObject Burst(GameObject prefab, Quaternion rotation, float speed)
    {
        GameObject o = ParticleSpawner.SpawnParticles(prefab, this.playerMovement.feet.position, rotation);
        if (o == null || !o.TryGetComponent(out ParticleSystem ps)) return o;
        ParticleSystem.VelocityOverLifetimeModule v = ps.velocityOverLifetime;
        Vector3 vel = this.playerMovement.rb.velocity;
        v.x = vel.x * speed;
        v.z = vel.z * speed;
        return o;
    }
}

public partial class UpgradeButton
{
}

public partial class UpgradeInventoryUI
{
    private InventoryItemPrefabUI Slot(List<InventoryItemPrefabUI> list, int i, Transform parent)
    {
        while (list.Count <= i) list.Add(UnityEngine.Object.Instantiate(this.itemContainerPrefab, parent).GetComponent<InventoryItemPrefabUI>());
        list[i].gameObject.SetActive(true);
        return list[i];
    }
}

public partial class UpgradePicker
{
}

public partial class XpBarUI
{
    private static float Ratio(PlayerXp xp) => (float)XpUtility.XpOnCurrentLevel(xp.GetXpInt()) / XpUtility.XpToNextLevelTotal(xp.GetXpInt());
}
