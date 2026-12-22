using System.Linq;
using TMPro;
using UnityEngine.UI;
using Easing = UnityEngine.UIElements.Experimental.Easing;
using Actors.Enemies;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
using Assets.Scripts.Inventory.Stats;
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
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;
using System.Collections;
using System.Diagnostics;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Steam.LeaderboardsNew;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5782

using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Camera
{

    public partial class MinimapCamera : MonoBehaviour
    {
        public Transform playerIcon; // 0x20
        public Transform arrowPrefab; // 0x28
        public GameObject enemyIconPrefab; // 0x30
        public bool staticOrientation; // 0x38
        [global::System.NonSerialized] public Vector3 staticRotation; // 0x3c
        public UnityEngine.Camera minimapCamera; // 0x48
        [global::System.NonSerialized] public bool bossSpotted; // 0x50
        [global::System.NonSerialized] public Transform bossSpawner; // 0x58
        public static Action<float> A_RotationUpdated; // static @0x0
        [global::System.NonSerialized] public Quaternion lastRotation; // 0x60
        [global::System.NonSerialized] public Color bossColor; // 0x70
        [global::System.NonSerialized] public Color portalColor; // 0x80
        [global::System.NonSerialized] public Dictionary<Transform, MinimapArrow> arrowDict; // 0x90
        [global::System.NonSerialized] public Dictionary<Enemy, GameObject> enemyIconDictionary; // 0x98
        // RVA: 0x4B2440 VA: 0x1804B2440
        public void Start()
        {
            this.TryFindBossSpawner();
            this.Invoke("TryFindBossSpawner", 2.0f);
            this.Invoke("TryFindBossSpawner", 5.0f);
            Action action1 = InteractableBossSpawner.A_BossSpawned;
            Action action2 = new Action(this.OnBossSpawnerInteract);
            Delegate delegate1 = Delegate.Combine(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                InteractableBossSpawner.A_BossSpawned = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableBossSpawner.A_BossSpawned = null;
            }
            Action<bool> action11 = InteractableBossSpawner.A_BossDefeated;
            Action<bool> action12 = new Action<bool>(this.OnBossSpawnerCompleted);
            Delegate delegate2 = Delegate.Combine(action11, action12);
            if (delegate2 != null)
            {
                Action<bool> action13 = delegate2 as Action<bool>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                InteractableBossSpawner.A_BossDefeated = action13;
                Action<bool> action14 = delegate2 as Action<bool>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableBossSpawner.A_BossDefeated = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy> action15 = Enemy.A_TargetOfInterestSpawn;
            Action<Enemy> action16 = new Action<Enemy>(this.OnEnemySpawn);
            Delegate delegate3 = Delegate.Combine(action15, action16);
            if (delegate3 != null)
            {
                Action<Enemy> action17 = delegate3 as Action<Enemy>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_TargetOfInterestSpawn = action17;
                Action<Enemy> action18 = delegate3 as Action<Enemy>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_TargetOfInterestSpawn = null;
            }
            Action<Enemy> action19 = Enemy.A_EnemyReleasedFromPool;
            Action<Enemy> action110 = new Action<Enemy>(this.OnEnemyDied);
            Delegate delegate4 = Delegate.Combine(action19, action110);
            if (delegate4 != null)
            {
                Action<Enemy> action111 = delegate4 as Action<Enemy>;
                if (action111 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_EnemyReleasedFromPool = action111;
                Action<Enemy> action112 = delegate4 as Action<Enemy>;
                if (action112 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_EnemyReleasedFromPool = null;
            }
        }
        // RVA: 0x4B1C50 VA: 0x1804B1C50
        public void OnDestroy()
        {
            Action action1 = InteractableBossSpawner.A_BossSpawned;
            Action action2 = new Action(this.OnBossSpawnerInteract);
            Delegate delegate1 = Delegate.Remove(action1, action2);
            if (delegate1 != null)
            {
                Action action = delegate1 as Action;
                if (action == null)
                {
                    throw new InvalidCastException();
                }
                InteractableBossSpawner.A_BossSpawned = action;
                Action action3 = delegate1 as Action;
                if (action3 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableBossSpawner.A_BossSpawned = null;
            }
            Action<bool> action11 = InteractableBossSpawner.A_BossDefeated;
            Action<bool> action12 = new Action<bool>(this.OnBossSpawnerCompleted);
            Delegate delegate2 = Delegate.Remove(action11, action12);
            if (delegate2 != null)
            {
                Action<bool> action13 = delegate2 as Action<bool>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                InteractableBossSpawner.A_BossDefeated = action13;
                Action<bool> action14 = delegate2 as Action<bool>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                InteractableBossSpawner.A_BossDefeated = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(Enemy).TypeHandle);
            Action<Enemy> action15 = Enemy.A_TargetOfInterestSpawn;
            Action<Enemy> action16 = new Action<Enemy>(this.OnEnemySpawn);
            Delegate delegate3 = Delegate.Remove(action15, action16);
            if (delegate3 != null)
            {
                Action<Enemy> action17 = delegate3 as Action<Enemy>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_TargetOfInterestSpawn = action17;
                Action<Enemy> action18 = delegate3 as Action<Enemy>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_TargetOfInterestSpawn = null;
            }
            Action<Enemy> action19 = Enemy.A_EnemyReleasedFromPool;
            Action<Enemy> action110 = new Action<Enemy>(this.OnEnemyDied);
            Delegate delegate4 = Delegate.Remove(action19, action110);
            if (delegate4 != null)
            {
                Action<Enemy> action111 = delegate4 as Action<Enemy>;
                if (action111 == null)
                {
                    throw new InvalidCastException();
                }
                Enemy.A_EnemyReleasedFromPool = action111;
                Action<Enemy> action112 = delegate4 as Action<Enemy>;
                if (action112 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                Enemy.A_EnemyReleasedFromPool = null;
            }
        }
        // RVA: 0x4B2200 VA: 0x1804B2200
        public void OnEnemySpawn(Enemy enemy)
        {
            if (enemy == null)
            {
                throw new NullReferenceException();
            }
            Transform transform1 = enemy.transform;
            Color color1 = this.bossColor;
            this.AddArrow(transform1, color1);
        }
        // RVA: 0x4B2070 VA: 0x1804B2070
        public void OnEnemyDied(Enemy enemy)
        {
            if (enemy != null)
            {
                Dictionary<Transform, MinimapArrow> dictionary21 = this.arrowDict;
                Transform transform1 = enemy.transform;
                if (dictionary21 != null)
                {
                    if (dictionary21.ContainsKey(transform1))
                    {
                        Transform transform2 = enemy.transform;
                        this.RemoveArrow(transform2);
                    }
                    Dictionary<Enemy, GameObject> dictionary22 = this.enemyIconDictionary;
                    if (dictionary22 != null)
                    {
                        if (!(dictionary22.ContainsKey(enemy)))
                        {
                            return;
                        }
                        Dictionary<Enemy, GameObject> dictionary23 = this.enemyIconDictionary;
                        if (dictionary23 != null)
                        {
                            if (!(dictionary23.ContainsKey(enemy)))
                            {
                                return;
                            }
                            Dictionary<Enemy, GameObject> dictionary24 = this.enemyIconDictionary;
                            if (dictionary24 != null)
                            {
                                GameObject gameObject1 = dictionary24[enemy];
                                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                                UnityEngine.Object.Destroy(gameObject1);
                                Dictionary<Enemy, GameObject> dictionary25 = this.enemyIconDictionary;
                                if (dictionary25 != null)
                                {
                                    bool flag4 = dictionary25.Remove(enemy);
                                    return;
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4B2990 VA: 0x1804B2990
        public void TryFindBossSpawner()
        {
            if (this.bossSpawner != null) return;
            Component c = UnityEngine.Object.FindAnyObjectByType<InteractableBossSpawner>();
            if (c == null) c = UnityEngine.Object.FindAnyObjectByType<InteractableBossSpawnerFinal>();
            if (c == null) c = UnityEngine.Object.FindAnyObjectByType<InteractableCrypt>();
            if (c != null) this.bossSpawner = c.transform;
        }
        // RVA: 0x4B3680 VA: 0x1804B3680
        public void Update()
        {
            if (!GameManager.Instance.isPlaying || MyPlayer.Instance == null || MyPlayer.Instance.inventory.playerHealth.IsDead()) return;
            if (this.transform.parent != null) this.transform.parent = null;
            this.playerIcon.rotation = Flat();
            if (SaveManager.__field_Instance.config.cfGameSettings.minimap_rotation == 0) this.StaticOrientation();
            else this.DynamicOrientation();
            this.TrySpotBossSpawner();
            this.UpdateArrows();
            this.UpdateEnemyMinimapIcons();
            this.lastRotation = this.transform.rotation;
        }
        // RVA: 0x4B28B0 VA: 0x1804B28B0
        public void StaticOrientation()
        {
            this.transform.rotation = Quaternion.Euler(this.staticRotation);
            MinimapCamera.A_RotationUpdated?.Invoke(this.staticRotation.y);
        }
        // RVA: 0x4B19E0 VA: 0x1804B19E0
        public void DynamicOrientation()
        {
            this.transform.rotation = Flat();
            MinimapCamera.A_RotationUpdated?.Invoke(MyPlayer.Instance.playerMovement.orientation.rotation.eulerAngles.y);
        }
        // RVA: 0x4B2D60 VA: 0x1804B2D60
        public void UpdateArrows()
        {
            if (this.arrowDict == null) return;
            foreach (MinimapArrow a in this.arrowDict.Values)
            {
                if (a == null || a.target == null) continue;
                float size = this.minimapCamera.orthographicSize;
                float dist = Vector3.Distance(VectorExtensions.XZVector(MyPlayer.Instance.transform.position), VectorExtensions.XZVector(a.target.position));
                if (!a.gameObject.activeInHierarchy)
                {
                    if (dist <= size * 0.95f) continue;
                    a.gameObject.SetActive(true);
                }
                if (size * 0.95f > dist) { a.gameObject.SetActive(false); continue; }
                Vector3 d = VectorExtensions.XZVector(a.target.position - this.transform.position);
                a.transform.rotation = Quaternion.Euler(90f, 90f - Mathf.Atan2(d.z, d.x) * Mathf.Rad2Deg, 0f);
                a.transform.position = this.transform.position + d.normalized * size * 0.8f + Vector3.down * 20f;
            }
        }
        // RVA: 0x4B3450 VA: 0x1804B3450
        public void UpdateEnemyMinimapIcons()
        {
            unsafe
            {
                Dictionary<Enemy, GameObject> dictionary21 = this.enemyIconDictionary;
                if (dictionary21 == null)
                {
                    throw new NullReferenceException();
                }
                Dictionary<Enemy, GameObject>.Enumerator dictionary22 = dictionary21.GetEnumerator();
                Dictionary<Enemy, GameObject>.Enumerator dictionary23 = dictionary22;
                ;
                long num1 = 0;
                object obj10 = null;
                try
                {
                    while (true)
                    {
                        if (!(dictionary23.MoveNext()))
                        {
                            break;
                        }
                        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                        if (!(dictionary23.Current.Value == null))
                        {
                            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                            if (!(dictionary23.Current.Key == null))
                            {
                                if (dictionary23.Current.Value == null)
                                {
                                    throw new NullReferenceException();
                                }
                                Transform transform1 = dictionary23.Current.Value.transform;
                                if (dictionary23.Current.Key == null)
                                {
                                    throw new NullReferenceException();
                                }
                                if (dictionary23.Current.Key.renderer == null)
                                {
                                    throw new NullReferenceException();
                                }
                                Transform transform2 = (dictionary23.Current.Key.renderer).transform;
                                if (transform2 == null)
                                {
                                    throw new NullReferenceException();
                                }
                                Vector3 vector31 = transform2.position;
                                if (transform1 == null)
                                {
                                    throw new NullReferenceException();
                                }
                                float real1 = vector31.z;
                                float real2 = vector31.z;
                                float real3 = vector31.y;
                                float real4 = vector31.x;
                                float real5 = vector31.x;
                                float real6 = vector31.y;
                                transform1.position = new Vector3 { x = real4, y = real3, z = real2 };
                            }
                        }
                    }
                }
                catch (System.Exception __ex)
                {
                    ;
                    throw;
                }
                dictionary23.Dispose();
                return;
                L_1804b364d:
                throw new NullReferenceException();
                L_1804b3653:
                throw new NullReferenceException();
                L_1804b3658:
                throw new NullReferenceException();
                L_1804b365d:
                throw new NullReferenceException();
                L_1804b3662:
                throw new NullReferenceException();
            }
        }
        // RVA: 0x4B2AE0 VA: 0x1804B2AE0
        public void TrySpotBossSpawner()
        {
            object obj21;
            Transform transform1 = this.bossSpawner;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (transform1 == null)
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                goto L_1804b2d5b;
            }
            L_1804b2d5a:
            throw new NullReferenceException();
            L_1804b2d5b:
            Transform transform2 = myPlayer1.transform;
            if (transform2 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector31 = transform2.position;
            float real1 = vector31.z;
            float real2 = vector31.x;
            float real3 = vector31.y;
            float real4 = vector31.z;
            float real5 = vector31.x;
            float real6 = vector31.y;
            vector31 = VectorExtensions.XZVector(new Vector3 { x = real2, y = real3, z = real4 });
            if (this.bossSpawner == null)
            {
                throw new NullReferenceException();
            }
            float real10 = vector31.z;
            float real11 = vector31.y;
            float real12 = vector31.x;
            Transform transform3 = this.bossSpawner.transform;
            if (transform3 == null)
            {
                throw new NullReferenceException();
            }
            vector31 = transform3.position;
            real1 = vector31.z;
            float real13 = vector31.x;
            float real14 = vector31.y;
            float real15 = vector31.z;
            float real16 = vector31.x;
            float real17 = vector31.y;
            vector31 = VectorExtensions.XZVector(new Vector3 { x = real13, y = real14, z = real15 });
            float real18 = vector31.z;
            float real19 = vector31.y;
            float real20 = vector31.x;
            RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
            if (!(this.bossSpotted))
            {
                float real25;
                if (this.minimapCamera == null)
                {
                    throw new NullReferenceException();
                }
                float real21 = (real11 - real19) * (real11 - real19) + (real12 - real20) * (real12 - real20) + (real10 - real18) * (real10 - real18);
                double real22 = (double)(real21);
                double real23 = (0f > real22) == true ? Math.Sqrt(real22) : Math.Sqrt(real22);
                UnityEngine.Camera camera1 = this.minimapCamera;
                float real24 = this.minimapCamera.orthographicSize;
                if (((real24) > ((float)(real23))) == false)
                {
                    real25 = (float)(real23);
                }
                else
                {
                    if (this.bossSpawner == null)
                    {
                        obj21 = this.bossSpawner;
                        float real26 = (float)(real23);
                        throw new NullReferenceException();
                    }
                    Transform transform4 = this.bossSpawner.transform;
                    Color color1 = this.bossColor;
                    this.AddArrow(transform4, color1);
                    this.bossSpotted = true;
                    real25 = (float)(real23);
                }
            }
        }
        // RVA: 0x4B16F0 VA: 0x1804B16F0
        public void AddArrow(Transform target, Color color)
        {
            Transform transform1 = this.arrowPrefab;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            Transform transform2 = UnityEngine.Object.Instantiate<Transform>(transform1);
            if (transform2 != null)
            {
                MinimapArrow minimapArrow1 = transform2.GetComponent<MinimapArrow>();
                if (minimapArrow1 != null)
                {
                    object obj4;
                    minimapArrow1.target = target;
                    if (minimapArrow1.arrowRenderer == null)
                    {
                        obj4 = minimapArrow1.arrowRenderer;
                    }
                    else
                    {
                        Material material1 = (Material)(((Renderer)(object)(minimapArrow1.arrowRenderer)).material);
                        minimapArrow1.material = material1;
                        if (minimapArrow1.material == null)
                        {
                            obj4 = minimapArrow1.material;
                        }
                        else
                        {
                            Color color1 = color;
                            minimapArrow1.material.SetColor("_Color", color1);
                            Transform transform3 = minimapArrow1.transform;
                            if (transform3 != null)
                            {
                                global::WebPort.Raw.SetParent(transform3, null);
                                GameObject gameObject1 = minimapArrow1.gameObject;
                                if (gameObject1 != null)
                                {
                                    gameObject1.SetActive(true);
                                    if (this.arrowDict == null)
                                    {
                                        obj4 = this.arrowDict;
                                    }
                                    else
                                    {
                                        this.arrowDict.Add(target, minimapArrow1); return;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4B2250 VA: 0x1804B2250
        public void RemoveArrow(Transform transform)
        {
            Dictionary<Transform, MinimapArrow> dictionary21;
            if (this.arrowDict == null)
            {
                dictionary21 = this.arrowDict;
            }
            else
            {
                if (!(this.arrowDict.ContainsKey(transform)))
                {
                    return;
                }
                if (this.arrowDict == null)
                {
                    dictionary21 = this.arrowDict;
                }
                else
                {
                    MinimapArrow minimapArrow1 = this.arrowDict[transform];
                    if (minimapArrow1 != null)
                    {
                        GameObject gameObject1 = minimapArrow1.gameObject;
                        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                        UnityEngine.Object.Destroy(gameObject1);
                        if (this.arrowDict == null)
                        {
                            dictionary21 = this.arrowDict;
                        }
                        else
                        {
                            bool flag2 = this.arrowDict.Remove(transform);
                            return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4B1870 VA: 0x1804B1870
        public void AddEnemyMinimapIcon(Enemy enemy, Material iconMaterial, float sizeMultiplier)
        {
            GameObject gameObject1 = this.enemyIconPrefab;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1);
            if (gameObject2 != null)
            {
                MeshRenderer meshRenderer1 = gameObject2.GetComponent<MeshRenderer>();
                if (meshRenderer1 != null)
                {
                    ((Renderer)(object)(meshRenderer1)).material = (Material)(object)(iconMaterial);
                    Transform transform1 = gameObject2.transform;
                    if (transform1 != null)
                    {
                        global::WebPort.Raw.SetParent(transform1, null);
                        gameObject2.SetActive(true);
                        Transform transform2 = gameObject2.transform;
                        if (transform2 != null)
                        {
                            Vector3 vector31 = transform2.localScale;
                            float real1 = sizeMultiplier * vector31.x;
                            float real2 = sizeMultiplier * vector31.y;
                            float real5 = sizeMultiplier * vector31.z;
                            float real6 = sizeMultiplier * vector31.z;
                            float real7 = vector31.x;
                            float real8 = vector31.y;
                            float real9 = vector31.z;
                            transform2.localScale = new Vector3 { x = real1, y = real2, z = real5 };
                            Dictionary<Enemy, GameObject> dictionary21 = this.enemyIconDictionary;
                            if (dictionary21 != null)
                            {
                                dictionary21.Add(enemy, gameObject2); return;
                            }
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4B2350 VA: 0x1804B2350
        public void RemoveEnemyMinimapIcon(Enemy enemy)
        {
            Dictionary<Enemy, GameObject> dictionary21 = this.enemyIconDictionary;
            if (dictionary21 != null)
            {
                if (!(dictionary21.ContainsKey(enemy)))
                {
                    return;
                }
                Dictionary<Enemy, GameObject> dictionary22 = this.enemyIconDictionary;
                if (dictionary22 != null)
                {
                    GameObject gameObject1 = dictionary22[enemy];
                    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                    UnityEngine.Object.Destroy(gameObject1);
                    Dictionary<Enemy, GameObject> dictionary23 = this.enemyIconDictionary;
                    if (dictionary23 != null)
                    {
                        bool flag2 = dictionary23.Remove(enemy);
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4B1C10 VA: 0x1804B1C10
        public void OnBossSpawnerInteract()
        {
            if (this.bossSpawner == null)
            {
                throw new NullReferenceException();
            }
            Transform transform1 = this.bossSpawner.transform;
            this.RemoveArrow(transform1); return;
        }
        // RVA: 0x4B1BC0 VA: 0x1804B1BC0
        public void OnBossSpawnerCompleted(bool openedPortal)
        {
            if (!openedPortal)
            {
                return;
            }
            if (this.bossSpawner == null)
            {
                throw new NullReferenceException();
            }
            Transform transform1 = this.bossSpawner.transform;
            Color color1 = this.portalColor;
            this.AddArrow(transform1, color1);
        }
        // RVA: 0x4B3C20 VA: 0x1804B3C20
        public MinimapCamera() : base()
        {
            this.staticOrientation = true;
            this.staticRotation = new Vector3(90f, 0f, 0f);
            this.bossColor = MyColorUtility.GetHexToColor("#ff0000");
            this.portalColor = MyColorUtility.GetHexToColor("#00a2ff");
            this.arrowDict = new Dictionary<Transform, MinimapArrow>();
            this.enemyIconDictionary = new Dictionary<Enemy, GameObject>();
        }
    }
}
