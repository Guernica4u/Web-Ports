using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Inventory__Items__Pickups.Pickups;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4794

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class Pickup : MonoBehaviour
{
    public LinkedListNode<Pickup> linkedListNode; // 0x20
    public EPickup ePickup; // 0x28
    [global::System.NonSerialized] public int value; // 0x2c
    [global::System.NonSerialized] public bool pickedUp; // 0x30
    [global::System.NonSerialized] public Transform target; // 0x38
    [global::System.NonSerialized] public float speed; // 0x40
    public Collider collider; // 0x48
    public Action<int> A_ValueUpdated; // 0x50
    public static Action<Pickup> A_PickupTriggered; // static @0x0
    [global::System.NonSerialized] public Vector3 startPosition; // 0x58
    [global::System.NonSerialized] public float readyForPickupTime; // 0x64
    [global::System.NonSerialized] public bool ignoreMagnetMultiplier; // 0x68
    public float floatOffset; // 0x6c
    public float floatSpeed; // 0x70
    [global::System.NonSerialized] public float floatRandomOffset; // 0x74
    public float floatRotationSpeed; // 0x78
    public bool animateRotation; // 0x7c
    public bool animatePosition; // 0x7d
    // RVA: 0x4D71B0 VA: 0x1804D71B0
    public void OnEnable()
    {
        unsafe
        {
            int num1 = this.value;
            this.value = num1;
            if (this.A_ValueUpdated == null)
            {
                Action<int> action11 = this.A_ValueUpdated;
            }
            else
            {
                this.A_ValueUpdated.Invoke(num1);
            }
            this.pickedUp = false;
            this.target = null;
            this.speed = 0.0f;
            Transform transform1 = this.transform;
            if (transform1 != null)
            {
                Vector3 vector31 = transform1.position;
                float real1 = vector31.x;
                float real2 = vector31.x;
                float real3 = vector31.y;
                float real4 = vector31.y;
                this.startPosition.x = real2;
                this.startPosition.y = real4;
                float real5 = vector31.z;
                this.startPosition.z = real5;
                if (this.collider == null)
                {
                    Collider collider1 = this.collider;
                }
                else
                {
                    this.collider.enabled = true; return;
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x4D7400 VA: 0x1804D7400
    public void Set(Vector3 pos, int value, float pickupDelay)
    {
        unsafe
        {
            this.value = value;
            if (this.A_ValueUpdated == null)
            {
                Action<int> action11 = this.A_ValueUpdated;
            }
            else
            {
                this.A_ValueUpdated.Invoke(value);
            }
            Transform transform1 = this.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            float real1 = pos.z;
            var obj10 = pos.x;
            float real2 = pos.x;
            float real3 = pos.y;
            float real4 = pos.x;
            float real5 = pos.y;
            transform1.position = new Vector3 { x = real2, y = real3, z = real1 };
            float real6 = pos.x;
            float real7 = pos.y;
            this.startPosition.x = real6;
            this.startPosition.y = real7;
            float real8 = pos.z;
            this.startPosition.z = real8;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            this.readyForPickupTime = pickupDelay + MyTime.time;
            this.ignoreMagnetMultiplier = this.ePickup == EPickup.Xp ? false : this.ePickup == EPickup.Gold ? false : true;
            return;
        }
    }
    // RVA: 0x4D7000 VA: 0x1804D7000
    public void Awake()
    {
        float real1 = UnityEngine.Random.Range(0f, 100.0f);
        this.floatRandomOffset = real1;
    }
    // RVA: 0x4D6BF0 VA: 0x1804D6BF0
    public void AddValue(int addValue)
    {
        this.value += addValue;
        this.A_ValueUpdated?.Invoke(this.value);
    }
    // RVA: 0x4D6C10 VA: 0x1804D6C10
    public void AddValue(Pickup other)
    {
        this.value += other.value;
        this.A_ValueUpdated?.Invoke(this.value);
    }
    // RVA: 0x4D73E0 VA: 0x1804D73E0
    public void SetValue(int v)
    {
        unsafe
        {
            this.value = v;
            if (this.A_ValueUpdated == null)
            {
                return;
            }
            this.A_ValueUpdated.Invoke(v);
            return;
        }
    }
    // RVA: 0x4D7240 VA: 0x1804D7240
    public void OnTriggerStay(Collider other)
    {
        if (!(this.CanPickup()))
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        if ((this.readyForPickupTime > MyTime.time) == true)
        {
            float real1 = this.readyForPickupTime;
            return;
        }
        if (other != null)
        {
            goto L_1804d73ce;
        }
        float real2 = this.readyForPickupTime;
        L_1804d73cd:
        throw new NullReferenceException();
        L_1804d73ce:
        GameObject gameObject1 = other.gameObject;
        if (gameObject1 == null)
        {
            throw new NullReferenceException();
        }
        if (gameObject1.CompareTag("Player"))
        {
            goto L_1804d73d0;
        }
        L_1804d73b2:
        return;
        L_1804d73d0:
        if (this.ignoreMagnetMultiplier)
        {
            Transform transform1 = other.transform;
            if (transform1 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector31 = transform1.position;
            float real3 = vector31.y;
            float real4 = vector31.x;
            float real5 = vector31.z;
            Transform transform2 = this.transform;
            if (transform2 == null)
            {
                throw new NullReferenceException();
            }
            vector31 = transform2.position;
            float real6 = (real4 - vector31.x) * (real4 - vector31.x);
            float real7 = (real5 - vector31.z) * (real5 - vector31.z);
            float real8 = (real3 - vector31.y) * (real3 - vector31.y) + real6 + real7;
            if (((16.0f) >= (real8)) == false)
            {
                float real9 = vector31.z;
                float real10 = vector31.y;
                float real11 = vector31.x;
                goto L_1804d73b2;
            }
            float real12 = vector31.z;
            float real13 = vector31.y;
            float real14 = vector31.x;
        }
        Transform transform3 = other.transform;
        this.StartFollowingPlayer(transform3);
        goto L_1804d73b2;
    }
    // RVA: 0x4D7680 VA: 0x1804D7680
    public void StartFollowingPlayer(Transform target)
    {
        float real1;
        object obj5;
        this.target = target;
        this.pickedUp = true;
        if (this.ePickup != EPickup.Xp)
        {
            real1 = 1.0f;
            this.speed = real1 * -20.0f;
            if (this.collider == null)
            {
                obj5 = this.collider;
            }
            else
            {
                this.collider.enabled = false; return;
            }
        }
        else
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 != null)
            {
                object obj7;
                if (myPlayer1.inventory == null)
                {
                    obj7 = myPlayer1.inventory;
                }
                else
                {
                    ItemInventory itemInventory1 = myPlayer1.inventory.itemInventory;
                    if (itemInventory1 == null)
                    {
                        obj7 = myPlayer1.inventory;
                    }
                    else if (itemInventory1.items == null)
                    {
                        obj7 = myPlayer1.inventory;
                        obj5 = itemInventory1.items;
                    }
                    else if (!(itemInventory1.items.ContainsKey(((global::Assets.Scripts.Inventory__Items__Pickups.Items.EItem)((int)(31))))))
                    {
                        real1 = 1.0f;
                        this.speed = real1 * -20.0f;
                        if (this.collider == null)
                        {
                            obj5 = this.collider;
                        }
                        else
                        {
                            this.collider.enabled = false; return;
                        }
                    }
                    else
                    {
                        MyPlayer myPlayer2 = MyPlayer.Instance;
                        if (myPlayer2 != null)
                        {
                            if (myPlayer2.inventory == null)
                            {
                                obj7 = myPlayer2.inventory;
                            }
                            else
                            {
                                ItemInventory itemInventory2 = myPlayer2.inventory.itemInventory;
                                if (itemInventory2 == null)
                                {
                                    obj7 = myPlayer2.inventory;
                                }
                                else
                                {
                                    int num1 = itemInventory2.GetAmount(EItem.ShatteredWisdom);
                                    float real2 = (float)(num1) * 3.0f + 1.0f;
                                    real1 = (float)(num1) * 3.0f + 1.0f;
                                    this.speed = real1 * -20.0f;
                                    if (this.collider == null)
                                    {
                                        obj5 = this.collider;
                                    }
                                    else
                                    {
                                        this.collider.enabled = false; return;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4D6C50 VA: 0x1804D6C50
    public void ApplyPickup()
    {
        unsafe
        {
            if (!(unchecked((uint)(unchecked((int)(this.ePickup)))) > 10))
            {
                goto L_1804d6fbb;
            }
            EPickup ePickup1 = this.ePickup;
            L_1804d6de0:
            L_1804d6e2f:
            var obj6 = this.ePickup - 0x3;
            if (!(unchecked((uint)(obj6)) > 6))
            {
                goto L_1804d6fbd;
            }
            EPickup ePickup2 = this.ePickup;
            L_1804d6f47:
            Action<Pickup> action11 = Pickup.A_PickupTriggered;
            if (action11 != null)
            {
                action11.Invoke(this);
            }
            RuntimeHelpers.RunClassConstructor(typeof(PickupManager).TypeHandle);
            if (PickupManager.Instance != null)
            {
                goto L_1804d6fbf;
            }
            var obj10 = PickupManager.Instance;
            L_1804d6fba:
            throw new NullReferenceException();
            L_1804d6fbf:
            PickupManager.Instance.PickupTriggered(this); return;
            goto L_1804d6fbe;
            L_1804d6fbd:
            Type type1 = typeof(EPickup);
            EPickup ePickup3 = this.ePickup;
            string text1 = type1.ToString();
            if (text1 != null)
            {
                string text2 = text1.ToUpper();
                string text3 = string.Concat(text2, "_NAME");
                string text4 = LocalizationUtility.GetLocalizedString("Game_ScoreUi", text3);
                Type type2 = typeof(EPickup);
                string text5 = type2.ToString();
                if (text5 != null)
                {
                    string text6 = text5.ToUpper();
                    string text7 = string.Concat(text6, "_DESC");
                    string text8 = LocalizationUtility.GetLocalizedString("Game_ScoreUi", text7);
                    if (UiManager.Instance == null)
                    {
                        var obj24 = UiManager.Instance;
                    }
                    else
                    {
                        ScoreUi scoreUi1 = UiManager.Instance.scoreUi;
                        if (scoreUi1 != null)
                        {
                            float real1 = 1.0f;
                            scoreUi1.AddScore(text8, text4, true, true, real1);
                            goto L_1804d6f47;
                        }
                    }
                }
            }
            throw new NullReferenceException();
            L_1804d6fbe:
            goto L_1804d6fbc;
            L_1804d6fbb:
            switch (this.ePickup)
            {
                case 0:
                {
                    goto L_1804d6cd5;
                }
                case ((global::Assets.Scripts.Inventory__Items__Pickups.Pickups.EPickup)(1)):
                case ((global::Assets.Scripts.Inventory__Items__Pickups.Pickups.EPickup)(2)):
                case ((global::Assets.Scripts.Inventory__Items__Pickups.Pickups.EPickup)(3)):
                case ((global::Assets.Scripts.Inventory__Items__Pickups.Pickups.EPickup)(4)):
                case ((global::Assets.Scripts.Inventory__Items__Pickups.Pickups.EPickup)(5)):
                case ((global::Assets.Scripts.Inventory__Items__Pickups.Pickups.EPickup)(6)):
                case ((global::Assets.Scripts.Inventory__Items__Pickups.Pickups.EPickup)(7)):
                case ((global::Assets.Scripts.Inventory__Items__Pickups.Pickups.EPickup)(8)):
                {
                    ePickup1 = this.ePickup;
                    goto L_1804d6de0;
                }
                case ((global::Assets.Scripts.Inventory__Items__Pickups.Pickups.EPickup)(9)):
                {
                    goto L_1804d6d33;
                }
                case ((global::Assets.Scripts.Inventory__Items__Pickups.Pickups.EPickup)(10)):
                default:
                {
                    goto L_1804d6d6f;
                }
            }
            L_1804d6fbc:
            L_1804d6cd5:
            if (AudioManager.Instance == null)
            {
                throw new NullReferenceException();
            }
            AudioManager.Instance.PlayXp();
            if (GameManager.Instance == null)
            {
                throw new NullReferenceException();
            }
            PlayerInventory playerInventory1 = GameManager.Instance.GetPlayerInventory();
            if (playerInventory1 == null)
            {
                throw new NullReferenceException();
            }
            int num5 = this.value;
            playerInventory1.AddXp(num5);
            goto L_1804d6e2f;
            L_1804d6d33:
            RuntimeHelpers.RunClassConstructor(typeof(PickupManager).TypeHandle);
            if (PickupManager.Instance == null)
            {
                throw new NullReferenceException();
            }
            PickupManager.Instance.PickupAllXp();
            goto L_1804d6e2f;
            L_1804d6d6f:
            if (AudioManager.Instance == null)
            {
                throw new NullReferenceException();
            }
            AudioManager.Instance.PlaySilver();
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer1.inventory == null)
            {
                throw new NullReferenceException();
            }
            myPlayer1.inventory.AddSilver(1);
            goto L_1804d6e2f;
        }
    }
    // RVA: 0x4D7500 VA: 0x1804D7500
    public void ShowUi(EPickup ePickup)
    {
        if (unchecked((uint)((ePickup - 0x3))) > 6)
        {
            return;
        }
        Type type1 = typeof(EPickup);
        string text1 = (ePickup).ToString();
        if (text1 != null)
        {
            string text2 = text1.ToUpper();
            string text3 = string.Concat(text2, "_NAME");
            string text4 = LocalizationUtility.GetLocalizedString("Game_ScoreUi", text3);
            Type type2 = typeof(EPickup);
            string text5 = (ePickup).ToString();
            if (text5 != null)
            {
                string text6 = text5.ToUpper();
                string text7 = string.Concat(text6, "_DESC");
                string text8 = LocalizationUtility.GetLocalizedString("Game_ScoreUi", text7);
                if (UiManager.Instance == null)
                {
                    var obj15 = UiManager.Instance;
                }
                else
                {
                    ScoreUi scoreUi1 = UiManager.Instance.scoreUi;
                    if (scoreUi1 != null)
                    {
                        float real1 = 1.0f;
                        scoreUi1.AddScore(text8, text4, true, true, real1);
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4D7800 VA: 0x1804D7800
    public void Update()
    {
        if (this.animateRotation)
        {
            float y = (this.transform.eulerAngles.y + Time.deltaTime * this.floatRotationSpeed) * 0.017453292f;
            this.transform.rotation = WebPort.Raw.FromEulerRad(new Vector3(0f, y, 0f));
        }
        if (this.animatePosition)
        {
            float length = this.floatOffset + this.floatOffset;
            float t = (Time.time + this.floatRandomOffset) * this.floatSpeed;
            float wrapped = Mathf.Clamp(t - Mathf.Floor(t / length) * length, 0f, length);
            float offset = this.floatOffset - Mathf.Abs(wrapped - this.floatOffset) - this.floatOffset * 0.5f;
            this.transform.position = this.startPosition + Vector3.up * offset;
        }
        if (!this.pickedUp) return;
        if (this.target != null)
        {
            Vector3 dir = (this.target.position - this.transform.position).normalized;
            this.transform.position += dir * (this.speed * MyTime.deltaTime);
            float maxSpeed;
            float accel;
            if (MyTime.finalSwarmTimer > 10f) { maxSpeed = 150f; accel = 4f; }
            else { maxSpeed = 50f; accel = 2.5f; }
            if (maxSpeed - 1f > this.speed)
            {
                float t = Mathf.Clamp01(accel * MyTime.deltaTime);
                this.speed = (maxSpeed - this.speed) * t + this.speed;
            }
        }
    }
    // RVA: 0x4D70B0 VA: 0x1804D70B0
    public void FixedUpdate()
    {
        if (!(this.pickedUp))
        {
            return;
        }
        float real1 = ((this.speed) > (50.0f)) == false ? 0.25f : 1.0f;
        if (this.target == null)
        {
            Transform transform1 = this.target;
            float real2 = this.speed;
        }
        else
        {
            Vector3 vector31 = this.target.position;
            float real3 = vector31.y;
            float real4 = vector31.x;
            float real5 = vector31.z;
            Transform transform2 = this.transform;
            if (transform2 != null)
            {
                vector31 = transform2.position;
                float real6 = (real4 - vector31.x) * (real4 - vector31.x);
                float real7 = (real5 - vector31.z) * (real5 - vector31.z);
                float real8 = (real3 - vector31.y) * (real3 - vector31.y) + real6 + real7;
                if ((real1 > real8) == false)
                {
                    float real9 = vector31.z;
                    float real10 = vector31.y;
                    float real11 = vector31.x;
                }
                else
                {
                    float real12 = vector31.z;
                    float real13 = vector31.y;
                    float real14 = vector31.x;
                    float real15 = (real3 - vector31.y) * (real3 - vector31.y) + (real4 - vector31.x) * (real4 - vector31.x) + (real5 - vector31.z) * (real5 - vector31.z);
                    float real16 = (real4 - vector31.x) * (real4 - vector31.x);
                    float real17 = (real5 - vector31.z) * (real5 - vector31.z);
                    this.ApplyPickup();
                }
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4D7030 VA: 0x1804D7030 Slot: 4
    public virtual bool CanPickup()
    {
        object obj1;
        if (this.pickedUp)
        {
            return false;
        }
        if (this.ePickup != EPickup.Health)
        {
            return true;
        }
        if (GameManager.Instance == null)
        {
            obj1 = GameManager.Instance;
        }
        else
        {
            PlayerInventory playerInventory1 = GameManager.Instance.GetPlayerInventory();
            if (playerInventory1 != null)
            {
                if (playerInventory1.playerHealth == null)
                {
                    obj1 = playerInventory1.playerHealth;
                }
                else
                {
                    if (!(playerInventory1.playerHealth.CanHeal()))
                    {
                        return false;
                    }
                    return true;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4D71A0 VA: 0x1804D71A0
    public int GetValue()
    {
        return this.value;
    }
    // RVA: 0x4D7C90 VA: 0x1804D7C90
    public Pickup() : base()
    {
        this.value = 1;
        this.floatOffset = 0.4f;
        this.floatSpeed = 0.25f;
        this.floatRotationSpeed = 100.0f;
        {} return;
    }
}
