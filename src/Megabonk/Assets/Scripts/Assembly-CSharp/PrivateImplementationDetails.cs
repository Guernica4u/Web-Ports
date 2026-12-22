// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5826

using System.Runtime.InteropServices;

public sealed partial class _PrivateImplementationDetails_
{
    public static _PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _0984C18BF121AC1DA650BE376217523B47FCB8BECF67AA10B080068842E75089; // static @0x0
    public static _PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _144A3A25E68EF88D6930E33E673F02E901F2FF9E4ACD280B598E9E353F95FCD1; // static @0x10
    public static _PrivateImplementationDetails_.__StaticArrayInitTypeSize_20 _4F6ADDC9659D6FB90FE94B6688A79F2A1FA8D36EC43F8F3E1D9B6528C448A384; // static @0x20
    public static _PrivateImplementationDetails_.__StaticArrayInitTypeSize_32 _55E0FC193223165BF3C7184B32032DAC37E3ACDC73BB971A68D83C9965DACBED; // static @0x34
    public static _PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _6C597E971911D11E593BBAB93B01302B01C7572E99E5346C35D23C638F508F25; // static @0x54
    public static _PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _9BDDEC4465A37D4CEAF7041278558F92F146E87C13E1552AF89786D482E9EAAF; // static @0x64
    public static _PrivateImplementationDetails_.__StaticArrayInitTypeSize_12 _9E55097E12981DF2C818FDA0472D37F666B509B069EF52452477737F32900A6B; // static @0x74
    public static _PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 A20438B231A65CF7F3DCB609527FD0A93338B9AC7681E1415651BB9760985904; // static @0x80
    public static long AAA67C9CE1D76FB464AF69544425FCD724B1841C09A396753929F96C889DD90C; // static @0x90
    public static _PrivateImplementationDetails_.__StaticArrayInitTypeSize_41898 AC7AB85FB1597EC7DCD31FB27233F2D110BFD83860808B89430E0377AB30CA94; // static @0x98
    public static _PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 BAED642339816AFFB3FE8719792D0E4CE82F12DB72B7373D244EAA65445800FE; // static @0xa442
    public static _PrivateImplementationDetails_.__StaticArrayInitTypeSize_36 BB9567C57820C6B58F58090AC45D8F1817A7ECB253DCAFDFC36457FB5870776C; // static @0xa452
    public static _PrivateImplementationDetails_.__StaticArrayInitTypeSize_32 C7331CEE3A956E6258424B3FDE12C24B968045C1ABFB485B8B74FFC97C9E00B3; // static @0xa476
    public static _PrivateImplementationDetails_.__StaticArrayInitTypeSize_20 EA036D72C27ACD4F2F298E31BB7F30C27D694D1F4E2345BD13EE7F085C44CADB; // static @0xa496
    public static _PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 F88121FCD1D23A6CB8AEEADAAA01189ED05A4340D143A90A7D1AF8348D9083D4; // static @0xa4aa
    public static _PrivateImplementationDetails_.__StaticArrayInitTypeSize_63585 FF04DBED52FD323287A61D5C9EC9433D1AB01360A3BAF075FA8987FBA584E83F; // static @0xa4ba
    // RVA: 0x4BF510 VA: 0x1804BF510
    public static uint ComputeStringHash(string s)
    {
        int num1;
        if (s == null)
        {
            num1 = 0;
        }
        else
        {
            int num2 = 0;
            int num3 = -2128831035;
            while (!(num2 >= s.Length))
            {
                char character1 = s[num2];
                num2 += 1;
                num3 = (unchecked((ushort)(character1)) ^ num3) * 16777619;
            }
            num1 = num3;
        }
        return unchecked((uint)(num1));
    }

    [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Pack = 1, Size = 12)]
    public partial struct __StaticArrayInitTypeSize_12
    {
    }

    [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Pack = 1, Size = 16)]
    public partial struct __StaticArrayInitTypeSize_16
    {
    }

    [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Pack = 1, Size = 20)]
    public partial struct __StaticArrayInitTypeSize_20
    {
    }

    [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Pack = 1, Size = 32)]
    public partial struct __StaticArrayInitTypeSize_32
    {
    }

    [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Pack = 1, Size = 36)]
    public partial struct __StaticArrayInitTypeSize_36
    {
    }

    [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Pack = 1, Size = 41898)]
    public partial struct __StaticArrayInitTypeSize_41898
    {
    }

    [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Pack = 1, Size = 63585)]
    public partial struct __StaticArrayInitTypeSize_63585
    {
    }
}
