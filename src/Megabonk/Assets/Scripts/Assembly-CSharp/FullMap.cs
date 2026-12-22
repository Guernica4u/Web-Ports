using System.Collections;
using TMPro;
using UnityEngine.UI;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4995

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.UI.InGame.FullMap;
using Assets.Scripts.Utility;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class FullMap : MonoBehaviour
{
    public Camera mapCamera; // 0x20
    [global::System.NonSerialized] public float worldSize; // 0x28
    [global::System.NonSerialized] public int textureSize; // 0x2c
    [global::System.NonSerialized] public float revealRadius; // 0x30
    [global::System.NonSerialized] public Texture2D fogTexture; // 0x38
    [global::System.NonSerialized] public Color32[] pixels; // 0x40
    public Material mapMaterial; // 0x48
    public Transform mapDisplayTransform; // 0x50
    public GameObject statsWindow; // 0x58
    [global::System.NonSerialized] public int mapsOpen; // 0x60
    [global::System.NonSerialized] public bool[] fullyRevealed; // 0x68
    [global::System.NonSerialized] public bool[] visitedCords; // 0x70
    [global::System.NonSerialized] public HashSet<int> revealedIndices; // 0x78
    [global::System.NonSerialized] public Vector3 lastPos; // 0x80
    // RVA: 0x534C40 VA: 0x180534C40
    public void Awake()
    {
        Action action1 = MapGenerationController.A_GenerationComplete;
        Action action2 = new Action(this.OnGenerationComplete);
        Delegate delegate1 = Delegate.Combine(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            MapGenerationController.A_GenerationComplete = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MapGenerationController.A_GenerationComplete = null;
        }
        Action<bool> action11 = FullMapUi.A_Toggle;
        Action<bool> action12 = new Action<bool>(this.OnMapToggle);
        Delegate delegate2 = Delegate.Combine(action11, action12);
        if (delegate2 != null)
        {
            Action<bool> action13 = delegate2 as Action<bool>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            FullMapUi.A_Toggle = action13;
            Action<bool> action14 = delegate2 as Action<bool>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            FullMapUi.A_Toggle = null;
        }
    }
    // RVA: 0x535150 VA: 0x180535150
    public void OnDestroy()
    {
        Action action1 = MapGenerationController.A_GenerationComplete;
        Action action2 = new Action(this.OnGenerationComplete);
        Delegate delegate1 = Delegate.Remove(action1, action2);
        if (delegate1 != null)
        {
            Action action = delegate1 as Action;
            if (action == null)
            {
                throw new InvalidCastException();
            }
            MapGenerationController.A_GenerationComplete = action;
            Action action3 = delegate1 as Action;
            if (action3 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            MapGenerationController.A_GenerationComplete = null;
        }
        Action<bool> action11 = FullMapUi.A_Toggle;
        Action<bool> action12 = new Action<bool>(this.OnMapToggle);
        Delegate delegate2 = Delegate.Combine(action11, action12);
        if (delegate2 != null)
        {
            Action<bool> action13 = delegate2 as Action<bool>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            FullMapUi.A_Toggle = action13;
            Action<bool> action14 = delegate2 as Action<bool>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            FullMapUi.A_Toggle = null;
        }
    }
    // RVA: 0x5354C0 VA: 0x1805354C0
    public void OnMapToggle(bool on)
    {
        this.mapsOpen = this.mapsOpen + ((on ? 1 : 0) * 2 - 0x1);
    }
    // RVA: 0x535370 VA: 0x180535370
    public void OnGenerationComplete()
    {
        object obj3;
        if (this.mapCamera == null)
        {
            obj3 = this.mapCamera;
        }
        else
        {
            Transform transform1 = this.mapCamera.transform;
            if (transform1 != null)
            {
                global::WebPort.Raw.SetParent(transform1, null);
                RuntimeHelpers.RunClassConstructor(typeof(MapInfo).TypeHandle);
                this.worldSize = MapInfo.mapSize.x;
                if (this.mapCamera == null)
                {
                    obj3 = this.mapCamera;
                }
                else
                {
                    Transform transform2 = this.mapCamera.transform;
                    Vector3 vector31 = Vector3.up * 1000.0f;
                    float real1 = Vector3.up.y * 1000.0f;
                    float real2 = Vector3.up.z * 1000.0f;
                    if (transform2 != null)
                    {
                        float real5 = (Vector3.up * 1000.0f).x;
                        Vector3 vector32 = Vector3.up * 1000.0f;
                        transform2.position = new Vector3 { x = real5, y = real1, z = real2 };
                        if (this.mapCamera == null)
                        {
                            obj3 = this.mapCamera;
                        }
                        else
                        {
                            this.mapCamera.orthographicSize = this.worldSize * 0.5f;
                            this.InitFogTexture(); return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x534F90 VA: 0x180534F90
    public void InitFogTexture()
    {
        this.fullyRevealed = new bool[this.textureSize * this.textureSize];
        this.visitedCords = new bool[this.textureSize * this.textureSize];
        this.fogTexture = new Texture2D(this.textureSize, this.textureSize, TextureFormat.R8, false);
        this.fogTexture.filterMode = FilterMode.Bilinear;
        this.pixels = new Color32[this.textureSize * this.textureSize];
        for (int i = 0; i < this.pixels.Length; i++)
        {
            this.pixels[i] = new Color32(0, 0, 0, 255);
        }
        this.fogTexture.SetPixels32(this.pixels);
        this.fogTexture.Apply();
        this.mapMaterial.SetTexture("_FogTex", this.fogTexture);
    }
    // RVA: 0x535C10 VA: 0x180535C10
    public void Update()
    {
        object obj5;
        if (!(PlayerStats.HasStats()))
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyInputManager).TypeHandle);
        if (!(MyInputManager.GetButton(MyInputManager.MapOverlay)))
        {
            goto L_180535cb8;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
        Transform transform1 = this.mapDisplayTransform;
        if (MyTime.paused)
        {
            goto L_180535cba;
        }
        if (transform1 != null)
        {
            GameObject gameObject1 = transform1.gameObject;
            if (gameObject1 != null)
            {
                if (gameObject1.activeInHierarchy)
                {
                    return;
                }
                Transform transform2 = this.mapDisplayTransform;
                if (transform2 != null)
                {
                    GameObject gameObject2 = transform2.gameObject;
                    if (gameObject2 != null)
                    {
                        gameObject2.SetActive(true);
                        if (this.statsWindow == null)
                        {
                            obj5 = this.statsWindow;
                        }
                        else
                        {
                            this.statsWindow.SetActive(true); return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
        L_180535cba:
        Transform transform3 = transform1;
        L_180535cb7:
        if (transform3 != null)
        {
            GameObject gameObject3 = transform3.gameObject;
            if (gameObject3 != null)
            {
                if (!(gameObject3.activeInHierarchy))
                {
                    return;
                }
                Transform transform4 = this.mapDisplayTransform;
                if (transform4 != null)
                {
                    GameObject gameObject4 = transform4.gameObject;
                    if (gameObject4 != null)
                    {
                        gameObject4.SetActive(false);
                        if (this.statsWindow == null)
                        {
                            obj5 = this.statsWindow;
                        }
                        else
                        {
                            this.statsWindow.SetActive(false); return;
                        }
                    }
                }
            }
        }
        L_180535cbb:
        throw new NullReferenceException();
        L_180535cb8:
        transform3 = this.mapDisplayTransform;
        goto L_180535cb7;
    }
    // RVA: 0x534E60 VA: 0x180534E60
    public void FixedUpdate()
    {
        Texture2D texture2D1 = this.fogTexture;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (texture2D1 == null)
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(ChallengesTracker).TypeHandle);
        if (ChallengesTracker.HasChallengeModifier("blind"))
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            Transform transform1 = myPlayer1.transform;
            if (transform1 != null)
            {
                Vector3 vector31 = transform1.position;
                float real1 = vector31.z;
                float real2 = vector31.x;
                float real3 = vector31.y;
                float real4 = vector31.z;
                float real5 = vector31.x;
                float real6 = vector31.y;
                this.QueueRevealFog(new Vector3 { x = real2, y = real3, z = real4 });
                if (this.mapsOpen <= 0)
                {
                    return;
                }
                this.RevealFog();
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x5354D0 VA: 0x1805354D0
    public void QueueRevealFog(Vector3 worldPos)
    {
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        if (myPlayer1 != null)
        {
            Transform transform1 = myPlayer1.transform;
            if (transform1 != null)
            {
                float real4;
                float real5;
                float real15;
                Vector3 vector31 = transform1.position;
                float real6;
                if (1 != 0)
                {
                    float real1 = vector31.z;
                    float real2 = vector31.y;
                    float real3 = vector31.x;
                    real4 = vector31.y - this.lastPos.y;
                    real5 = vector31.x - this.lastPos.x;
                    real6 = vector31.z - this.lastPos.z;
                }
                else
                {
                    float real7 = vector31.z;
                    float real8 = vector31.y;
                    float real9 = vector31.x;
                    float real10 = vector31.y - this.lastPos.y;
                    float real11 = vector31.x - this.lastPos.x;
                    float real12 = vector31.z - this.lastPos.z;
                    RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
                    real4 = real10;
                    real5 = real11;
                    real6 = real12;
                }
                double real13 = (double)(real4 * real4 + real5 * real5 + real6 * real6);
                double real14 = (0f > real13) == true ? Math.Sqrt(real13) : Math.Sqrt(real13);
                if ((1.0f > (float)(real14)) == true)
                {
                    real15 = (float)(real14);
                    return;
                }
                MyPlayer myPlayer2 = MyPlayer.Instance;
                if (myPlayer2 != null)
                {
                    Transform transform2 = myPlayer2.transform;
                    if (transform2 != null)
                    {
                        float real22;
                        object obj20;
                        vector31 = transform2.position;
                        float real16 = vector31.x;
                        float real17 = vector31.x;
                        float real18 = vector31.y;
                        float real19 = vector31.y;
                        this.lastPos.x = real17;
                        this.lastPos.y = real19;
                        float real20 = vector31.z;
                        this.lastPos.z = real20;
                        float real21 = ((-(this.worldSize))) * 0.5f;
                        if (((real21) > worldPos.x) == true)
                        {
                            return;
                        }
                        if ((worldPos.x > this.worldSize * 0.5f) == true)
                        {
                            real22 = worldPos.x;
                            real15 = this.worldSize * 0.5f;
                            return;
                        }
                        float real23 = ((-(this.worldSize))) * 0.5f;
                        if (((real23) > worldPos.z) == true)
                        {
                            real15 = this.worldSize * 0.5f;
                            return;
                        }
                        if ((worldPos.z > this.worldSize * 0.5f) == true)
                        {
                            real22 = worldPos.z;
                            real15 = this.worldSize * 0.5f;
                            return;
                        }
                        float real24 = (float)(this.textureSize);
                        float real25 = (float)(this.textureSize);
                        float real26 = (this.worldSize * 0.5f + worldPos.z) / this.worldSize * real25;
                        int num1 = this.textureSize;
                        float real27 = (this.worldSize * 0.5f + worldPos.x) / this.worldSize * real25;
                        int num2 = (real26 >= -2147483648f && real26 < 2147483648f ? unchecked((int)real26) : int.MinValue) * num1;
                        int num3 = (real27 >= -2147483648f && real27 < 2147483648f ? unchecked((int)real27) : int.MinValue);
                        int num4 = num2 + num3;
                        float real28 = (this.worldSize * 0.5f + worldPos.z) / this.worldSize * (float)(this.textureSize);
                        float real29 = (this.worldSize * 0.5f + worldPos.x) / this.worldSize * (float)(this.textureSize);
                        if (((num4)) < 0)
                        {
                            return;
                        }
                        int num5 = this.textureSize;
                        if (num4 >= num5 * num5)
                        {
                            return;
                        }
                        if (this.visitedCords == null)
                        {
                            obj20 = this.visitedCords;
                        }
                        else
                        {
                            if (unchecked((uint)(num4)) >= unchecked((uint)(this.visitedCords.Length)))
                            {
                                throw new IndexOutOfRangeException();
                            }
                            if (this.visitedCords[unchecked((long)(int)(num4))])
                            {
                                var obj21 = this.visitedCords;
                                return;
                            }
                            this.visitedCords[unchecked((long)(int)(num4))] = true;
                            if (this.revealedIndices == null)
                            {
                                obj20 = this.revealedIndices;
                            }
                            else
                            {
                                bool flag1 = this.revealedIndices.Add(num4);
                                return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x535140 VA: 0x180535140
    public bool IsMapOpen()
    {
        return this.mapsOpen > 0;
    }
    // RVA: 0x5357D0 VA: 0x1805357D0
    public void RevealFog()
    {
        if (this.revealedIndices == null) throw new NullReferenceException();
        if (this.revealedIndices.Count <= 0) return;
        bool revealedAny = false;
        foreach (int index in this.revealedIndices)
        {
            int row = index / this.textureSize;
            int col = index % this.textureSize;
            float radius = this.revealRadius / this.worldSize * (float)this.textureSize;
            int radiusInt = (int)Math.Ceiling((double)radius);
            int radiusSq = radiusInt * radiusInt;
            for (int dy = -radiusInt; dy <= radiusInt; dy++)
            {
                int dySq = dy * dy;
                for (int dx = -radiusInt; dx <= radiusInt; dx++)
                {
                    int x = col + dy;
                    int y = row + dx;
                    if (x < 0 || y < 0 || x >= this.textureSize || y >= this.textureSize) continue;

                    int pixelIndex = y * this.textureSize + x;
                    if (pixelIndex >= this.fullyRevealed.Length) throw new IndexOutOfRangeException();
                    if (this.fullyRevealed[pixelIndex]) continue;
                    int distSq = dx * dx + dySq;
                    if (distSq > radiusSq) continue;

                    float dist = Mathf.Sqrt((float)distSq) / (float)radiusInt;
                    float t = Mathf.Clamp01(dist);
                    float eased = Easing.InPower(t, 5);
                    float alpha = 0.01f <= eased ? eased : 0f;
                    byte value = (byte)(int)((1f - alpha) * 255f);
                    if (value > this.pixels[pixelIndex].r)
                    {
                        this.pixels[pixelIndex] = new Color32(value, value, value, 255);
                        revealedAny = true;
                        if (value == 255) this.fullyRevealed[pixelIndex] = true;
                    }
                }
            }
        }
        this.revealedIndices.Clear();
        if (revealedAny)
        {
            this.fogTexture.SetPixels32(this.pixels);
            this.fogTexture.Apply();
        }
    }
    // RVA: 0x535D90 VA: 0x180535D90
    public FullMap() : base()
    {
        this.textureSize = 64;
        this.revealRadius = 110.0f;
        HashSet<int> hashSet11 = new HashSet<int>();
        this.revealedIndices = hashSet11;
        {} return;
    }
}
