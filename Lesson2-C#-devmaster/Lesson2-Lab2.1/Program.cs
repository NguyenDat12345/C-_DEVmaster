using System;

namespace Lesson2_CSharp_devmaster
{
    /// <summary>
    /// tính tiền điện 
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            //khai báo biến
            string Name;
            int number;
            double money = 0;

            //Nhập thông tin từ bàn phím
            Console.Write("Nhap ten Thue bao: ");
            Name = Console.ReadLine();
            Console.Write("Nhap so dien tieu thu: ");
            number = Convert.ToInt32(Console.ReadLine());

            //tính tiền điện
            if (number <= 30)
            {
                money = 30;
            }
            else if (number > 30 && number <= 50)
            {
                money = 30 + (number - 30) * 1.2;
            }
            else if (number > 50)
            {
                money = 30 + 20 *1.2 + (number - 50) * 1.5;
            }

            // In ra thông tin cùng số tiền điện
            Console.WriteLine("\n Thong tin Thue bao:");
            Console.WriteLine("Ten Thue bao: " + Name);
            Console.WriteLine("So dien tieu thu: " + number);
            Console.WriteLine("So tien dien phai tra: ${0:C}", money);

            // Giữ cửa sổ console mở
            Console.ReadLine();
        }
    }
}