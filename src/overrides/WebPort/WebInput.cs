using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace WebPort
{
    /// <summary>
    /// Stands in for Rewired. Bindings are the game's own defaults, read from the Rewired data in
    /// MainMenu.unity. Addition: Left Shift also slides, because Ctrl+W closes a browser tab.
    /// </summary>
    public static class WebInput
    {
        static readonly Dictionary<string, KeyCode[]> Buttons = new Dictionary<string, KeyCode[]>
        {
            ["Interact"] = new[] { KeyCode.E },
            ["Jump"] = new[] { KeyCode.Space },
            ["Slide"] = new[] { KeyCode.LeftControl, KeyCode.LeftShift },
            ["Aim"] = new[] { KeyCode.Mouse1 },
            ["QuickReset"] = new[] { KeyCode.R },
            ["MapOverlay"] = new[] { KeyCode.Tab },
            ["UISubmit"] = new[] { KeyCode.E, KeyCode.Space, KeyCode.Return },
            ["UICancel"] = new[] { KeyCode.Escape },
            ["UIAbort"] = new[] { KeyCode.Escape },
        };
        static readonly KeyCode[] None = new KeyCode[0];
        static KeyCode[] Keys(string a) => a != null && Buttons.TryGetValue(a, out var k) ? k : None;

        public static bool IsBound(string a) => Keys(a).Length > 0;
        public static bool Get(string a) { foreach (var k in Keys(a)) if (Input.GetKey(k)) return true; return false; }
        public static bool Down(string a) { foreach (var k in Keys(a)) if (Input.GetKeyDown(k)) return true; return false; }
        public static bool Up(string a) { foreach (var k in Keys(a)) if (Input.GetKeyUp(k)) return true; return false; }

        static float Pair(KeyCode neg, KeyCode pos) => (Input.GetKey(pos) ? 1f : 0f) - (Input.GetKey(neg) ? 1f : 0f);
        public static float Axis(string a)
        {
            switch (a)
            {
                case "Move Horizontal": return Pair(KeyCode.A, KeyCode.D);
                case "Move Vertical": return Pair(KeyCode.S, KeyCode.W);
                case "Look Horizontal": return Input.GetAxisRaw("Mouse X");
                case "Look Vertical": return Input.GetAxisRaw("Mouse Y");
                case "UIHorizontal": return Mathf.Clamp(Pair(KeyCode.A, KeyCode.D) + Pair(KeyCode.LeftArrow, KeyCode.RightArrow), -1f, 1f);
                case "UIVertical": return Mathf.Clamp(Pair(KeyCode.S, KeyCode.W) + Pair(KeyCode.DownArrow, KeyCode.UpArrow), -1f, 1f);
                default: return 0f;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Boot()
        {
            SceneManager.sceneLoaded += (s, m) => UseUnityUiInput();
            var go = new GameObject("WebInputProbe");
            Object.DontDestroyOnLoad(go);
            go.AddComponent<WebInputProbe>();
        }

        /// <summary>The scenes' EventSystem is driven by Rewired's input module; give it Unity's instead.</summary>
        public static void UseUnityUiInput()
        {
            foreach (var es in Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                string before = "";
                foreach (var im in es.GetComponents<BaseInputModule>()) before += im.GetType().Name + "(en=" + im.enabled + ",act=" + im.IsActive() + ") ";
                foreach (var im in es.GetComponents<BaseInputModule>()) im.enabled = im is StandaloneInputModule;
                if (es.GetComponent<StandaloneInputModule>() == null) es.gameObject.AddComponent<StandaloneInputModule>();
                string after = "";
                foreach (var im in es.GetComponents<BaseInputModule>()) after += im.GetType().Name + "(en=" + im.enabled + ",act=" + im.IsActive() + ") ";
                int raycasters = Object.FindObjectsByType<BaseRaycaster>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
                Debug.Log("[WebInput] EventSystem '" + es.name + "' activeSelf=" + es.gameObject.activeSelf + " activeInHierarchy=" + es.gameObject.activeInHierarchy + " before[" + before + "] after[" + after + "] raycasters=" + raycasters);
            }
        }
    }
}
