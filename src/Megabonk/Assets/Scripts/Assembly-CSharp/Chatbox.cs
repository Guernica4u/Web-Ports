using System.Collections;
using System.Collections.Generic;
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
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4949

using Assets.Scripts.UI.Debug;
using Assets.Scripts.UI.HUD.Chatbox;
using Assets.Scripts.Utility;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

public partial class Chatbox : MonoBehaviour
{
    public CanvasGroup overlay; // 0x20
    public bool isTyping; // 0x28
    [global::System.NonSerialized] public bool cooldown; // 0x29
    public TextMeshProUGUI messages; // 0x30
    public TMP_InputField inputField; // 0x38
    public ScrollRect ScrollRect; // 0x40
    [global::System.NonSerialized] public float chatFadeTimer; // 0x48
    [global::System.NonSerialized] public float chatFadeTime; // 0x4c
    public static Action<ulong, string, string> A_NewMessage; // static @0x0
    public static string storedChat; // static @0x8
    public static Chatbox Instance; // static @0x10
    public const int chatTokenMax = 5;
    public const float chatTokenAddInterval = 1.5f;
    [global::System.NonSerialized] public float chatSentAtTime; // 0x50
    [global::System.NonSerialized] public float currentTokens; // 0x54
    // RVA: 0x52EBF0 VA: 0x18052EBF0
    public void Awake()
    {
    Chatbox chatbox1 = Chatbox.Instance;
    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
    if ((bool)((UnityEngine.Object)(chatbox1)))
    {
        GameObject gameObject1 = this.gameObject;
        UnityEngine.Object.Destroy(gameObject1); return;
    }
    else
    {
        Chatbox.Instance = this;
        if (this.messages == null)
        {
            throw new NullReferenceException();
        }
        this.messages.text = Chatbox.storedChat;
        return;
    }
    }
    // RVA: 0x52EF20 VA: 0x18052EF20
    public void OnDestroy()
    {
    if (this.messages == null)
    {
        throw new NullReferenceException();
    }
    string text1 = this.messages.text;
    Chatbox.storedChat = text1;
    }
    // RVA: 0x52F400 VA: 0x18052F400
    public void Update()
    {
    float real2;
    RuntimeHelpers.RunClassConstructor(typeof(SaveManager).TypeHandle);
    SaveManager saveManager1 = SaveManager.__field_Instance;
    RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
    bool flag1 = (saveManager1 == null);
    if (!(flag1))
    {
        goto L_18052f68a;
    }
    if (this.overlay != null)
    {
        goto L_18052f68c;
    }
    var obj8 = this.overlay;
    L_18052f689:
    throw new NullReferenceException();
    L_18052f68c:
    float real1 = this.overlay.alpha;
    if (((real1) >= (0f)) == false)
    {
        return;
    }
    if (this.overlay == null)
    {
        throw new NullReferenceException();
    }
    real2 = 0f;
    goto L_18052f68b;
    L_18052f68a:
    if (true == flag1)
    {

    }
    RuntimeHelpers.RunClassConstructor(typeof(WindowManager).TypeHandle);
    if (!(WindowManager.HasOpenWindow()))
    {
        DebugConsole debugConsole1 = DebugConsole.Instance;
        if (debugConsole1 == null)
        {
            throw new NullReferenceException();
        }
        if (!(debugConsole1.IsActive()))
        {
            if (Input.GetKeyDown(KeyCode.Return) /* shared icall */)
            {
                if (!this.isTyping)
                {
                    this.isTyping = true;
                    if (this.inputField == null)
                    {
                        throw new NullReferenceException();
                    }
                    this.inputField.Select();
                    if (this.inputField == null)
                    {
                        throw new NullReferenceException();
                    }
                    Graphic graphic1 = this.inputField.placeholder;
                    if (graphic1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    GameObject gameObject1 = graphic1.gameObject;
                    if (gameObject1 == null)
                    {
                        throw new NullReferenceException();
                    }
                    gameObject1.SetActive(false);
                    this.chatFadeTimer = this.chatFadeTime;
                    if (this.overlay == null)
                    {
                        throw new NullReferenceException();
                    }
                    this.overlay.alpha = 1.0f;
                }
                else
                {
                    this.SendMessage();
                }
            }
            if (Input.GetKeyDown(KeyCode.Escape) /* shared icall */)
            {
                this.StopTyping();
            }
        }
    }
    if (this.isTyping)
    {
        return;
    }
    if (this.overlay == null)
    {
        throw new NullReferenceException();
    }
    float real3 = this.overlay.alpha;
    if (((0f) >= (real3)) != false)
    {
        if ((0f >= this.chatFadeTimer) == true)
        {
            return;
        }
    }
    float real4 = this.chatFadeTimer;
    float real5 = Time.deltaTime;
    this.chatFadeTimer = real4 - real5;
    if (this.overlay == null)
    {
        throw new NullReferenceException();
    }
    real2 = (1.0f > real4 - real5) == true ? real4 - real5 : 1.0f;
    L_18052f68b:
    this.overlay.alpha = real2;
    }
    // RVA: 0x52ED00 VA: 0x18052ED00
    public void CheckFade()
    {
    if (this.isTyping)
    {
        return;
    }
    if (this.overlay != null)
    {
        float real1 = this.overlay.alpha;
        if (((0f) >= (real1)) != false)
        {
            if ((0f >= this.chatFadeTimer) == true)
            {
                return;
            }
        }
        float real2 = this.chatFadeTimer;
        float real3 = Time.deltaTime;
        this.chatFadeTimer = real2 - real3;
        if (this.overlay != null)
        {
            float real4 = ((1.0f) > (real2 - real3)) == false ? 1.0f : real2 - real3;
            this.overlay.alpha = real4;
            return;
        }
    }
    throw new NullReferenceException();
    }
    // RVA: 0x52ED80 VA: 0x18052ED80
    public void CheckInput()
    {
    RuntimeHelpers.RunClassConstructor(typeof(WindowManager).TypeHandle);
    if (WindowManager.HasOpenWindow())
    {
        return;
    }
    DebugConsole debugConsole1 = DebugConsole.Instance;
    if (debugConsole1 != null)
    {
        goto L_18052eeb8;
    }
    L_18052eeb7:
    throw new NullReferenceException();
    L_18052eeb8:
    if (debugConsole1.IsActive())
    {
        return;
    }
    if (Input.GetKeyDown(KeyCode.Return) /* shared icall */)
    {
        if (!this.isTyping)
        {
            object obj2;
            this.isTyping = true;
            if (this.inputField == null)
            {
                throw new NullReferenceException();
            }
            this.inputField.Select();
            if (this.inputField == null)
            {
                throw new NullReferenceException();
            }
            Graphic graphic1 = this.inputField.placeholder;
            if (graphic1 == null)
            {
                throw new NullReferenceException();
            }
            GameObject gameObject1 = graphic1.gameObject;
            if (gameObject1 == null)
            {
                throw new NullReferenceException();
            }
            gameObject1.SetActive(false);
            this.chatFadeTimer = this.chatFadeTime;
            if (this.overlay == null)
            {
                throw new NullReferenceException();
            }
            this.overlay.alpha = 1.0f;
        }
        else
        {
            this.SendMessage();
        }
    }
    if (!(Input.GetKeyDown(KeyCode.Escape) /* shared icall */))
    {
        return;
    }
    this.StopTyping(); return;
    }
    // RVA: 0x52F1A0 VA: 0x18052F1A0
    public void StartTyping()
    {
    object obj1;
    this.isTyping = true;
    if (this.inputField == null)
    {
        obj1 = this.inputField;
    }
    else
    {
        this.inputField.Select();
        if (this.inputField == null)
        {
            obj1 = this.inputField;
        }
        else
        {
            Graphic graphic1 = this.inputField.placeholder;
            if (graphic1 != null)
            {
                GameObject gameObject1 = graphic1.gameObject;
                if (gameObject1 != null)
                {
                    gameObject1.SetActive(false);
                    this.chatFadeTimer = this.chatFadeTime;
                    if (this.overlay == null)
                    {
                        var obj4 = this.chatFadeTime;
                        obj1 = this.overlay;
                    }
                    else
                    {
                        this.overlay.alpha = 1.0f; return;
                    }
                }
            }
        }
    }
    throw new NullReferenceException();
    }
    // RVA: 0x52F220 VA: 0x18052F220
    public void StopTyping()
    {
    object obj1;
    this.isTyping = false;
    if (this.inputField == null)
    {
        obj1 = this.inputField;
    }
    else
    {
        this.inputField.text = "";
        if (this.inputField == null)
        {
            obj1 = this.inputField;
        }
        else
        {
            this.inputField.ReleaseSelection();
            RuntimeHelpers.RunClassConstructor(typeof(EventSystem).TypeHandle);
            EventSystem eventSystem1 = EventSystem.current;
            if (eventSystem1 != null)
            {
                eventSystem1.SetSelectedGameObject(null);
                if (this.inputField == null)
                {
                    obj1 = this.inputField;
                }
                else
                {
                    Graphic graphic1 = this.inputField.placeholder;
                    if (graphic1 != null)
                    {
                        GameObject gameObject1 = graphic1.gameObject;
                        if (gameObject1 != null)
                        {
                            gameObject1.SetActive(true); return;
                        }
                    }
                }
            }
        }
    }
    throw new NullReferenceException();
    }
    // RVA: 0x52EFA0 VA: 0x18052EFA0
    public void SendMessage()
    {
    string text2;
    ulong num2;
    if (this.inputField != null)
    {
        goto L_18052f19a;
    }
    var obj5 = this.inputField;
    L_18052f199:
    throw new NullReferenceException();
    L_18052f19a:
    string text1 = this.inputField.text;
    this.StopTyping();
    float real1 = Time.time;
    float real2 = (real1 - this.chatSentAtTime) / 1.5f;
    float real3 = this.currentTokens;
    RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
    double real4 = Math.Floor((double)(real2));
    float real5 = (float)((real4 >= -2147483648d && real4 < 2147483648d ? unchecked((int)real4) : int.MinValue)) + real3;
    float real6 = (real5 < 5.0f ? real5 : 5.0f);
    if ((0f >= real6) == true)
    {
        text2 = "Your message was not sent. You're sending too many messages.";
        int num1 = (real4 >= -2147483648d && real4 < 2147483648d ? unchecked((int)real4) : int.MinValue);
        num2 = 1;
    }
    else
    {
        float real7 = (real6 - 1.0f < 5.0f ? real6 - 1.0f : 5.0f);
        this.currentTokens = real7;
        float real8 = Time.time;
        this.chatSentAtTime = real8;
        if (string.IsNullOrWhiteSpace(text1))
        {
            return;
        }
        if (text1 == "")
        {
            return;
        }
        RuntimeHelpers.RunClassConstructor(typeof(ChatUtility).TypeHandle);
        string text3 = ChatUtility.SanitizeString(text1);
        if (text3 == "")
        {
            return;
        }
        if (this.ScrollRect == null)
        {
            throw new NullReferenceException();
        }
        this.ScrollRect.verticalNormalizedPosition = 0f;
        RuntimeHelpers.RunClassConstructor(typeof(SteamManager).TypeHandle);
        text2 = text3;
        num2 = SteamManager.steamId;
    }
    this.AppendMessage(num2, text2);
    }
    // RVA: 0x52E960 VA: 0x18052E960
    public void AppendMessage(ulong fromUser, string msg)
    {
    unsafe
    {
    RuntimeHelpers.RunClassConstructor(typeof(ChatboxUtility).TypeHandle);
    string text1 = ChatboxUtility.ColorPlayerName(fromUser);
    RuntimeHelpers.RunClassConstructor(typeof(ChatUtility).TypeHandle);
    string text2 = ChatUtility.SanitizeString(msg);
    string text3 = ChatUtility.RemoveRichEmbedding(text2);
    TextMeshProUGUI textMeshProUgui1 = this.messages;
    string[] textArray1 = new string[5];
    if (textMeshProUgui1 != null)
    {
        goto L_18052ebd4;
    }
    L_18052ebd3:
    throw new NullReferenceException();
    L_18052ebd4:
    string text4 = textMeshProUgui1.text;
    if (textArray1 == null)
    {
        throw new NullReferenceException();
    }
    if (!(unchecked((uint)(textArray1.Length)) <= 0))
    {
        textArray1[0x0] = text4;
        if (!(unchecked((uint)(textArray1.Length)) <= 1))
        {
            textArray1[0x1] = "\n";
            if (!(unchecked((uint)(textArray1.Length)) <= 2))
            {
                textArray1[0x2] = text1;
                if (!(unchecked((uint)(textArray1.Length)) <= 3))
                {
                    textArray1[0x3] = " : ";
                    if (!(unchecked((uint)(textArray1.Length)) <= 4))
                    {
                        TextMeshProUGUI textMeshProUgui2;
                        textArray1[0x4] = text3;
                        string text5 = string.Concat(textArray1);
                        textMeshProUgui1.text = text5;
                        if (this.messages == null)
                        {
                            throw new NullReferenceException();
                        }
                        string text6 = this.messages.text;
                        if (text6 == null)
                        {
                            throw new NullReferenceException();
                        }
                        if (!(text6.Length <= 4500))
                        {
                            if (this.messages == null)
                            {
                                throw new NullReferenceException();
                            }
                            TextMeshProUGUI textMeshProUgui3 = this.messages;
                            string text7 = this.messages.text;
                            if (text7 == null)
                            {
                                throw new NullReferenceException();
                            }
                            string text8 = text7.Substring(2500);
                            textMeshProUgui3.text = text8;
                        }
                        this.chatFadeTimer = this.chatFadeTime;
                        if (Chatbox.A_NewMessage == null)
                        {
                            Action<ulong, string, string> action31 = Chatbox.A_NewMessage;
                        }
                        else
                        {
                            IntPtr num1 = default;
                            Chatbox.A_NewMessage.Invoke(fromUser, msg, text3);
                        }
                        return;
                    }
                }
            }
        }
    }
    throw new IndexOutOfRangeException();
    }
    }
    // RVA: 0x52F2F0 VA: 0x18052F2F0
    public bool TrySendMessage()
    {
    float real1 = Time.time;
    float real2 = (real1 - this.chatSentAtTime) / 1.5f;
    float real3 = this.currentTokens;
    RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
    double real4 = Math.Floor((double)(real2));
    float real5 = (float)((real4 >= -2147483648d && real4 < 2147483648d ? unchecked((int)real4) : int.MinValue)) + real3;
    float real6 = (real5 < 5.0f ? real5 : 5.0f);
    if ((0f >= real6) == true)
    {
        this.AppendMessage(1, "Your message was not sent. You're sending too many messages.");
        return false;
    }
    float real7 = (real6 - 1.0f < 5.0f ? real6 - 1.0f : 5.0f);
    this.currentTokens = real7;
    float real8 = Time.time;
    this.chatSentAtTime = real8;
    return true;
    }
    // RVA: 0x52EBE0 VA: 0x18052EBE0
    public void AppendMessage(Chatbox.EChatUserType fromUser, string msg)
    {
        this.AppendMessage((ulong)fromUser, msg);
    }
    // RVA: 0x52EEC0 VA: 0x18052EEC0
    public void Cooldown()
    {
    this.cooldown = false;
    }
    // RVA: 0x52EED0 VA: 0x18052EED0
    public static bool IsTyping()
    {
    if (Chatbox.Instance == null)
    {
        throw new NullReferenceException();
    }
    bool flag1 = Chatbox.Instance.isTyping;
    return flag1;
    }
    // RVA: 0x52F690 VA: 0x18052F690
    public Chatbox() : base()
    {
    this.chatFadeTime = 8.0f;
    this.currentTokens = 5.0f;
    {} return;
    }

    public enum EChatUserType
    {
        Game = 0,
        Server = 1,
        Player = 2,
        OtherPlayerStatus = 3,
        Lobby = 4,
    }
}
