using Store;

namespace Lab7_1
{
    class Program
    {
        static void Main(string[] args)
        {
            //Tạo mới nhà phân phối cung cấp đầy đủ namespace
            Supply.Manufacturer dealer = new Supply.Manufacturer();

            //gán giá trị
            dealer.Name = "Coca Cola";
            dealer.Email = "cocacola@gmail.com";
            dealer.Phone = "0123456789";

            //in thông tin nhà phân phối
            Console.WriteLine("Nhà phân phối:");
            Console.WriteLine($"Tên: {dealer.Name}");
            Console.WriteLine($"Email: {dealer.Email}");
            Console.WriteLine($"Số điện thoại: {dealer.Phone}");
            Console.WriteLine();

            //Tạo mới sản phẩm nằm trong namespace Store
            StoreItem si = new StoreItem();

            //gán giá trị
            si.itemNo = 576283;
            si.itemName = "Fanta";
            si.itemPrice = 12000m;

            //in thông tin
            Console.WriteLine("Sản phẩm:");
            Console.WriteLine($"Mã sản phẩm: {si.itemNo}");
            Console.WriteLine($"Tên sản phẩm: {si.itemName}");
            Console.WriteLine($"Giá sản phẩm: {si.itemPrice} VND");
            Console.WriteLine();

            Console.Read();
        }
    }
}