namespace lesson4
{
    class NapChong
    {
        static int Sum(int a)
        {
            int S = 0;
            for (int i = 1; i <= a; i++)
            {
                S = +i;
            }
            return S;
        }

        static int Sum(int a, int b)
        {
            int S = 0;
            for (int i = a; i <= b; i++)
            {
                S += i;
            }
            return S;
        }

        static int Add(int a, int b)
        {
            return a + b;
        }
        static double Add(double a, double b)
        {
            return a + b;
        }
    }
}