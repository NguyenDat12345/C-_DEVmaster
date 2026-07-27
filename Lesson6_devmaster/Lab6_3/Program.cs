using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //khai báo và khởi tạo danh sách sinh viên sử dụng List generic
            List<Student> List = new List<Student>()
            {
                new Student{ StudentID="S001", FirstName="Nguyen Ha", LastName="An", Avg=8 },
                new Student{ StudentID="S002", FirstName="Tran Van", LastName="Binh", Avg=6.5 },
                new Student{ StudentID="S003", FirstName="Le Thi", LastName="Chi", Avg=9 },
                new Student{ StudentID="S004", FirstName="Pham Van", LastName="Dung", Avg=5.5 },
                new Student{ StudentID="S005", FirstName="Hoang Thi", LastName="Yen", Avg=7 },
                new Student{ StudentID="S006", FirstName="Vu Van", LastName="Phong", Avg=8.5 }
            };

            //in danh sách sinh viên
            Console.WriteLine("Student list:");
            foreach (Student st in List)
            {
                Console.WriteLine(st);
            }

            //tìm sinh viên có điểm trung bình cao nhất
            double max = List[0].Avg;
            Student stmax = List[0];
            foreach (var st in List)
            {
                if (st.Avg > max)
                {
                    max = st.Avg;
                    stmax = st;
                }
            }

            //in kết quả
            Console.WriteLine("\nStudent with highest average score:");
            Console.WriteLine(stmax);
        }
    }
}
