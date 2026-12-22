// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4946

using Assets.Scripts.UI.DynamicWindows;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

using static __SharedBodyStubs;

public partial class DynamicWindows : MonoBehaviour
{
    public Transform contentParent; // 0x20
    public Transform overlay; // 0x28
    public GameObject dynamicWindowPrefab; // 0x30
    public GameObject dynamicWindowPromptPrefab; // 0x38
    // RVA: 0x5175A0 VA: 0x1805175A0
    public void Awake()
    {
        UnityAction<Scene, LoadSceneMode> unityAction21 = new UnityAction<Scene, LoadSceneMode>(this.OnNewSceneLoaded);
        RuntimeHelpers.RunClassConstructor(typeof(SceneManager).TypeHandle);
        SceneManager.sceneLoaded += unityAction21; return;
    }
    // RVA: 0x5177F0 VA: 0x1805177F0
    public void OnDestroy()
    {
        UnityAction<Scene, LoadSceneMode> unityAction21 = new UnityAction<Scene, LoadSceneMode>(this.OnNewSceneLoaded);
        RuntimeHelpers.RunClassConstructor(typeof(SceneManager).TypeHandle);
        SceneManager.sceneLoaded -= unityAction21; return;
    }
    // RVA: 0x517930 VA: 0x180517930
    public void Update()
    {
        Transform transform1;
        if (this.contentParent == null)
        {
            transform1 = this.contentParent;
        }
        else
        {
            Transform transform2 = this.contentParent.transform;
            if (transform2 != null)
            {
                int num1 = transform2.childCount;
                if (this.overlay == null)
                {
                    transform1 = this.overlay;
                }
                else if (num1 > 1)
                {
                    GameObject gameObject1 = this.overlay.gameObject;
                    if (gameObject1 != null)
                    {
                        if (gameObject1.activeSelf)
                        {
                            return;
                        }
                        if (this.overlay == null)
                        {
                            transform1 = this.overlay;
                        }
                        else
                        {
                            GameObject gameObject2 = this.overlay.gameObject;
                            if (gameObject2 != null)
                            {
                                gameObject2.SetActive(true); return;
                            }
                        }
                    }
                }
                else
                {
                    GameObject gameObject3 = this.overlay.gameObject;
                    if (gameObject3 != null)
                    {
                        if (!(gameObject3.activeSelf))
                        {
                            return;
                        }
                        if (this.overlay == null)
                        {
                            transform1 = this.overlay;
                        }
                        else
                        {
                            GameObject gameObject4 = this.overlay.gameObject;
                            if (gameObject4 != null)
                            {
                                gameObject4.SetActive(false); return;
                            }
                        }
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x517630 VA: 0x180517630
    public bool HasWindows()
    {
        if (this.contentParent == null)
        {
            throw new NullReferenceException();
        }
        int num1 = this.contentParent.childCount;
        return num1 > 1;
    }
    // RVA: 0x517880 VA: 0x180517880
    public void OnNewSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Transform transform1;
        if (this.contentParent == null)
        {
            transform1 = this.contentParent;
        }
        else
        {
            int num1 = this.contentParent.childCount;
            if ((num1 - 0x1) < 1)
            {
                return;
            }
            int num2 = (num1 - 0x1);
            while (true)
            {
                if (this.contentParent == null)
                {
                    transform1 = this.contentParent;
                    break;
                }
                Transform transform2 = this.contentParent.GetChild(num2);
                if (transform2 == null)
                {
                    break;
                }
                GameObject gameObject1 = transform2.gameObject;
                RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                UnityEngine.Object.Destroy(gameObject1);
                if (!(num2 - 1 >= 1))
                {
                    return;
                }
                num2 -= 1;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x517720 VA: 0x180517720
    public void NewWindow(string header, string content)
    {
        Transform transform1 = this.contentParent;
        GameObject gameObject1 = this.dynamicWindowPrefab;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, transform1);
        if (gameObject2 != null)
        {
            DWindow dWindow1 = gameObject2.GetComponent<DWindow>();
            if (dWindow1 != null)
            {
                dWindow1.Set(header, content, "Okey");
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x517660 VA: 0x180517660
    public void NewWindowPrompt(string header, string content, Action A_Accept)
    {
        Transform transform1 = this.contentParent;
        GameObject gameObject1 = this.dynamicWindowPromptPrefab;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, transform1);
        if (gameObject2 != null)
        {
            DWindowPrompt dWindowPrompt1 = gameObject2.GetComponent<DWindowPrompt>();
            if (dWindowPrompt1 != null)
            {
                dWindowPrompt1.Set(header, content, A_Accept); return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3321F0 VA: 0x1803321F0
    public DynamicWindows() : base()
    {
        {} return;
    }
}
