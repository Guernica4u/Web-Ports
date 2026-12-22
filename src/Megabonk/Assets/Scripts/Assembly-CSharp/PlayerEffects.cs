// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4638

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs.ConfigSettingsTypes;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class PlayerEffects : MonoBehaviour
{
    public GameObject mirrorFx; // 0x20
    public GameObject flexFx; // 0x28
    public PlayerRenderer playerRenderer; // 0x30
    public ParticleSystem dashPs; // 0x38
    public ParticleSystem dashCloudPs; // 0x40
    [global::System.NonSerialized] public ParticleSystem.EmissionModule dashEmission; // 0x48
    [global::System.NonSerialized] public float dangerValue; // 0x50
    [global::System.NonSerialized] public float dangerTarget; // 0x54
    [global::System.NonSerialized] public float lastHp; // 0x58
    [global::System.NonSerialized] public float timeLowHp; // 0x5c
    public const float dangerIncreaseSpeed = 4.0f;
    public const float dangerDecaySpeed = 0.02f;
    public const float sustainedLowThreshold = 15.0f;
    public const float lerpSpeed = 1.5f;
    // RVA: 0x337B10 VA: 0x180337B10
    public void Awake()
    {
        if (this.dashPs == null)
        {
            ParticleSystem particleSystem1 = this.dashPs;
        }
        else
        {
            ParticleSystem.EmissionModule emissionModule1 = (ParticleSystem.EmissionModule)(this.dashPs.emission);
            this.dashEmission = emissionModule1;
            Action<bool> action11 = ItemMirror.A_MirrorReady;
            Action<bool> action12 = new Action<bool>(this.OnMirrorReady);
            Delegate delegate1 = Delegate.Combine(action11, action12);
            if (delegate1 != null)
            {
                Action<bool> action13 = delegate1 as Action<bool>;
                if (action13 == null)
                {
                    throw new InvalidCastException();
                }
                ItemMirror.A_MirrorReady = action13;
                Action<bool> action14 = delegate1 as Action<bool>;
                if (action14 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                ItemMirror.A_MirrorReady = null;
            }
            RuntimeHelpers.RunClassConstructor(typeof(PassiveAbilityFlex).TypeHandle);
            Action<bool> action15 = PassiveAbilityFlex.A_FlexReady;
            Action<bool> action16 = new Action<bool>(this.OnFlexReady);
            Delegate delegate2 = Delegate.Combine(action15, action16);
            if (delegate2 != null)
            {
                Action<bool> action17 = delegate2 as Action<bool>;
                if (action17 == null)
                {
                    throw new InvalidCastException();
                }
                PassiveAbilityFlex.A_FlexReady = action17;
                Action<bool> action18 = delegate2 as Action<bool>;
                if (action18 == null)
                {
                    throw new InvalidCastException();
                }
            }
            else
            {
                PassiveAbilityFlex.A_FlexReady = null;
            }
            if (this.playerRenderer == null)
            {
                PlayerRenderer playerRenderer1 = this.playerRenderer;
            }
            else
            {
                Action<CharacterData> action19 = this.playerRenderer.A_CharacterSet;
                PlayerRenderer playerRenderer2 = this.playerRenderer;
                Action<CharacterData> action110 = new Action<CharacterData>(this.OnCharacterSet);
                Delegate delegate3 = Delegate.Combine(action19, action110);
                if (delegate3 != null)
                {
                    Action<CharacterData> action111 = delegate3 as Action<CharacterData>;
                    if (action111 == null)
                    {
                        throw new InvalidCastException();
                    }
                    playerRenderer2.A_CharacterSet = action111;
                    Action<CharacterData> action112 = delegate3 as Action<CharacterData>;
                    if (action112 == null)
                    {
                        throw new InvalidCastException();
                    }
                }
                else
                {
                    playerRenderer2.A_CharacterSet = null;
                }
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x338130 VA: 0x180338130
    public void OnDestroy()
    {
        Action<bool> action11 = ItemMirror.A_MirrorReady;
        Action<bool> action12 = new Action<bool>(this.OnMirrorReady);
        Delegate delegate1 = Delegate.Remove(action11, action12);
        if (delegate1 != null)
        {
            Action<bool> action13 = delegate1 as Action<bool>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            ItemMirror.A_MirrorReady = action13;
            Action<bool> action14 = delegate1 as Action<bool>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ItemMirror.A_MirrorReady = null;
        }
        RuntimeHelpers.RunClassConstructor(typeof(PassiveAbilityFlex).TypeHandle);
        Action<bool> action15 = PassiveAbilityFlex.A_FlexReady;
        Action<bool> action16 = new Action<bool>(this.OnFlexReady);
        Delegate delegate2 = Delegate.Remove(action15, action16);
        if (delegate2 != null)
        {
            Action<bool> action17 = delegate2 as Action<bool>;
            if (action17 == null)
            {
                throw new InvalidCastException();
            }
            PassiveAbilityFlex.A_FlexReady = action17;
            Action<bool> action18 = delegate2 as Action<bool>;
            if (action18 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            PassiveAbilityFlex.A_FlexReady = null;
        }
        if (this.playerRenderer == null)
        {
            throw new NullReferenceException();
        }
        Action<CharacterData> action19 = this.playerRenderer.A_CharacterSet;
        PlayerRenderer playerRenderer1 = this.playerRenderer;
        Action<CharacterData> action110 = new Action<CharacterData>(this.OnCharacterSet);
        Delegate delegate3 = Delegate.Remove(action19, action110);
        if (delegate3 != null)
        {
            Action<CharacterData> action111 = delegate3 as Action<CharacterData>;
            if (action111 == null)
            {
                throw new InvalidCastException();
            }
            playerRenderer1.A_CharacterSet = action111;
            Action<CharacterData> action112 = delegate3 as Action<CharacterData>;
            if (action112 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            playerRenderer1.A_CharacterSet = null;
        }
    }
    // RVA: 0x337FC0 VA: 0x180337FC0
    public void OnCharacterSet(CharacterData characterData)
    {
        object obj5;
        if (this.flexFx == null)
        {
            obj5 = this.flexFx;
        }
        else
        {
            Transform transform1 = this.flexFx.transform;
            if (transform1 != null)
            {
                float real1;
                float real2;
                float real3;
                Vector3 vector31 = transform1.position;
                if (this.playerRenderer == null)
                {
                    real1 = vector31.z;
                    real2 = vector31.y;
                    real3 = vector31.x;
                    float real4 = vector31.x;
                    obj5 = this.playerRenderer;
                    float real5 = vector31.z;
                }
                else
                {
                    float real6 = vector31.z;
                    float real7 = vector31.y;
                    float real8 = vector31.x;
                    Transform transform2 = this.playerRenderer.transform;
                    if (transform2 != null)
                    {
                        vector31 = transform2.position;
                        if (characterData == null)
                        {
                            real1 = vector31.z;
                            real2 = vector31.y;
                            real3 = vector31.x;
                        }
                        else if (this.flexFx == null)
                        {
                            real1 = vector31.z;
                            real2 = vector31.y;
                            real3 = vector31.x;
                            obj5 = this.flexFx;
                            float real9 = characterData.colliderHeight * 0.75f;
                        }
                        else
                        {
                            float real10 = vector31.z;
                            float real11 = vector31.y;
                            float real12 = vector31.x;
                            float real13 = characterData.colliderHeight * 0.75f;
                            Transform transform3 = this.flexFx.transform;
                            if (transform3 != null)
                            {
                                transform3.position = new Vector3 { x = real8, y = real13 + real11, z = real6 };
                                if (this.mirrorFx == null)
                                {
                                    obj5 = this.mirrorFx;
                                }
                                else
                                {
                                    Transform transform4 = this.mirrorFx.transform;
                                    if (transform4 != null)
                                    {
                                        vector31 = transform4.position;
                                        if (this.playerRenderer == null)
                                        {
                                            real1 = vector31.z;
                                            real2 = vector31.y;
                                            real3 = vector31.x;
                                            obj5 = this.playerRenderer;
                                        }
                                        else
                                        {
                                            float real17 = vector31.z;
                                            float real18 = vector31.y;
                                            float real19 = vector31.x;
                                            Transform transform5 = this.playerRenderer.transform;
                                            if (transform5 != null)
                                            {
                                                vector31 = transform5.position;
                                                if (this.mirrorFx == null)
                                                {
                                                    real1 = vector31.z;
                                                    real2 = vector31.y;
                                                    real3 = vector31.x;
                                                    obj5 = this.mirrorFx;
                                                }
                                                else
                                                {
                                                    float real20 = vector31.z;
                                                    float real21 = vector31.y;
                                                    float real22 = vector31.x;
                                                    Transform transform6 = this.mirrorFx.transform;
                                                    if (transform6 != null)
                                                    {
                                                        transform6.position = new Vector3 { x = real8, y = real13 + real11, z = real6 };
                                                        return;
                                                    }
                                                }
                                            }
                                        }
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
    // RVA: 0x3384B0 VA: 0x1803384B0
    public void Update()
    {
        unsafe
        {
            object obj2;
            float real5;
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                return;
            }
            if (myPlayer1.inventory == null)
            {
                obj2 = myPlayer1.inventory;
                return;
            }
            if (myPlayer1.inventory.playerHealth == null)
            {
                obj2 = myPlayer1.inventory;
                return;
            }
            if (this.dashPs != null)
            {
                goto L_180338a00;
            }
            var obj5 = myPlayer1.inventory;
            var obj6 = this.dashPs;
            L_1803389ff:
            throw new NullReferenceException();
            L_180338a00:
            if (!(this.dashPs.isPlaying))
            {
                goto L_180338a02;
            }
            L_1803385e7:
            if (this.dashPs == null)
            {
                throw new NullReferenceException();
            }
            if (this.dashPs.isPlaying)
            {
                MyPlayer myPlayer2 = MyPlayer.Instance;
                if (myPlayer2 == null)
                {
                    throw new NullReferenceException();
                }
                if (myPlayer2.playerMovement == null)
                {
                    throw new NullReferenceException();
                }
                if (myPlayer2.playerMovement.isDashing)
                {
                    var obj8 = myPlayer2.playerMovement;
                }
                else
                {
                    if (this.dashPs == null)
                    {
                        throw new NullReferenceException();
                    }
                    this.dashPs.Stop();
                }
            }
            goto L_180338a03;
            L_180338a02:
            MyPlayer myPlayer3 = MyPlayer.Instance;
            if (myPlayer3 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer3.playerMovement == null)
            {
                throw new NullReferenceException();
            }
            if (!myPlayer3.playerMovement.isDashing)
            {
                var obj10 = myPlayer3.playerMovement;
                goto L_1803385e7;
            }
            if (this.dashCloudPs == null)
            {
                throw new NullReferenceException();
            }
            this.dashCloudPs.Play();
            if (this.dashPs == null)
            {
                throw new NullReferenceException();
            }
            this.dashPs.Play();
            L_180338a03:
            RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
            SaveManager saveManager1 = SaveManager.__field_Instance;
            if (saveManager1 == null)
            {
                throw new NullReferenceException();
            }
            if (saveManager1.config == null)
            {
                throw new NullReferenceException();
            }
            CFVisualsSettings cfVisualsSettings1 = saveManager1.config.cfVisualsSettings;
            if (cfVisualsSettings1 == null)
            {
                throw new NullReferenceException();
            }
            if (saveManager1.config.cfVisualsSettings.low_hp_effects == 0)
            {
                { this.dangerValue = default; this.dangerTarget = default; }
                return;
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
            PlayerHealth playerHealth1 = myPlayer4.inventory.playerHealth;
            if (playerHealth1 == null)
            {
                throw new NullReferenceException();
            }
            if (playerHealth1.IsDead())
            {
                this.dangerTarget = 0.0f;
                float real1 = this.dangerValue;
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real2 = MyTime.deltaTime * 1.5f;
                float real3 = (0f > real2) == true ? 0f : ((real2) > (1.0f)) == false ? real2 : 1.0f;
                this.dangerValue = (0f - real1) * real3 + real1;
                return;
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
            PlayerHealth playerHealth2 = myPlayer5.inventory.playerHealth;
            if (playerHealth2 == null)
            {
                throw new NullReferenceException();
            }
            int num1 = playerHealth2.GetCombinedHp();
            MyPlayer myPlayer6 = MyPlayer.Instance;
            if (myPlayer6 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer6.inventory == null)
            {
                throw new NullReferenceException();
            }
            PlayerHealth playerHealth3 = myPlayer6.inventory.playerHealth;
            if (playerHealth3 == null)
            {
                throw new NullReferenceException();
            }
            int num2 = playerHealth3.GetCombinedMaxHp();
            float real4 = (float)(num1) / (float)(num2);
            if ((real4 >= 0.25f) == true)
            {
                this.timeLowHp = 0.0f;
                real5 = 0f;
            }
            else
            {
                float real6 = this.timeLowHp;
                RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
                float real7 = real6 + MyTime.deltaTime;
                this.timeLowHp = real7;
                if ((this.lastHp > 0f) == false)
                {
                    float real8 = this.lastHp;
                }
                else
                {
                    float real9 = this.lastHp - (float)(num1);
                    if (((real9) > (0f)) != false)
                    {
                        float real10 = real9 / (float)(num2) * 4.0f + this.dangerTarget;
                        this.dangerTarget = real10;
                    }
                }
                if (((real7) > (15.0f)) != false)
                {
                    float real11 = this.dangerTarget;
                    float real12 = MyTime.deltaTime * 0.02f;
                    float real13 = real11 - MyTime.deltaTime * 0.02f;
                    this.dangerTarget = real11 - real12;
                }
                if ((0f > this.dangerTarget) == true)
                {
                    float real14 = this.dangerTarget;
                    real5 = 0f;
                }
                else
                {
                    real5 = ((this.dangerTarget) > (1.0f)) == false ? this.dangerTarget : 1.0f;
                }
            }
            this.dangerTarget = real5;
            this.lastHp = (float)(num1);
            float real15 = this.dangerTarget;
            float real16 = this.dangerValue;
            RuntimeHelpers.RunClassConstructor(typeof(MyTime).TypeHandle);
            float real17 = MyTime.deltaTime * 1.5f;
            float real18 = (0f > real17) == true ? 0f : ((real17) > (1.0f)) == false ? real17 : 1.0f;
            this.dangerValue = (real15 - real16) * real18 + real16;
            return;
        }
    }
    // RVA: 0x337E40 VA: 0x180337E40
    public void DashFx()
    {
        object obj3;
        if (this.dashPs != null)
        {
            goto L_180337f60;
        }
        ParticleSystem particleSystem1 = this.dashPs;
        L_180337f5f:
        throw new NullReferenceException();
        L_180337f60:
        if (!(this.dashPs.isPlaying))
        {
            RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
            MyPlayer myPlayer1 = MyPlayer.Instance;
            if (myPlayer1 == null)
            {
                throw new NullReferenceException();
            }
            if (myPlayer1.playerMovement == null)
            {
                throw new NullReferenceException();
            }
            if (!myPlayer1.playerMovement.isDashing)
            {
                var obj4 = myPlayer1.playerMovement;
            }
            else
            {
                if (this.dashCloudPs == null)
                {
                    throw new NullReferenceException();
                }
                this.dashCloudPs.Play();
                if (this.dashPs == null)
                {
                    throw new NullReferenceException();
                }
                this.dashPs.Play(); return;
            }
        }
        if (this.dashPs == null)
        {
            throw new NullReferenceException();
        }
        if (!(this.dashPs.isPlaying))
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer2 = MyPlayer.Instance;
        if (myPlayer2 == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer2.playerMovement == null)
        {
            throw new NullReferenceException();
        }
        if (myPlayer2.playerMovement.isDashing)
        {
            var obj6 = myPlayer2.playerMovement;
            return;
        }
        if (this.dashPs == null)
        {
            throw new NullReferenceException();
        }
        this.dashPs.Stop(); return;
    }
    // RVA: 0x338480 VA: 0x180338480
    public float RemapHpRatio(float hpRatio, float min, float max)
    {
        float real1;
        if ((hpRatio >= max) == true)
        {
            real1 = 0f;
            return real1;
        }
        if ((min >= hpRatio) == true)
        {
            real1 = 1.0f;
            return real1;
        }
        return 1.0f - (hpRatio - min) / (max - min);
    }
    // RVA: 0x337FB0 VA: 0x180337FB0
    public float GetDangerRatio()
    {
        return this.dangerValue;
    }
    // RVA: 0x337F70 VA: 0x180337F70
    public float GetDangerRatioMusic()
    {
        float real1 = (this.dangerValue - 0.6f) / 0.39999998f;
        if ((0f > real1) == true)
        {
            float real2 = 0f;
            return real2;
        }
        if (((real1) > (1.0f)) == false)
        {
            return real1;
        }
        return 1.0f;
    }
    // RVA: 0x338460 VA: 0x180338460
    public void OnMirrorReady(bool isReady)
    {
        if (this.mirrorFx == null)
        {
            throw new NullReferenceException();
        }
        this.mirrorFx.SetActive(isReady); return;
    }
    // RVA: 0x338440 VA: 0x180338440
    public void OnFlexReady(bool isReady)
    {
        if (this.flexFx == null)
        {
            throw new NullReferenceException();
        }
        this.flexFx.SetActive(isReady); return;
    }
    // RVA: 0x338A10 VA: 0x180338A10
    public PlayerEffects() : base()
    {
        this.lastHp = -1.0f;
        {} return;
    }
}
