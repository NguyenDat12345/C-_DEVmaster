// See https://aka.ms/new-console-template for more information
namespace lesson3_devmaster
{
    //class Student
    //{
    //    private string id;
    //    private string name;
    //    private double mark1, mark2, mark3;

    //    //khai bao thuoc tinh
    //    public string Id
    //    {
    //        get { return id; }
    //        set { id = value; }
    //    }
    //    public string Name
    //    {
    //        get { return name; } 
    //        set { name = value; }
    //    }
    //    //phuong thuc khong tham so va khong tra ve
    //    public void Display()
    //    {

    //    }
    //    //phuong thuc khong tham so va tra ve gia tri kieu double
    //    public double Average()
    //    {
    //        return (mark1 + mark2 + mark3) / 3;
    //    }
    //    //phuong thuc co tham so va tra ve giu lieu kieu nguyen
    //    public int Add(int a, int b)
    //    {
    //        return a + b;
    //    }

    //    static void Main(string[] args)
    //    {
    //        Student student = new Student();
    //        //truy xuat thuoc tinh
    //        student.Id = "S001";
    //        //truy xuat cac truong
    //        student.name = "Nguyen Van A";
    //        student.mark1 = 8.5;
    //        student.mark2 = 7.0;
    //        student.mark3 = 9.0;
    //        //goi phuong thuc
    //        student.Display();
    //        double avg = student.Average();
    //        int sum = student.Add(5, 10);
    //    }

    //}

    class Number
    {
        public static void Swap(int a, int b)
        {
            int tg = a;
            a = b;
            b = tg;
        }

        public static void Swap(ref int a, ref int b)
        {
            int tg = a;
            a = b;
            b = tg;
        }

        public static void Cal(out double area, double r)
        {
            area = 3.14 * r * r;
        }

        public static void Main(string[] args)
        {
            int a=10, b=20;
            double area;

            //truyen tham tri
            Swap(a, b);
            Console.WriteLine($"a={a}, b={b}");
            //truyen tham chieu dung tu khoa ref
            Swap(ref a, ref b);
            Console.WriteLine($"a={a}, b={b}");
            //truyen tham so dung tu khoa out
            Cal(out area, 5);
            Console.WriteLine($"Dien tich hinh tron r=5 la: {area}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
