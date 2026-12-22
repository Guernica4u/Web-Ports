// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4950

using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Settings___Saves.SaveFiles;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class ServerFeed : MonoBehaviour
{
    public GameObject serverFeedPrefab; // 0x20
    public Transform content; // 0x28
    [global::System.NonSerialized] public int numMaxPrefabs; // 0x30
    [global::System.NonSerialized] public List<ServerFeedPrefab> activePrefabs; // 0x38
    // RVA: 0x540810 VA: 0x180540810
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
    // RVA: 0x540940 VA: 0x180540940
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
    // RVA: 0x540BE0 VA: 0x180540BE0
    public void SetFeed(string text, float duration, Texture icon = default)
    {
        ServerFeedPrefab serverFeedPrefab2;
        Action<ServerFeedPrefab> action12;
        if (this.activePrefabs != null)
        {
            goto L_180540f28;
        }
        var obj11 = this.activePrefabs;
        L_180540f27:
        throw new NullReferenceException();
        L_180540f28:
        int num1 = this.numMaxPrefabs;
        if (global::WebPort.Raw.L(this.activePrefabs)._size < num1)
        {
            GameObject gameObject1 = this.serverFeedPrefab;
            Transform transform1 = this.content;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, transform1);
            if (gameObject2 == null)
            {
                throw new NullReferenceException();
            }
            ServerFeedPrefab serverFeedPrefab1 = gameObject2.GetComponent<ServerFeedPrefab>();
            if (this.activePrefabs == null)
            {
                throw new NullReferenceException();
            }
            object obj16 = (global::WebPort.Raw.Add(this.activePrefabs, serverFeedPrefab1));
            Action<ServerFeedPrefab> action11 = new Action<ServerFeedPrefab>(this.TimeoutPrefab);
            if (serverFeedPrefab1 == null)
            {
                throw new NullReferenceException();
            }
            serverFeedPrefab2 = serverFeedPrefab1;
            action12 = action11;
        }
        else
        {
            ServerFeedPrefab serverFeedPrefab3 = this.activePrefabs[0];
            if (this.activePrefabs == null)
            {
                throw new NullReferenceException();
            }
            this.activePrefabs.RemoveAt(0);
            if (this.activePrefabs == null)
            {
                throw new NullReferenceException();
            }
            object obj21 = (global::WebPort.Raw.Add(this.activePrefabs, serverFeedPrefab3));
            if (serverFeedPrefab3 == null)
            {
                throw new NullReferenceException();
            }
            Transform transform2 = serverFeedPrefab3.transform;
            if (transform2 == null)
            {
                throw new NullReferenceException();
            }
            transform2.SetAsLastSibling();
            serverFeedPrefab3.StopAllCoroutines();
            Action<ServerFeedPrefab> action13 = new Action<ServerFeedPrefab>(this.TimeoutPrefab);
            serverFeedPrefab2 = serverFeedPrefab3;
            action12 = action13;
        }
        serverFeedPrefab2.timeoutAction = action12;
        if (serverFeedPrefab2.t_info == null)
        {
            throw new NullReferenceException();
        }
        GameObject gameObject3 = serverFeedPrefab2.t_info.gameObject;
        if (gameObject3 == null)
        {
            throw new NullReferenceException();
        }
        gameObject3.SetActive(true);
        if (serverFeedPrefab2.t_info == null)
        {
            throw new NullReferenceException();
        }
        serverFeedPrefab2.t_info.text = text;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        bool flag1 = (icon == null);
        if (serverFeedPrefab2.i_icon == null)
        {
            throw new NullReferenceException();
        }
        if (flag1)
        {
            serverFeedPrefab2.i_icon.enabled = false;
        }
        else
        {
            serverFeedPrefab2.i_icon.enabled = true;
            if (serverFeedPrefab2.i_icon == null)
            {
                throw new NullReferenceException();
            }
            serverFeedPrefab2.i_icon.texture = icon;
        }
        serverFeedPrefab2.startFadeTime = duration;
        serverFeedPrefab2.currentTime = 0.0f;
        ServerFeedPrefab._Show_d__9 obj25 = (global::ServerFeedPrefab._Show_d__9)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(global::ServerFeedPrefab._Show_d__9));
        obj25.__1__state = 0;
        obj25.__4__this = serverFeedPrefab2;
        ((MonoBehaviour)(object)(serverFeedPrefab2)).StartCoroutine((System.Collections.IEnumerator)(object)(obj25)); return;
    }
    // RVA: 0x3321E0 VA: 0x1803321E0
    public void TimeoutPrefab(ServerFeedPrefab prefab)
    {
    }
    // RVA: 0x540A70 VA: 0x180540A70
    public void OnItemAdded(EItem eItem)
    {
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            if (saveManager1.config == null)
            {
                var obj6 = saveManager1.config;
            }
            else
            {
                CFGameSettings cfGameSettings1 = saveManager1.config.cfGameSettings;
                if (cfGameSettings1 != null)
                {
                    if (saveManager1.config.cfGameSettings.show_item_feed == 0)
                    {
                        return;
                    }
                    if (DataManager.Instance == null)
                    {
                        var obj8 = DataManager.Instance;
                    }
                    else
                    {
                        ItemData itemData1 = DataManager.Instance.GetItem(eItem);
                        if (itemData1 != null)
                        {
                            string text1 = itemData1.GetName();
                            string text2 = string.Concat("+1 ", text1);
                            Texture texture1 = itemData1.GetIcon();
                            this.SetFeed(text2, 5.0f, texture1);
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x540F30 VA: 0x180540F30
    public ServerFeed() : base()
    {
        this.numMaxPrefabs = 13;
        List<ServerFeedPrefab> list11 = new List<ServerFeedPrefab>();
        this.activePrefabs = list11;
        {} return;
    }
}
