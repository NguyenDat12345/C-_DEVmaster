using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLySanPham
{
    class Program
    {
        static ProductRepository repository = new ProductRepository();

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            while (true)
            {
                Console.WriteLine("\n========== QUẢN LÝ SẢN PHẨM ==========");
                Console.WriteLine("1. Thêm sản phẩm");
                Console.WriteLine("2. Hiển thị sản phẩm");
                Console.WriteLine("3. Cập nhật sản phẩm");
                Console.WriteLine("4. Xóa sản phẩm");
                Console.WriteLine("5. Tìm theo mã");
                Console.WriteLine("6. Tìm gần đúng theo tên");
                Console.WriteLine("7. Lọc theo danh mục");
                Console.WriteLine("8. Sản phẩm sắp hết hàng");
                Console.WriteLine("9. Sắp xếp theo giá");
                Console.WriteLine("10. Tổng giá trị tồn kho");
                Console.WriteLine("11. Thống kê theo danh mục");
                Console.WriteLine("12. Quản lý tag");
                Console.WriteLine("0. Thoát");

                Console.Write("Chọn chức năng: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddProduct();
                        break;

                    case "2":
                        DisplayAll();
                        break;

                    case "3":
                        UpdateProduct();
                        break;

                    case "4":
                        DeleteProduct();
                        break;

                    case "5":
                        FindById();
                        break;

                    case "6":
                        SearchByName();
                        break;

                    case "7":
                        FilterCategory();
                        break;

                    case "8":
                        LowStock();
                        break;

                    case "9":
                        SortByPrice();
                        break;

                    case "10":
                        TotalInventory();
                        break;

                    case "11":
                        Statistics();
                        break;

                    case "12":
                        DisplayTags();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ!");
                        break;
                }
            }
        }


        // =================================
        // 1. THÊM
        // =================================
        static void AddProduct()
        {
            Console.Write("Mã sản phẩm: ");
            string id = Console.ReadLine();

            // Kiểm tra mã trùng trước khi nhập tiếp
            if (repository.GetById(id) != null)
            {
                Console.WriteLine("Mã sản phẩm đã tồn tại!");
                return;
            }

            Console.Write("Tên sản phẩm: ");
            string name = Console.ReadLine();

            Console.Write("Danh mục: ");
            string category = Console.ReadLine();

            Console.Write("Giá bán: ");
            double price = double.Parse(Console.ReadLine());

            Console.Write("Số lượng tồn: ");
            int quantity = int.Parse(Console.ReadLine());

            Console.Write("Nhà cung cấp: ");
            string supplier = Console.ReadLine();

            Console.Write("Nhập tag, cách nhau bằng dấu phẩy: ");
            string tagInput = Console.ReadLine();

            List<string> tagList = new List<string>();

            string[] tagArray = tagInput.Split(',');

            foreach (string tag in tagArray)
            {
                string tagName = tag.Trim();

                if (tagName != "")
                {
                    tagList.Add(tagName);
                }
            }

            Product product = new Product(
                id,
                name,
                category,
                price,
                quantity,
                supplier,
                tagList
            );

            repository.Add(product);
        }


        // =================================
        // 2. HIỂN THỊ
        // =================================
        static void DisplayAll()
        {
            Console.WriteLine("\n===== DANH SÁCH SẢN PHẨM =====");

            foreach (Product product in repository.GetAll())
            {
                product.Display();
            }
        }


        // =================================
        // 3. CẬP NHẬT
        // =================================
        static void UpdateProduct()
        {
            Console.Write("Nhập mã sản phẩm cần cập nhật: ");
            string id = Console.ReadLine();

            Product oldProduct = repository.GetById(id);

            if (oldProduct == null)
            {
                Console.WriteLine("Không tìm thấy sản phẩm!");
                return;
            }

            Console.Write("Tên mới: ");
            string name = Console.ReadLine();

            Console.Write("Danh mục mới: ");
            string category = Console.ReadLine();

            Console.Write("Giá mới: ");
            double price = double.Parse(Console.ReadLine());

            Console.Write("Số lượng mới: ");
            int quantity = int.Parse(Console.ReadLine());

            Console.Write("Nhà cung cấp mới: ");
            string supplier = Console.ReadLine();

            Console.Write("Tag mới: ");
            string tagInput = Console.ReadLine();

            List<string> tagList = new List<string>();

            foreach (string tag in tagInput.Split(','))
            {
                if (tag.Trim() != "")
                {
                    tagList.Add(tag.Trim());
                }
            }

            Product newProduct = new Product(
                id,
                name,
                category,
                price,
                quantity,
                supplier,
                tagList
            );

            if (repository.Update(newProduct))
            {
                Console.WriteLine("Cập nhật thành công!");
            }
        }


        // =================================
        // 4. XÓA
        // =================================
        static void DeleteProduct()
        {
            Console.Write("Nhập mã cần xóa: ");
            string id = Console.ReadLine();

            if (repository.Delete(id))
            {
                Console.WriteLine("Xóa thành công!");
            }
            else
            {
                Console.WriteLine("Không tìm thấy sản phẩm!");
            }
        }


        // =================================
        // 5. TÌM THEO MÃ
        // =================================
        static void FindById()
        {
            Console.Write("Nhập mã sản phẩm: ");
            string id = Console.ReadLine();

            Product product = repository.GetById(id);

            if (product != null)
            {
                product.Display();
            }
            else
            {
                Console.WriteLine("Không tìm thấy!");
            }
        }


        // =================================
        // 6. TÌM GẦN ĐÚNG THEO TÊN
        // =================================
        static void SearchByName()
        {
            Console.Write("Nhập tên cần tìm: ");
            string name = Console.ReadLine();

            List<Product> result =
                repository.SearchByName(name);

            foreach (Product product in result)
            {
                product.Display();
            }

            if (result.Count == 0)
            {
                Console.WriteLine("Không tìm thấy!");
            }
        }


        // =================================
        // 7. LỌC THEO DANH MỤC
        // =================================
        static void FilterCategory()
        {
            Console.Write("Nhập danh mục: ");
            string category = Console.ReadLine();

            List<Product> result =
                repository.FilterByCategory(category);

            foreach (Product product in result)
            {
                product.Display();
            }

            if (result.Count == 0)
            {
                Console.WriteLine("Không có sản phẩm!");
            }
        }


        // =================================
        // 8. SẮP HẾT HÀNG
        // =================================
        static void LowStock()
        {
            Console.Write("Nhập mức tồn kho: ");
            int limit = int.Parse(Console.ReadLine());

            List<Product> result =
                repository.LowStock(limit);

            foreach (Product product in result)
            {
                product.Display();
            }
        }


        // =================================
        // 9. SẮP XẾP THEO GIÁ
        // =================================
        static void SortByPrice()
        {
            List<Product> result =
                repository.SortByPrice();

            foreach (Product product in result)
            {
                product.Display();
            }
        }


        // =================================
        // 10. TỔNG GIÁ TRỊ TỒN KHO
        // =================================
        static void TotalInventory()
        {
            double total =
                repository.TotalInventoryValue();

            Console.WriteLine(
                $"Tổng giá trị tồn kho: {total:N0} VNĐ");
        }


        // =================================
        // 11. THỐNG KÊ
        // =================================
        static void Statistics()
        {
            Console.WriteLine("\n===== THỐNG KÊ =====");

            repository.StatisticsByCategory();
        }


        // =================================
        // 12. TAG
        // =================================
        static void DisplayTags()
        {
            repository.DisplayTags();
        }
    }
}