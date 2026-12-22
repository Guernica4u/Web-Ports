using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MsPlayer = Assets.Scripts.Actors.Player.MyPlayer;
using MsEnemy = Assets.Scripts.Actors.Enemies.Enemy;
using MsEnemyState = Assets.Scripts.Actors.Enemies.EEnemyState;
using MsEnemyFlag = Assets.Scripts.Actors.Enemies.EEnemyFlag;
using MsEnemyManager = Assets.Scripts.Managers.EnemyManager;
using MsEEnemy = Actors.Enemies.EEnemy;
using MsTime = Assets.Scripts.Utility.MyTime;
using MsLogger = Assets.Scripts.Utility.MyLogger;
using MsMoney = Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney.MoneyUtility;
using MsRandom = Utility.MyRandom;
using MsXp = Inventory__Items__Pickups.XpUtility;
using MsRarity = Assets.Scripts.Inventory__Items__Pickups.Rarity;
using MsItemRarity = Assets.Scripts.Inventory__Items__Pickups.Items.EItemRarity;
using MsItem = Assets.Scripts.Inventory__Items__Pickups.Items.EItem;
using MsPickup = Assets.Scripts.Inventory__Items__Pickups.Pickups.EPickup;
using MsPool = Assets.Scripts.Objects.Pooling.PoolManager;
using MsSpawnPositions = Assets.Scripts.Game.Spawning.SpawnPositions;
using MsMapInfo = Assets.Scripts.MapGeneration.MapInfo;
using MsAchievements = Assets.Scripts.Saves___Serialization.Progression.Unlocks.MyAchievements;
using MsChallengeSummoner = Assets.Scripts.Game.Spawning.New.Summoners.ChallengeSummoner;
using MsRaycastUtility = Utility.RaycastUtility;
using MsChallengesTracker = Assets.Scripts.Saves___Serialization.Progression.Challenges.ChallengesTracker;

// Hand-ported from the recovered bodies; lost constants were read from the machine code.
public static partial class GridPathGenerator
{
    public static Dictionary<Vector2Int, Nullable<Vector2Int>> GenerateRandomSpanningTree(int size)
    {
        HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>();
        Dictionary<Vector2Int, Nullable<Vector2Int>> dictionary = new Dictionary<Vector2Int, Nullable<Vector2Int>>();
        List<Vector2Int> list = new List<Vector2Int>();
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                list.Add(new Vector2Int(j, i));
            }
        }
        Vector2Int vector2Int = list[UnityEngine.Random.Range(0, list.Count)];
        hashSet.Add(vector2Int);
        dictionary[vector2Int] = null;
        while (hashSet.Count < list.Count)
        {
            Vector2Int vector2Int2;
            int num = 0;
            while (true)
            {
                vector2Int2 = list[UnityEngine.Random.Range(0, list.Count)];
                num++;
                if (num > 1000)
                {
                    MsLogger.LogError("Failed to find a starting node not in the tree.");
                    return dictionary;
                }
                if (!hashSet.Contains(vector2Int2))
                {
                    break;
                }
            }
            List<Vector2Int> list2 = new List<Vector2Int>();
            list2.Add(vector2Int2);
            HashSet<Vector2Int> hashSet2 = new HashSet<Vector2Int>();
            while (true)
            {
                hashSet2.Add(list2[list2.Count - 1]);
                while (true)
                {
                    Vector2Int vector2Int3 = list2[list2.Count - 1];
                    if (hashSet.Contains(vector2Int3))
                    {
                        break;
                    }
                    List<Vector2Int> neighbors = GridPathGenerator.GetNeighbors(vector2Int3, size);
                    if (neighbors.Count == 0)
                    {
                        break;
                    }
                    Vector2Int item = neighbors[UnityEngine.Random.Range(0, neighbors.Count)];
                    if (!hashSet2.Contains(item))
                    {
                        list2.Add(item);
                        hashSet2.Add(item);
                        continue;
                    }
                    int num2 = list2.IndexOf(item);
                    list2.RemoveRange(num2 + 1, list2.Count - num2 - 1);
                }
                for (int k = 0; k < list2.Count - 1; k++)
                {
                    hashSet.Add(list2[k]);
                    dictionary[list2[k]] = list2[k + 1];
                }
                if (list2.Count > 0)
                {
                    hashSet.Add(list2[list2.Count - 1]);
                }
                break;
            }
        }
        return dictionary;
    }

    public static List<Vector2Int> ExtractRandomPathFromTree(Dictionary<Vector2Int, Nullable<Vector2Int>> tree, int pathLength)
    {
        List<Vector2Int> list = new List<Vector2Int>(tree.Keys);
        int num = 0;
        while (true)
        {
            Vector2Int item = list[UnityEngine.Random.Range(0, list.Count)];
            List<Vector2Int> list2 = new List<Vector2Int>();
            list2.Add(item);
            HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
            visited.Add(item);
            while (list2.Count < pathLength)
            {
                List<Vector2Int> treeNeighbors = GridPathGenerator.GetTreeNeighbors(list2[list2.Count - 1], tree);
                treeNeighbors.RemoveAll(n => visited.Contains(n));
                if (treeNeighbors.Count == 0)
                {
                    break;
                }
                Vector2Int item2 = treeNeighbors[UnityEngine.Random.Range(0, treeNeighbors.Count)];
                list2.Add(item2);
                visited.Add(item2);
            }
            if (list2.Count == pathLength)
            {
                return list2;
            }
            num++;
            if (num >= 100)
            {
                return null;
            }
        }
    }

    public static List<Vector2Int> GetNeighbors(Vector2Int pos, int size)
    {
        List<Vector2Int> list = new List<Vector2Int>();
        Vector2Int[] array = new Vector2Int[4]
        {
            new Vector2Int(0, 1),
            new Vector2Int(1, 0),
            new Vector2Int(0, -1),
            new Vector2Int(-1, 0)
        };
        for (int i = 0; i < array.Length; i++)
        {
            Vector2Int vector2Int = array[i] + pos;
            if (vector2Int.x < 0 || vector2Int.x >= size)
            {
                continue;
            }
            if (vector2Int.y < 0 || vector2Int.y >= size)
            {
                continue;
            }
            list.Add(vector2Int);
        }
        return list;
    }

    public static List<Vector2Int> GetTreeNeighbors(Vector2Int node, Dictionary<Vector2Int, Nullable<Vector2Int>> tree)
    {
        List<Vector2Int> list = new List<Vector2Int>();
        Vector2Int[] array = new Vector2Int[4]
        {
            new Vector2Int(0, 1),
            new Vector2Int(1, 0),
            new Vector2Int(0, -1),
            new Vector2Int(-1, 0)
        };
        for (int i = 0; i < array.Length; i++)
        {
            Vector2Int key = array[i] + node;
            if (!tree.ContainsKey(key))
            {
                continue;
            }
            Nullable<Vector2Int> nullable = tree[key];
            if (nullable.HasValue && nullable.Value == node)
            {
                list.Add(key);
                continue;
            }
            Nullable<Vector2Int> nullable2 = tree[node];
            if (nullable2.HasValue && nullable2.Value == key)
            {
                list.Add(key);
            }
        }
        return list;
    }
}

public partial class CinematicBars
{
    public void InstaShow()
    {
        this.isShowing = true;
        this.moveTimer = 1f;
        this.topBar.gameObject.SetActive(true);
        this.bottomBar.gameObject.SetActive(true);
        this.topBar.anchoredPosition = Vector2.zero;
        this.bottomBar.anchoredPosition = Vector2.zero;
    }

    public void Show()
    {
        if (this.isShowing)
        {
            return;
        }
        this.isShowing = true;
        this.moveTimer = 0f;
        this.topBar.anchoredPosition = new Vector2(0f, this.barHeight);
        this.bottomBar.anchoredPosition = new Vector2(0f, -this.barHeight);
        this.topBar.gameObject.SetActive(true);
        this.bottomBar.gameObject.SetActive(true);
    }

    public void Hide()
    {
        if (!this.isShowing)
        {
            return;
        }
        this.isShowing = false;
        this.moveTimer = 0f;
        this.topBar.anchoredPosition = Vector2.zero;
        this.bottomBar.anchoredPosition = Vector2.zero;
    }

    public void Update()
    {
        if (this.moveTimer > 1f)
        {
            return;
        }
        this.moveTimer += Mathf.Clamp01(Time.deltaTime / this.moveTime);
        float num = Mathf.Clamp01(this.moveTimer);
        float num2 = this.isShowing ? UnityEngine.UIElements.Experimental.Easing.OutCirc(num) : UnityEngine.UIElements.Experimental.Easing.InOutCubic(num);
        if (this.isShowing)
        {
            this.topBar.anchoredPosition = new Vector2(0f, this.barHeight - num2 * this.barHeight);
            this.bottomBar.anchoredPosition = new Vector2(0f, num2 * this.barHeight + -this.barHeight);
            this.canvasGroup.alpha = num2;
            return;
        }
        this.topBar.anchoredPosition = new Vector2(0f, num2 * this.barHeight);
        this.bottomBar.anchoredPosition = new Vector2(0f, -this.barHeight * num2);
        this.canvasGroup.alpha = 1f - num2;
        if (num2 >= 1f)
        {
            this.topBar.gameObject.SetActive(false);
            this.bottomBar.gameObject.SetActive(false);
        }
    }
}

public partial class ControllerShaker
{
    public static void Shake(int motor, float intensity, float duration)
    {
        if (!ControllerShaker.CanShake())
        {
            return;
        }
        Rewired.Controller controller = MyInputManager.GetLastActiveController();
        if (controller == null)
        {
            return;
        }
        Rewired.Joystick joystick = controller as Rewired.Joystick;
        if (joystick == null)
        {
            return;
        }
        if (joystick.vibrationMotorCount <= 0)
        {
            return;
        }
        int motorIndex = motor;
        if (motor > 0)
        {
            motorIndex = joystick.vibrationMotorCount > 1 ? motor : 0;
        }
        MyInputManager.GetPlayer().SetVibration(motorIndex, intensity, duration);
    }

    public static bool CanShake()
    {
        if (SaveManager.__field_Instance.config.cfControlSettings.controller_vibration <= 0f)
        {
            return false;
        }
        Rewired.Controller controller = MyInputManager.GetLastActiveController();
        if (controller == null)
        {
            return false;
        }
        if (controller.type != Rewired.ControllerType.Joystick)
        {
            return false;
        }
        Rewired.Joystick joystick = controller as Rewired.Joystick;
        if (joystick == null)
        {
            return false;
        }
        return joystick.supportsVibration;
    }
}

public partial class QuestMonke
{
    public void Update()
    {
        AnimatorStateInfo currentAnimatorStateInfo = this.animator.GetCurrentAnimatorStateInfo(0);
        bool flag = currentAnimatorStateInfo.IsName("Walking");
        if (!flag)
        {
            this.isWalking = flag;
            return;
        }
        if (this.isWalking)
        {
            return;
        }
        this.isWalking = true;
        this.rb.isKinematic = true;
    }

    public void FixedUpdate()
    {
        if (!this.isWalking)
        {
            return;
        }
        if (MsTime.paused)
        {
            if (this.rb.isKinematic)
            {
                return;
            }
            this.rb.isKinematic = true;
            this.savedVelocity = this.rb.velocity;
            return;
        }
        if (this.rb.isKinematic)
        {
            this.rb.isKinematic = false;
            this.rb.velocity = this.savedVelocity;
        }
        this.TryClimb();
        this.rb.velocity = new Vector3(this.speed * this.runDir.x, this.rb.velocity.y, this.speed * this.runDir.z);
        if (this.isClimbingWall)
        {
            Vector3 normalized = (-this.runDir.normalized + Vector3.up).normalized;
            this.rb.MoveRotation(Quaternion.Slerp(this.rb.rotation, Quaternion.FromToRotation(this.transform.up, normalized) * this.transform.rotation, Time.fixedDeltaTime * 10f));
        }
        else if (Physics.Raycast(this.transform.position, Vector3.down, out RaycastHit raycastHit, 2f))
        {
            Vector3 normalized2 = Vector3.Cross(this.runDir, raycastHit.normal).normalized;
            if (normalized2.sqrMagnitude > 0.001f)
            {
                this.rb.MoveRotation(Quaternion.Slerp(this.rb.rotation, Quaternion.LookRotation(normalized2, raycastHit.normal), Time.fixedDeltaTime * 10f));
            }
        }
        if (MsMapInfo.DespawnEnemyHeight() > this.transform.position.y)
        {
            this.Die();
        }
        if (MsTime.time > this.deadTime)
        {
            this.Die();
        }
        this.isClimbingWall = false;
    }

    public void TryClimb()
    {
        Vector3 position = this.transform.position;
        Ray ray = new Ray(position + Vector3.up * 0.5f, this.runDir.normalized);
        if (!Physics.SphereCast(ray, 0.3f, 2.5f, GameManager.Instance.whatIsGroundAndObjects))
        {
            return;
        }
        Vector3 velocity = this.rb.velocity;
        this.rb.velocity = new Vector3(velocity.x, this.climbSpeed, velocity.z);
        this.isClimbingWall = true;
    }
}

public partial class InteractableShadyGuy
{
    public void Start()
    {
        base.Start();
        this.rarity = MsRarity.GetShadyGuyRarity(0f, null);
        switch (this.rarity)
        {
            case MsItemRarity.Rare:
                this.meshRenderer.material = this.matRare;
                break;
            case MsItemRarity.Epic:
                this.meshRenderer.material = this.matEpic;
                break;
            case MsItemRarity.Legendary:
                this.meshRenderer.material = this.matLegendary;
                break;
        }
        this.Invoke("FindItems", 1f);
        UpgradePicker.A_ShadyGuyDone += this.OnShadyGuyDone;
    }

    public void UpdatePrices()
    {
        this.prices = new List<int>();
        for (int i = 0; i < this.items.Count; i++)
        {
            ItemData itemData = this.items[i];
            int num = MsMoney.GetItemPriceShadyGuy(itemData.rarity);
            float num2 = (float)num * this.pricesMultipliers[i];
            this.prices.Add((int)Math.Round((double)num2));
        }
    }
}

public partial class InteractableTumbleWeed
{
    public override bool Interact()
    {
        if (this.broken)
        {
            return false;
        }
        this.broken = true;
        if (0.75f >= (float)MsRandom.random.NextDouble())
        {
            int xp = MsPlayer.Instance.inventory.playerXp.xp;
            int num = MsXp.XpToNextLevelTotal(xp);
            float num2 = (float)num * 0.1f;
            int num3 = Math.Max((int)Math.Ceiling((double)num2), 5);
            this.SpawnXp(MsPickup.Xp, num3, 0.25f);
        }
        else
        {
            MsMoney.SpawnSilver(this.transform.position);
        }
        this.Despawn();
        return true;
    }

    public void Despawn()
    {
        if ((this.transform.position - MsPlayer.Instance.transform.position).magnitude < 40f)
        {
            GameObject gameObject = MsPool.Instance.tumbleweedBreakPool.Get();
            if (gameObject != null)
            {
                gameObject.transform.position = this.transform.position;
            }
        }
        this.gameObject.SetActive(false);
        MsPool.Instance.tumbleweedPool.Release(this.gameObject);
    }
}

public partial class InteractableEgg
{
    public void Update()
    {
        if (this.frogEnemies == null || this.frogEnemies.Count <= 0)
        {
            return;
        }
        foreach (MsEnemy enemy in this.frogEnemies)
        {
            if (enemy.state == MsEnemyState.Default)
            {
                enemy.state = MsEnemyState.FollowTarget;
            }
            float num = Vector3.Distance(enemy.transform.position, MsPlayer.Instance.transform.position);
            if (num > this.playerDistanceThreshold)
            {
                float num2 = Vector3.Distance(VectorExtensions.XZVector(enemy.transform.position), VectorExtensions.XZVector(this.frogTargets[enemy].target.position));
                if (2f > num2 || MsTime.time >= this.frogTargets[enemy].lastFoundRandomPositionTime + this.newRandomDirectionInterval)
                {
                    this.frogTargets[enemy].target.position = MsSpawnPositions.GetRandomSpawnPositionOnMap(0f);
                    this.frogTargets[enemy].lastFoundRandomPositionTime = MsTime.time;
                }
                continue;
            }
            Vector3 normalized = (enemy.transform.position - MsPlayer.Instance.transform.position).normalized;
            Vector3 vector = enemy.transform.position + normalized * 20f;
            if (MsTime.time < this.frogTargets[enemy].lockDirectionUntilTime)
            {
                Vector3 normalized2 = VectorExtensions.XZVector(MsMapInfo.mapCenter - enemy.transform.position).normalized;
                vector = enemy.transform.position + normalized2 * 20f;
            }
            else if (enemy.transform.position.x > MsMapInfo.mapBoundsUpper.x - 10f
                || enemy.transform.position.z > MsMapInfo.mapBoundsUpper.z - 10f
                || enemy.transform.position.x < MsMapInfo.mapBoundsLower.x + 10f
                || enemy.transform.position.z < MsMapInfo.mapBoundsLower.z + 10f)
            {
                this.frogTargets[enemy].lockDirectionUntilTime = MsTime.time + this.lockDirectionTime;
            }
            this.frogTargets[enemy].target.position = vector;
        }
    }
}

public partial class InteractableCryptLeave
{
    public void Teleport()
    {
        GameManager.Instance.StopDungeon();
        MsPlayer.Instance.isTeleporting = false;
        MsPlayer.Instance.TeleportPlayerImmediate(this.teleportPosition, this.teleportDir, this.teleportDirCamera, 20f);
        if (this.dungeonType == RsgController.EDungeonType.BossDungeon)
        {
            RsgController.Instance.roomBoss.Activate();
            MusicController.Instance.StopMusic();
        }
        else
        {
            if (!MsChallengesTracker.HasChallengeModifier("crypt"))
            {
                UiManager.Instance.mapTile.StartAnimation();
            }
            this.ShowTime();
            UiManager.Instance.objective.GraveyardKeys();
            if (InteractableCryptLeave.A_FirstDungeonCompleted != null)
            {
                InteractableCryptLeave.A_FirstDungeonCompleted.Invoke(MsTime.cryptTimer);
            }
        }
        RsgController.Instance.ClearMap();
    }
}

public partial class InteractableGravestone
{
    public override bool Interact()
    {
        if (this.done)
        {
            return false;
        }
        this.done = true;
        this.gameObject.SetActive(false);
        this.fx.SetActive(true);
        this.fx.transform.SetParent(null);
        for (int i = 0; i < this.statEffects.Length; i++)
        {
            EffectStat effectStat = this.statEffects[i];
            effectStat.ApplyEffect();
            string effectName = effectStat.GetEffectName();
            string effectNumber = effectStat.GetEffectNumber();
            if (!string.IsNullOrEmpty(effectNumber) && !string.IsNullOrEmpty(effectName))
            {
                UiManager.Instance.scoreUi.AddScore(effectName, effectNumber, true, true, 1f);
            }
        }
        int num = InteractableGravestone.numInteractions == 0 ? 16 : (InteractableGravestone.numInteractions - 1 == 0 ? 17 : (InteractableGravestone.numInteractions - 1 == 1 ? 40 : 39));
        EnemyData enemyData = DataManager.Instance.GetEnemyData((MsEEnemy)num);
        MsEnemyManager.Instance.SpawnEnemy(enemyData, this.transform.position, 0, false, MsEnemyFlag.None, true, 1f);
        InteractableGravestone.numInteractions++;
        return true;
    }
}

public partial class InteractableMicrowave
{
    public float GetCookTime()
    {
        return (float)this.__field_rarity * 2f + 4f;
    }

    public sealed partial class _CookItem_d__36
    {
        bool IEnumerator.MoveNext()
        {
            int state = this.__1__state;
            InteractableMicrowave interactableMicrowave = this.__4__this;
            if (state == 0)
            {
                this.__1__state = -1;
                interactableMicrowave.__field_usesLeft--;
                List<MsItem> list = new List<MsItem>();
                foreach (MsItem eItem in MsPlayer.Instance.inventory.itemInventory.items.Keys)
                {
                    ItemData itemData = DataManager.Instance.GetItem(eItem);
                    if (itemData.rarity == interactableMicrowave.__field_rarity && eItem != this.itemToCreate)
                    {
                        list.Add(eItem);
                    }
                }
                MsItem chosen = list[UnityEngine.Random.Range(0, list.Count)];
                MsPlayer.Instance.inventory.itemInventory.RemoveItem(chosen, false);
                EffectManager.Instance.TakeItem(DataManager.Instance.GetItem(chosen), interactableMicrowave.microwaveCenterTransform, Vector3.zero, 0.85f, 0.15f, 1f);
                MsPlayer.Instance.inventory.ChangeGold(-Mathf.RoundToInt((float)MsMoney.GetChestPrice() * 0.34f));
                interactableMicrowave.__field_isCooking = true;
                interactableMicrowave.sfxStart.Play();
                interactableMicrowave.animator.Play("Start");
                interactableMicrowave.exclamationMark.SetActive(false);
                interactableMicrowave.cookingParticles.SetActive(true);
                interactableMicrowave.progressBar.SetActive(true);
                this._timer_5__2 = 0f;
                this._cookTime_5__3 = interactableMicrowave.GetCookTime();
            }
            else if (state != 1)
            {
                return false;
            }
            this.__1__state = -1;
            if (this._cookTime_5__3 > this._timer_5__2)
            {
                this._timer_5__2 += MsTime.deltaTime;
                interactableMicrowave.progressBarProgress.transform.localScale = new Vector3(this._timer_5__2 / this._cookTime_5__3, 1f, 1f);
                this.__2__current = null;
                this.__1__state = 1;
                return true;
            }
            interactableMicrowave.__field_isCooking = false;
            interactableMicrowave.hasItem = true;
            interactableMicrowave.newItem = this.itemToCreate;
            interactableMicrowave.sfxFinish.Play();
            interactableMicrowave.sfxStart.Stop();
            interactableMicrowave.animator.Play("Finish");
            interactableMicrowave.itemIcon.texture = DataManager.Instance.GetItem(interactableMicrowave.newItem).icon;
            interactableMicrowave.particles.SetActive(true);
            interactableMicrowave.exclamationMark.SetActive(true);
            interactableMicrowave.cookingParticles.SetActive(false);
            interactableMicrowave.progressBar.SetActive(false);
            return false;
        }
    }
}

public partial class InteractableShrineChallenge
{
    public override bool Interact()
    {
        if (this.done)
        {
            return false;
        }
        this.done = true;
        MsChallengeSummoner challengeSummoner = new MsChallengeSummoner(0, new List<MsEEnemy>());
        float num = UnityEngine.Random.Range(0f, 1f);
        bool flag = 0.5f > num;
        this.enemies = new HashSet<MsEnemy>();
        Vector3 position = this.transform.position;
        Vector3 normalized = VectorExtensions.XZVector(position - MsPlayer.Instance.transform.position).normalized;
        Vector3 vector = position + normalized * 10f + Vector3.up * 100f;
        Vector3 ground = MsRaycastUtility.RayToGround(vector, 9999f);
        if ((ground - vector).sqrMagnitude >= 1e-10f)
        {
            position = ground;
        }
        foreach (MsEnemy enemy in challengeSummoner.SpawnEnemies(flag, position))
        {
            this.enemies.Add(enemy);
        }
        foreach (MsEnemy enemy2 in this.enemies)
        {
            enemy2.MakeChallenge();
        }
        this.fx.SetActive(true);
        UnityEngine.Object.Destroy(this.minimapIcon);
        UnityEngine.Object.Destroy(this.alertIcon);
        this.OnDestroy();
        return true;
    }
}

public partial class InteractableUnlock
{
    public override bool Interact()
    {
        if (this.done)
        {
            return false;
        }
        this.done = true;
        if (this.useUnlock)
        {
            MsAchievements.TryUnlock(this.unlock.GetUnlockRequirement().internalName);
        }
        if (this.unlock is WeaponData)
        {
            WeaponData weaponData = (WeaponData)this.unlock;
            MsPlayer.Instance.inventory.weaponInventory.AddWeapon(DataManager.Instance.GetWeapon(weaponData.eWeapon), null);
        }
        else if (this.unlock is TomeData)
        {
            TomeData tomeData = (TomeData)this.unlock;
            MsPlayer.Instance.inventory.tomeInventory.AddTome(tomeData, tomeData.GetUpgradeOffer(ERarity.New), ERarity.New);
        }
        else if (this.unlock is ItemData)
        {
            MsPlayer.Instance.inventory.itemInventory.AddItem(((ItemData)this.unlock).eItem);
        }
        else if (this.unlock is HatData)
        {
            MsPlayer.Instance.playerRenderer.SetHat((HatData)this.unlock);
        }
        this.fx.transform.SetParent(null);
        this.fx.SetActive(true);
        UnityEngine.Object.Destroy(this.gameObject);
        return true;
    }
}

public partial class InteractableBossSpawnerFinal
{
    public sealed partial class _DoLoadNextStage_d__4
    {
        bool IEnumerator.MoveNext()
        {
            int state = this.__1__state;
            if (state == 0)
            {
                this.__1__state = -1;
                GameManager.Instance.cutscene = true;
                MsPlayer.Instance.TeleportPlayerNextStage();
                this.__2__current = new WaitForSeconds(2f);
                this.__1__state = 1;
                return true;
            }
            if (state == 1)
            {
                this.__1__state = -1;
                if (MsPlayer.Instance.IsDead())
                {
                    return false;
                }
                MapController.LoadFinalStage();
            }
            return false;
        }
    }
}

public partial class AnimationFootstepFx
{
    public void Spawn(Vector3 position)
    {
        GameObject gameObject = MsPool.Instance.footstepPool.Get();
        if (gameObject == null)
        {
            return;
        }
        gameObject.transform.position = position;
        gameObject.transform.rotation = Quaternion.LookRotation(-this.transform.forward);
    }
}

public partial class AnimationFootstepFx2
{
    public void Spawn(Vector3 position)
    {
        GameObject gameObject = MsPool.Instance.footstepPool.Get();
        if (gameObject == null)
        {
            return;
        }
        gameObject.transform.position = position;
        gameObject.transform.rotation = Quaternion.LookRotation(-this.transform.forward);
    }
}

public partial class AudioSpamFilter
{
    public void OnEnable()
    {
        if (!this.isStringInit)
        {
            this.isStringInit = true;
            this.id = this.gameObject.name;
        }
        if (!AudioSpamFilter.spamFilter.ContainsKey(this.id))
        {
            AudioSpamFilter.spamFilter.Add(this.id, new AudioSpamFilter.SpamFilterContainer());
        }
        float time = MsTime.time;
        if (AudioSpamFilter.spamFilter[this.id].unmuteTime > time)
        {
            this.audioSource.Stop();
            this.audioSource.enabled = false;
            return;
        }
        float lastPlayedTime = AudioSpamFilter.spamFilter[this.id].lastPlayedTime;
        AudioSpamFilter.spamFilter[this.id].lastPlayedTime = MsTime.time;
        AudioSpamFilter.spamFilter[this.id].unmuteTime = MsTime.time + this.spamDelay;
        this.audioSource.enabled = true;
        float minInterval = this.overrideMinInterval > 0f ? this.overrideMinInterval : this.spamDelay;
        float volumeMultiplier = AudioSpamFilter.FindVolumeMultiplier(minInterval, this.maxInterval, MsTime.time - lastPlayedTime, this.minVolumeMultiplier, false);
        this.randomSfx.Play(0f, volumeMultiplier);
    }
}

public partial class Chatbox
{
    public void AppendMessage(Chatbox.EChatUserType fromUser, string msg)
    {
        this.AppendMessage((ulong)fromUser, msg);
    }
}
