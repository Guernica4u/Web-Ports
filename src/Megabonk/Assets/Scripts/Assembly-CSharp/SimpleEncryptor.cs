// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 5192

using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

public static partial class SimpleEncryptor
{
    public static byte[] Key; // static @0x0
    public static byte[] IV; // static @0x8
    // RVA: 0x38F1F0 VA: 0x18038F1F0
    public static string Encrypt(string plainText)
    {
        RuntimeHelpers.RunClassConstructor(typeof(Aes).TypeHandle);
        Aes aes1 = Aes.Create();
        RuntimeHelpers.RunClassConstructor(typeof(SimpleEncryptor).TypeHandle);
        if (aes1 == null)
        {
            throw new NullReferenceException();
        }
        aes1.Key = SimpleEncryptor.Key;
        if (aes1 == null)
        {
            throw new NullReferenceException();
        }
        aes1.IV = SimpleEncryptor.IV;
        if (aes1 == null)
        {
            throw new NullReferenceException();
        }
        byte[] byteArray1 = aes1.Key;
        if (aes1 == null)
        {
            throw new NullReferenceException();
        }
        byte[] byteArray2 = aes1.IV;
        ICryptoTransform cryptoTransform1 = aes1.CreateEncryptor(byteArray1, byteArray2);
        MemoryStream memoryStream1 = new MemoryStream();
        CryptoStream cryptoStream1 = new CryptoStream(memoryStream1, cryptoTransform1, CryptoStreamMode.Write);
        StreamWriter streamWriter1 = new StreamWriter(cryptoStream1);
        if (streamWriter1 == null)
        {
            throw new NullReferenceException();
        }
        streamWriter1.Write(plainText);
        if (streamWriter1 == null)
        {
            throw new NullReferenceException();
        }
        streamWriter1.Flush();
        if (cryptoStream1 == null)
        {
            throw new NullReferenceException();
        }
        cryptoStream1.FlushFinalBlock();
        if (memoryStream1 == null)
        {
            throw new NullReferenceException();
        }
        byte[] byteArray3 = memoryStream1.ToArray();
        RuntimeHelpers.RunClassConstructor(typeof(Convert).TypeHandle);
        string text1 = Convert.ToBase64String(byteArray3);
        streamWriter1?.Dispose();
        cryptoStream1?.Dispose();
        memoryStream1?.Dispose();
        cryptoTransform1?.Dispose();
        aes1?.Dispose();
        return text1;
    }
    // RVA: 0x38ED70 VA: 0x18038ED70
    public static string Decrypt(string encryptedText)
    {
        RuntimeHelpers.RunClassConstructor(typeof(Convert).TypeHandle);
        byte[] byteArray1 = Convert.FromBase64String(encryptedText);
        RuntimeHelpers.RunClassConstructor(typeof(Aes).TypeHandle);
        Aes aes1 = Aes.Create();
        RuntimeHelpers.RunClassConstructor(typeof(SimpleEncryptor).TypeHandle);
        if (aes1 == null)
        {
            throw new NullReferenceException();
        }
        aes1.Key = SimpleEncryptor.Key;
        if (aes1 == null)
        {
            throw new NullReferenceException();
        }
        aes1.IV = SimpleEncryptor.IV;
        if (aes1 == null)
        {
            throw new NullReferenceException();
        }
        byte[] byteArray2 = aes1.Key;
        if (aes1 == null)
        {
            throw new NullReferenceException();
        }
        byte[] byteArray3 = aes1.IV;
        ICryptoTransform cryptoTransform1 = aes1.CreateDecryptor(byteArray2, byteArray3);
        MemoryStream memoryStream1 = new MemoryStream(byteArray1);
        CryptoStream cryptoStream1 = new CryptoStream(memoryStream1, cryptoTransform1, CryptoStreamMode.Read);
        StreamReader streamReader1 = new StreamReader(cryptoStream1);
        if (streamReader1 == null)
        {
            throw new NullReferenceException();
        }
        string text1 = streamReader1.ReadToEnd();
        streamReader1?.Dispose();
        cryptoStream1?.Dispose();
        memoryStream1?.Dispose();
        cryptoTransform1?.Dispose();
        aes1?.Dispose();
        return text1;
    }
    // RVA: 0x38F6D0 VA: 0x18038F6D0
    static SimpleEncryptor()
    {
        byte[] byteArray1 = new byte[32] { 217, 64, 132, 13, 90, 231, 199, 144, 123, 9, 36, 55, 188, 12, 91, 68, 170, 247, 14, 39, 62, 18, 208, 251, 77, 162, 184, 199, 103, 204, 145, 29 };
        SimpleEncryptor.Key = byteArray1;
        byte[] byteArray2 = new byte[16] { 55, 134, 78, 241, 92, 36, 188, 10, 203, 198, 14, 57, 120, 239, 31, 6 };
        SimpleEncryptor.IV = byteArray2;
    }
}
