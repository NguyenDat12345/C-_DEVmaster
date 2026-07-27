namespace Bai5_2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Bai 5.2");
            // khởi tạo mảng 2 chiều 4x4 ngâu nhiên
            Random rand = new Random();
            int[,] arr = new int[4, 4];

            //in mảng theo hàng cột
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    arr[i, j] = rand.Next(1, 100);
                    Console.Write(arr[i, j] + "\t");
                }
                Console.WriteLine();
            }

            //tính tông các phần tử trong mảng có chỉ số hàng bằng chỉ số cột
            int sum = 0;
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    if (i == j)
                    {
                        sum += arr[i, j];
                    }
                }
            }
            Console.WriteLine($"Tổng các phần tử có chỉ số hàng bằng chỉ số cột là: {sum}");

            //in ra các phần tử nhỏ nhất trên cột
            for (int j = 0; j < arr.GetLength(1); j++)
            {
                int min = arr[0, j];
                for (int i = 1; i < arr.GetLength(0); i++)
                {
                    if (arr[i, j] < min)
                    {
                        min = arr[i, j];
                    }
                }
                Console.WriteLine($"Phần tử nhỏ nhất cột {j} là: {min}");
            }

            //liệt kê các phần tử chia hết cho 7
            Console.WriteLine("Các phần tử chia hết cho 7 là: ");
            bool anyDivisibleBy7 = false;
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    if (arr[i, j] % 7 == 0)
                    {
                        if (anyDivisibleBy7) Console.Write(", ");
                        Console.Write(arr[i, j]);
                        anyDivisibleBy7 = true;
                    }
                }
            }
            if (!anyDivisibleBy7) Console.Write("Không có phần tử nào chia hết cho 7");

            //tìm tổng các phần tử trên đường viền của mảng
            int borderSum = 0;
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    if (i == 0 || i == arr.GetLength(0) - 1 || j == 0 || j == arr.GetLength(1) - 1)
                    {
                        borderSum += arr[i, j];
                    }
                }
            }
            Console.WriteLine($"\nTổng các phần tử trên đường viền của mảng là: {borderSum}");

            //chuyển thành mảng 1 chiều và sắp xếp theo thứ tự tăng dần
            int[] arr1D = new int[arr.GetLength(0) * arr.GetLength(1)];
            int index = 0;
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    arr1D[index++] = arr[i, j];
                }
            }
            Array.Sort(arr1D);

        }
    }
}