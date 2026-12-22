using System;
using System.Collections;
using TMPro;
using UnityEngine;
using Assets.Scripts.UI;
using Assets.Scripts.Saves___Serialization.SaveFiles;

// In-run HUD audit. The HUD root ("HUD", CanvasGroup alpha 1) lives under the overlay
// Canvas on "GameUI" together with CanvasScaler (1920x1080, ScaleWithScreenSize) and a
// GraphicRaycaster, so the Canvas/raycaster/scale setup itself is intact in GeneratedMap.unity.
// What can hide every HUD element at once is UiManager: TryInit() does hud.SetActive(false)
// and only SpawnPlayerPortal.A_PortalClosed re-enables it. Map generation runs from Awake and
// can close the portal in the same Awake pass (skip_portal_animation), before UiManager has
// subscribed, leaving the HUD off for the whole run. Re-apply the visible state once at Start.
public partial class UiManager
{
    public void Start()
    {
        this.RefreshHud();
        UiUtility.RebuildUi(this.transform);
        this.Hd_ReapplyHudVisibility();
        this.StartCoroutine(this.Hd_HudRecovery());
    }

    // The portal intro owns the HUD while it is running (OnPortalOpen hides it and
    // OnPortalClose shows it). Once the game is playing - or when there is no cutscene at
    // all - a still-hidden HUD means the close event was raised before Awake subscribed.
    private void Hd_ReapplyHudVisibility()
    {
        if (this.hud == null) return;
        if (this.hud.activeSelf) return;
        GameManager gameManager = GameManager.Instance;
        if (gameManager == null) return;
        if (gameManager.cutscene && !gameManager.isPlaying) return;
        this.hud.SetActive(true);
    }

    // SpawnPlayerPortal._DoPortal_d__12 shows the HUD only after its last wait. If anything in
    // the intro coroutine throws, cutscene stays true and the HUD stays hidden forever. The
    // intro takes ~7s; give it 15s of unscaled time and then stop trusting it.
    private IEnumerator Hd_HudRecovery()
    {
        float deadline = 15f;
        while (deadline > 0f)
        {
            if (this.hud == null || this.hud.activeSelf) yield break;
            GameManager gameManager = GameManager.Instance;
            if (gameManager == null || !gameManager.cutscene) yield break;
            deadline -= Time.unscaledDeltaTime;
            yield return null;
        }
        if (this.hud != null && !this.hud.activeSelf) this.hud.SetActive(true);
    }
}

public partial class XpAndGoldHUD
{
    // Recovered body throws if SaveManager/config/cfVisualsSettings is not ready yet.
    // This runs inside the multicast events A_XpAdded / A_GoldChange / A_SilverChanged,
    // and one throwing handler stops every later HUD subscriber, so treat "not loaded"
    // as "hud disabled" instead.
    public bool IsActive()
    {
        SaveManager saveManager = SaveManager.__field_Instance;
        if (saveManager == null) return false;
        if (saveManager.config == null) return false;
        if (saveManager.config.cfVisualsSettings == null) return false;
        return saveManager.config.cfVisualsSettings.xp_gold_hud == 1;
    }
}

public partial class KillsAndGoldCounter
{
    // Recovered body only guards the inventory (shows 0 gold when it is missing) and throws
    // when MyPlayer does not exist yet. Update() calls this as soon as Awake queued a gold
    // update, which happens before the player is spawned, so show 0 instead of throwing.
    public void UpdateGoldCounter()
    {
        this.queuedGoldUpdate = false;
        int gold = 0;
        MyPlayer player = MyPlayer.Instance;
        if (player != null && player.inventory != null)
        {
            double floored = Math.Floor(player.inventory.__field_gold);
            gold = floored >= -2147483648d && floored < 2147483648d ? unchecked((int)floored) : int.MinValue;
        }
        string text = string.Format("<size=110%><sprite name=gold></size> {0:N0}", (object)gold);
        if (this.t_gold == null) throw new NullReferenceException();
        this.t_gold.text = text;
    }
}
