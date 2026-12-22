using System;

public partial class ConsistentRandom
{
    // Knuth's subtractive generator, the same as .NET Framework's System.Random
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
}
