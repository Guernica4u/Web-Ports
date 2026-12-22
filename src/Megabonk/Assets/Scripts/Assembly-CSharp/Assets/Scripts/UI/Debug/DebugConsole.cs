using System.Linq;
using Assets.Scripts._Data.Tomes;
using Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Mouse;
using Utility;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5451

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

using static __SharedBodyStubs;

using static __RawAddr;

namespace Assets.Scripts.UI.Debug
{

    public partial class DebugConsole : MonoBehaviour
    {
        public TextMeshProUGUI textField; // 0x20
        public TextMeshProUGUI suggestionText; // 0x28
        public TextMeshProUGUI inputFieldText; // 0x30
        public TMP_InputField inputField; // 0x38
        public ScrollRect scrollRect; // 0x40
        public Transform suggestionParent; // 0x48
        public GameObject suggestionPrefab; // 0x50
        [global::System.NonSerialized] public List<CommandSuggestion> suggestionPrefabs; // 0x58
        [global::System.NonSerialized] public List<DebugCommandBase> suggestions; // 0x60
        [global::System.NonSerialized] public int suggestionIndex; // 0x68
        public List<object> commandList; // 0x70
        public static DebugConsole Instance; // static @0x0
        [global::System.NonSerialized] public bool isTyping; // 0x78
        public GameObject consoleTransform; // 0x80
        [global::System.NonSerialized] public bool oldPauseState; // 0x88
        [global::System.NonSerialized] public bool movedIndexThisFrame; // 0x89
        [global::System.NonSerialized] public int nSuggestions; // 0x8c
        // RVA: 0x3DCFB0 VA: 0x1803DCFB0
        public void OnEnable()
        {
            if (this.scrollRect == null)
            {
                throw new NullReferenceException();
            }
            this.scrollRect.verticalNormalizedPosition = 0f; return;
        }
        // RVA: 0x3DD040 VA: 0x1803DD040
        public void Start()
        {
            object obj4;
            DebugConsole debugConsole1 = DebugConsole.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (debugConsole1 != this)
            {
                return;
            }
            if (this.scrollRect == null)
            {
                obj4 = this.scrollRect;
            }
            else
            {
                this.scrollRect.verticalNormalizedPosition = 0f;
                if (this.consoleTransform == null)
                {
                    obj4 = this.consoleTransform;
                }
                else
                {
                    this.consoleTransform.SetActive(true);
                    if (this.consoleTransform == null)
                    {
                        obj4 = this.consoleTransform;
                    }
                    else
                    {
                        this.consoleTransform.SetActive(false);
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3DB940 VA: 0x1803DB940
        public void Awake()
        {
            // Chatbox and PlayerInput ask the instance whether the console is open
            if (Instance != null && Instance != this) { UnityEngine.Object.Destroy(this.gameObject); return; }
            Instance = this;
            this.consoleTransform.SetActive(false);
        }
        // RVA: 0x3DD8A0 VA: 0x1803DD8A0
        public void Update() { }
        // RVA: 0x3DBF00 VA: 0x1803DBF00
        public void CheckToggle()
        {
            object obj4;
            if (!(Input.GetKeyDown(KeyCode.F10) /* shared icall */))
            {
                return;
            }
            RuntimeHelpers.RunClassConstructor(typeof(LoadingScreen).TypeHandle);
            if (LoadingScreen.isLoading)
            {
                return;
            }
            UiManager uiManager1 = UiManager.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(uiManager1 != null))
            {
                if (this.consoleTransform == null)
                {
                    obj4 = this.consoleTransform;
                }
                else
                {
                    GameObject gameObject1 = this.consoleTransform;
                    bool flag3 = this.consoleTransform.activeInHierarchy;
                    gameObject1.SetActive(!(flag3));
                    this.StopTyping();
                    this.isTyping = true;
                    if (this.inputField == null)
                    {
                        obj4 = this.inputField;
                    }
                    else
                    {
                        this.inputField.Select();
                        if (this.inputField == null)
                        {
                            obj4 = this.inputField;
                        }
                        else
                        {
                            Graphic graphic1 = this.inputField.placeholder;
                            if (graphic1 != null)
                            {
                                GameObject gameObject2 = graphic1.gameObject;
                                if (gameObject2 != null)
                                {
                                    gameObject2.SetActive(false);
                                    return;
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                object obj8;
                if (UiManager.Instance == null)
                {
                    obj8 = UiManager.Instance;
                }
                else
                {
                    PauseUi pauseUi1 = UiManager.Instance.pause;
                    if (pauseUi1 == null)
                    {
                        obj8 = UiManager.Instance;
                    }
                    else
                    {
                        if (!(pauseUi1.IsPaused()))
                        {
                            return;
                        }
                        if (this.consoleTransform == null)
                        {
                            obj4 = this.consoleTransform;
                        }
                        else
                        {
                            GameObject gameObject3 = this.consoleTransform;
                            bool flag5 = this.consoleTransform.activeInHierarchy;
                            gameObject3.SetActive(!(flag5));
                            this.StopTyping();
                            this.isTyping = true;
                            if (this.inputField == null)
                            {
                                obj4 = this.inputField;
                            }
                            else
                            {
                                this.inputField.Select();
                                if (this.inputField == null)
                                {
                                    obj4 = this.inputField;
                                }
                                else
                                {
                                    Graphic graphic2 = this.inputField.placeholder;
                                    if (graphic2 != null)
                                    {
                                        GameObject gameObject4 = graphic2.gameObject;
                                        if (gameObject4 != null)
                                        {
                                            gameObject4.SetActive(false);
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
        // RVA: 0x3DBE40 VA: 0x1803DBE40
        public void CheckInput()
        {
            if (this.consoleTransform == null)
            {
                throw new NullReferenceException();
            }
            if (!(this.consoleTransform.activeInHierarchy))
            {
                return;
            }
            this.movedIndexThisFrame = false;
            if (Input.GetKeyDown(KeyCode.Return) /* shared icall */)
            {
                this.HandleInput();
            }
            if (Input.GetKey(KeyCode.Tab) /* shared icall */)
            {
                this.DoAutoComplete();
            }
            if (Input.GetKeyDown(KeyCode.DownArrow) /* shared icall */)
            {
                this.MoveSelectionIndex(1);
            }
            if (!(Input.GetKeyDown(KeyCode.UpArrow) /* shared icall */))
            {
                return;
            }
            this.MoveSelectionIndex(-1); return;
        }
        // RVA: 0x3DCFE0 VA: 0x1803DCFE0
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
                            gameObject1.SetActive(false); return;
                        }
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3DD100 VA: 0x1803DD100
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
        // RVA: 0x3DCE30 VA: 0x1803DCE30
        public bool IsActive()
        {
            if (this.consoleTransform == null)
            {
                throw new NullReferenceException();
            }
            return this.consoleTransform.activeInHierarchy; /* tail */
        }
        // RVA: 0x3DD1D0 VA: 0x1803DD1D0
        public void Toggle()
        {
            object obj4;
            RuntimeHelpers.RunClassConstructor(typeof(LoadingScreen).TypeHandle);
            if (LoadingScreen.isLoading)
            {
                return;
            }
            UiManager uiManager1 = UiManager.Instance;
            RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
            if (!(uiManager1 != null))
            {
                if (this.consoleTransform == null)
                {
                    obj4 = this.consoleTransform;
                }
                else
                {
                    GameObject gameObject1 = this.consoleTransform;
                    bool flag2 = this.consoleTransform.activeInHierarchy;
                    gameObject1.SetActive(!(flag2));
                    this.StopTyping();
                    this.isTyping = true;
                    if (this.inputField == null)
                    {
                        obj4 = this.inputField;
                    }
                    else
                    {
                        this.inputField.Select();
                        if (this.inputField == null)
                        {
                            obj4 = this.inputField;
                        }
                        else
                        {
                            Graphic graphic1 = this.inputField.placeholder;
                            if (graphic1 != null)
                            {
                                GameObject gameObject2 = graphic1.gameObject;
                                if (gameObject2 != null)
                                {
                                    gameObject2.SetActive(false);
                                    return;
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                object obj8;
                if (UiManager.Instance == null)
                {
                    obj8 = UiManager.Instance;
                }
                else
                {
                    PauseUi pauseUi1 = UiManager.Instance.pause;
                    if (pauseUi1 == null)
                    {
                        obj8 = UiManager.Instance;
                    }
                    else
                    {
                        if (!(pauseUi1.IsPaused()))
                        {
                            return;
                        }
                        if (this.consoleTransform == null)
                        {
                            obj4 = this.consoleTransform;
                        }
                        else
                        {
                            GameObject gameObject3 = this.consoleTransform;
                            bool flag4 = this.consoleTransform.activeInHierarchy;
                            gameObject3.SetActive(!(flag4));
                            this.StopTyping();
                            this.isTyping = true;
                            if (this.inputField == null)
                            {
                                obj4 = this.inputField;
                            }
                            else
                            {
                                this.inputField.Select();
                                if (this.inputField == null)
                                {
                                    obj4 = this.inputField;
                                }
                                else
                                {
                                    Graphic graphic2 = this.inputField.placeholder;
                                    if (graphic2 != null)
                                    {
                                        GameObject gameObject4 = graphic2.gameObject;
                                        if (gameObject4 != null)
                                        {
                                            gameObject4.SetActive(false);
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
        // RVA: 0x3DC2B0 VA: 0x1803DC2B0
        public void HandleInput() { }
        // RVA: 0x3DB7B0 VA: 0x1803DB7B0
        public void AppendMessage(string msg)
        {
            if (this.scrollRect != null)
            {
                goto L_1803db92e;
            }
            var obj5 = this.scrollRect;
            L_1803db92d:
            throw new NullReferenceException();
            L_1803db92e:
            this.scrollRect.verticalNormalizedPosition = 0f;
            if (this.textField == null)
            {
                throw new NullReferenceException();
            }
            TextMeshProUGUI textMeshProUgui2 = this.textField;
            string text1 = this.textField.text;
            string text2 = string.Concat(text1, "\n", msg);
            textMeshProUgui2.text = text2;
            if (this.textField == null)
            {
                throw new NullReferenceException();
            }
            string text3 = this.textField.text;
            if (text3 == null)
            {
                throw new NullReferenceException();
            }
            if (!(text3.Length <= 5000))
            {
                if (this.textField == null)
                {
                    throw new NullReferenceException();
                }
                TextMeshProUGUI textMeshProUgui3 = this.textField;
                string text4 = this.textField.text;
                if (text4 == null)
                {
                    throw new NullReferenceException();
                }
                string text5 = text4.Substring(0, 2500);
                textMeshProUgui3.text = text5;
            }
            if (this.suggestionText == null)
            {
                throw new NullReferenceException();
            }
            this.suggestionText.text = "";
            if (this.inputField == null)
            {
                throw new NullReferenceException();
            }
            this.inputField.text = "";
            if (this.inputField == null)
            {
                throw new NullReferenceException();
            }
            this.inputField.caretPosition = 0; return;
        }
        // RVA: 0x3DD340 VA: 0x1803DD340
        public void TryAutoComplete() { }
        // RVA: 0x3DCE60 VA: 0x1803DCE60
        public void MoveSelectionIndex(int dir)
        {
            int num2;
            object obj3;
            int num1 = this.suggestionIndex;
            this.movedIndexThisFrame = true;
            if (dir + num1 < -1)
            {
                num2 = -1;
            }
            else
            {
                int num3 = this.nSuggestions;
                num2 = dir + num1 <= num3 - 1 ? dir + num1 : num3 - 1;
            }
            this.suggestionIndex = num2;
            if (num1 == -1)
            {
                if (this.suggestionIndex == -1)
                {
                    return;
                }
                if (this.suggestionPrefabs == null)
                {
                    obj3 = this.suggestionPrefabs;
                }
                else
                {
                    int num4 = this.suggestionIndex;
                    CommandSuggestion commandSuggestion1 = this.suggestionPrefabs[num4];
                    if (commandSuggestion1 != null)
                    {
                        commandSuggestion1.Select(true);
                        if (this.suggestionIndex == -1)
                        {
                            return;
                        }
                        if (this.suggestions == null)
                        {
                            obj3 = this.suggestions;
                        }
                        else
                        {
                            int num5 = this.suggestionIndex;
                            DebugCommandBase debugCommandBase1 = this.suggestions[num5];
                            if (debugCommandBase1 != null)
                            {
                                string text1 = string.Concat(debugCommandBase1.__field_commandId, " ");
                                if (this.inputField == null)
                                {
                                    obj3 = this.inputField;
                                }
                                else
                                {
                                    this.inputField.text = text1;
                                    if (text1 != null)
                                    {
                                        if (this.inputField == null)
                                        {
                                            obj3 = this.inputField;
                                        }
                                        else
                                        {
                                            int num6 = text1.Length;
                                            this.inputField.caretPosition = num6;
                                            return;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            else if (this.suggestionPrefabs == null)
            {
                obj3 = this.suggestionPrefabs;
            }
            else
            {
                CommandSuggestion commandSuggestion2 = this.suggestionPrefabs[num1];
                if (commandSuggestion2 != null)
                {
                    commandSuggestion2.Select(false);
                    if (this.suggestionIndex == -1)
                    {
                        return;
                    }
                    if (this.suggestionPrefabs == null)
                    {
                        obj3 = this.suggestionPrefabs;
                    }
                    else
                    {
                        int num7 = this.suggestionIndex;
                        CommandSuggestion commandSuggestion3 = this.suggestionPrefabs[num7];
                        if (commandSuggestion3 != null)
                        {
                            commandSuggestion3.Select(true);
                            if (this.suggestionIndex == -1)
                            {
                                return;
                            }
                            if (this.suggestions == null)
                            {
                                obj3 = this.suggestions;
                            }
                            else
                            {
                                int num8 = this.suggestionIndex;
                                DebugCommandBase debugCommandBase2 = this.suggestions[num8];
                                if (debugCommandBase2 != null)
                                {
                                    string text2 = string.Concat(debugCommandBase2.__field_commandId, " ");
                                    if (this.inputField == null)
                                    {
                                        obj3 = this.inputField;
                                    }
                                    else
                                    {
                                        this.inputField.text = text2;
                                        if (text2 != null)
                                        {
                                            if (this.inputField == null)
                                            {
                                                obj3 = this.inputField;
                                            }
                                            else
                                            {
                                                var obj11 = text2.Length;
                                                this.inputField.caretPosition = obj11;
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
            throw new NullReferenceException();
        }
        // RVA: 0x3DC080 VA: 0x1803DC080
        public void DoAutoComplete() { }
        // RVA: 0x3321F0 VA: 0x1803321F0
        public DebugConsole() : base()
        {
            {} return;
        }
    }
}
