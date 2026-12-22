// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5389

using Assets.Scripts.Actors.Player;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Assets.Scripts._Data.Progression.Achievements.Challenges.ChallengeModifiers
{

    public partial class ChallengeModifierBlind : ChallengeModifier
    {
        // RVA: 0x3BAEA0 VA: 0x1803BAEA0 Slot: 4
        public override void Init(ChallengeData challengeData)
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
        }
        // RVA: 0x3BAD80 VA: 0x1803BAD80 Slot: 5
        public override void Cleanup()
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
        }
        // RVA: 0x3BAFC0 VA: 0x1803BAFC0
        public void OnGenerationComplete()
        {
            RuntimeHelpers.RunClassConstructor(typeof(EffectManager).TypeHandle);
            if (EffectManager.Instance == null)
            {
                var obj3 = EffectManager.Instance;
            }
            else
            {
                GameObject gameObject1 = EffectManager.Instance.blindSphere;
                RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
                MyPlayer myPlayer1 = MyPlayer.Instance;
                if (myPlayer1 != null)
                {
                    Transform transform1 = myPlayer1.transform;
                    if (transform1 != null)
                    {
                        Vector3 vector31 = transform1.position;
                        float real1 = vector31.z;
                        float real2 = vector31.y;
                        float real3 = vector31.x;
                        Quaternion quaternion1 = Quaternion.identity;
                        float real4 = vector31.x;
                        float real5 = vector31.y;
                        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
                        GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject1, new Vector3 { x = real4, y = real5, z = real1 }, quaternion1);
                        RenderSettings.fogDensity = 0.035f;
                        Color color1 = RenderSettings.fogColor;
                        float real8 = (0.0f - color1.r) * 0.5f + color1.r;
                        float real9 = (0.0f - color1.b) * 0.5f + color1.b;
                        float real10 = (0.0f - color1.g) * 0.5f + color1.g;
                        float real11 = (1.0f - color1.a) * 0.5f + color1.a;
                        float real13 = color1.r;
                        float real14 = color1.g;
                        float real15 = color1.b;
                        float real16 = color1.a;
                        float real17 = (0.0f - color1.r) * 0.5f + color1.r;
                        float real18 = (0.0f - color1.b) * 0.5f + color1.b;
                        float real19 = (0.0f - color1.g) * 0.5f + color1.g;
                        float real20 = (0.0f - color1.r) * 0.5f + color1.r;
                        float real21 = (0.0f - color1.b) * 0.5f + color1.b;
                        float real22 = (0.0f - color1.g) * 0.5f + color1.g;
                        RenderSettings.fogColor = new Color { r = real17, g = real19, b = real18, a = real11 };
                        return;
                    }
                }
            }
            throw new NullReferenceException();
        }
        // RVA: 0x3BB1D0 VA: 0x1803BB1D0
        public ChallengeModifierBlind() : base()
        {
        }
    }
}
