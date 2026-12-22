// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4650

using Assets.Scripts.Actors.Player;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

using static __SharedBodyStubs;

public partial class MusicPauseZone : MonoBehaviour
{
    public float radius; // 0x20
    [global::System.NonSerialized] public float nextCheckTime; // 0x24
    [global::System.NonSerialized] public float checkDelay; // 0x28
    // RVA: 0x35A410 VA: 0x18035A410
    public void Update()
    {
        float real1 = Time.time;
        if ((this.nextCheckTime > real1) == true)
        {
            float real2 = this.nextCheckTime;
            return;
        }
        float real3 = Time.time;
        this.nextCheckTime = real3 + this.checkDelay;
        RuntimeHelpers.RunClassConstructor(typeof(MyPlayer).TypeHandle);
        MyPlayer myPlayer1 = MyPlayer.Instance;
        RuntimeHelpers.RunClassConstructor(typeof(UnityEngine.Object).TypeHandle);
        if (myPlayer1 == null)
        {
            return;
        }
        Transform transform1 = this.transform;
        if (transform1 != null)
        {
            Vector3 vector31 = transform1.position;
            float real4 = vector31.z;
            float real5 = vector31.y;
            float real6 = vector31.x;
            MyPlayer myPlayer2 = MyPlayer.Instance;
            if (myPlayer2 != null)
            {
                Transform transform2 = myPlayer2.transform;
                if (transform2 != null)
                {
                    float real10;
                    float real11;
                    float real22;
                    float real23;
                    vector31 = transform2.position;
                    float real12;
                    if (1 != 0)
                    {
                        float real7 = vector31.z;
                        float real8 = vector31.y;
                        float real9 = vector31.x;
                        real10 = real5 - vector31.y;
                        real11 = real6 - vector31.x;
                        real12 = real4 - vector31.z;
                    }
                    else
                    {
                        float real13 = vector31.z;
                        float real14 = vector31.y;
                        float real15 = vector31.x;
                        float real16 = real5 - vector31.y;
                        float real17 = real6 - vector31.x;
                        float real18 = real4 - vector31.z;
                        RuntimeHelpers.RunClassConstructor(typeof(Math).TypeHandle);
                        real10 = real16;
                        real11 = real17;
                        real12 = real18;
                    }
                    double real19 = (double)(real10 * real10 + real11 * real11 + real12 * real12);
                    double real20 = (0f > real19) == true ? Math.Sqrt(real19) : Math.Sqrt(real19);
                    float real21 = ((this.radius) > ((float)(real20))) == false ? 1.0f : 0.12f;
                    MusicController musicController1 = MusicController.Instance;
                    if (musicController1 == null)
                    {
                        real22 = this.radius;
                        real23 = (float)(real20);
                    }
                    else if (musicController1.zoneInfluences == null)
                    {
                        var obj21 = musicController1.zoneInfluences;
                        real22 = this.radius;
                        real23 = (float)(real20);
                    }
                    else
                    {
                        musicController1.zoneInfluences[this] = real21;
                        return;
                    }
                }
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x35A3B0 VA: 0x18035A3B0
    public void OnDrawGizmosSelected()
    {
        Transform transform1 = this.transform;
        if (transform1 == null)
        {
            throw new NullReferenceException();
        }
        Vector3 vector31 = transform1.position;
        float real1 = vector31.z;
        float real2 = vector31.x;
        float real3 = vector31.y;
        float real4 = vector31.z;
        float real5 = vector31.x;
        float real6 = vector31.y;
        Gizmos.DrawWireSphere(new Vector3 { x = real2, y = real3, z = real4 }, this.radius);
    }
    // RVA: 0x35A6B0 VA: 0x18035A6B0
    public MusicPauseZone() : base()
    {
        this.checkDelay = 0.1f;
        {} return;
    }
}
