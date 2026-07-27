// See https://aka.ms/new-console-template for more information
using System.ComponentModel.DataAnnotations;
using Lab3_1;

namespace LAB3_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //tao doi tuong car1 tu lop Car
            Car car1 = new Car();

            //gan gia tri cho cac truong
            car1.make = "Toyota";
            car1.model = "MR2";
            car1.color = "Red";
            car1.year = 2020;

            //hien thi thong tin
            Console.WriteLine("Thong tin xe:");
            Console.WriteLine("Hang xe: " + car1.make);
            Console.WriteLine("Dong xe: " + car1.model);
            Console.WriteLine("Mau xe: " + car1.color);
            Console.WriteLine("Nam san xuat: " + car1.year);

            //goi phuong thuc
            car1.Start();
            car1.Stop();
        }
    }
}
