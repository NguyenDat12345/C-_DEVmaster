using System;

namespace Lesson2_CSharp_devmaster
{
    /// <summary>
    /// tính tổng các số chẵn và không chia hết cho 3 từ 1 đến 100
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            //khai báo biến
            int sum = 0;

            //duyệt các số từ 1 đến 100
            for (int i = 1; i <= 100; i++)
            {
                if (i % 2 == 0 && i % 3 != 0)//kiểm tra số chẵn và không chia hết cho 3
                {
                    sum += i;//tính tổng
                }
            }

            //in ra kết quả
            Console.WriteLine("Tong cac so chan va khong chia het cho 3 tu 1 den 100 la: " + sum);

            Console.ReadLine();
        }
    }
}