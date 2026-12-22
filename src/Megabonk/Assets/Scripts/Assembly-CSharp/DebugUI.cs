// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4927

using Assets.Scripts.Actors.Player;
using Assets.Scripts.Settings___Saves.SaveFiles;
using System;
using System.Linq;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Profiling;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class DebugUI : MonoBehaviour
{
    public TextMeshProUGUI t_fps; // 0x20
    public TextMeshProUGUI t_speed; // 0x28
    public TextMeshProUGUI t_ram; // 0x30
    [global::System.NonSerialized] public float fpsTimer; // 0x38
    [global::System.NonSerialized] public int frameCount; // 0x3c
    [global::System.NonSerialized] public float fpsUpdateInterval; // 0x40
    [global::System.NonSerialized] public float[] speedSamples; // 0x48
    [global::System.NonSerialized] public int speedSampleIndex; // 0x50
    [global::System.NonSerialized] public float sampleSpeedInterval; // 0x54
    [global::System.NonSerialized] public float sampleRamInterval; // 0x58
    // RVA: 0x516710 VA: 0x180516710
    public void Awake()
    {
        this.InvokeRepeating("SampleSpeed", 0f, this.sampleSpeedInterval);
        this.InvokeRepeating("SampleRam", 0f, this.sampleRamInterval);
        RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
        SaveManager saveManager1 = SaveManager.__field_Instance;
        if (saveManager1 != null)
        {
            if ((SaveManager.__field_Instance).config != null)
            {
                object obj4;
                object obj7;
                if (this.t_fps == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject1 = this.t_fps.gameObject;
                SaveManager saveManager2 = SaveManager.__field_Instance;
                if (saveManager2 == null)
                {
                    throw new NullReferenceException();
                }
                if (saveManager2.config == null)
                {
                    throw new NullReferenceException();
                }
                CFGameSettings cfGameSettings1 = saveManager2.config.cfGameSettings;
                if (cfGameSettings1 == null)
                {
                    throw new NullReferenceException();
                }
                if (gameObject1 == null)
                {
                    throw new NullReferenceException();
                }
                int num2 = saveManager2.config.cfGameSettings.debug_fps;
                gameObject1.SetActive((num2 == 1));
                if (this.t_speed == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject2 = this.t_speed.gameObject;
                SaveManager saveManager3 = SaveManager.__field_Instance;
                if (saveManager3 == null)
                {
                    throw new NullReferenceException();
                }
                if (saveManager3.config == null)
                {
                    throw new NullReferenceException();
                }
                CFGameSettings cfGameSettings2 = saveManager3.config.cfGameSettings;
                if (cfGameSettings2 == null)
                {
                    throw new NullReferenceException();
                }
                if (gameObject2 == null)
                {
                    throw new NullReferenceException();
                }
                int num3 = saveManager3.config.cfGameSettings.debug_speed;
                gameObject2.SetActive((num3 == 1));
                if (this.t_ram == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject3 = this.t_ram.gameObject;
                SaveManager saveManager4 = SaveManager.__field_Instance;
                if (saveManager4 == null)
                {
                    throw new NullReferenceException();
                }
                if (saveManager4.config == null)
                {
                    throw new NullReferenceException();
                }
                CFGameSettings cfGameSettings3 = saveManager4.config.cfGameSettings;
                if (cfGameSettings3 == null)
                {
                    throw new NullReferenceException();
                }
                if (gameObject3 == null)
                {
                    throw new NullReferenceException();
                }
                int num4 = saveManager4.config.cfGameSettings.debug_ram;
                gameObject3.SetActive((num4 == 1));
            }
        }
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        Action<string, object, object> action31 = CurrentSettings.A_SettingUpdated;
        Action<string, object, object> action32 = new Action<string, object, object>(this.OnSettingUpdated);
        Delegate delegate1 = Delegate.Combine(action31, action32);
        if (delegate1 != null)
        {
            Action<string, object, object> action33 = delegate1 as Action<string, object, object>;
            if (action33 == null)
            {
                throw new InvalidCastException();
            }
            CurrentSettings.A_SettingUpdated = action33;
            Action<string, object, object> action34 = delegate1 as Action<string, object, object>;
            if (action34 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            CurrentSettings.A_SettingUpdated = null;
        }
    }
    // RVA: 0x516B10 VA: 0x180516B10
    public void OnDestroy()
    {
        RuntimeHelpers.RunClassConstructor(typeof(CurrentSettings).TypeHandle);
        Action<string, object, object> action31 = CurrentSettings.A_SettingUpdated;
        Action<string, object, object> action32 = new Action<string, object, object>(this.OnSettingUpdated);
        Delegate delegate1 = Delegate.Remove(action31, action32);
        if (delegate1 != null)
        {
            Action<string, object, object> action33 = delegate1 as Action<string, object, object>;
            if (action33 == null)
            {
                throw new InvalidCastException();
            }
            CurrentSettings.A_SettingUpdated = action33;
            Action<string, object, object> action34 = delegate1 as Action<string, object, object>;
            if (action34 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            CurrentSettings.A_SettingUpdated = null;
        }
    }
    // RVA: 0x516C60 VA: 0x180516C60
    public void OnSettingUpdated(string setting, object oldValue, object newValue)
    {
        unsafe
        {
            TextMeshProUGUI textMeshProUgui1;
            GameObject gameObject2;
            if (setting == "debug_fps")
            {
                if (this.t_fps == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject1 = this.t_fps.gameObject;
                if (gameObject1 == null)
                {
                    throw new NullReferenceException();
                }
                if (newValue == null)
                {
                    throw new NullReferenceException();
                }
                if (!(newValue is int))
                {
                    throw new InvalidCastException();
                }
                gameObject2 = gameObject1;
            }
            else if (setting == "debug_speed")
            {
                if (this.t_speed == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject3 = this.t_speed.gameObject;
                if (gameObject3 == null)
                {
                    throw new NullReferenceException();
                }
                if (newValue == null)
                {
                    throw new NullReferenceException();
                }
                if (!(newValue is int))
                {
                    throw new InvalidCastException();
                }
                gameObject2 = gameObject3;
            }
            else
            {
                if (setting != "debug_ram")
                {
                    return;
                }
                if (this.t_ram == null)
                {
                    throw new NullReferenceException();
                }
                GameObject gameObject4 = this.t_ram.gameObject;
                if (gameObject4 == null)
                {
                    throw new NullReferenceException();
                }
                if (newValue == null)
                {
                    throw new NullReferenceException();
                }
                if (!(newValue is int))
                {
                    throw new InvalidCastException();
                }
                gameObject2 = gameObject4;
            }
            int obj10 = (int)newValue;
            int num1 = obj10;
            gameObject2.SetActive((num1 == 1));
            return;
        }
    }
    // RVA: 0x517220 VA: 0x180517220
    public void Update()
    {
        unsafe
        {
            if (this.t_fps == null)
            {
                TextMeshProUGUI textMeshProUgui1 = this.t_fps;
            }
            else
            {
                GameObject gameObject1 = this.t_fps.gameObject;
                if (gameObject1 != null)
                {
                    if (!(gameObject1.activeInHierarchy))
                    {
                        return;
                    }
                    float real1 = this.fpsTimer;
                    float real2 = Time.unscaledDeltaTime;
                    int num1 = this.frameCount;
                    this.frameCount = num1 + 1;
                    this.fpsTimer = real2 + real1;
                    if ((real2 + real1 >= this.fpsUpdateInterval) == false)
                    {
                        return;
                    }
                    TextMeshProUGUI textMeshProUgui2 = this.t_fps;
                    int num2 = Mathf.RoundToInt((float)(num1 + 1) / (real2 + real1));
                    object obj8 = (object)(num2);
                    string text1 = string.Format("FPS: {0}", obj8);
                    if (textMeshProUgui2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    textMeshProUgui2.text = text1;
                    { this.fpsTimer = default; this.frameCount = default; }
                    return;
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x517220 VA: 0x180517220
    public void UpdateFps()
    {
        unsafe
        {
            if (this.t_fps == null)
            {
                TextMeshProUGUI textMeshProUgui1 = this.t_fps;
            }
            else
            {
                GameObject gameObject1 = this.t_fps.gameObject;
                if (gameObject1 != null)
                {
                    if (!(gameObject1.activeInHierarchy))
                    {
                        return;
                    }
                    float real1 = this.fpsTimer;
                    float real2 = Time.unscaledDeltaTime;
                    int num1 = this.frameCount;
                    this.frameCount = num1 + 1;
                    this.fpsTimer = real2 + real1;
                    if ((real2 + real1 >= this.fpsUpdateInterval) == false)
                    {
                        return;
                    }
                    TextMeshProUGUI textMeshProUgui2 = this.t_fps;
                    int num2 = Mathf.RoundToInt((float)(num1 + 1) / (real2 + real1));
                    object obj8 = (object)(num2);
                    string text1 = string.Format("FPS: {0}", obj8);
                    if (textMeshProUgui2 == null)
                    {
                        throw new NullReferenceException();
                    }
                    textMeshProUgui2.text = text1;
                    { this.fpsTimer = default; this.frameCount = default; }
                    return;
                }
            }
            throw new NullReferenceException();
        }
    }
    // RVA: 0x516F60 VA: 0x180516F60
    public void SampleSpeed()
    {
        TextMeshProUGUI textMeshProUgui1;
        if (this.t_speed == null)
        {
            textMeshProUgui1 = this.t_speed;
        }
        else
        {
            GameObject gameObject1 = this.t_speed.gameObject;
            if (gameObject1 != null)
            {
                if (!(gameObject1.activeInHierarchy))
                {
                    return;
                }
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                if (myPlayer1 == null)
                {
                    return;
                }
                MyPlayer myPlayer2 = MyPlayer.Instance;
                if (myPlayer2 != null)
                {
                    if (myPlayer2.playerMovement == null)
                    {
                        var obj7 = myPlayer2.playerMovement;
                    }
                    else
                    {
                        Rigidbody rigidbody1 = myPlayer2.playerMovement.rb;
                        if (rigidbody1 == null)
                        {
                            return;
                        }
                        MyPlayer myPlayer3 = MyPlayer.Instance;
                        if (!(myPlayer3 == null))
                        {
                            if (this.speedSamples == null)
                            {
                                float[] floatArray1 = this.speedSamples;
                            }
                            else
                            {
                                int num1 = this.speedSampleIndex;
                                float[] floatArray2 = this.speedSamples;
                                MyPlayer myPlayer4 = MyPlayer.Instance;
                                if (myPlayer4 != null)
                                {
                                    if (myPlayer4.playerMovement == null)
                                    {
                                        var obj17 = myPlayer4.playerMovement;
                                    }
                                    else
                                    {
                                        float real1 = myPlayer4.playerMovement.GetSpeedHorizontal();
                                        int num2 = floatArray2.Length;
                                        int num3 = checked((int)(unchecked((int)(num1)) / unchecked((int)(num2))));
                                        int num4 = unchecked((int)(num1) - num3 * (int)(num2));
                                        if (unchecked((uint)(num4)) >= unchecked((uint)(floatArray2.Length)))
                                        {
                                            throw new IndexOutOfRangeException();
                                        }
                                        floatArray2[unchecked((long)(int)(unchecked((int)(num1) - num3 * (int)(num2))))] = real1;
                                        int num5 = unchecked((int)(this.speedSampleIndex));
                                        int num6 = unchecked((int)(num5 + 1));
                                        this.speedSampleIndex = num6;
                                        float real2 = Enumerable.Average(this.speedSamples);
                                        object obj18 = (object)(real2);
                                        TextMeshProUGUI textMeshProUgui2 = this.t_speed;
                                        string text1 = string.Format("SPD: {0:F1}", obj18);
                                        if (textMeshProUgui2 != null)
                                        {
                                            textMeshProUgui2.text = text1;
                                            return;
                                        }
                                    }
                                }
                            }
                            throw new NullReferenceException();
                        }
                        else if (this.t_speed == null)
                        {
                            textMeshProUgui1 = this.t_speed;
                        }
                        else
                        {
                            this.t_speed.text = "SPD: 0";
                            return;
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x516DF0 VA: 0x180516DF0
    public void SampleRam()
    {
        if (this.t_ram == null)
        {
            var obj8 = this.t_ram;
        }
        else
        {
            GameObject gameObject1 = this.t_ram.gameObject;
            if (gameObject1 != null)
            {
                if (!(gameObject1.activeInHierarchy))
                {
                    return;
                }
                long num1 = Profiler.GetTotalReservedMemoryLong();
                int num2 = (int)(UnityEngine.SystemInfo.systemMemorySize);
                float real1 = (float)(num1) * 9.536743e-07f;
                float real2 = (float)(((num2 <= 0) ? 16000 : num2));
                object obj10 = (object)(real1);
                float real4 = (float)(num1) * 9.536743e-07f / (float)(((num2 <= 0) ? 16000 : num2)) * 100.0f;
                object obj11 = (object)(real4);
                TextMeshProUGUI textMeshProUgui1 = this.t_ram;
                string text1 = string.Format("RAM: {0:N0} MB ({1:N0}%)", obj10, obj11);
                if (textMeshProUgui1 == null)
                {
                    throw new NullReferenceException();
                }
                textMeshProUgui1.text = text1;
                float real6 = (float)(num1) * 9.536743e-07f / (float)(((num2 <= 0) ? 16000 : num2)) * 100.0f;
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x517320 VA: 0x180517320
    public DebugUI() : base()
    {
        this.fpsUpdateInterval = 0.25f;
        float[] floatArray1 = new float[2];
        this.speedSamples = floatArray1;
        this.sampleSpeedInterval = 0.1f;
        this.sampleRamInterval = 0.5f;
        {} return;
    }
}
