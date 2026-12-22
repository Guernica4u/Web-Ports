using System.Collections;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Player.Movement;
using Inventory__Items__Pickups.Xp_and_Levels;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4636

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.Hats;
using MK.Toon;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class PlayerRenderer : MonoBehaviour
{
    public PlayerMovement playerMovement; // 0x20
    public Animator animator; // 0x28
    public Material damageFlash; // 0x30
    [global::System.NonSerialized] public Material defaultMaterial; // 0x38
    public SkinnedMeshRenderer renderer; // 0x40
    [global::System.NonSerialized] public Transform hatTransform; // 0x48
    [global::System.NonSerialized] public MeshRenderer hatRenderer; // 0x50
    [global::System.NonSerialized] public MeshFilter hatFilter; // 0x58
    public Transform hips; // 0x60
    public Transform torso; // 0x68
    [global::System.NonSerialized] public Quaternion desiredLookRotation; // 0x70
    [global::System.NonSerialized] public float rotationSpeed; // 0x80
    [global::System.NonSerialized] public float stoppedMovingAtTime; // 0x84
    [global::System.NonSerialized] public float movingToIdleTimeout; // 0x88
    [global::System.NonSerialized] public bool moving; // 0x8c
    [global::System.NonSerialized] public float resetMaterialTime; // 0x90
    [global::System.NonSerialized] public GameObject rendererObject; // 0x98
    public Action<CharacterData> A_CharacterSet; // 0xa0
    [global::System.NonSerialized] public CharacterData characterData; // 0xa8
    [global::System.NonSerialized] public SkinData skinData; // 0xb0
    public List<Renderer> subRenderers; // 0xb8
    [global::System.NonSerialized] public Material[] activeMaterials; // 0xc0
    [global::System.NonSerialized] public List<Material> allMaterials; // 0xc8
    [global::System.NonSerialized] public Color defaultGoochDarkColor; // 0xd0
    [global::System.NonSerialized] public HatData currentHat; // 0xe0
    [global::System.NonSerialized] public bool isDamageFlash; // 0xe8
    [global::System.NonSerialized] public Material[] beforeDamageFlashMaterials; // 0xf0
    [global::System.NonSerialized] public bool shieldActive; // 0xf8
    [global::System.NonSerialized] public Outline outline; // 0x100
    [global::System.NonSerialized] public Outline hatOutline; // 0x108
    public Color shieldColor; // 0x110
    public Color colorFreeze; // 0x120
    public Color colorMud; // 0x130
    public Color poisonColor; // 0x140
    public Color colorNothing; // 0x150
    [global::System.NonSerialized] public Vector3 smoothedNormal; // 0x160
    [global::System.NonSerialized] public Vector3 lastValidMoveDirection; // 0x16c
    [global::System.NonSerialized] public float smoothingMultiplier; // 0x178
    // RVA: 0x344B90 VA: 0x180344B90
    public void Awake()
    {
        GameObject gameObject1 = new GameObject("PlayerHat");
        if (gameObject1 != null)
        {
            Transform transform2;
            Transform transform1 = gameObject1.transform;
            this.hatTransform = transform1;
            if (this.hatTransform == null)
            {
                transform2 = this.hatTransform;
            }
            else
            {
                GameObject gameObject2 = this.hatTransform.gameObject;
                int num1 = LayerMask.NameToLayer("Player");
                if (gameObject2 != null)
                {
                    gameObject2.layer = num1;
                    Transform transform3 = this.hatTransform;
                    Transform transform4 = this.transform;
                    if (transform3 != null)
                    {
                        global::WebPort.Raw.SetParent(transform3, transform4);
                        MeshRenderer meshRenderer1 = ComponentHolderProtocol.AddComponent<MeshRenderer>(this.hatTransform);
                        this.hatRenderer = meshRenderer1;
                        MeshFilter meshFilter1 = ComponentHolderProtocol.AddComponent<MeshFilter>(this.hatTransform);
                        this.hatFilter = meshFilter1;
                        if (this.hatTransform == null)
                        {
                            transform2 = this.hatTransform;
                        }
                        else
                        {
                            GameObject gameObject3 = this.hatTransform.gameObject;
                            if (gameObject3 != null)
                            {
                                gameObject3.SetActive(false);
                                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                                Action<bool> action11 = MyTime.A_Pause;
                                Action<bool> action12 = new Action<bool>(this.OnPause);
                                Delegate delegate1 = Delegate.Combine(action11, action12);
                                if (delegate1 != null)
                                {
                                    Action<bool> action13 = delegate1 as Action<bool>;
                                    if (action13 == null)
                                    {
                                        throw new InvalidCastException();
                                    }
                                    MyTime.A_Pause = action13;
                                    Action<bool> action14 = delegate1 as Action<bool>;
                                    if (action14 == null)
                                    {
                                        throw new InvalidCastException();
                                    }
                                }
                                else
                                {
                                    MyTime.A_Pause = null;
                                }
                                RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
                                Action<PlayerHealth, DamageContainer, bool> action31 = PlayerHealth.A_TakeDamage;
                                Action<PlayerHealth, DamageContainer, bool> action32 = new Action<PlayerHealth, DamageContainer, bool>(this.OnDamage);
                                Delegate delegate2 = Delegate.Combine(action31, action32);
                                if (delegate2 != null)
                                {
                                    Action<PlayerHealth, DamageContainer, bool> action33 = delegate2 as Action<PlayerHealth, DamageContainer, bool>;
                                    if (action33 == null)
                                    {
                                        throw new InvalidCastException();
                                    }
                                    PlayerHealth.A_TakeDamage = action33;
                                    Action<PlayerHealth, DamageContainer, bool> action34 = delegate2 as Action<PlayerHealth, DamageContainer, bool>;
                                    if (action34 == null)
                                    {
                                        throw new InvalidCastException();
                                    }
                                }
                                else
                                {
                                    PlayerHealth.A_TakeDamage = null;
                                }
                                Action<PlayerHealth, float, bool> action35 = PlayerHealth.A_Heal;
                                Action<PlayerHealth, float, bool> action36 = new Action<PlayerHealth, float, bool>(this.OnHeal);
                                Delegate delegate3 = Delegate.Combine(action35, action36);
                                if (delegate3 != null)
                                {
                                    Action<PlayerHealth, float, bool> action37 = delegate3 as Action<PlayerHealth, float, bool>;
                                    if (action37 == null)
                                    {
                                        throw new InvalidCastException();
                                    }
                                    PlayerHealth.A_Heal = action37;
                                    Action<PlayerHealth, float, bool> action38 = delegate3 as Action<PlayerHealth, float, bool>;
                                    if (action38 == null)
                                    {
                                        throw new InvalidCastException();
                                    }
                                }
                                else
                                {
                                    PlayerHealth.A_Heal = null;
                                }
                                Action action1 = PlayerHealth.A_Died;
                                Action action2 = new Action(this.OnDeath);
                                Delegate delegate4 = Delegate.Combine(action1, action2);
                                if (delegate4 != null)
                                {
                                    Action action = delegate4 as Action;
                                    if (action == null)
                                    {
                                        throw new InvalidCastException();
                                    }
                                    PlayerHealth.A_Died = action;
                                    Action action3 = delegate4 as Action;
                                    if (action3 == null)
                                    {
                                        throw new InvalidCastException();
                                    }
                                }
                                else
                                {
                                    PlayerHealth.A_Died = null;
                                }
                                Action<EStatusEffect, bool> action21 = PlayerStatusEffects.A_StatusEffectAdded;
                                Action<EStatusEffect, bool> action22 = new Action<EStatusEffect, bool>(this.OnStatusEffectAdded);
                                Delegate delegate5 = Delegate.Combine(action21, action22);
                                if (delegate5 != null)
                                {
                                    Action<EStatusEffect, bool> action23 = delegate5 as Action<EStatusEffect, bool>;
                                    if (action23 == null)
                                    {
                                        throw new InvalidCastException();
                                    }
                                    PlayerStatusEffects.A_StatusEffectAdded = action23;
                                    Action<EStatusEffect, bool> action24 = delegate5 as Action<EStatusEffect, bool>;
                                    if (action24 == null)
                                    {
                                        throw new InvalidCastException();
                                    }
                                }
                                else
                                {
                                    PlayerStatusEffects.A_StatusEffectAdded = null;
                                }
                                Action<EStatusEffect> action15 = PlayerStatusEffects.A_StatusEffectRemoved;
                                Action<EStatusEffect> action16 = new Action<EStatusEffect>(this.OnStatusEffectRemoved);
                                Delegate delegate6 = Delegate.Combine(action15, action16);
                                if (delegate6 != null)
                                {
                                    Action<EStatusEffect> action17 = delegate6 as Action<EStatusEffect>;
                                    if (action17 == null)
                                    {
                                        throw new InvalidCastException();
                                    }
                                    PlayerStatusEffects.A_StatusEffectRemoved = action17;
                                    Action<EStatusEffect> action18 = delegate6 as Action<EStatusEffect>;
                                    if (action18 == null)
                                    {
                                        throw new InvalidCastException();
                                    }
                                }
                                else
                                {
                                    PlayerStatusEffects.A_StatusEffectRemoved = null;
                                }
                                Action action4 = PlayerMovement.A_StartedWallClimb;
                                Action action5 = new Action(this.ForceWalkAnimation);
                                Delegate delegate7 = Delegate.Combine(action4, action5);
                                if (delegate7 != null)
                                {
                                    Action action6 = delegate7 as Action;
                                    if (action6 == null)
                                    {
                                        throw new InvalidCastException();
                                    }
                                    PlayerMovement.A_StartedWallClimb = action6;
                                    Action action7 = delegate7 as Action;
                                    if (action7 == null)
                                    {
                                        throw new InvalidCastException();
                                    }
                                }
                                else
                                {
                                    PlayerMovement.A_StartedWallClimb = null;
                                }
                                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                                Action<PlayerInventory> action19 = MyPlayer.A_PlayerInventoryInitialized;
                                Action<PlayerInventory> action110 = new Action<PlayerInventory>(this.OnInventoryInit);
                                Delegate delegate8 = Delegate.Combine(action19, action110);
                                if (delegate8 != null)
                                {
                                    Action<PlayerInventory> action111 = delegate8 as Action<PlayerInventory>;
                                    if (action111 == null)
                                    {
                                        throw new InvalidCastException();
                                    }
                                    MyPlayer.A_PlayerInventoryInitialized = action111;
                                    Action<PlayerInventory> action112 = delegate8 as Action<PlayerInventory>;
                                    if (action112 == null)
                                    {
                                        throw new InvalidCastException();
                                    }
                                }
                                else
                                {
                                    MyPlayer.A_PlayerInventoryInitialized = null;
                                }
                                return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x345FC0 VA: 0x180345FC0
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        Action<bool> action11 = MyTime.A_Pause;
        Action<bool> action12 = new Action<bool>(this.OnPause);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<bool> action13 = delegate1 as Action<bool>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            MyTime.A_Pause = action13;
            Action<bool> action14 = delegate1 as Action<bool>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyTime.A_Pause = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(PlayerHealth).TypeHandle);
        Action<PlayerHealth, DamageContainer, bool> action31 = PlayerHealth.A_TakeDamage;
        Action<PlayerHealth, DamageContainer, bool> action32 = new Action<PlayerHealth, DamageContainer, bool>(this.OnDamage);
        Delegate delegate2 = Delegate.Remove(action31, action32);
        if (delegate2 != null)
        {
            Action<PlayerHealth, DamageContainer, bool> action33 = delegate2 as Action<PlayerHealth, DamageContainer, bool>;
            if (action33 == null)
            {
                throw new InvalidCastException();
            }
            PlayerHealth.A_TakeDamage = action33;
            Action<PlayerHealth, DamageContainer, bool> action34 = delegate2 as Action<PlayerHealth, DamageContainer, bool>;
            if (action34 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerHealth.A_TakeDamage = null;
        }
        Action<PlayerHealth, float, bool> action35 = PlayerHealth.A_Heal;
        Action<PlayerHealth, float, bool> action36 = new Action<PlayerHealth, float, bool>(this.OnHeal);
        Delegate delegate3 = Delegate.Remove(action35, action36);
        if (delegate3 != null)
        {
            Action<PlayerHealth, float, bool> action37 = delegate3 as Action<PlayerHealth, float, bool>;
            if (action37 == null)
            {
                throw new InvalidCastException();
            }
            PlayerHealth.A_Heal = action37;
            Action<PlayerHealth, float, bool> action38 = delegate3 as Action<PlayerHealth, float, bool>;
            if (action38 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerHealth.A_Heal = null;
        }
        Action action1 = PlayerHealth.A_Died;
        Action action2 = new Action(this.OnDeath);
        Delegate delegate4 = Delegate.Remove(action1, action2);
        if (delegate4 != null)
        {
            Action action = delegate4 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            PlayerHealth.A_Died = action;
            Action action3 = delegate4 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerHealth.A_Died = null;
        }
        Action<EStatusEffect, bool> action21 = PlayerStatusEffects.A_StatusEffectAdded;
        Action<EStatusEffect, bool> action22 = new Action<EStatusEffect, bool>(this.OnStatusEffectAdded);
        Delegate delegate5 = Delegate.Remove(action21, action22);
        if (delegate5 != null)
        {
            Action<EStatusEffect, bool> action23 = delegate5 as Action<EStatusEffect, bool>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            PlayerStatusEffects.A_StatusEffectAdded = action23;
            Action<EStatusEffect, bool> action24 = delegate5 as Action<EStatusEffect, bool>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerStatusEffects.A_StatusEffectAdded = null;
        }
        Action<EStatusEffect> action15 = PlayerStatusEffects.A_StatusEffectRemoved;
        Action<EStatusEffect> action16 = new Action<EStatusEffect>(this.OnStatusEffectRemoved);
        Delegate delegate6 = Delegate.Remove(action15, action16);
        if (delegate6 != null)
        {
            Action<EStatusEffect> action17 = delegate6 as Action<EStatusEffect>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            PlayerStatusEffects.A_StatusEffectRemoved = action17;
            Action<EStatusEffect> action18 = delegate6 as Action<EStatusEffect>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerStatusEffects.A_StatusEffectRemoved = null;
        }
        Action action4 = PlayerMovement.A_StartedWallClimb;
        Action action5 = new Action(this.ForceWalkAnimation);
        Delegate delegate7 = Delegate.Remove(action4, action5);
        if (delegate7 != null)
        {
            Action action6 = delegate7 as Action;
            if (action6 == null)
            {
                throw new InvalidCastException();
            }
            PlayerMovement.A_StartedWallClimb = action6;
            Action action7 = delegate7 as Action;
            if (action7 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PlayerMovement.A_StartedWallClimb = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        Action<PlayerInventory> action19 = MyPlayer.A_PlayerInventoryInitialized;
        Action<PlayerInventory> action110 = new Action<PlayerInventory>(this.OnInventoryInit);
        Delegate delegate8 = Delegate.Remove(action19, action110);
        if (delegate8 != null)
        {
            Action<PlayerInventory> action111 = delegate8 as Action<PlayerInventory>;
            if (action111 == null)
            {
                throw new InvalidCastException();
            }
            MyPlayer.A_PlayerInventoryInitialized = action111;
            Action<PlayerInventory> action112 = delegate8 as Action<PlayerInventory>;
            if (action112 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MyPlayer.A_PlayerInventoryInitialized = null;
        }
    }
    // RVA: 0x346830 VA: 0x180346830
    public void OnInventoryInit(PlayerInventory inventory)
    {
        if (inventory != null)
        {
            if (inventory.playerHealth == null)
            {
                PlayerHealth playerHealth1 = inventory.playerHealth;
            }
            else
            {
                float real1 = inventory.playerHealth.shield;
                bool flag1 = (real1 > 0f) == true;
                if (this.shieldActive == flag1)
                {
                    return;
                }
                this.shieldActive = flag1;
                this.RefreshPlayerOutlines(); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3474F0 VA: 0x1803474F0
    public void SetCharacter(CharacterData characterData, PlayerInventory inventory, Vector3 spawnDir)
    {
        this.hatTransform.SetParent(null);
        this.characterData = characterData;
        if (this.rendererObject != null) UnityEngine.Object.Destroy(this.rendererObject);
        this.animator = null;
        if (characterData == null) return;
        var preferences = SaveManager.__field_Instance.config.preferences;
        this.skinData = DataManager.Instance.GetSkin(characterData.eCharacter, (int)preferences.characterSkins[characterData.eCharacter]);
        this.desiredLookRotation = Quaternion.identity;
        if (spawnDir != Vector3.zero) this.transform.rotation = this.desiredLookRotation = Quaternion.LookRotation(spawnDir);
        this.lastValidMoveDirection = spawnDir;
        if (characterData.prefab == null) return;
        this.rendererObject = UnityEngine.Object.Instantiate<GameObject>(characterData.prefab, this.transform);
        this.rendererObject.transform.localPosition = Vector3.zero;
        this.rendererObject.transform.localRotation = Quaternion.identity;
        this.animator = this.rendererObject.GetComponent<Animator>();
        this.renderer = this.rendererObject.GetComponentInChildren<SkinnedMeshRenderer>();
        this.SetSkin(this.skinData);
        if (this.rendererObject.layer != LayerMask.NameToLayer("Player"))
            foreach (Transform t in this.rendererObject.GetComponentsInChildren<Transform>())
            {
                string n = t.gameObject.name.ToLower();
                if (n == "torso") this.torso = t;
                if (n == "hips" || n == "root") this.hips = t;
            }
        this.SetHat(DataManager.Instance.GetHat(preferences.GetCharacterHat(characterData.eCharacter)));
        this.A_CharacterSet?.Invoke(characterData);
    }
    // RVA: 0x345540 VA: 0x180345540
    public void CreateMaterials(int amount)
    {
        unsafe
        {
            object obj24;
            Material[] materialArray2;
            if (this.allMaterials == null)
            {
                List<Material> list11 = new List<Material>();
                this.allMaterials = list11;
            }
            Material[] materialArray1 = new Material[amount];
            this.activeMaterials = materialArray1;
            if (this.allMaterials != null)
            {
                goto L_180345add;
            }
            var obj17 = this.allMaterials;
            L_180345ab6:
            throw new NullReferenceException();
            L_180345add:
            List<Material> list12 = this.allMaterials;
            while (!(global::WebPort.Raw.L(list12)._size >= amount))
            {
                if (AlwaysManager.Instance == null)
                {
                    throw new NullReferenceException();
                }
                Material material1 = AlwaysManager.Instance.playerMaterialPreset;
                List<Material> list13 = this.allMaterials;
                Material material2 = new Material(material1);
                if (list13 == null)
                {
                    throw new NullReferenceException();
                }
                object obj23 = null;
                global::WebPort.Raw.L(list13)._version += 1;
                if (global::WebPort.Raw.L(list13)._items == null)
                {
                    throw new NullReferenceException();
                }
                int num1 = global::WebPort.Raw.L(list13)._size;
                long num2 = unchecked((long)(int)(num1));
                if (unchecked((uint)(unchecked((int)(num2)))) < unchecked((uint)(global::WebPort.Raw.L(list13)._items.Length)))
                {
                    int num3 = unchecked((int)(unchecked((long)(int)(num1)))) + 0x1;
                    global::WebPort.Raw.L(list13)._size = unchecked((int)(num2)) + 0x1;
                    if (unchecked((uint)(unchecked((int)(num2)))) >= unchecked((uint)(global::WebPort.Raw.L(list13)._items.Length)))
                    {
                        materialArray2 = global::WebPort.Raw.L(list13)._items;
                        throw new IndexOutOfRangeException();
                    }
                    global::WebPort.Raw.L(list13)._items[num2] = material2;
                }
                else
                {
                    list13.Add(material2);
                }
                if (this.allMaterials == null)
                {
                    throw new NullReferenceException();
                }
                list12 = this.allMaterials;
            }
            if (!(amount <= 0))
            {
                goto L_180345adf;
            }
            L_1803457c5:
            if (this.activeMaterials == null)
            {
                throw new NullReferenceException();
            }
            int num4 = this.activeMaterials.Length;
            Material[] materialArray4 = new Material[num4];
            if (materialArray4 == null)
            {
                throw new NullReferenceException();
            }
            int num5 = 0;
            Material[] materialArray5 = materialArray4;
            while (!(num5 >= materialArray5.Length))
            {
                if (this.activeMaterials == null)
                {
                    throw new NullReferenceException();
                }
                if (unchecked((uint)(num5)) >= unchecked((uint)(this.activeMaterials.Length)))
                {
                    materialArray2 = this.activeMaterials;
                    throw new IndexOutOfRangeException();
                }
                long num6 = unchecked((long)(int)(num5));
                Material material3 = this.activeMaterials[num6];
                if (material3 == null)
                {
                    Material[] materialArray6 = this.activeMaterials;
                }
                else
                {
                    Material material = material3 as Material;
                    if (material == null)
                    {
                        throw new System.ArrayTypeMismatchException();
                    }
                }
                if (unchecked((uint)(num5)) >= unchecked((uint)(materialArray5.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                materialArray5[unchecked((long)(int)(num5))] = material3;
                num5 += 1;
            }
            if (this.renderer == null)
            {
                throw new NullReferenceException();
            }
            ((Renderer)(object)(this.renderer)).materials = (Material[])(object)(materialArray5);
            if (this.activeMaterials == null)
            {
                throw new NullReferenceException();
            }
            Material[] materialArray7 = this.activeMaterials;
            int num7 = 0;
            float real1 = 1.0f;
            while (!(num7 >= materialArray7.Length))
            {
                Material[] materialArray8;
                Material[] materialArray9;
                RuntimeHelpers.RunClassConstructor(typeof(Properties).TypeHandle);
                if (this.activeMaterials == null)
                {
                    throw new NullReferenceException();
                }
                if (unchecked((uint)(num7)) >= unchecked((uint)(this.activeMaterials.Length)))
                {
                    materialArray9 = this.activeMaterials;
                    throw new IndexOutOfRangeException();
                }
                ColorProperty colorProperty1 = Properties.iridescenceColor;
                if (colorProperty1 == null)
                {
                    throw new NullReferenceException();
                }
                Color color1 = this.colorNothing;
                Material material4 = this.activeMaterials[unchecked((long)(int)(num7))];
                colorProperty1.SetValue(material4, color1);
                if (this.activeMaterials == null)
                {
                    throw new NullReferenceException();
                }
                if (unchecked((uint)(num7)) >= unchecked((uint)(this.activeMaterials.Length)))
                {
                    materialArray9 = this.activeMaterials;
                    throw new IndexOutOfRangeException();
                }
                ColorProperty colorProperty2 = Properties.albedoColor;
                if (colorProperty2 == null)
                {
                    throw new NullReferenceException();
                }
                color1 = Color.white;
                Material material5 = this.activeMaterials[unchecked((long)(int)(num7))];
                colorProperty2.SetValue(material5, color1);
                if (this.activeMaterials == null)
                {
                    throw new NullReferenceException();
                }
                if (unchecked((uint)(num7)) >= unchecked((uint)(this.activeMaterials.Length)))
                {
                    materialArray9 = this.activeMaterials;
                    throw new IndexOutOfRangeException();
                }
                ColorProperty colorProperty3 = Properties.emissionColor;
                if (colorProperty3 == null)
                {
                    throw new NullReferenceException();
                }
                color1 = Color.black;
                Material material6 = this.activeMaterials[unchecked((long)(int)(num7))];
                colorProperty3.SetValue(material6, color1);
                if (this.activeMaterials == null)
                {
                    throw new NullReferenceException();
                }
                if (unchecked((uint)(num7)) >= unchecked((uint)(this.activeMaterials.Length)))
                {
                    materialArray9 = this.activeMaterials;
                    throw new IndexOutOfRangeException();
                }
                ColorProperty colorProperty4 = Properties.goochDarkColor;
                if (colorProperty4 == null)
                {
                    throw new NullReferenceException();
                }
                Color color2 = this.defaultGoochDarkColor;
                color1 = color2;
                Material material7 = this.activeMaterials[unchecked((long)(int)(num7))];
                colorProperty4.SetValue(material7, color2);
                if (this.activeMaterials == null)
                {
                    throw new NullReferenceException();
                }
                if (unchecked((uint)(num7)) >= unchecked((uint)(this.activeMaterials.Length)))
                {
                    materialArray2 = this.activeMaterials;
                    throw new IndexOutOfRangeException();
                }
                long num8 = unchecked((long)(int)(num7));
                Material material8 = this.activeMaterials[num8];
                if (material8 == null)
                {
                    throw new NullReferenceException();
                }
                material8.SetFloat("_IndirectFade", real1);
                if (this.activeMaterials == null)
                {
                    goto L_180345a83;
                }
                materialArray7 = this.activeMaterials;
                num7 += 1;
            }
            return;
            goto L_180345ae0;
            L_180345adf:
            int num9 = 0;
            while (true)
            {
                if (this.allMaterials == null)
                {
                    obj24 = this.allMaterials;
                    break;
                }
                Material[] materialArray10 = this.activeMaterials;
                Material material9 = this.allMaterials[num9];
                if (materialArray10 == null)
                {
                    break;
                }
                if (material9 != null)
                {
                    var obj48 = material9;
                    if (obj48 == null)
                    {
                        throw new System.ArrayTypeMismatchException();
                    }
                }
                if (unchecked((uint)(num9)) >= unchecked((uint)(materialArray10.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                materialArray10[num9] = material9;
                if (!(num9 + 1 < amount))
                {
                    goto L_1803457c5;
                }
                num9 += 1;
            }
            throw new NullReferenceException();
            L_180345ae0:
            L_180345a83:
            throw new NullReferenceException();
            L_180345abc:
            throw new System.ArrayTypeMismatchException();
            L_180345acc:
            throw new System.ArrayTypeMismatchException();
            L_180345adc:
            throw new IndexOutOfRangeException();
        }
    }
    // RVA: 0x348790 VA: 0x180348790
    public void SetSkin(SkinData skinData)
    {
        this.CreateMaterials(skinData.materials.Length);
        for (int i = 0; i < this.activeMaterials.Length; i++)
        {
            Material from = skinData.materials[i], to = this.activeMaterials[i];
            if (from.mainTexture != null) to.SetTexture("_MainTex", from.mainTexture);
            if (to.HasProperty("_Color")) to.SetColor("_Color", from.color);
        }
    }
    // RVA: 0x345E20 VA: 0x180345E20
    public HatData GetCurrentHat()
    {
        return this.currentHat;
    }
    // RVA: 0x347CF0 VA: 0x180347CF0
    public void SetHat(HatData hatData)
    {
        this.currentHat = hatData;
        if (this.characterData.meshDefault != null) this.renderer.sharedMesh = this.characterData.meshDefault;
        foreach (Transform t in this.rendererObject.GetComponentsInChildren<Transform>())
        {
            string n = t.gameObject.name.ToLower();
            if (n != "head" && n != "neck") continue;
            this.hatTransform.SetParent(t);
            this.hatTransform.localPosition = Vector3.zero;
            this.hatTransform.localRotation = Quaternion.identity;
            break;
        }
        this.hatTransform.gameObject.SetActive(hatData != null);
        if (hatData == null) return;
        this.hatFilter.sharedMesh = hatData.mesh;
        this.hatRenderer.material = hatData.material;
        HatOrientation o = hatData.orientations.Find(x => x.character == this.characterData.eCharacter);
        if (o == null) return;
        this.hatTransform.localPosition = o.pos;
        this.hatTransform.localRotation = Quaternion.Euler(o.rot);
        this.hatTransform.localScale = o.scale;
        if (o.meshForHat == EMeshForHat.Low) this.renderer.sharedMesh = this.characterData.meshLow;
        else if (o.meshForHat == EMeshForHat.Lowest) this.renderer.sharedMesh = this.characterData.meshLowest;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void LateUpdate()
    {
    }
    // RVA: 0x345E30 VA: 0x180345E30
    public bool HasRenderer()
    {
        GameObject gameObject1 = this.rendererObject;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        return (gameObject1 != null); /* tail */
    }
    // RVA: 0x3474B0 VA: 0x1803474B0
    public void ResetMaterial()
    {
        if (!this.isDamageFlash)
        {
            return;
        }
        this.isDamageFlash = false;
        if (this.renderer == null)
        {
            throw new NullReferenceException();
        }
        ((Renderer)(object)(this.renderer)).materials = (Material[])(object)(this.beforeDamageFlashMaterials); return;
    }
    // RVA: 0x345AF0 VA: 0x180345AF0
    public void ForceMoving(bool b)
    {
        if (this.animator == null)
        {
            throw new NullReferenceException();
        }
        this.animator.SetBool("moving", b); return;
    }
    // RVA: 0x3492F0 VA: 0x1803492F0
    public void Update()
    {
        if (this.activeMaterials == null) return;
        if (PlayerCamera.Instance != null && PlayerCamera.Instance.cameraState == PlayerCamera.ECameraState.Portal) return;
        PlayerMovement pm = this.playerMovement;
        if (pm == null || this.animator == null || this.animator.speed <= 0f || MyTime.paused || this.rendererObject == null) return;
        if (this.isDamageFlash && MyTime.time > this.resetMaterialTime) this.ResetMaterial();
        this.transform.position = pm.feet.position;
        Vector3 wish = pm.GetWishDir();
        if (ChallengesTracker.HasChallengeModifier("no_movement")) wish = Quaternion.Euler(0f, MyPlayer.Instance.playerInput.cameraRotation.y, 0f) * Vector3.forward;

        bool climbing = pm.climbCancel < pm.climbCancelTicks;
        if (pm.x != 0f || pm.y != 0f || climbing) { this.animator.SetBool("moving", true); this.moving = true; }
        else if (this.moving) { this.stoppedMovingAtTime = MyTime.time; this.moving = false; }
        else if (MyTime.time >= this.movingToIdleTimeout + this.stoppedMovingAtTime) this.animator.SetBool("moving", false);
        if (wish != Vector3.zero) { this.lastValidMoveDirection.x = wish.x; this.lastValidMoveDirection.z = wish.z; }

        this.smoothingMultiplier = 1f;
        Vector3 up = Vector3.up;
        if (PlayerMovement.Instance.IsGrinding())
        {
            up = ((Vector3)pm.rail.splineContainer.EvaluateUpVector(pm.progress)).normalized;
            Vector3 along = ((Vector3)pm.rail.splineContainer.EvaluateTangent(pm.progress) * pm.railDirectionMultiplier).normalized;
            this.lastValidMoveDirection.x = along.x;
            this.lastValidMoveDirection.z = along.z;
        }
        else if (climbing) up = (pm.__field_wallNormal + Vector3.up).normalized;
        else if (Physics.Raycast(this.transform.position + Vector3.up, Vector3.down, out RaycastHit hit, 51f, GameManager.Instance.whatIsGround) && !hit.collider.gameObject.CompareTag("CameraIgnore"))
        {
            this.smoothingMultiplier = 1f - Mathf.Clamp01((hit.distance - 1f) / 3f) * 0.95f;
            up = hit.normal;
        }
        this.smoothedNormal = Vector3.Lerp(this.smoothedNormal, up, Time.deltaTime * 14f * this.smoothingMultiplier);
        Vector3 look = Vector3.ProjectOnPlane(this.lastValidMoveDirection, this.smoothedNormal);
        if (look != Vector3.zero) this.desiredLookRotation = Quaternion.LookRotation(look, this.smoothedNormal);
        this.transform.rotation = this.desiredLookRotation;
        this.animator.SetBool("grounded", pm.IsTouchingGround() || climbing);
        this.animator.SetBool("jumping", pm.resetJumpCounter < 4);
        this.animator.SetBool("grinding", pm.IsGrinding() || (pm.__field_crouchState > 0 && MyTime.time > pm.jumpedTime + pm.jumpAnimationCooldownSlide && pm.resetJumpCounter >= 4));
    }
    // RVA: 0x345B50 VA: 0x180345B50
    public void ForceRotation(Vector3 dir)
    {
        unsafe
        {
            float real12;
            float real13;
            this.smoothedNormal.x = Vector3.up.x;
            this.smoothedNormal.y = Vector3.up.y;
            float real1 = Vector3.up.z;
            this.smoothedNormal.z = real1;
            float real2 = dir.x;
            float real3 = this.smoothedNormal.x;
            float real4 = dir.y;
            float real5 = this.smoothedNormal.y;
            this.lastValidMoveDirection.x = real2;
            this.lastValidMoveDirection.y = real4;
            float real6 = dir.z;
            float real7 = this.smoothedNormal.z;
            this.lastValidMoveDirection.z = real6;
            float real8 = this.lastValidMoveDirection.x;
            float real9 = this.lastValidMoveDirection.y;
            float real10 = this.lastValidMoveDirection.z;
            float real11 = Mathf.Epsilon;
            float real14;
            if ((real11 > real5 * real5 + real3 * real3 + real7 * real7) == true)
            {
                real12 = this.lastValidMoveDirection.y;
                real13 = this.lastValidMoveDirection.z;
                real14 = real8;
            }
            else
            {
                float real15 = real9 * real5 + real8 * real3 + real10 * real7;
                float real16 = this.lastValidMoveDirection.x * real3;
                float real17 = this.lastValidMoveDirection.z * real7;
                float real18 = real3 * (this.lastValidMoveDirection.y * real5 + this.lastValidMoveDirection.x * real3 + this.lastValidMoveDirection.z * real7) / (real5 * real5 + real3 * real3 + real7 * real7);
                float real19 = real5 * real15 / (real5 * real5 + real3 * real3 + real7 * real7);
                float real20 = real7 * real15 / (real5 * real5 + real3 * real3 + real7 * real7);
                real12 = this.lastValidMoveDirection.y - real5 * real15 / (real5 * real5 + real3 * real3 + real7 * real7);
                real13 = this.lastValidMoveDirection.z - real7 * real15 / (real5 * real5 + real3 * real3 + real7 * real7);
                real14 = real8 - real3 * (this.lastValidMoveDirection.y * real5 + this.lastValidMoveDirection.x * real3 + this.lastValidMoveDirection.z * real7) / (real5 * real5 + real3 * real3 + real7 * real7);
            }
            Vector3 vector31 = Vector3.zero;
            float real21 = (real13 - Vector3.zero.z) * (real13 - Vector3.zero.z);
            float real22 = (real14 - vector31.x) * (real14 - vector31.x);
            bool flag1 = (9.9999994e-11f > (real12 - Vector3.zero.y) * (real12 - Vector3.zero.y) + real22 + real21) == true;
            float real23 = (real12 - Vector3.zero.y) * (real12 - Vector3.zero.y) + (real14 - vector31.x) * (real14 - vector31.x) + (real13 - Vector3.zero.z) * (real13 - Vector3.zero.z);
            if (flag1)
            {
                float real24 = Vector3.zero.y;
                float real25 = Vector3.zero.x;
                return;
            }
            var obj17 = this.smoothedNormal.x;
            float real27 = this.smoothedNormal.z;
            float real28 = this.smoothedNormal.x;
            float real29 = this.smoothedNormal.y;
            float real30 = this.smoothedNormal.x;
            float real31 = this.smoothedNormal.y;
            Quaternion quaternion1 = Quaternion.LookRotation(new Vector3 { x = real14, y = real12, z = real13 }, new Vector3 { x = real28, y = real29, z = real27 });
            this.desiredLookRotation = quaternion1;
            float real32 = quaternion1.x;
            float real33 = quaternion1.y;
            float real34 = quaternion1.z;
            float real35 = quaternion1.w;
            Transform transform1 = this.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            Quaternion quaternion2 = this.desiredLookRotation;
            transform1.rotation = quaternion2;
            return;
        }
    }
    // RVA: 0x345DD0 VA: 0x180345DD0
    public void ForceWalkAnimation()
    {
        if (this.animator == null)
        {
            throw new NullReferenceException();
        }
        this.animator.Play("Walking"); return;
    }
    // RVA: 0x346880 VA: 0x180346880
    public void OnPause(bool paused)
    {
        Animator animator1 = this.animator;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (animator1 == null)
        {
            return;
        }
        float real1 = !(paused) ? 1.0f : 0f;
        if (this.animator == null)
        {
            throw new NullReferenceException();
        }
        this.animator.speed = real1;
    }
    // RVA: 0x345E90 VA: 0x180345E90
    public void OnDamage(PlayerHealth ph, DamageContainer dc, bool shieldDamage)
    {
        if (this.isDamageFlash)
        {
            return;
        }
        if (ph != null)
        {
            object obj3;
            bool flag1 = (ph.shield > 0f) == true;
            if (this.shieldActive == flag1)
            {
                float real1 = ph.shield;
            }
            else
            {
                this.shieldActive = flag1;
                this.RefreshPlayerOutlines();
            }
            if (this.renderer == null)
            {
                obj3 = this.renderer;
            }
            else
            {
                Material[] materialArray1 = (Material[])(this.renderer.sharedMaterials);
                this.beforeDamageFlashMaterials = materialArray1;
                if (this.renderer == null)
                {
                    obj3 = this.renderer;
                }
                else
                {
                    ((Renderer)(object)(this.renderer)).material = (Material)(object)(this.damageFlash);
                    RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                    float real2 = MyTime.time + 0.15f;
                    this.isDamageFlash = true;
                    this.resetMaterialTime = real2;
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3467F0 VA: 0x1803467F0
    public void OnHeal(PlayerHealth ph, float amount, bool isShield)
    {
        if (ph == null)
        {
            throw new NullReferenceException();
        }
        bool flag1 = (ph.shield > 0f) == true;
        if (this.shieldActive == flag1)
        {
            return;
        }
        this.shieldActive = flag1;
        this.RefreshPlayerOutlines(); return;
    }
    // RVA: 0x345520 VA: 0x180345520
    public void ChangeShield(bool on)
    {
        if (this.shieldActive == on)
        {
            return;
        }
        this.shieldActive = on;
        this.RefreshPlayerOutlines(); return;
    }
    // RVA: 0x346930 VA: 0x180346930
    public void RefreshPlayerOutlines()
    {
        Color color1;
        if (!(this.shieldActive))
        {
            goto L_180346c0d;
        }
        Outline obj3;
        if (1 != 0)
        {
            obj3 = this.outline;
        }
        else
        {
            Outline outline1 = this.outline;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            obj3 = outline1;
        }
        if (obj3 == null)
        {
            goto L_180346c0f;
        }
        L_180346ad6:
        if (this.outline != null)
        {
            goto L_180346c11;
        }
        var obj5 = this.outline;
        L_180346c0c:
        throw new NullReferenceException();
        L_180346c11:
        this.outline.enabled = true;
        if (this.hatTransform == null)
        {
            throw new NullReferenceException();
        }
        GameObject gameObject1 = this.hatTransform.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        if (!(gameObject1.activeInHierarchy))
        {
            return;
        }
        Outline outline2 = this.hatOutline;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (outline2 == null)
        {
            if (this.hatRenderer == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject2 = this.hatRenderer.gameObject;
            if (gameObject2 == null)
            {
                throw new NullReferenceException();
            }
            Outline outline3 = gameObject2.AddComponent<Outline>();
            this.hatOutline = outline3;
            if (this.hatOutline == null)
            {
                throw new NullReferenceException();
            }
            color1 = this.shieldColor;
            this.hatOutline.OutlineColor = color1;
            if (this.hatOutline == null)
            {
                throw new NullReferenceException();
            }
            this.hatOutline.OutlineWidth = 6.0f;
            if (this.hatOutline == null)
            {
                throw new NullReferenceException();
            }
            this.hatOutline.OutlineMode = Outline.Mode.OutlineVisible;
        }
        if (this.hatOutline == null)
        {
            throw new NullReferenceException();
        }
        this.hatOutline.enabled = true; return;
        goto L_180346c10;
        L_180346c0f:
        if (this.renderer == null)
        {
            throw new NullReferenceException();
        }
        GameObject gameObject3 = this.renderer.gameObject;
        if (gameObject3 == null)
        {
            throw new NullReferenceException();
        }
        Outline outline4 = gameObject3.AddComponent<Outline>();
        this.outline = outline4;
        if (this.outline == null)
        {
            throw new NullReferenceException();
        }
        color1 = this.shieldColor;
        this.outline.OutlineColor = color1;
        if (this.outline == null)
        {
            throw new NullReferenceException();
        }
        this.outline.OutlineWidth = 6.0f;
        if (this.outline == null)
        {
            throw new NullReferenceException();
        }
        this.outline.OutlineMode = Outline.Mode.OutlineVisible;
        goto L_180346ad6;
        L_180346c10:
        goto L_180346c0e;
        L_180346c0d:
        Outline obj13;
        if (1 != 0)
        {
            obj13 = this.outline;
        }
        else
        {
            Outline outline5 = this.outline;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            obj13 = outline5;
        }
        if (obj13 != null)
        {
            if (this.outline == null)
            {
                throw new NullReferenceException();
            }
            this.outline.enabled = false;
        }
        Outline outline6 = this.hatOutline;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(outline6 != null))
        {
            return;
        }
        if (this.hatOutline == null)
        {
            throw new NullReferenceException();
        }
        this.hatOutline.enabled = false;
        return;
        L_180346c0e: ;
    }
    // RVA: 0x348310 VA: 0x180348310
    public void SetMaterial(Material mat)
    {
        foreach (Renderer r in this.GetComponentsInChildren<Renderer>())
        {
            if (r.GetComponent<ParticleSystem>() != null) continue;
            Material[] list = r.materials;
            for (int i = 0; i < list.Length; i++) list[i] = mat;
            r.materials = list;
        }
    }
    // RVA: 0x348220 VA: 0x180348220
    public void SetIdle()
    {
        Animator animator2;
        Animator animator1 = this.animator;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (animator1 == null)
        {
            return;
        }
        if (this.animator == null)
        {
            animator2 = this.animator;
        }
        else
        {
            this.animator.SetBool("grounded", true);
            if (this.animator == null)
            {
                animator2 = this.animator;
            }
            else
            {
                object obj5;
                this.animator.SetBool("moving", false);
                if (this.characterData == null)
                {
                    obj5 = this.characterData;
                }
                else
                {
                    if (this.characterData.eCharacter != ECharacter.Calcium)
                    {
                        var obj6 = this.characterData;
                        return;
                    }
                    if (this.animator == null)
                    {
                        obj5 = this.characterData;
                        animator2 = this.animator;
                    }
                    else
                    {
                        this.animator.SetBool("idle", true);
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x345F90 VA: 0x180345F90
    public void OnDeath()
    {
        if (this.animator == null)
        {
            throw new NullReferenceException();
        }
        this.animator.speed = 0f; return;
    }
    // RVA: 0x346920 VA: 0x180346920
    public void OnStatusEffectAdded(EStatusEffect effect, bool newEffect)
    {
        this.RefreshStatusEffectColor(); return;
    }
    // RVA: 0x346920 VA: 0x180346920
    public void OnStatusEffectRemoved(EStatusEffect effect)
    {
        this.RefreshStatusEffectColor(); return;
    }
    // RVA: 0x346C20 VA: 0x180346C20
    public void RefreshStatusEffectColor()
    {
        Color color1;
        object obj18;
        object obj20;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (!(myPlayer1 == null))
        {
            goto L_1803474ab;
        }
        if (this.activeMaterials != null)
        {
            goto L_1803474ad;
        }
        var obj12 = this.activeMaterials;
        L_1803474aa:
        throw new NullReferenceException();
        L_1803474ad:
        int num1 = 0;
        Material[] materialArray1 = this.activeMaterials;
        while (!(num1 >= materialArray1.Length))
        {
            if (unchecked((uint)(num1)) >= unchecked((uint)(materialArray1.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            Material material1 = materialArray1[unchecked((long)(int)(num1))];
            RuntimeHelpers.RunClassConstructor(typeof(Properties).TypeHandle);
            ColorProperty colorProperty1 = Properties.iridescenceColor;
            if (colorProperty1 == null)
            {
                throw new NullReferenceException();
            }
            color1 = this.colorNothing;
            colorProperty1.SetValue(material1, color1);
            num1 += 1;
        }
        L_180347485:
        return;
        throw new IndexOutOfRangeException();
        L_1803474ab:
        MyPlayer myPlayer2 = MyPlayer.Instance;
        if (myPlayer2 == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer2.inventory == null)
        {
            throw new NullReferenceException();
        }
        PlayerStatusEffects playerStatusEffects1 = myPlayer2.inventory.statusEffects;
        if (playerStatusEffects1 == null)
        {
            throw new NullReferenceException();
        }
        if (playerStatusEffects1.HasStatusEffect(EStatusEffect.Freeze))
        {
            if (this.activeMaterials == null)
            {
                throw new NullReferenceException();
            }
            int num2 = 0;
            Material[] materialArray2 = this.activeMaterials;
            float real1 = 0.18f;
            while (!(num2 >= materialArray2.Length))
            {
                if (unchecked((uint)(num2)) >= unchecked((uint)(materialArray2.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                Material material2 = materialArray2[unchecked((long)(int)(num2))];
                RuntimeHelpers.RunClassConstructor(typeof(Properties).TypeHandle);
                EnumProperty<Iridescence> enumProperty11 = Properties.iridescence;
                if (enumProperty11 == null)
                {
                    throw new NullReferenceException();
                }
                enumProperty11.SetValue(material2, Iridescence.On);
                if (material2 == null)
                {
                    throw new NullReferenceException();
                }
                material2.EnableKeyword("_IRIDESCENCE_ON");
                ColorProperty colorProperty2 = Properties.iridescenceColor;
                if (colorProperty2 == null)
                {
                    throw new NullReferenceException();
                }
                color1 = this.colorFreeze;
                colorProperty2.SetValue(material2, color1);
                RangeProperty rangeProperty1 = Properties.iridescenceSize;
                if (rangeProperty1 == null)
                {
                    throw new NullReferenceException();
                }
                rangeProperty1.SetValue(material2, real1);
                num2 += 1;
            }
            goto L_180347485;
        }
        MyPlayer myPlayer3 = MyPlayer.Instance;
        if (myPlayer3 == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer3.inventory == null)
        {
            throw new NullReferenceException();
        }
        PlayerStatusEffects playerStatusEffects2 = myPlayer3.inventory.statusEffects;
        if (playerStatusEffects2 == null)
        {
            throw new NullReferenceException();
        }
        if (playerStatusEffects2.HasStatusEffect(EStatusEffect.Slow))
        {
            if (this.activeMaterials == null)
            {
                throw new NullReferenceException();
            }
            int num3 = 0;
            Material[] materialArray3 = this.activeMaterials;
            float real2 = 0.18f;
            while (!(num3 >= materialArray3.Length))
            {
                if (unchecked((uint)(num3)) >= unchecked((uint)(materialArray3.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                Material material3 = materialArray3[unchecked((long)(int)(num3))];
                RuntimeHelpers.RunClassConstructor(typeof(Properties).TypeHandle);
                EnumProperty<Iridescence> enumProperty12 = Properties.iridescence;
                if (enumProperty12 == null)
                {
                    throw new NullReferenceException();
                }
                enumProperty12.SetValue(material3, Iridescence.On);
                if (material3 == null)
                {
                    throw new NullReferenceException();
                }
                material3.EnableKeyword("_MK_IRIDESCENCE_DEFAULT");
                ColorProperty colorProperty3 = Properties.iridescenceColor;
                if (colorProperty3 == null)
                {
                    throw new NullReferenceException();
                }
                color1 = this.colorMud;
                colorProperty3.SetValue(material3, color1);
                RangeProperty rangeProperty2 = Properties.iridescenceSize;
                if (rangeProperty2 == null)
                {
                    throw new NullReferenceException();
                }
                rangeProperty2.SetValue(material3, real2);
                num3 += 1;
            }
            goto L_180347485;
        }
        MyPlayer myPlayer4 = MyPlayer.Instance;
        if (myPlayer4 == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer4.inventory == null)
        {
            throw new NullReferenceException();
        }
        PlayerStatusEffects playerStatusEffects3 = myPlayer4.inventory.statusEffects;
        if (playerStatusEffects3 == null)
        {
            throw new NullReferenceException();
        }
        if (playerStatusEffects3.HasStatusEffect(EStatusEffect.Bleed))
        {
            if (this.activeMaterials == null)
            {
                throw new NullReferenceException();
            }
            int num4 = 0;
            Material[] materialArray4 = this.activeMaterials;
            float real3 = 0.18f;
            while (!(num4 >= materialArray4.Length))
            {
                if (unchecked((uint)(num4)) >= unchecked((uint)(materialArray4.Length)))
                {
                    throw new IndexOutOfRangeException();
                }
                Material material4 = materialArray4[unchecked((long)(int)(num4))];
                RuntimeHelpers.RunClassConstructor(typeof(Properties).TypeHandle);
                EnumProperty<Iridescence> enumProperty13 = Properties.iridescence;
                if (enumProperty13 == null)
                {
                    throw new NullReferenceException();
                }
                enumProperty13.SetValue(material4, Iridescence.On);
                if (material4 == null)
                {
                    throw new NullReferenceException();
                }
                material4.EnableKeyword("_MK_IRIDESCENCE_DEFAULT");
                ColorProperty colorProperty4 = Properties.iridescenceColor;
                if (colorProperty4 == null)
                {
                    throw new NullReferenceException();
                }
                color1 = Color.red;
                colorProperty4.SetValue(material4, color1);
                RangeProperty rangeProperty3 = Properties.iridescenceSize;
                if (rangeProperty3 == null)
                {
                    throw new NullReferenceException();
                }
                rangeProperty3.SetValue(material4, real3);
                num4 += 1;
            }
            goto L_180347485;
        }
        MyPlayer myPlayer5 = MyPlayer.Instance;
        if (myPlayer5 == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer5.inventory == null)
        {
            throw new NullReferenceException();
        }
        PlayerStatusEffects playerStatusEffects4 = myPlayer5.inventory.statusEffects;
        if (playerStatusEffects4 == null)
        {
            throw new NullReferenceException();
        }
        if (!(playerStatusEffects4.HasStatusEffect(EStatusEffect.Poison)))
        {
            MyPlayer myPlayer6 = MyPlayer.Instance;
            if (myPlayer6 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer6.inventory == null)
            {
                throw new NullReferenceException();
            }
            PlayerStatusEffects playerStatusEffects5 = myPlayer6.inventory.statusEffects;
            if (playerStatusEffects5 == null)
            {
                throw new NullReferenceException();
            }
            if (!(playerStatusEffects5.HasStatusEffect(EStatusEffect.BossPoison)))
            {
                if (this.activeMaterials == null)
                {
                    throw new NullReferenceException();
                }
                int num5 = 0;
                Material[] materialArray5 = this.activeMaterials;
                while (!(num5 >= materialArray5.Length))
                {
                    if (unchecked((uint)(num5)) >= unchecked((uint)(materialArray5.Length)))
                    {
                        throw new IndexOutOfRangeException();
                    }
                    Material material5 = materialArray5[unchecked((long)(int)(num5))];
                    RuntimeHelpers.RunClassConstructor(typeof(Properties).TypeHandle);
                    ColorProperty colorProperty5 = Properties.iridescenceColor;
                    if (colorProperty5 == null)
                    {
                        throw new NullReferenceException();
                    }
                    color1 = this.colorNothing;
                    colorProperty5.SetValue(material5, color1);
                    if (material5 == null)
                    {
                        throw new NullReferenceException();
                    }
                    material5.EnableKeyword("_MK_IRIDESCENCE_DEFAULT");
                    num5 += 1;
                }
                goto L_180347485;
            }
        }
        if (this.activeMaterials == null)
        {
            throw new NullReferenceException();
        }
        int num6 = 0;
        Material[] materialArray6 = this.activeMaterials;
        float real4 = 0.5f;
        while (!(num6 >= materialArray6.Length))
        {
            if (unchecked((uint)(num6)) >= unchecked((uint)(materialArray6.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            Material material6 = materialArray6[unchecked((long)(int)(num6))];
            RuntimeHelpers.RunClassConstructor(typeof(Properties).TypeHandle);
            EnumProperty<Iridescence> enumProperty14 = Properties.iridescence;
            if (enumProperty14 == null)
            {
                throw new NullReferenceException();
            }
            enumProperty14.SetValue(material6, Iridescence.On);
            if (material6 == null)
            {
                throw new NullReferenceException();
            }
            material6.EnableKeyword("_MK_IRIDESCENCE_DEFAULT");
            ColorProperty colorProperty6 = Properties.iridescenceColor;
            if (colorProperty6 == null)
            {
                throw new NullReferenceException();
            }
            color1 = this.poisonColor;
            colorProperty6.SetValue(material6, color1);
            RangeProperty rangeProperty4 = Properties.iridescenceSize;
            if (rangeProperty4 == null)
            {
                throw new NullReferenceException();
            }
            rangeProperty4.SetValue(material6, real4);
            num6 += 1;
        }
        goto L_180347485;
        L_1803474ac:
        L_1803474a4:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x348490 VA: 0x180348490
    public void SetOutlineColor(Color color)
    {
        if (this.activeMaterials != null)
        {
            goto L_180348567;
        }
        Material[] materialArray1 = this.activeMaterials;
        L_180348566:
        throw new NullReferenceException();
        L_180348567:
        int num1 = 0;
        Color color1 = color;
        Material[] materialArray2 = this.activeMaterials;
        while (!(num1 >= materialArray2.Length))
        {
            if (unchecked((uint)(num1)) >= unchecked((uint)(materialArray2.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            Material material1 = materialArray2[unchecked((long)(int)(num1))];
            RuntimeHelpers.RunClassConstructor(typeof(Properties).TypeHandle);
            ColorProperty colorProperty1 = Properties.outlineColor;
            if (colorProperty1 == null)
            {
                throw new NullReferenceException();
            }
            colorProperty1.SetValue(material1, color1);
            num1 += 1;
        }
        return;
        L_180348560:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x348630 VA: 0x180348630
    public void SetRim(Color color, float size)
    {
        if (this.activeMaterials != null)
        {
            goto L_180348780;
        }
        Material[] materialArray1 = this.activeMaterials;
        L_18034877f:
        throw new NullReferenceException();
        L_180348780:
        int num1 = 0;
        Color color1 = color;
        Material[] materialArray2 = this.activeMaterials;
        while (!(num1 >= materialArray2.Length))
        {
            if (unchecked((uint)(num1)) >= unchecked((uint)(materialArray2.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            Material material1 = materialArray2[unchecked((long)(int)(num1))];
            RuntimeHelpers.RunClassConstructor(typeof(Properties).TypeHandle);
            if (Properties.rim == null)
            {
                throw new NullReferenceException();
            }
            Properties.rim.SetValue(material1, Rim.Default);
            ColorProperty colorProperty1 = Properties.rimColor;
            if (colorProperty1 == null)
            {
                throw new NullReferenceException();
            }
            colorProperty1.SetValue(material1, color1);
            RangeProperty rangeProperty1 = Properties.rimSize;
            if (rangeProperty1 == null)
            {
                throw new NullReferenceException();
            }
            rangeProperty1.SetValue(material1, size);
            num1 += 1;
        }
        return;
        L_180348779:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x348570 VA: 0x180348570
    public void SetRimOff()
    {
        if (this.activeMaterials != null)
        {
            goto L_180348627;
        }
        Material[] materialArray1 = this.activeMaterials;
        L_180348626:
        throw new NullReferenceException();
        L_180348627:
        int num1 = 0;
        Material[] materialArray2 = this.activeMaterials;
        while (!(num1 >= materialArray2.Length))
        {
            if (unchecked((uint)(num1)) >= unchecked((uint)(materialArray2.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            Material material1 = materialArray2[unchecked((long)(int)(num1))];
            RuntimeHelpers.RunClassConstructor(typeof(Properties).TypeHandle);
            if (Properties.rim == null)
            {
                throw new NullReferenceException();
            }
            Properties.rim.SetValue(material1, Rim.Off);
            num1 += 1;
        }
        return;
        L_180348620:
        throw new IndexOutOfRangeException();
    }
    // RVA: 0x34A230 VA: 0x18034A230
    public PlayerRenderer() : base()
    {
        this.rotationSpeed = 15.0f;
        this.movingToIdleTimeout = 0.1f;
        List<Renderer> list11 = new List<Renderer>();
        this.subRenderers = list11;
        RuntimeHelpers.RunClassConstructor(typeof(MyColorUtility).TypeHandle);
        Color color1 = (Color)(global::Assets.Scripts.Utility.MyColorUtility.GetHexToColor("#808080"));
        this.smoothingMultiplier = 1.0f;
        float real1 = color1.r;
        float real2 = color1.r;
        float real3 = color1.g;
        float real4 = color1.g;
        this.colorNothing.r = default;
        this.colorNothing.g = default;
        this.defaultGoochDarkColor = color1;
        float real5 = color1.b;
        float real6 = color1.b;
        float real7 = color1.a;
        float real8 = color1.a;
        this.colorNothing.b = default;
        this.colorNothing.a = default;
        {} return;
    }

    public sealed partial class __c__DisplayClass32_0
    {
        public ECharacter character; // 0x10
        // RVA: 0x34A570 VA: 0x18034A570
        public __c__DisplayClass32_0() : base()
        {
        }
        // RVA: 0x34A550 VA: 0x18034A550
        public bool _SetHat_b__0(HatOrientation x)
        {
            if (x == null)
            {
                throw new NullReferenceException();
            }
            return unchecked((int)(x.character)) == unchecked((int)(this.character));
        }
    }
}
