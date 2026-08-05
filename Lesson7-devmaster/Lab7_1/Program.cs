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
            Console.WriteLine("Nha phan phoi:");
            Console.WriteLine($"Ten: {dealer.Name}");
            Console.WriteLine($"Email: {dealer.Email}");
            Console.WriteLine($"So dien thoai: {dealer.Phone}");
            Console.WriteLine("===========================================");

            //Tạo mới sản phẩm nằm trong namespace Store
            StoreItem si = new StoreItem();

            //gán giá trị
            si.itemNo = 576283;
            si.itemName = "Fanta";
            si.itemPrice = 12000m;

            //in thông tin
            Console.WriteLine("San pham:");
            Console.WriteLine($"Ma san pham: {si.itemNo}");
            Console.WriteLine($"Ten san pham: {si.itemName}");
            Console.WriteLine($"Gia san pham: {si.itemPrice} VND");
            Console.WriteLine();

            Console.Read();
        }
    }
}