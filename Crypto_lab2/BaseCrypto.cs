namespace Crypto_lab2
{
    internal class BaseCrypto
    {
        private static readonly Random random = new Random();

        public static long PowByModule(long a, long exp, long module)
        {
            long res = 1;
            long dp = a;

            for (int i = 0; i <= (int)Math.Log(exp, 2); i++)
            {
                if (((exp >> i) & 1) == 1)
                {
                    res = (res * dp) % module;
                }
                dp = (dp * dp) % module;
            }

            return res;
        }

        public static bool TestFerma(long p, int k)
        {
            if (p == 2) return true;
            if ((p & 1) == 0) return false;

            for (int i = 0; i < k; i++)
            {
                long a = (random.Next() % (p - 2)) + 2;

                if (Gcd(a, p) != 1 || PowByModule(a, p - 1, p) != 1)
                {
                    return false;
                }
            }

            return true;
        }

        public static long Gcd(long a, long b)
        {
            if (b == 0)
                return a;
            return Gcd(b, a % b);
        }


        public static long[] CommonGcd(long firstCoof, long secondCoof)
        {
            if (firstCoof < secondCoof)
                return null;

            long[] res = new long[3] { firstCoof, 1, 0 };
            long[] v = new long[3] { secondCoof, 0, 1 };
            long[] tmp = new long[3];

            while (v[0] != 0)
            {
                long q = res[0] / v[0];
                tmp[0] = res[0] % v[0];
                tmp[1] = res[1] - v[1] * q;
                tmp[2] = res[2] - v[2] * q;

                Array.Copy(v, res, 3);
                Array.Copy(tmp, v, 3);
            }

            return res;
        }


        public static long GetSimpleDigit(int rangeMin, int rangeMax)
        {
            long res;
            do
            {
                res = random.Next(rangeMin, rangeMax + 1);
            } while (!TestFerma(res, 100));

            return res;
        }

        public static long BabyStepGiantStep(long a, long y, long p)
        {
            if (a % p == 0)
                return 0;

            long m = (long)Math.Ceiling(Math.Sqrt(p - 1));

            // y * a^j mod p для j = 0, 1, ..., m-1
            var babySteps = new List<(long value, int index)>();
            long current = y % p;

            for (int j = 0; j < m; j++)
            {
                babySteps.Add((current, j));
                current = (current * a) % p;
            }

            babySteps.Sort((x, y) => x.value.CompareTo(y.value));

            // a^m mod p
            long a_m = PowByModule(a, m, p);

            // (a^m)^i mod p для i = 1, 2, ..., m
            long giantStep = 1;
            for (int i = 1; i <= m; i++)
            {
                giantStep = (giantStep * a_m) % p;

                int left = 0, right = babySteps.Count - 1;
                while (left <= right)
                {
                    int mid = left + (right - left) / 2;
                    if (babySteps[mid].value == giantStep)
                    {
                        long result = (long)i * m - babySteps[mid].index;
                        return result % (p - 1);
                    }
                    else if (babySteps[mid].value < giantStep)
                    {
                        left = mid + 1;
                    }
                    else
                    {
                        right = mid - 1;
                    }
                }
            }

            return -1;
        }
    }
}
