using Business;
using Business.Dealership;

namespace Lab7_2
{
    class Program
    {
        static void Main(string[] args)
        {
            //Tạo mới đối tượng house trong namespace Business
            House h = new House();

            //gán giá trị
            h.HouseNo = "H001";
            h.Price = 1500000000;

            //in thông tin nhà ở
            Console.WriteLine("Nhà ở:");
            Console.WriteLine($"Mã nhà: {h.HouseNo}");
            Console.WriteLine($"Giá nhà: {h.Price} VND");
            Console.WriteLine();

            //Tạo mới đối tượng car trong namespace con Business.Dealership
            Car c = new Car();

            //gán giá trị
            c.CarNo = "C001";
            c.Price = 800000000;

            //in thông tin xe
            Console.WriteLine("Xe:");
            Console.WriteLine($"Mã xe: {c.CarNo}");
            Console.WriteLine($"Giá xe: {c.Price} VND");
            Console.WriteLine();
        }
    }
}