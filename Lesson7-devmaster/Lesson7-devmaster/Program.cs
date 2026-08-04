//Sử dụng namespace để tổ chức mã nguồn và tránh xung đột tên lớp trong C#. 

using Electronic.Sony;
using Hr = HumanResourse;

using ES = Electronic.Samsung;

namespace Lesson_7
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Namespace: ");
            Hr.Emlployee emlployee = new Hr.Emlployee("John Doe", 30, "Software Engineer");
            emlployee.DisplayInfo();

            Console.WriteLine("TV: ");
            Electronic.TV tv = new Electronic.TV();
            tv.Display();

            // Sử dụng namespace lồng nhau
            //cách 1
            Electronic.Sony.XperiaZ sonyTv = new Electronic.Sony.XperiaZ();
            sonyTv.Display();

            Electronic.Samsung.Galaxy5 samsungTv = new Electronic.Samsung.Galaxy5();
            samsungTv.Display();

            //cách 2
            XperiaZ sonyTv2 = new Electronic.Sony.XperiaZ();
            sonyTv2.Display();

            //cách 3 dùng bí danh (alias) cho namespace
            ES.Galaxy5 samsungTV = new ES.Galaxy5();
            samsungTV.Display();
        }
    }
}

//tạo một namespace có tên là HumanResourse, trong đó chứa lớp Emlployee. Lớp Emlployee có các thuộc tính Name, Age và Position, cùng với một phương thức DisplayInfo để hiển thị thông tin của nhân viên.
namespace HumanResourse
{
    class Emlployee
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Position { get; set; }
        public Emlployee(string name, int age, string position)
        {
            Name = name;
            Age = age;
            Position = position;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}, Position: {Position}");
        }
    }
}