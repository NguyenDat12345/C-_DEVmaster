namespace BaiTap7_4
{
    class Lecture
    {
        public string Name { get; set; }

        private double salary;
        public double Salary
        {
            get { return salary; }
            set
            {
                if (value < 60000)
                {
                    throw new AmountException("Luong phai lon hon hoac bang 60000$.");
                }
                salary = value;
            }
        }

        private double bonus;
        public double Bonus
        {
            get { return bonus; }
            set
            {
                if (value > 10000)
                {
                    throw new AmountException("Thuong khong duoc vuot qua 10000$.");
                }
                bonus = value;
            }
        }
    }

    //tạo lớp custom exception AmountException để điều khiển nghiệp vụ
    //khi giảng viên lương (salary) thấp hơn 60000$
    //hoặc thưởng (bonus) nhiều hơn 10000$
    class AmountException : Exception
    {
        public AmountException(string message) : base(message)
        {

        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Lecture lecture = new Lecture();
            Console.Write("Nhap ten giang vien: ");
            lecture.Name = Console.ReadLine();
            // Nhập lương
            while (true)
            {
                try
                {
                    Console.Write("Nhap luong: ");
                    lecture.Salary = Convert.ToDouble(Console.ReadLine());
                    break; // Nhập đúng thì thoát vòng lặp
                }
                catch (AmountException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (FormatException)
                {
                    Console.WriteLine("Luong phai la mot so.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Gia tri nhap vao qua lon.");
                }
            }
            // Nhập thưởng
            while (true)
            {
                try
                {
                    Console.Write("Nhap thuong: ");
                    lecture.Bonus = Convert.ToDouble(Console.ReadLine());
                    break; // Nhập đúng thì thoát vòng lặp
                }
                catch (AmountException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (FormatException)
                {
                    Console.WriteLine("Thuong phai la mot so.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Gia tri nhap vao qua lon.");
                }
            }
            Console.WriteLine($"Thong tin giang vien: Ten: {lecture.Name}, Luong: {lecture.Salary}, Thuong: {lecture.Bonus}");
        }
    }
}