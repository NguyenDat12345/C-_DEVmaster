namespace Lab3_4
{
    /// <summary>
    /// Minh họa việc sử dụng tham số ref và out trong C#
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 20, b = 30;
            double area;
            Utility u = new Utility();
            Console.WriteLine($"Truoc khi hoan vi: a = {a}, b = {b}");
            u.SwapFake(a, b);
            Console.WriteLine($"Sau khi hoan vi dang fake: a = {a}, b = {b}");
            u.SwapReally(ref a, ref b);
            Console.WriteLine($"Sau khi hoan vi dang really: a = {a}, b = {b}");
            u.AreaCircle(100, out area);
            Console.WriteLine($"Dien tich hinh tron ban kinh 100 la: {area}");
        }
    }
}