using System;
using System.Collections.Generic;
using UnityEngine;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Audio.Music;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Managers;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;

// Hand-ported runtime members for InteractableShadyGuy and MusicController.
//
// Every body below was checked against the native x64 code (tools/disasm.py). The decompiler
// turned the compiler's implicit null checks into explicit `throw new NullReferenceException()`
// (and `Delegate.Remove` casts into `throw new InvalidCastException()`). Those throws are NOT
// original logic: the original C# has plain dereferences there, so a missing reference really did
// NRE on the desktop build. The bodies below restore the original code. For the per-frame
// MusicController paths a missing scene reference is logged once and skipped instead of killing
// the frame loop in the browser; those spots are marked with a comment.
public partial class InteractableShadyGuy
{
    // RVA: 0x4CD230 VA: 0x1804CD230
    public void FindItems()
    {
        this.items = InventoryUtility.GetRandomItemsShadyGuy(this.rarity);
        this.pricesMultipliers = new float[this.items.Count];
        for (int i = 0; i < this.items.Count; i++)
        {
            this.pricesMultipliers[i] = UnityEngine.Random.Range(0.5f, 1.5f);
        }
        this.UpdatePrices();
    }

    // RVA: 0x4CD4C0 VA: 0x1804CD4C0
    public void OnDestroy()
    {
        base.OnDestroy();
        UpgradePicker.A_ShadyGuyDone -= this.OnShadyGuyDone;
    }

    // RVA: 0x4CD400 VA: 0x1804CD400 Slot: 4
    public override bool Interact()
    {
        InteractableShadyGuy.currentlyInteracting = this;
        this.UpdatePrices();
        // Original dereferences UiManager.Instance.encounterWindows (NRE if unbound).
        UiManager.Instance.encounterWindows.AddEncounter(EEncounter.ShadyGuy);
        return false;
    }

    // RVA: 0x4CD5F0 VA: 0x1804CD5F0
    public void OnShadyGuyDone()
    {
        if (InteractableShadyGuy.currentlyInteracting != this) return;
        AudioManager.Instance.purchaseSfx.Play(0f, 1f);
        this.done = true;
        this.Invoke("Disappear", 1f);
        foreach (GameObject gameObject in this.hideAfterPurchase)
        {
            gameObject.SetActive(false);
        }
        InteractableShadyGuy.currentlyInteracting = null;
        Action<InteractableShadyGuy> action = InteractableShadyGuy.A_ShadyGuyDone;
        if (action != null) action(this);
    }

    // RVA: 0x4CCFE0 VA: 0x1804CCFE0
    public void Disappear()
    {
        UnityEngine.Object.Destroy(this.transform.parent.gameObject);
        this.smokeFx.transform.SetParent(null);
        this.smokeFx.GetComponent<AudioSource>().enabled = true;
        this.smokeFx.SetActive(true);
        DestroyObject destroyObject = this.smokeFx.AddComponent<DestroyObject>();
        destroyObject.time = 2f;
        EffectManager.Instance.PopupText(
            LocalizationUtility.GetLocalizedString("Game_Interactables", "SHADY_GUY_LEAVE"),
            Color.white,
            this.hideAfterPurchase[1].transform.position,
            22);
    }
}

public partial class MusicController
{
    private static readonly HashSet<string> Mr_logged = new HashSet<string>();

    private static void Mr_Log(string message)
    {
        if (Mr_logged.Add(message)) Debug.LogWarning("[Mu] " + message);
    }

    // RVA: 0x35A110 VA: 0x18035A110
    public void Update()
    {
        if (this.isPlayingIntro)
        {
            // Original dereferences musicSource and currentTrack directly.
            if (this.musicSource == null)
            {
                Mr_Log("Update: musicSource is null; intro skipped");
                this.isPlayingIntro = false;
            }
            else if (this.musicSource.time >= this.introLength - 0.02f || !this.musicSource.isPlaying)
            {
                if (this.currentTrack == null)
                {
                    Mr_Log("Update: currentTrack is null; intro skipped");
                    this.isPlayingIntro = false;
                }
                else
                {
                    this.musicSource.clip = this.currentTrack.loop;
                    this.musicSource.loop = true;
                    this.musicSource.Play();
                    this.isPlayingIntro = false;
                }
            }
        }

        this.UpdateZoneInfluences();
        this.volumeMultiplier = Mathf.Lerp(this.volumeMultiplier, this.desiredVolumeMultiplier, Mathf.Clamp01(Time.deltaTime * 3f));
        if (this.musicSource != null)
        {
            this.musicSource.volume = this.volumeMultiplier * this.desiredVolume * this.zoneMultiplier;
        }
        else
        {
            Mr_Log("Update: musicSource is null");
        }
        this.UpdateDesiredLowpass();
        if (this.lowpassFilter != null)
        {
            this.lowpassFilter.cutoffFrequency = Mathf.Lerp(this.lowpassFilter.cutoffFrequency, this.desiredLowpass, Mathf.Clamp01(Time.deltaTime * 8f));
        }
        else
        {
            Mr_Log("Update: lowpassFilter is null");
        }
        this.UpdatePitch();
    }

    // RVA: 0x359130 VA: 0x180359130
    public void OnMainMenu()
    {
        this.currentDangerPitch = 1f;
        if (this.zoneInfluences != null) this.zoneInfluences.Clear();
        else Mr_Log("OnMainMenu: zoneInfluences is null");
        this.zoneMultiplier = 1f;
        this.PlayMusicTrack(this.menuMusicTrack);
        this.desiredVolume = 0.75f;
        if (this.musicSource != null) this.musicSource.volume = 0.75f;
        else Mr_Log("OnMainMenu: musicSource is null");
        // Original dereferences DataManager.Instance.unsortedMusic directly.
        DataManager dataManager = DataManager.Instance;
        if (dataManager == null)
        {
            Mr_Log("OnMainMenu: DataManager.Instance is null");
            return;
        }
        if (dataManager.unsortedMusic == null)
        {
            Mr_Log("OnMainMenu: DataManager.unsortedMusic is null");
            return;
        }
        foreach (MusicTrack musicTrack in dataManager.unsortedMusic)
        {
            if (musicTrack == null) continue;
            if (musicTrack != this.menuMusicTrack) musicTrack.UnloadFromMemory();
        }
    }

    // RVA: 0x359540 VA: 0x180359540
    public void PlayMenuTrack()
    {
        if (this.zoneInfluences != null) this.zoneInfluences.Clear();
        else Mr_Log("PlayMenuTrack: zoneInfluences is null");
        this.zoneMultiplier = 1f;
        this.PlayMusicTrack(this.menuMusicTrack);
        this.desiredVolume = 0.75f;
        if (this.musicSource != null) this.musicSource.volume = 0.75f;
        else Mr_Log("PlayMenuTrack: musicSource is null");
    }

    // RVA: 0x359370 VA: 0x180359370
    public void OnSceneTransitionStart()
    {
        if (this.zoneInfluences != null) this.zoneInfluences.Clear();
        else Mr_Log("OnSceneTransitionStart: zoneInfluences is null");
        this.zoneMultiplier = 1f;
        this.desiredVolumeMultiplier = 0f;
    }

    // RVA: 0x359C90 VA: 0x180359C90
    public void UpdatePitch()
    {
        MyPlayer myPlayer = MyPlayer.Instance;
        if (myPlayer == null)
        {
            this.Mr_ResetPitchToDefault();
            return;
        }

        // Original dereferences SaveManager.Instance.config.cfVisualsSettings directly.
        SaveManager saveManager = SaveManager.Instance;
        if (saveManager != null && saveManager.config != null && saveManager.config.cfVisualsSettings != null &&
            saveManager.config.cfVisualsSettings.low_hp_effects != 0)
        {
            if (myPlayer.playerEffects != null)
            {
                float dangerRatio = myPlayer.playerEffects.GetDangerRatioMusic();
                if (dangerRatio > 0.01f)
                {
                    float targetPitch = (1f - dangerRatio * 0.25f) * this.defaultPitch;
                    this.currentDangerPitch = Mathf.Lerp(this.currentDangerPitch, targetPitch, Mathf.Clamp01(Time.deltaTime * 0.5f));
                }
                else if (this.currentDangerPitch >= 0.99f)
                {
                    this.currentDangerPitch = 1f;
                }
                else
                {
                    this.currentDangerPitch = Mathf.Lerp(this.currentDangerPitch, 1f, Mathf.Clamp01(Time.deltaTime + Time.deltaTime));
                }
                if (this.musicSource != null) this.musicSource.pitch = this.currentDangerPitch;
                else Mr_Log("UpdatePitch: musicSource is null");
                return;
            }
            // Original NREs here; fall back to the default pitch instead.
            Mr_Log("UpdatePitch: MyPlayer.playerEffects is null");
        }
        this.Mr_ResetPitchToDefault();
    }

    private void Mr_ResetPitchToDefault()
    {
        if (this.musicSource == null)
        {
            Mr_Log("UpdatePitch: musicSource is null");
            return;
        }
        // `!=` on floats is true for NaN, matching the original ucomiss jp/je pair.
        if (this.musicSource.pitch != this.defaultPitch) this.musicSource.pitch = this.defaultPitch;
    }

    // RVA: 0x3598F0 VA: 0x1803598F0
    public void UpdateDesiredLowpass()
    {
        if (this.nextCheckTime > Time.time) return;
        this.desiredLowpass = 22000f;
        this.nextCheckTime = Time.time + this.checkCooldown;
        if (MyTime.paused) this.desiredLowpass = (float)this.lowpassLow;

        MapData currentMap = MapController.currentMap;
        if (currentMap != null && currentMap.eMap == EMap.Graveyard)
        {
            // Original checks RsgController.Instance != null, then dereferences roomBoss.
            RsgController rsgController = RsgController.Instance;
            if (rsgController != null && rsgController.roomBoss != null && rsgController.roomBoss.isBossDefeated)
            {
                // Original dereferences GameManager.Instance directly.
                if (GameManager.Instance != null && !GameManager.Instance.IsFinalSwarm())
                    this.desiredLowpass = (float)this.lowpassLow;
                else if (GameManager.Instance == null)
                    Mr_Log("UpdateDesiredLowpass: GameManager.Instance is null");
            }
        }

        if (!MapController.isFinalBossStage) return;
        if (this.finalFightController == null)
        {
            this.finalFightController = UnityEngine.Object.FindAnyObjectByType<FinalFightController>();
            return;
        }
        if (!this.finalFightController.isBossDefeated) return;
        if (GameManager.Instance == null)
        {
            Mr_Log("UpdateDesiredLowpass: GameManager.Instance is null");
            return;
        }
        if (GameManager.Instance.IsFinalSwarm()) return;
        this.desiredLowpass = (float)this.lowpassLow;
    }

    // RVA: 0x3598B0 VA: 0x1803598B0
    public void SetMusicVolume(float volume)
    {
        this.desiredVolume = volume;
        if (this.musicSource != null) this.musicSource.volume = volume;
        else Mr_Log("SetMusicVolume: musicSource is null");
    }

    // RVA: 0x359840 VA: 0x180359840
    public void RegisterZoneInfluence(MusicPauseZone zone, float influence)
    {
        if (this.zoneInfluences == null)
        {
            Mr_Log("RegisterZoneInfluence: zoneInfluences is null");
            return;
        }
        this.zoneInfluences[zone] = influence;
    }

    // RVA: 0x359F10 VA: 0x180359F10
    public void UpdateZoneInfluences()
    {
        this.zoneMultiplier = Mathf.Lerp(this.zoneMultiplier, 1f, Mathf.Clamp01(Time.deltaTime));
        if (this.zoneInfluences == null)
        {
            Mr_Log("UpdateZoneInfluences: zoneInfluences is null");
            return;
        }
        foreach (float influence in this.zoneInfluences.Values)
        {
            if (this.zoneMultiplier > influence)
            {
                this.zoneMultiplier = Mathf.Lerp(this.zoneMultiplier, influence, Mathf.Clamp01(Time.deltaTime * 7f));
            }
        }
    }

    // RVA: 0x359320 VA: 0x180359320
    public void OnPlayerDied()
    {
        AudioSource audioSource = this.GetComponent<AudioSource>();
        if (audioSource != null) audioSource.Stop();
        else Mr_Log("OnPlayerDied: no AudioSource on MusicController");
    }
}
