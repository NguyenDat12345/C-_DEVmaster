namespace Lab7_3
{
    class Program
    {
        static void Main(string[] args)
        {
            // Khai báo mảng
            byte[] a = new byte[5];

            //nhập mảng
            try
            {
                for (int i = 0; i <= 5; i++)
                {
                    Console.Write("a[{0}]", i + 1);
                    a[i] = Convert.ToByte(Console.ReadLine());
                }
            }
            catch (FormatException ex)
            {
                Console.WriteLine("Khon gduoc nhap ki tu cho mang so");
            }
            catch (OverflowException ex)
            {
                Console.WriteLine("Gia tri nhap vao vuot qua mien 0-255");
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine("Chi so mang vuot qua gioi han cua mang");
            }

            //in mảng
            Console.WriteLine("Mang vua nhap la:");
            for (int i = 0; i < a.Length; i++)
                Console.WriteLine("a[{0}] = {1}", i + 1, a[i]);
        }
    }
}