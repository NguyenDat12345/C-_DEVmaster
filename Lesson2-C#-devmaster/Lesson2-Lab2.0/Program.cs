using System;

namespace Lesson2_CSharp_devmaster
{
    /// <summary>
    /// nhập thông tin sinh viên và tính điểm trung bình
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            //khai báo biến
            int ID;
            string Name;
            double Mark1, Mark2, Mark3, Arg;

            //Nhập dữ liệu từ bàn phím
            Console.Write("Nhap ID: ");
            ID = Convert.ToInt32(Console.ReadLine());
            Console.Write("Nhap Ten: ");
            Name = Console.ReadLine();
            Console.Write("Nhap diem mon 1: ");
            Mark1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Nhap diem mon 2: ");
            Mark2 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Nhap diem mon 3: ");
            Mark3 = Convert.ToDouble(Console.ReadLine());

            //Tính điểm trung bình
            Arg = (Mark1 + Mark2 + Mark3) / 3;

            // In ra thông tin cùng điểm trung bình
            Console.WriteLine("\n Thong tin sinh vien:");
            Console.WriteLine("ID: " + ID);
            Console.WriteLine("Ten: " + Name);
            Console.WriteLine($"Diem mon 1: {Mark1} | Diem mon 2: {Mark2} | Diem mon 3: {Mark3}");
            Console.WriteLine("Diem trung binh: " + Arg);

            // Giữ cửa sổ console mở
            Console.ReadLine();
        }
    }
}