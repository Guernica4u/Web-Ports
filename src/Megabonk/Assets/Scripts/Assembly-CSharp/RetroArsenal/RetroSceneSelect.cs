// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5812

using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

using static __SharedBodyStubs;

namespace RetroArsenal
{

    public partial class RetroSceneSelect : MonoBehaviour
    {
        [global::System.NonSerialized] public bool GUIHide01; // 0x20
        [global::System.NonSerialized] public bool GUIHide02; // 0x21
        [global::System.NonSerialized] public bool GUIHide03; // 0x22
        // RVA: 0x4BBED0 VA: 0x1804BBED0
        public void CBLoadSceneBeams()
        {
            RuntimeHelpers.RunClassConstructor(typeof(SceneManager).TypeHandle);
            SceneManager.LoadScene("R_Beams"); return;
        }
        // RVA: 0x4BBF30 VA: 0x1804BBF30
        public void CBLoadSceneEmojis()
        {
            RuntimeHelpers.RunClassConstructor(typeof(SceneManager).TypeHandle);
            SceneManager.LoadScene("R_Emojis"); return;
        }
        // RVA: 0x4BBF90 VA: 0x1804BBF90
        public void CBLoadSceneExplosions()
        {
            RuntimeHelpers.RunClassConstructor(typeof(SceneManager).TypeHandle);
            SceneManager.LoadScene("R_Explosions"); return;
        }
        // RVA: 0x4BBFF0 VA: 0x1804BBFF0
        public void CBLoadSceneLibrary()
        {
            RuntimeHelpers.RunClassConstructor(typeof(SceneManager).TypeHandle);
            SceneManager.LoadScene("R_Library"); return;
        }
        // RVA: 0x4BC050 VA: 0x1804BC050
        public void CBLoadSceneLoot()
        {
            RuntimeHelpers.RunClassConstructor(typeof(SceneManager).TypeHandle);
            SceneManager.LoadScene("R_Loot"); return;
        }
        // RVA: 0x4BC0B0 VA: 0x1804BC0B0
        public void CBLoadSceneMissiles()
        {
            RuntimeHelpers.RunClassConstructor(typeof(SceneManager).TypeHandle);
            SceneManager.LoadScene("R_Missiles"); return;
        }
        // RVA: 0x4BC110 VA: 0x1804BC110
        public void CBLoadScenePowerups()
        {
            RuntimeHelpers.RunClassConstructor(typeof(SceneManager).TypeHandle);
            SceneManager.LoadScene("R_Powerups"); return;
        }
        // RVA: 0x4BC170 VA: 0x1804BC170
        public void Update()
        {
        }
        // RVA: 0x3321E0 VA: 0x1803321E0
        public void CheckKeyCode(KeyCode keyCode, ref bool guiHide, string canvasName)
        {
        }
        // RVA: 0x3321F0 VA: 0x1803321F0
        public RetroSceneSelect() : base()
        {
            {} return;
        }
    }
}
