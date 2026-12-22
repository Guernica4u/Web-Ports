
// COMPILE-GATE OUTPUT -- NOT FAITHFUL SOURCE: every member is public and readonly is dropped (--publicize); `(byte*)E` raw bases route through __addr(E) (--raw-addr). Built to measure compiler errors, not to read.
// Decompiled by il2csharp | Assembly-CSharp.dll | TypeDefIndex: 4860

using System;
using System.Runtime.CompilerServices;

public partial class ConsistentRandom : Random
{
    public const int MBIG = 2147483647;
    public const int MSEED = 161803398;
    public const int MZ = 0;
    [global::System.NonSerialized] public int inext; // 0x20
    [global::System.NonSerialized] public int inextp; // 0x24
    [global::System.NonSerialized] public int[] SeedArray; // 0x28
    // RVA: 0x4F88C0 VA: 0x1804F88C0
    public ConsistentRandom() : this((int)(Environment.TickCount))
    {
    }
    // RVA: 0x4F88F0 VA: 0x1804F88F0
    public ConsistentRandom(int seed) : base()
    {
        this.SeedArray = new int[56];
        int mj = MSEED - (seed == int.MinValue ? int.MaxValue : Math.Abs(seed)), mk = 1;
        this.SeedArray[55] = mj;
        for (int i = 1; i < 55; i++)
        {
            int ii = 21 * i % 55;
            this.SeedArray[ii] = mk;
            mk = mj - mk;
            if (mk < 0) mk += MBIG;
            mj = this.SeedArray[ii];
        }
        for (int k = 1; k < 5; k++)
            for (int i = 1; i < 56; i++)
            {
                this.SeedArray[i] = unchecked(this.SeedArray[i] - this.SeedArray[1 + (i + 30) % 55]);
                if (this.SeedArray[i] < 0) this.SeedArray[i] += MBIG;
            }
        this.inext = 0;
        this.inextp = 21;
    }
    // RVA: 0x4F88A0 VA: 0x1804F88A0 Slot: 4
    protected override double Sample()
    {
        int num1 = this.InternalSample();
        return (double)(num1) * 4.656612875245797e-10d;
    }
    // RVA: 0x4F85D0 VA: 0x1804F85D0
    public int InternalSample()
    {
        int num1 = this.inext;
        int num2 = this.inextp;
        int num3 = ((num1 + 1 < 56) ? num1 + 1 : 1);
        int num4 = ((num2 + 1 < 56) ? num2 + 1 : 1);
        if (this.SeedArray == null)
        {
            var obj1 = this.SeedArray;
        }
        else
        {
            if (unchecked((uint)(num3)) >= unchecked((uint)(this.SeedArray.Length)))
            {
                throw new IndexOutOfRangeException();
            }
            if (unchecked((uint)(num4)) >= unchecked((uint)(this.SeedArray.Length)))
            {
                int[] intArray1 = this.SeedArray;
                throw new IndexOutOfRangeException();
            }
            int num5 = this.SeedArray[unchecked((long)(int)(((num1 + 1 < 56) ? num1 + 1 : 1)))];
            int num6 = this.SeedArray[unchecked((long)(int)(((num2 + 1 < 56) ? num2 + 1 : 1)))];
            int num7 = ((num5 - num6 != 2147483647) ? num5 - num6 : 2147483646);
            int num8 = ((num7 >= 0) ? num7 : (((num5 - num6 != 2147483647) ? num5 - num6 : 2147483646) + 0x7fffffff));
            if (this.SeedArray == null)
            {
                int[] intArray2 = this.SeedArray;
            }
            else
            {
                this.SeedArray[unchecked((long)(int)(((num1 + 1 < 56) ? num1 + 1 : 1)))] = num8;
                this.inext = num3;
                this.inextp = num4;
                return num8;
            }
        }
        throw new NullReferenceException();
    }
    // RVA: 0x4F8890 VA: 0x1804F8890 Slot: 5
    public override int Next()
    {
        return this.InternalSample(); /* tail */
    }
    // RVA: 0x4F8580 VA: 0x1804F8580
    public double GetSampleForLargeRange()
    {
        int num1 = this.InternalSample();
        int num2 = this.InternalSample();
        return ((double)((((unchecked((sbyte)(num2)) & 1) != 0) ? num1 : -num1)) + 2147483646.0d) / 4294967293.0d;
    }
    // RVA: 0x4F8790 VA: 0x1804F8790 Slot: 6
    public override int Next(int minValue, int maxValue)
    {
        int num3;
        long num1 = unchecked((long)(int)(minValue));
        if (unchecked((int)(num1)) > maxValue)
        {
            ArgumentOutOfRangeException argumentOutOfRangeException1 = new ArgumentOutOfRangeException("minValue");
            throw argumentOutOfRangeException1;
        }
        long num2 = unchecked((long)(int)(maxValue)) - num1;
        if (num2 <= 2147483647)
        {
            double real1 = this.Sample();
            double real2 = real1 * (double)(num2);
            double real3 = real1 * (double)(num2);
            num3 = (real3 >= -2147483648d && real3 < 2147483648d ? unchecked((int)real3) : int.MinValue);
            double real4 = (double)(num2);
        }
        else
        {
            int num4 = this.InternalSample();
            int num5 = this.InternalSample();
            double real5 = ((double)((((unchecked((sbyte)(num5)) & 1) != 0) ? num4 : -num4)) + 2147483646.0d) / 4294967293.0d * (double)(num2);
            double real6 = ((double)((((unchecked((sbyte)(num5)) & 1) != 0) ? num4 : -num4)) + 2147483646.0d) / 4294967293.0d * (double)(num2);
            num3 = (((int)(real6 >= -9223372036854775808d && real6 < 9223372036854775808d ? unchecked((long)real6) : long.MinValue)));
            int num6 = (((unchecked((sbyte)(num5)) & 1) != 0) ? num4 : -num4);
            double real7 = (double)(num2);
        }
        return num3 + unchecked((int)(num1));
    }
    // RVA: 0x4F8660 VA: 0x1804F8660 Slot: 9
    public override void NextBytes(byte[] buffer)
    {
        if (buffer == null)
        {
            ArgumentNullException argumentNullException1 = new ArgumentNullException("buffer");
            throw argumentNullException1;
        }
        int num1 = 0;
        while (!(num1 >= buffer.Length))
        {
            object obj4;
            int[] intArray1;
            int num2 = this.inext;
            int num3 = this.inextp;
            int num4 = ((num2 + 1 < 56) ? num2 + 1 : 1);
            int num5 = ((num3 + 1 < 56) ? num3 + 1 : 1);
            if (this.SeedArray == null)
            {
                throw new NullReferenceException();
            }
            if (unchecked((uint)(num4)) >= unchecked((uint)(this.SeedArray.Length)))
            {
                obj4 = this.SeedArray;
                throw new IndexOutOfRangeException();
            }
            if (unchecked((uint)(num5)) >= unchecked((uint)(this.SeedArray.Length)))
            {
                intArray1 = this.SeedArray;
                obj4 = this.SeedArray;
                throw new IndexOutOfRangeException();
            }
            int num6 = this.SeedArray[unchecked((long)(int)(((num2 + 1 < 56) ? num2 + 1 : 1)))];
            int num7 = this.SeedArray[unchecked((long)(int)(((num3 + 1 < 56) ? num3 + 1 : 1)))];
            int num8 = ((num6 - num7 != 2147483647) ? num6 - num7 : 2147483646);
            int num9 = ((num8 >= 0) ? num8 : (((num6 - num7 != 2147483647) ? num6 - num7 : 2147483646) + 0x7fffffff));
            long num10 = unchecked((long)(int)(((num2 + 1 < 56) ? num2 + 1 : 1)));
            this.SeedArray[num10] = num9;
            this.inext = num4;
            this.inextp = num5;
            if (unchecked((uint)(num1)) >= unchecked((uint)(buffer.Length)))
            {
                intArray1 = this.SeedArray;
                throw new IndexOutOfRangeException();
            }
            int num11 = (num9 & -2147483393) >= 0 ? num9 & -2147483393 : ((num9 & -2147483393) - 1 | -256) + 1;
            buffer[unchecked((long)(int)(num1))] = unchecked((byte)(num11));
            num1 += 1;
            int[] intArray2 = this.SeedArray;
        }
        return;
        L_1804f8730:
        throw new IndexOutOfRangeException();
        L_1804f8736:
        throw new NullReferenceException();
    }
}
