using System;

namespace Lesson2_CSharp_devmaster
{
    /// <summary>
    /// tính phương trình bâc hai
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Giai phuong trinh bac hai: ax^2 + bx + c = 0");
            //khai báo biến
            double a, b, c, d, x1, x2;
        //Nhập dữ liệu từ bàn phím
        NhapSo:
            Console.Write("Nhap a: ");
            a = Convert.ToDouble(Console.ReadLine());
            Console.Write("Nhap b: ");
            b = Convert.ToDouble(Console.ReadLine());
            Console.Write("Nhap c: ");
            c = Convert.ToDouble(Console.ReadLine());

            if(a == 0) {
                Console.WriteLine("a phai khac 0, hay nhap lai!");
                goto NhapSo;
            }

            //tính delta
            d = b * b - 4 * a * c;

            //tính nghiệm
            if (d < 0)
            {
                Console.WriteLine("Phuong trinh vo nghiem");
            }
            else if (d == 0)
            {
                x1 = -b / (2 * a);
                Console.WriteLine("Phuong trinh co nghiem kep: x1 = x2 = {0}", x1);
            }
            else
            {
                x1 = (-b + Math.Sqrt(d)) / (2 * a);
                x2 = (-b - Math.Sqrt(d)) / (2 * a);
                Console.WriteLine("Phuong trinh co 2 nghiem phan biet:");
                Console.WriteLine("x1 = {0}", x1);
                Console.WriteLine("x2 = {0}", x2);
            }
        }
    }
}