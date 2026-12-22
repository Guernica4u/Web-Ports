// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5161

using Assets.Scripts.UI.Mouse;
using System;
using TMPro;
using UnityEngine;

using static __SharedBodyStubs;

public partial class ToolTipMouse : MonoBehaviour
{
    public GameObject parent; // 0x20
    public TextMeshProUGUI t_tooltip; // 0x28
    [global::System.NonSerialized] public bool opening; // 0x30
    [global::System.NonSerialized] public float lerpValue; // 0x34
    [global::System.NonSerialized] public float scaleTime; // 0x38
    // RVA: 0x391FD0 VA: 0x180391FD0
    public void Awake()
    {
        Action<string, Vector2> action21 = ToolTipsText.A_OpenTooltip;
        Action<string, Vector2> action22 = new Action<string, Vector2>(this.OpenTooltip);
        Delegate delegate1 = Delegate.Combine(action21, action22);
        if (delegate1 != null)
        {
            Action<string, Vector2> action23 = delegate1 as Action<string, Vector2>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            ToolTipsText.A_OpenTooltip = action23;
            Action<string, Vector2> action24 = delegate1 as Action<string, Vector2>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ToolTipsText.A_OpenTooltip = null;
        }
        Action<string> action11 = ToolTipsText.A_CloseTooltip;
        Action<string> action12 = new Action<string>(this.CloseTooltip);
        Delegate delegate2 = Delegate.Combine(action11, action12);
        if (delegate2 != null)
        {
            Action<string> action13 = delegate2 as Action<string>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            ToolTipsText.A_CloseTooltip = action13;
            Action<string> action14 = delegate2 as Action<string>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ToolTipsText.A_CloseTooltip = null;
        }
        if (this.parent == null)
        {
            GameObject gameObject1 = this.parent;
        }
        else
        {
            Transform transform1 = this.parent.transform;
            if (transform1 != null)
            {
                Vector3 vector31 = Vector3.zero;
                float real1 = vector31.z;
                float real2 = Vector3.zero.x;
                float real3 = Vector3.zero.y;
                Vector3 vector32 = Vector3.zero;
                transform1.localScale = new Vector3 { x = real2, y = real3, z = real1 };
                return;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x392270 VA: 0x180392270
    public void OnDestroy()
    {
        Action<string, Vector2> action21 = ToolTipsText.A_OpenTooltip;
        Action<string, Vector2> action22 = new Action<string, Vector2>(this.OpenTooltip);
        Delegate delegate1 = Delegate.Remove(action21, action22);
        if (delegate1 != null)
        {
            Action<string, Vector2> action23 = delegate1 as Action<string, Vector2>;
            if (action23 == null)
            {
                throw new InvalidCastException();
            }
            ToolTipsText.A_OpenTooltip = action23;
            Action<string, Vector2> action24 = delegate1 as Action<string, Vector2>;
            if (action24 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ToolTipsText.A_OpenTooltip = null;
        }
        Action<string> action11 = ToolTipsText.A_CloseTooltip;
        Action<string> action12 = new Action<string>(this.CloseTooltip);
        Delegate delegate2 = Delegate.Remove(action11, action12);
        if (delegate2 != null)
        {
            Action<string> action13 = delegate2 as Action<string>;
            if (action13 == null)
            {
                throw new InvalidCastException();
            }
            ToolTipsText.A_CloseTooltip = action13;
            Action<string> action14 = delegate2 as Action<string>;
            if (action14 == null)
            {
                throw new InvalidCastException();
            }
        }
        else
        {
            ToolTipsText.A_CloseTooltip = null;
        }
    }
    // RVA: 0x392490 VA: 0x180392490
    public void OpenTooltip(string linkID, Vector2 position)
    {
        GameObject gameObject1;
        this.lerpValue = -1.0f / this.scaleTime;
        Vector2 vector21 = position;
        if (this.parent == null)
        {
            gameObject1 = this.parent;
            float real1 = -1.0f / this.scaleTime;
        }
        else
        {
            Transform transform1 = this.parent.transform;
            if (transform1 != null)
            {
                Vector3 vector31 = Vector3.zero;
                float real2 = vector31.z;
                float real3 = Vector3.zero.x;
                float real4 = Vector3.zero.y;
                Vector3 vector32 = Vector3.zero;
                transform1.localScale = new Vector3 { x = real3, y = real4, z = real2 };
                TextMeshProUGUI textMeshProUgui1 = this.t_tooltip;
                string text1 = Tooltip.GetIdInfo(linkID);
                if (textMeshProUgui1 != null)
                {
                    textMeshProUgui1.text = text1;
                    if (this.parent == null)
                    {
                        gameObject1 = this.parent;
                    }
                    else
                    {
                        GameObject gameObject2 = this.parent.gameObject;
                        if (gameObject2 != null)
                        {
                            gameObject2.SetActive(true);
                            this.opening = true;
                            if (this.parent == null)
                            {
                                gameObject1 = this.parent;
                            }
                            else
                            {
                                Transform transform2 = this.parent.transform;
                                if (transform2 != null)
                                {
                                    Vector3 vector33 = Vector3.zero;
                                    real2 = vector33.z;
                                    float real5 = Vector3.zero.x;
                                    float real6 = Vector3.zero.y;
                                    Vector3 vector34 = Vector3.zero;
                                    transform2.localScale = new Vector3 { x = real5, y = real6, z = real2 };
                                    if (this.parent == null)
                                    {
                                        gameObject1 = this.parent;
                                    }
                                    else
                                    {
                                        Transform transform3 = this.parent.transform;
                                        if (transform3 != null)
                                        {
                                            float real7 = vector21.y;
                                            float real8 = position.x;
                                            transform3.position = new Vector3 { x = real8, y = real7, z = 0.0f };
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
    // RVA: 0x392260 VA: 0x180392260
    public void CloseTooltip(string linkID)
    {
        this.opening = false;
    }
    // RVA: 0x392660 VA: 0x180392660
    public void Update()
    {
        float real3;
        object obj7;
        bool flag1 = this.opening;
        float real4;
        if (flag1)
        {
            float real1 = this.lerpValue;
            float real2 = Time.deltaTime;
            real3 = real2 / this.scaleTime + real1;
            real4 = real2 / this.scaleTime + real1;
        }
        else
        {
            float real5 = this.lerpValue;
            float real6 = Time.deltaTime;
            real3 = real6 / this.scaleTime;
            real4 = real5 - real6 / this.scaleTime;
        }
        this.lerpValue = real4;
        float real7 = (-1.0f > real4) == true ? -1.0f : ((real4) > (1.0f)) == false ? real4 : 1.0f;
        this.lerpValue = real7;
        if (this.parent == null)
        {
            obj7 = this.parent;
        }
        else
        {
            Transform transform1 = this.parent.transform;
            Vector3 vector31 = Vector3.one;
            float real8 = Vector3.one.z;
            float real10 = (0f > this.lerpValue) == true ? 0f : ((this.lerpValue) > (1.0f)) == false ? this.lerpValue : 1.0f;
            float real11 = (real10 + 0f) * real8;
            float real12 = ((real10 + 0f) * vector31).x;
            float real13 = (real10 + 0f) * Vector3.one.y;
            if (transform1 == null)
            {
                float real14 = Vector3.one.y;
                float real15 = Vector3.one.x;
            }
            else
            {
                transform1.localScale = new Vector3 { x = real12, y = real13, z = real11 };
                if (this.opening)
                {
                    return;
                }
                if (((0f) >= (this.lerpValue)) == false)
                {
                    return;
                }
                if (this.parent == null)
                {
                    obj7 = this.parent;
                }
                else
                {
                    this.parent.SetActive(false);
                    return;
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x3927C0 VA: 0x1803927C0
    public ToolTipMouse() : base()
    {
        this.scaleTime = 0.1f;
        {} return;
    }
}
