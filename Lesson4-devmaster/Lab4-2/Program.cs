using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //khởi tạo sin viên cao đẳng và in ra thông tin
            Console.WriteLine("Student of College");
            StudentCollage sv1 = new StudentCollage("Hanh", 1992, 9.5, 8, 7);
            sv1.Display();
            Console.WriteLine("Average of score: {0}", sv1.Average());
            //khởi tạo sin viên dai hoc và in ra thông tin
            Console.WriteLine("Student of University");
            StudentCollage sv2 = new StudentUniversity("Thanh", 1991, 8, 9, 8, 9);
            sv2.Display();
            Console.WriteLine("Average of score: {0}", sv2.Average());
        }
    }
}