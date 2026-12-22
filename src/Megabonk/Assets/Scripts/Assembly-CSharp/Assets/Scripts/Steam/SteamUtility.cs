using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Menu.Shop.Leaderboards;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Steam.LeaderboardsNew;
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5464

using Steamworks;
using System;
using UnityEngine;

using static __RawAddr;

namespace Assets.Scripts.Steam
{

    public partial class SteamUtility
    {
        // RVA: 0x3F10E0 VA: 0x1803F10E0
        public static Texture2D LoadAvatar(ulong steamId, int quality = 0) => null;
        // RVA: 0x3F0F60 VA: 0x1803F0F60
        public static Texture2D FlipTexture(Texture2D original)
        {
            if (original != null)
            {
                goto L_1803f10cd;
            }
            L_1803f10cc:
            throw new NullReferenceException();
            L_1803f10cd:
            int num1 = original.width;
            int num2 = original.height;
            Texture2D texture2D1 = new Texture2D(num1, num2);
            int num3 = original.width;
            int num4 = original.height;
            if (!(num3 <= 0))
            {
                goto L_1803f10cf;
            }
            L_1803f108f:
            if (texture2D1 == null)
            {
                throw new NullReferenceException();
            }
            texture2D1.Apply();
            return texture2D1;
            goto L_1803f10d0;
            L_1803f10cf:
            int num5 = num4;
            int num6 = 0;
            while (true)
            {
                if (!(num5 <= 0))
                {
                    goto L_1803f10d1;
                }
                int num7 = num5;
                int num8 = num6;
                L_1803f1088:
                if (!(num8 + 1 < num3))
                {
                    goto L_1803f108f;
                }
                num5 = num7;
                num6 = num8 + 1;
                goto L_1803f10d2;
                L_1803f10d1:
                int num9 = num5;
                int num10 = 0;
                int num11 = num6;
                while (true)
                {
                    Color color1 = original.GetPixel(num6, num10);
                    if (texture2D1 == null)
                    {
                        float real1 = color1.a;
                        float real2 = color1.b;
                        float real3 = color1.g;
                        float real4 = color1.r;
                        break;
                    }
                    float real5 = color1.a;
                    float real6 = color1.b;
                    float real7 = color1.g;
                    float real8 = color1.r;
                    float real9 = color1.r;
                    float real10 = color1.g;
                    float real11 = color1.b;
                    float real12 = color1.a;
                    texture2D1.SetPixel(num11, num9 - num10 - 1, new Color { r = real8, g = real7, b = real6, a = real5 });
                    if (!(num10 + 1 < num9))
                    {
                        num7 = num9;
                        num8 = num11;
                        goto L_1803f1088;
                    }
                    num10 += 1;
                }
                throw new NullReferenceException();
                L_1803f10d2: ;
            }
            throw new NullReferenceException();
            L_1803f10d0: ;
        }
        // RVA: 0x34A570 VA: 0x18034A570
        public SteamUtility() : base()
        {
        }
    }
}
