using Lab5_3;
namespace Lab5_3
{
    internal class Program
    {
        /// <summary>
        /// Sử dụng lớp Student với chỉ mục đơn và chỉ mục kép
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            Student st = new Student(3, 2);
            //sử dụng chỉ mục đơn để truy cập thành phần mảng
            st[0] = "Nguyen Van A";
            st[0, 0] = 9.5;
            st[0, 1] = 10;
            st[1] = "Nguyen Van B";
            st[1, 0] = 8.5;
            st[1, 1] = 9;
            st[2] = "Nguyen Van C";
            st[2, 0] = 7.5;
            st[2, 1] = 8;

            //in ra thông tin sinh viên
            Console.WriteLine("Thong tin sinh vien:");
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Ten sinh vien: {st[i]}");
                Console.WriteLine("Điem: ");
                for (int j = 0; j < 2; j++)
                {
                    Console.WriteLine($"Mon {j + 1}: {st[i, j]}");
                }
                Console.WriteLine();
            }
        }
    }
}