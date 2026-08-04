namespace TvcLesson7_TryCatch
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Try-Catch Example:");
            int a = 10;
            int b = 2;

            //while (b >= 0)
            //{
            //    Console.WriteLine("{0} / {1} = {2}", a, b, a/b);
            //    b--;
            //}

            try
            {
                while (b >= 0)
                {
                    Console.WriteLine("{0} / {1} = {2}", a, b, a / b);
                    b--;
                }
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Exception Message: " + ex.Message);
            }

            Console.WriteLine("End of Program.");
        }
    }
}