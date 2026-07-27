using System;

namespace Bai5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Bai 5.1");
            // khởi tạo mảng 1 chiều nhẫu nhiên gồm 10 nguyên tử
            Random rand = new Random();
            int[] arr = new int[10];

            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = rand.Next(-100, 100);
            }

            // tìm phần tử nhỏ nhất trong mảng
            int min = arr[0];
            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] < min)
                {
                    min = arr[i];
                }
            }
            Console.WriteLine($"Phần tử nhỏ nhất trong mảng là: {min}");

            // đảo ngược mảng (phiên bản đảo ban đầu)
            Array.Reverse(arr);
            Console.WriteLine("Mảng sau khi đảo ngược:");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + (i < arr.Length - 1 ? ", " : ""));
            }

            // sắp xếp mảng theo thứ tự tăng dần
            Array.Sort(arr);
            Console.WriteLine("\nMảng sau khi sắp xếp theo thứ tự tăng dần:");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + (i < arr.Length - 1 ? ", " : ""));
            }

            // sắp xếp mảng theo thứ tự giảm dần (từ mảng đã sắp xếp tăng)
            Array.Reverse(arr);
            Console.WriteLine("\nMảng sau khi sắp xếp theo thứ tự giảm dần:");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + (i < arr.Length - 1 ? ", " : ""));
            }

            // tìm phần tử là số nguyên tố trong mảng
            Console.WriteLine("\nSố nguyên tố trong mảng là: ");
            bool anyPrime = false;
            for (int i = 0; i < arr.Length; i++)
            {
                if (IsPrime(arr[i]))
                {
                    if (anyPrime) Console.Write(", ");
                    Console.Write(arr[i]);
                    anyPrime = true;
                }
            }
            if (!anyPrime) Console.Write("\nKhông có số nguyên tố");

            //in ra số lượng các số nguyên dương liên tiếp nhiều nhất
            int maxCount = 0;
            int currentCount = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] > 0)
                {
                    currentCount++;
                    if (currentCount > maxCount)
                    {
                        maxCount = currentCount;
                    }
                }
                else
                {
                    currentCount = 0;
                }
            }
            Console.WriteLine($"\nSố lượng các số nguyên dương liên tiếp nhiều nhất là: {maxCount}");

            //Tính trung bình cộng của các phần tử dương
            int sumPositive = 0;
            int countPositive = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] > 0)
                {
                    sumPositive += arr[i];
                    countPositive++;
                }
            }
            if (countPositive > 0)
            {
                double averagePositive = (double)sumPositive / countPositive;
                Console.WriteLine($"Trung bình cộng của các phần tử dương là: {averagePositive}");
            }
            else
            {
                Console.WriteLine("Không có phần tử dương trong mảng.");
            }

            //kiểm tra xem mảng có phải chứa các phần tử âm dương, đan xen nhau hay không
            bool isAlternating = true;
            for (int i = 0; i < arr.Length - 1; i++)
            {
                if ((arr[i] >= 0 && arr[i + 1] >= 0) || (arr[i] < 0 && arr[i + 1] < 0))
                {
                    isAlternating = false;
                    break;
                }
            }
            if (isAlternating)
            {
                Console.WriteLine("Mảng chứa các phần tử âm dương đan xen nhau.");
            }
            else
            {
                Console.WriteLine("Mảng không chứa các phần tử âm dương đan xen nhau.");
            }

        }

        private static bool IsPrime(int n)
        {
            if (n <= 1) return false;
            if (n == 2) return true;
            if (n % 2 == 0) return false;
            int limit = (int)Math.Sqrt(n);
            for (int i = 3; i <= limit; i += 2)
            {
                if (n % i == 0) return false;
            }
            return true;
        }
    }
}
