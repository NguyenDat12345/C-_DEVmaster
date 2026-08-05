namespace Lab7_3
{
    class Program
    {
        static void Main(string[] args)
        {
            // Khai báo mảng
            byte[] a = new byte[5];

        //nhập mảng
        Nhap:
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
                Console.WriteLine("Khong duoc nhap ki tu cho mang so");
                Console.WriteLine("Nhap lai tu dau");
                goto Nhap;
            }
            catch (OverflowException ex)
            {
                Console.WriteLine("Gia tri nhap vao vuot qua mien 0-255");
                Console.WriteLine("Nhap lai tu dau");
                goto Nhap;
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