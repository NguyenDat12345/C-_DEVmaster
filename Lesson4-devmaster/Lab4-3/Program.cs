using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //tạo đối tượng hình tròn và hình chữ nhật
            Circle circle = new Circle();
            Rectangle rectangle = new Rectangle();
            //nhập dữ liệu cho hình tròn và hình chữ nhật
            Console.WriteLine("Nhap thong tin hinh tron:");
            circle.InputData();
            Console.WriteLine("Nhap thong tin hinh chu nhat:");
            rectangle.InputData();
            //hiển thị kết quả tính diện tích và chu vi của hình tròn
            Console.WriteLine("\nThong tin hinh tron:");
            Console.WriteLine("Dien tich: " + circle.Area());
            Console.WriteLine("Chu vi: " + circle.Circumference());
            //hiển thị kết quả tính diện tích và chu vi của hình chữ nhật
            Console.WriteLine("\nThong tin hinh chu nhat:");
            Console.WriteLine("Dien tich: " + rectangle.Area());
            Console.WriteLine("Chu vi: " + rectangle.Circumference());
            Console.ReadKey();
        }
    }
}