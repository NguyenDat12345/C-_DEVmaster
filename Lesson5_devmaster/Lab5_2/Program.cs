namespace Lab5_2
{
    internal class Program
    {
        /// <summary>
        /// thao tac voi mang 2 chieu
        /// - khai bao mang 2 chieu 4x3 (số nguyên có 2 chữ số ngẫu nhiên)
        /// - duyet mang 2 chieu
        /// - in các phần tử trong mảng 2 chiều
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            Console.WriteLine("khai bao va khoi tao mang 2 chieu 4x3 (so nguyen co 2 chu so ngau nhien)");
            int[,] arr = new int[4, 3];
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    arr[i, j] = new Random().Next(10, 100);
                }
            }

            //in cac phan tu trong mang 2 chieu
            Console.WriteLine("In mảng");
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    Console.Write(arr[i, j] + "\t");
                }
                Console.WriteLine();
            }

            //tim phan tu lon nhat trong mang 2 chieu
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                int max = arr[i, 0];
                for (int j = 1; j < arr.GetLength(1); j++)
                {
                    if (arr[i, j] > max)
                    {
                        max = arr[i, j];
                    }
                }
                Console.WriteLine($"Phần tử lớn nhất hàng {i} là {max}");


            }
            //Các phần tử có chỉ số hàng bằng chỉ số cột
            for (int i = 0; i < arr.GetLength(1); i++)
            {
                for (int j = 0; j < arr.GetLength(0); j++)
                {
                    if (i == j)
                    {
                        Console.WriteLine($"Phần tử có chỉ số hàng bằng chỉ số cột: arr[{i},{j}] = {arr[i, j]}");
                    }
                }
            }

            //In các phần tử trên biến(in theo ma trận)
            Console.WriteLine("In các phần tử trên biến (in theo ma trận)");
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    Console.Write(arr[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }
    }
}