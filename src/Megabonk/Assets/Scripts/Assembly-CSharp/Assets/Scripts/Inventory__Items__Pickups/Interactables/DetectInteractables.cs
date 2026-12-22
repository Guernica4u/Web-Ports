using System.Collections.Generic;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.InGame.Rewards;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5693

using Assets.Scripts.Actors.Player;
using Assets.Scripts.UI.InGame.Levelup;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.Inventory__Items__Pickups.Interactables
{

    public partial class DetectInteractables : MonoBehaviour
    {
        [global::System.NonSerialized] public float interactableRange; // 0x20
        public LayerMask whatIsInteractable; // 0x24
        [global::System.NonSerialized] public BaseInteractable currentInteractable; // 0x28
        public TextMeshProUGUI t_interact; // 0x30
        public Transform uiParent; // 0x38
        public MyGlyphDisplay glyphContainer; // 0x40
        [global::System.NonSerialized] public string tagInteractable; // 0x48
        public static Action<BaseInteractable, bool> A_Interacted; // static @0x0
        [global::System.NonSerialized] public float animationTime; // 0x50
        [global::System.NonSerialized] public float animateOverTime; // 0x54
        [global::System.NonSerialized] public Vector3 fromScale; // 0x58
        [global::System.NonSerialized] public Vector3 toScale; // 0x64
        // RVA: 0x451A60 VA: 0x180451A60
        public void Awake()
        {
            if (this.uiParent == null)
            {
                Transform transform1 = this.uiParent;
            }
            else
            {
                Transform transform2 = this.uiParent.transform;
                if (transform2 != null)
                {
                    Transform transform3 = (Transform)(((Transform)(object)(transform2)).parent);
                    if (transform3 != null)
                    {
                        global::WebPort.Raw.SetParent(transform3, null); return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x451B40 VA: 0x180451B40
        public void FixedUpdate()
        {
            Collider[] colliders = Physics.OverlapSphere(this.transform.position, this.interactableRange, (int)this.whatIsInteractable);
            if (this.currentInteractable != null && !this.currentInteractable.CompareTag(this.tagInteractable))
            {
                this.StopHovering();
            }
            GameObject best = null;
            float bestDist = float.MaxValue;
            for (int i = 0; i < colliders.Length; i++)
            {
                Collider collider = colliders[i];
                if (!collider.gameObject.CompareTag(this.tagInteractable)) continue;
                Vector3 closest = collider.ClosestPoint(this.transform.position);
                float dist = Vector3.Distance(this.transform.position, closest);
                if (bestDist > dist)
                {
                    BaseInteractable candidate = collider.gameObject.GetComponent<BaseInteractable>();
                    if (candidate != null && candidate.CanInteract())
                    {
                        best = collider.gameObject;
                        bestDist = dist;
                    }
                }
            }
            if (this.currentInteractable != null && best != this.currentInteractable.gameObject)
            {
                this.StopHovering();
            }
            if (best != null)
            {
                if (this.currentInteractable != null && this.currentInteractable.gameObject == best) return;
                this.currentInteractable = best.GetComponent<BaseInteractable>();
                this.currentInteractable.StartHover(this);
                this.animationTime = 0f;
                this.RefreshGlyphContainer();
                this.uiParent.gameObject.SetActive(true);
                this.uiParent.transform.localScale = Vector3.zero;
                this.fromScale = this.uiParent.transform.localScale;
                this.toScale = Vector3.one;
                return;
            }
            this.currentInteractable = null;
        }
        // RVA: 0x452500 VA: 0x180452500
        public void TryInteract()
        {
            unsafe
            {
                if (UiManager.Instance == null)
                {
                    var obj3 = UiManager.Instance;
                }
                else
                {
                    EncounterWindows encounterWindows1 = UiManager.Instance.encounterWindows;
                    if (encounterWindows1 != null)
                    {
                        if (UiManager.Instance.encounterWindows.__field_encounterInProgress)
                        {
                            return;
                        }
                        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                        MyPlayer myPlayer1 = MyPlayer.Instance;
                        if (myPlayer1 != null)
                        {
                            if (MyPlayer.Instance.isTeleporting)
                            {
                                return;
                            }
                            BaseInteractable baseInteractable1 = this.currentInteractable;
                            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                            if (baseInteractable1 == null)
                            {
                                return;
                            }
                            BaseInteractable baseInteractable2 = this.currentInteractable;
                            if (baseInteractable2 != null)
                            {
                                bool flag2 = baseInteractable2.Interact();
                                BaseInteractable baseInteractable3 = this.currentInteractable;
                                if (baseInteractable3 == null)
                                {
                                    this.StopHovering();
                                }
                                Action<BaseInteractable, bool> action21 = DetectInteractables.A_Interacted;
                                if (action21 != null)
                                {
                                    action21.Invoke(this.currentInteractable, flag2);
                                }
                                return;
                            }
                        }
                    }
                }
                throw new NullReferenceException();
            }
        }
        // RVA: 0x451AA0 VA: 0x180451AA0
        public bool CanInteract()
        {
            if (UiManager.Instance == null)
            {
                var obj1 = UiManager.Instance;
            }
            else
            {
                EncounterWindows encounterWindows1 = UiManager.Instance.encounterWindows;
                if (encounterWindows1 != null)
                {
                    if (UiManager.Instance.encounterWindows.__field_encounterInProgress)
                    {
                        return false;
                    }
                    RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                    MyPlayer myPlayer1 = MyPlayer.Instance;
                    if (myPlayer1 != null)
                    {
                        if (MyPlayer.Instance.isTeleporting)
                        {
                            return false;
                        }
                        return true;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x4526A0 VA: 0x1804526A0
        public void Update()
        {
            if (this.animateOverTime > this.animationTime)
            {
                this.animationTime = Mathf.Clamp(this.animationTime + MyTime.deltaTime, 0f, this.animateOverTime);
                if (this.animationTime >= this.animateOverTime && this.currentInteractable == null)
                {
                    this.uiParent.gameObject.SetActive(false);
                    return;
                }
            }
            if (this.uiParent == null) return;
            if (this.currentInteractable == null)
            {
                float k = Mathf.Clamp01(Easing.InOutCirc(this.animationTime / this.animateOverTime));
                this.uiParent.transform.localScale = new Vector3(
                    (this.toScale.x - this.fromScale.x) * k + this.fromScale.x,
                    (this.toScale.y - this.fromScale.y) * k + this.fromScale.y,
                    (this.toScale.z - this.fromScale.z) * k + this.fromScale.z);
                return;
            }
            BaseInteractable ci = this.currentInteractable;
            if (ci != null)
            {
                this.uiParent.transform.position = ci.transform.position + ci.textOffsetCalculated + new Vector3(0f, 3f, 0f);
                float k = Mathf.Clamp01(Easing.InOutCirc(this.animationTime / this.animateOverTime));
                this.uiParent.transform.localScale = new Vector3(
                    (this.toScale.x - this.fromScale.x) * k + this.fromScale.x,
                    (this.toScale.y - this.fromScale.y) * k + this.fromScale.y,
                    (this.toScale.z - this.fromScale.z) * k + this.fromScale.z);
            }
        }
        // RVA: 0x452200 VA: 0x180452200
        public void StartHovering(GameObject newObject)
        {
            if (newObject != null)
            {
                BaseInteractable baseInteractable1 = newObject.GetComponent<BaseInteractable>();
                this.currentInteractable = baseInteractable1;
                BaseInteractable baseInteractable2 = this.currentInteractable;
                if (baseInteractable2 != null)
                {
                    object obj5;
                    baseInteractable2.StartHover(this);
                    this.animationTime = 0.0f;
                    this.RefreshGlyphContainer();
                    if (this.uiParent == null)
                    {
                        obj5 = this.uiParent;
                    }
                    else
                    {
                        GameObject gameObject1 = this.uiParent.gameObject;
                        if (gameObject1 != null)
                        {
                            gameObject1.SetActive(true);
                            if (this.uiParent == null)
                            {
                                obj5 = this.uiParent;
                            }
                            else
                            {
                                Transform transform1 = this.uiParent.transform;
                                if (transform1 != null)
                                {
                                    Vector3 vector31 = Vector3.zero;
                                    float real1 = vector31.z;
                                    float real2 = Vector3.zero.x;
                                    float real3 = Vector3.zero.y;
                                    Vector3 vector32 = Vector3.zero;
                                    transform1.localScale = new Vector3 { x = real2, y = real3, z = real1 };
                                    if (this.uiParent == null)
                                    {
                                        obj5 = this.uiParent;
                                    }
                                    else
                                    {
                                        Transform transform2 = this.uiParent.transform;
                                        if (transform2 != null)
                                        {
                                            Vector3 vector33 = transform2.localScale;
                                            float real4 = vector33.x;
                                            float real5 = vector33.x;
                                            float real6 = vector33.y;
                                            float real7 = vector33.y;
                                            this.fromScale.x = real5;
                                            this.fromScale.y = real7;
                                            float real8 = vector33.z;
                                            this.fromScale.z = real8;
                                            this.toScale.x = Vector3.one.x;
                                            this.toScale.y = Vector3.one.y;
                                            float real9 = Vector3.one.z;
                                            this.toScale.z = real9;
                                            return;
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
        // RVA: 0x452100 VA: 0x180452100
        public void RefreshCurrentInteractable()
        {
            BaseInteractable baseInteractable1 = this.currentInteractable;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(baseInteractable1 == null))
            {
                this.RefreshGlyphContainer();
            }
        }
        // RVA: 0x4523A0 VA: 0x1804523A0
        public void StopHovering()
        {
            Transform transform1 = this.uiParent;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (transform1 == null)
            {
                return;
            }
            if (this.uiParent != null)
            {
                goto L_1804524fa;
            }
            var obj4 = this.uiParent;
            L_1804524f9:
            throw new NullReferenceException();
            L_1804524fa:
            GameObject gameObject1 = this.uiParent.gameObject;
            if (gameObject1 == null)
            {
                return;
            }
            if (this.uiParent == null)
            {
                throw new NullReferenceException();
            }
            Transform transform2 = this.uiParent.transform;
            if (transform2 == null)
            {
                throw new NullReferenceException();
            }
            Vector3 vector31 = transform2.localScale;
            float real1 = vector31.x;
            float real2 = vector31.x;
            float real3 = vector31.y;
            float real4 = vector31.y;
            this.fromScale.x = real2;
            this.fromScale.y = real4;
            float real5 = vector31.z;
            this.fromScale.z = real5;
            this.toScale.x = Vector3.zero.x;
            this.toScale.y = Vector3.zero.y;
            float real6 = Vector3.zero.z;
            Vector3 vector32 = Vector3.zero;
            this.toScale.z = real6;
            BaseInteractable baseInteractable1 = this.currentInteractable;
            if (baseInteractable1 != null)
            {
                BaseInteractable baseInteractable2 = this.currentInteractable;
                if (baseInteractable2 == null)
                {
                    throw new NullReferenceException();
                }
                baseInteractable2.StopHover();
            }
            this.animationTime = 0.0f;
        }
        // RVA: 0x4520F0 VA: 0x1804520F0
        public void InteractableDestroyed()
        {
            this.StopHovering(); return;
        }
        // RVA: 0x452170 VA: 0x180452170
        public void RefreshGlyphContainer()
        {
            if (this.glyphContainer == null)
            {
                var obj1 = this.glyphContainer;
            }
            else
            {
                this.glyphContainer.SetAction("Interact");
                BaseInteractable baseInteractable1 = this.currentInteractable;
                if (baseInteractable1 != null)
                {
                    TextMeshProUGUI textMeshProUgui1 = this.t_interact;
                    string text1 = baseInteractable1.GetInteractString();
                    if (textMeshProUgui1 != null)
                    {
                        textMeshProUgui1.text = text1;
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x452970 VA: 0x180452970
        public DetectInteractables() : base()
        {
            this.interactableRange = 5.0f;
            this.tagInteractable = "Interactable";
            this.animateOverTime = 0.3f;
            {} return;
        }
    }
}
