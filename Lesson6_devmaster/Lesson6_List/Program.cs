using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lesson6_List;

using Leston6_ArrayListObject;

namespace Lesson6_List
{
    internal class Program
    {
        static void Main(string[] args) 
        {
            Console.WriteLine("List Collection");
            List<Student> students = new List<Student>()
            {
                new Student{ID = "S001", Name = "Alice", Age = 20},
                new Student{ID = "S002", Name = "Bob", Age = 27},
                new Student{ID = "S003", Name = "Laze", Age = 21},
                new Student{ID = "S004", Name = "Nam", Age = 30},
                new Student{ID = "S005", Name = "Phong", Age = 22},
            };

            students.Add(new Student{ID = "S006", Name = "Tien", Age=20});
            Console.WriteLine("List student");
            foreach(var st in students)
            {
                Console.WriteLine(st);
            }

        }
    }
}
