using System;
namespace Mark
{
    class InvalidMarkException : Exception
    {
        public InvalidMarkException(string? message) : base(message)
        {
        }
    }

    class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public float TheoryMark { get; set; }
        public float LabMark { get; set; }

        public Student(int id, string name, float theoryMark, float labMark)
        {
            // Kiểm tra điểm lý thuyết
            if (theoryMark < 0 || theoryMark > 10)
            {
                throw new InvalidMarkException(
                    $"Điểm lý thuyết không hợp lệ: {theoryMark}. " +
                    "Điểm phải nằm trong khoảng từ 0 đến 10.");
            }

            // Kiểm tra điểm thực hành
            if (labMark < 0 || labMark > 10)
            {
                throw new InvalidMarkException(
                    $"Điểm thực hành không hợp lệ: {labMark}. " +
                    "Điểm phải nằm trong khoảng từ 0 đến 10.");
            }

            Id = id;
            Name = name;
            TheoryMark = theoryMark;
            LabMark = labMark;
        }

    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== Quản lý sinh viên ===");

            // Hợp lệ
            try
            {
                Student student1 = new Student(1, "Nguyễn Văn A", 8.5f, 9.0f);
                Console.WriteLine("Tạo sinh viên thành công:" + student1);
            }
            catch (InvalidMarkException ex)
            {
                Console.WriteLine("Lỗi: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi không xác định: " + ex.Message);
            }

            Console.WriteLine();

            // Điểm lí thuyết > 10
            try
            {
                Student st2 = new Student(2, "Trần Thị B", 11.0f, 8.0f);
                Console.WriteLine("Tạo sinh viên thành công:" + st2);
            }catch (InvalidMarkException ex)
            {
                Console.WriteLine("Lỗi: " + ex.Message);
            }
            Console.WriteLine();

            // Điểm thực hành < 0
            try
            {
                Student st3 = new Student(3, "Lê Văn C", 7.0f, -2.0f);
                Console.WriteLine("Tạo sinh viên thành công:" + st3);
            }
            catch (InvalidMarkException ex)
            {
                Console.WriteLine("Lỗi: " + ex.Message);
            }

            // cả 2 điểm đều sai
            try
            {
                Student st4 = new Student(3, "Lê Văn C", -1.0f, 12.0f);
                Console.WriteLine("Tạo sinh viên thành công:" + st4);
            }
            catch (InvalidMarkException ex)
            {
                Console.WriteLine("Lỗi: " + ex.Message);
            }

            Console.WriteLine("\n=== Kết thúc chương trình ===");

            Console.ReadKey();
        }
    }
}