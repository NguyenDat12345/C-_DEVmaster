namespace BaiTap7_3
{
    class Program
    {
        public class InvalidMarkException : Exception
        {
            public InvalidMarkException()
                : base("Diem chi trong khoang tu 0 den 10") { }
        }

        class Student
        {
            // Them Id
            public string Id { get; set; }

            public string Name { get; set; }

            // TheoryMark
            private double theoryMark;
            public double TheoryMark
            {
                get { return theoryMark; }
                set
                {
                    if (value < 0 || value > 10)
                    {
                        throw new InvalidMarkException();
                    }
                    theoryMark = value;
                }
            }

            // LabMark
            private double labMark;
            public double LabMark
            {
                get { return labMark; }
                set
                {
                    if (value < 0 || value > 10)
                    {
                        throw new InvalidMarkException();
                    }
                    labMark = value;
                }
            }
        }

        static void Main(string[] args)
        {
            Student student = new Student();

            Console.Write("Nhap ID sinh vien: ");
            student.Id = Console.ReadLine();

            Console.Write("Nhap ten sinh vien: ");
            student.Name = Console.ReadLine();

            // Nhập điểm lý thuyết
            while (true)
            {
                try
                {
                    Console.Write("Nhap diem ly thuyet: ");
                    student.TheoryMark = Convert.ToDouble(Console.ReadLine());
                    break; // Nhập đúng thì thoát vòng lặp
                }
                catch (InvalidMarkException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (FormatException)
                {
                    Console.WriteLine("Diem phai la mot so.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Gia tri nhap vao qua lon.");
                }
            }

            // Nhập điểm thực hành
            while (true)
            {
                try
                {
                    Console.Write("Nhap diem thuc hanh: ");
                    student.LabMark = Convert.ToDouble(Console.ReadLine());
                    break; // Nhập đúng thì thoát vòng lặp
                }
                catch (InvalidMarkException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (FormatException)
                {
                    Console.WriteLine("Diem phai la mot so.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Gia tri nhap vao qua lon.");
                }
            }

            Console.WriteLine("\n===== THONG TIN SINH VIEN =====");
            Console.WriteLine("ID: " + student.Id);
            Console.WriteLine("Ten: " + student.Name);
            Console.WriteLine("Diem ly thuyet: " + student.TheoryMark);
            Console.WriteLine("Diem thuc hanh: " + student.LabMark);

            Console.ReadKey();
        }
    }
}