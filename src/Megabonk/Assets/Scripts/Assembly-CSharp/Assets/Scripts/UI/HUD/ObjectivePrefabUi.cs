using System.Collections;
using System.Linq;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Camera;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Movement;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility.Controllers;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5439

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.UI.HUD
{

    public partial class ObjectivePrefabUi : MonoBehaviour
    {
        public GameObject checkBox; // 0x20
        public GameObject checkMark; // 0x28
        public TextMeshProUGUI t_objective; // 0x30
        public LayoutGroup content; // 0x38
        public TextSizer textSizer; // 0x40
        [global::System.NonSerialized] public EObjective eObjective; // 0x48
        [global::System.NonSerialized] public LocalizedString localizedObjective; // 0x50
        public RawImage overlay; // 0x58
        [global::System.NonSerialized] public float padding; // 0x60
        [global::System.NonSerialized] public int paddingWidth; // 0x64
        [global::System.NonSerialized] public float slideTime; // 0x68
        [global::System.NonSerialized] public float timer; // 0x6c
        [global::System.NonSerialized] public bool completed; // 0x70
        [global::System.NonSerialized] public Color completedColor; // 0x74
        // RVA: 0x3E6430 VA: 0x1803E6430
        public void Awake()
        {
            Action<EItem> action11 = ItemInventory.A_ItemAdded;
            Action<EItem> action12 = new Action<EItem>(this.OnItemAdded);
            Delegate delegate1 = Delegate.Combine(action11, action12);
            if (delegate1 != null)
            {
                Action<EItem> action13 = delegate1 as Action<EItem>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                ItemInventory.A_ItemAdded = action13;
                Action<EItem> action14 = delegate1 as Action<EItem>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ItemInventory.A_ItemAdded = null;
            }
        }
        // RVA: 0x3E6640 VA: 0x1803E6640
        public void OnDestroy()
        {
            Action<EItem> action11 = ItemInventory.A_ItemAdded;
            Action<EItem> action12 = new Action<EItem>(this.OnItemAdded);
            Delegate delegate1 = Delegate.Remove(action11, action12);
            if (delegate1 != null)
            {
                Action<EItem> action13 = delegate1 as Action<EItem>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                ItemInventory.A_ItemAdded = action13;
                Action<EItem> action14 = delegate1 as Action<EItem>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ItemInventory.A_ItemAdded = null;
            }
        }
        // RVA: 0x3E6770 VA: 0x1803E6770
        public void OnItemAdded(EItem eItem)
        {
            if (this.eObjective != EObjective.CryptKeys)
            {
                return;
            }
            if (eItem != EItem.CryptKey)
            {
                return;
            }
            this.RefreshText(); return;
        }
        // RVA: 0x3E6A50 VA: 0x1803E6A50
        public void RefreshText()
        {
            if (this.eObjective == EObjective.Generic)
            {
                this.t_objective.text = this.localizedObjective.GetLocalizedString();
            }
            else if (this.eObjective == EObjective.CryptKeys)
            {
                Dictionary<string, string> args = new Dictionary<string, string>();
                args.Add("current", MyPlayer.Instance.inventory.itemInventory.GetAmount(EItem.CryptKey).ToString());
                args.Add("target", 4.ToString());
                this.t_objective.text = this.localizedObjective.GetLocalizedString(new object[] { args });
            }
            this.Invoke("PadAndRebuild", 0.5f);
        }
        // RVA: 0x3E6CD0 VA: 0x1803E6CD0
        public void Set(LocalizedString localizedObjective, bool showCheckmark, EObjective eObjective = (EObjective)0)
        {
            this.eObjective = eObjective;
            GameObject gameObject1 = this.gameObject;
            if (gameObject1 != null)
            {
                gameObject1.SetActive(true);
                if (this.checkBox == null)
                {
                    GameObject gameObject2 = this.checkBox;
                }
                else
                {
                    this.checkBox.SetActive(showCheckmark);
                    this.localizedObjective = localizedObjective;
                    this.RefreshText(); return;
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3E6D50 VA: 0x1803E6D50
        public void Update()
        {
            if (this.timer >= 1f)
            {
                if (this.content.padding.left != 0) this.content.padding.left = 0;
                return;
            }
            if (!this.completed)
            {
                this.timer = Mathf.Clamp01(this.timer + MyTime.deltaTime / this.slideTime);
                this.content.padding.left = (int)((0f - (float)this.paddingWidth) * Mathf.Clamp01(Easing.OutCubic(this.timer)) + (float)this.paddingWidth);
                float num = Mathf.Clamp(this.timer * 4f - Mathf.Floor(this.timer * 4f / 1.9f) * 1.9f, 0f, 1.9f);
                float c = 0.95f - Mathf.Abs(num - 0.95f);
                this.overlay.color = new Color(c, c, c, 1f);
                this.content.transform.localScale = Vector3.Lerp(Vector3.one * 1.5f, Vector3.one, Mathf.Clamp01(Easing.OutCirc(this.timer)));
                this.content.SetLayoutHorizontal();
                this.content.SetLayoutVertical();
                if (this.timer < 1f) return;
                this.overlay.color = Color.black;
                this.content.transform.localScale = Vector3.one;
                this.content.padding.left = 0;
                return;
            }
            this.timer = Mathf.Clamp01(this.timer + MyTime.deltaTime * 2f);
            float t = Mathf.Clamp01(Easing.InQuad(this.timer));
            this.overlay.color = new Color(
                this.completedColor.r * t,
                (this.completedColor.g - 1f) * t + 1f,
                this.completedColor.b * t,
                (this.completedColor.a - 1f) * t + 1f);
            this.content.transform.localScale = Vector3.Lerp(Vector3.one * 1.5f, Vector3.one, Mathf.Clamp01(Easing.OutCirc(this.timer)));
        }
        // RVA: 0x3E6790 VA: 0x1803E6790
        public void PadAndRebuild()
        {
            this.Rebuild();
            Canvas.ForceUpdateCanvases();
            LayoutGroup layoutGroup1 = this.content;
            if (layoutGroup1 != null)
            {
                RectTransform rectTransform1 = (((Component)layoutGroup1)).GetComponent<RectTransform>();
                if (rectTransform1 != null)
                {
                    float real3;
                    float real4;
                    float real5;
                    float real6;
                    object obj4;
                    Rect rect1 = rectTransform1.rect;
                    float real1 = (-(this.padding + this.padding + rect1.width));
                    float real2 = (-(this.padding + this.padding + rect1.width));
                    int num1 = (real2 >= -2147483648f && real2 < 2147483648f ? unchecked((int)real2) : int.MinValue);
                    this.paddingWidth = num1;
                    if (this.content == null)
                    {
                        real3 = rect1.height;
                        real4 = rect1.width;
                        real5 = rect1.yMin;
                        real6 = rect1.xMin;
                        obj4 = this.content;
                    }
                    else if (this.content.padding == null)
                    {
                        real3 = rect1.height;
                        real4 = rect1.width;
                        real5 = rect1.yMin;
                        real6 = rect1.xMin;
                        obj4 = this.content.padding;
                    }
                    else
                    {
                        this.content.padding.left = num1; return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3E6840 VA: 0x1803E6840
        public void Rebuild()
        {
            this.textSizer.Refresh();
            this.textSizer.Recalculate();
            LayoutRebuilder.ForceRebuildLayoutImmediate(this.textSizer.transform as RectTransform);
            // The element type was lost in the decompile; the two virtual calls are the
            // layout-input pair that only LayoutGroup exposes.
            LayoutGroup[] layoutGroups = this.transform.GetComponentsInChildren<LayoutGroup>();
            for (int i = layoutGroups.Length - 1; i >= 0; i--)
            {
                layoutGroups[i].CalculateLayoutInputHorizontal();
                layoutGroups[i].CalculateLayoutInputVertical();
                LayoutRebuilder.ForceRebuildLayoutImmediate(layoutGroups[i].transform as RectTransform);
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate(this.GetComponent<RectTransform>());
        }
        // RVA: 0x3E6560 VA: 0x1803E6560
        public void Complete()
        {
            object obj1;
            if (this.checkMark == null)
            {
                obj1 = this.checkMark;
            }
            else
            {
                this.checkMark.SetActive(true);
                if (this.overlay == null)
                {
                    obj1 = this.overlay;
                }
                else
                {
                    Color color1 = Color.green;
                    this.overlay.color = color1;
                    this.timer = 0.0f;
                    if (this.content == null)
                    {
                        obj1 = this.content;
                    }
                    else if (this.content.padding == null)
                    {
                        obj1 = this.content.padding;
                    }
                    else
                    {
                        this.content.padding.left = 0;
                        this.completed = true;
                        RectTransform rectTransform1 = this.GetComponent<RectTransform>();
                        RuntimeHelpers.RunClassConstructor(typeof(LayoutRebuilder).TypeHandle);
                        LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform1); return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3E73F0 VA: 0x1803E73F0
        public ObjectivePrefabUi() : base()
        {
            unsafe
            {
                this.padding = 20.0f;
                this.slideTime = 1.0f;
                { this.completedColor.g = 0.19999999f; this.completedColor.b = default; }
                this.completedColor.r = 0.0f;
                this.completedColor.a = 1.0f;
                {} return;
            }
        }
    }
}
