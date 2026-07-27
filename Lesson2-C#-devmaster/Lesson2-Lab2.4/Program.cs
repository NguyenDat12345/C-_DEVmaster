using System;

namespace Lesson2_CSharp_devmaster
{
    /// <summary>
    /// In ra số nguyên tố từ 2 đến 100
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            //khai báo biến
            bool check;
            Console.WriteLine("Cac so nguyen to tu 2 den 100 la: ");
            //duyệt các số nguyên tố từ 2 đến 100
            for (int i = 2; i <= 100; i++)
            {
                check = true;// giả sử i là số nguyên tố
                for (int j = 2; j <= i/2; j++)// duyệt 2-j/2
                {
                    if (i % j == 0) // nếu i chia hết cho j thì i không phải số nguyên tố
                    {
                        check = false;//thì i không phải số nguyên tố
                        break;//thoát khỏi vòng lặp
                    }
                }
                if (check)// nếu i là số nguyên tố thì in ra màn hình
                {
                    Console.Write(i + " ");
                }
            }
        }
    }
}