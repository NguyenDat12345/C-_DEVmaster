using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TvcDictionaryDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Dictionary Demo");
            Dictionary<int, Student> dicStudent = new Dictionary<int, Student>();
            //nhập sinh viên
            int i = 1;
            do
            {
                Console.WriteLine("Nhap thong tin sinh vien thu" + i);
                Student student = new Student();
                Console.Write("Nhap ID (Nhap 0 de ket thuc): ");
                student.id = int.Parse(Console.ReadLine());
                if (student.id = 0) break;
                Console.Write("Fullname: ");
                student.fullname = Console.ReadLine();
                Console.Write("Age: ");
                student.age = Console.ReadLine();
            }while (true);
            Console.WriteLine("Danh sach: ");
            foreach (var item in dicStudent.Values) 
            {
                Console.WriteLine(item.ToString());
            }

            //Sắp xếp theo tuổi giảm dần
            Console.WriteLine("Sap xep theo tuoi giam dan: ");
            var sortAge = dicStudent.OrderByDescending(item => item.Value.age)
                .ToDictionary(
                    item => item.Key,
                    item => item.Value
                );
            Console.WriteLine("Danh sach: ");
            foreach (var item in sortAge.Values)
            {
                Console.WriteLine(item.ToString());
            }
        }
    }
}
