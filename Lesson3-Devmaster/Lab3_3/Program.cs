// See https://aka.ms/new-console-template for more information
using Lab3_3;

namespace Lab3_3
{
    public class Program 
    {
        static void Main(string[] args)
        {
            //tạo đối tượng
            StudentModel action = new StudentModel();
            //gọi phương thức lấy tất cả sinh viên
            List<Student> listall = action.GetStudents();
            //hiển thị 
            foreach (var item in listall)
            {
                item.Display();
                Console.WriteLine("--------------");
            }
            
            //gọi phương thức lấy sinh viên theo id
            Student st = action.GetStudent(2);

            //hiển thị
            st.Display();

            //gọi phương thức lấy sinh viên theo tuổi từ 20 đến 25
            List<Student> listage = action.GetStudent(20, 25);
            //hiển thị
            foreach (var item in listage)
            {
                Console.WriteLine("Các sinh viên 20 đến 25 tuổi");
                item.Display();
                Console.WriteLine("--------------");
            }
        }
    }
}
