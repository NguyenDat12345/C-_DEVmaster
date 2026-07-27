using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //tạo một nhân viên
            Staff staff = new Staff();
            object obj1 = "Bach khoa Abtech";

            //gọi các hành động
            staff.Insert(obj1);
            staff.Delete(obj1);
            staff.Update(obj1);
            staff.Display(obj1);

            //tạo một sinh viên
            Student st = new Student() { ID = "A23", Name = "Nguyen Van A", Age = 20 };
            //hiển thị thông tin sinh viên
            st.Display(st);
        }
    }
}