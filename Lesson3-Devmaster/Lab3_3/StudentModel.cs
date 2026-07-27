using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab3_3;

namespace Lab3_3
{
    internal class StudentModel
    {
        //khai bao tap hop cac sinh vien
        List<Student> liststudents;

        //phuong thuc khoi tao
        public StudentModel()
        {
            this.liststudents = new List<Student>
            {
                new Student { Id = 1, Name = "Nguyen Van A", Age = 20 },
                new Student { Id = 2, Name = "Tran Thi B", Age = 21 },
                new Student { Id = 3, Name = "Le Van C", Age = 22 },
                new Student { Id = 4, Name = "Pham Thi D", Age = 23 },
                new Student { Id = 5, Name = "Hoang Van E", Age = 24 }
            };
        }

        #region các phương thức overloading
        //phuong thuc trả về danh sách sinh vien
        public List<Student> GetStudents()
        {
            return this.liststudents;
        }
        //phuong thuc tra ve sinh vien theo id
        public Student GetStudent(int id)
        {
            Student st = null;
            foreach (var item in liststudents)
            {
                if (item.Id == id)
                    st = item;
            }
            return st;
        }

        //phuong thuc tra ve sinh vien theo tuoi tu x den y
        public List<Student> GetStudent(int x, int y)
        {
            List<Student> result = new List<Student>();
            foreach (var item in liststudents)
            {
                if (item.Age >= x && item.Age <= y)
                    result.Add(item);
            }
            return result;
        }
        #endregion
    }
}
