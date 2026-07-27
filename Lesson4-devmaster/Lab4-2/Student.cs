using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_2
{
    abstract class Student
    {
        protected string name;
        protected int year;
        //phương thức khởi tạo
        public Student(string name, int year)
        {
            this.name = name;
            this.year = year;
        }

        //phương thức hển thị thông tin
        public virtual void Display()
        {
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Year: " + year);
        }

        public abstract double Average();
    }
}
