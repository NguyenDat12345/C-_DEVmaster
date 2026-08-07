using System;
using System.Collections.Generic;
using System.Linq;

namespace QuanLySanPham
{
    public class ProductRepository : IRepository<Product>
    {
        // 1. List lưu toàn bộ sản phẩm
        private List<Product> products = new List<Product>();

        // 2. Dictionary tra cứu sản phẩm theo mã
        private Dictionary<string, Product> productDictionary
            = new Dictionary<string, Product>();

        // 3. HashSet lưu tất cả tag không trùng
        private HashSet<string> tags
            = new HashSet<string>();

        // 4. SortedDictionary nhóm sản phẩm theo danh mục
        private SortedDictionary<string, List<Product>> productsByCategory
            = new SortedDictionary<string, List<Product>>();


        // =========================
        // THÊM SẢN PHẨM
        // =========================
        public void Add(Product product)
        {
            // Kiểm tra mã trùng
            if (productDictionary.ContainsKey(product.Id))
            {
                Console.WriteLine("Mã sản phẩm đã tồn tại!");
                return;
            }

            // Thêm vào List
            products.Add(product);

            // Thêm vào Dictionary
            productDictionary.Add(product.Id, product);

            // Thêm các tag vào HashSet
            foreach (string tag in product.Tags)
            {
                tags.Add(tag);
            }

            // Thêm vào SortedDictionary theo danh mục
            if (!productsByCategory.ContainsKey(product.Category))
            {
                productsByCategory[product.Category]
                    = new List<Product>();
            }

            productsByCategory[product.Category].Add(product);

            Console.WriteLine("Thêm sản phẩm thành công!");
        }


        // =========================
        // CẬP NHẬT
        // =========================
        public bool Update(Product product)
        {
            if (!productDictionary.ContainsKey(product.Id))
            {
                return false;
            }

            Product oldProduct = productDictionary[product.Id];

            // Xóa sản phẩm cũ khỏi List
            int index = products.IndexOf(oldProduct);

            if (index != -1)
            {
                products[index] = product;
            }

            // Cập nhật Dictionary
            productDictionary[product.Id] = product;

            // Cập nhật danh mục
            productsByCategory[oldProduct.Category]
                .Remove(oldProduct);

            if (!productsByCategory.ContainsKey(product.Category))
            {
                productsByCategory[product.Category]
                    = new List<Product>();
            }

            productsByCategory[product.Category].Add(product);

            // Cập nhật tag
            RebuildTags();

            return true;
        }


        // =========================
        // XÓA
        // =========================
        public bool Delete(string id)
        {
            if (!productDictionary.ContainsKey(id))
            {
                return false;
            }

            Product product = productDictionary[id];

            // Xóa List
            products.Remove(product);

            // Xóa Dictionary
            productDictionary.Remove(id);

            // Xóa khỏi danh mục
            productsByCategory[product.Category]
                .Remove(product);

            // Xóa danh mục nếu không còn sản phẩm
            if (productsByCategory[product.Category].Count == 0)
            {
                productsByCategory.Remove(product.Category);
            }

            // Cập nhật lại tag
            RebuildTags();

            return true;
        }


        // =========================
        // TÌM THEO MÃ
        // =========================
        public Product? GetById(string id)
        {
            if (productDictionary.ContainsKey(id))
            {
                return productDictionary[id];
            }

            return null;
        }


        // =========================
        // LẤY TẤT CẢ
        // =========================
        public IReadOnlyList<Product> GetAll()
        {
            return products.AsReadOnly();
        }


        // =========================
        // TÌM GẦN ĐÚNG THEO TÊN
        // =========================
        public List<Product> SearchByName(string name)
        {
            return products
                .Where(p => p.Name.Contains(
                    name,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }


        // =========================
        // LỌC THEO DANH MỤC
        // =========================
        public List<Product> FilterByCategory(string category)
        {
            if (productsByCategory.ContainsKey(category))
            {
                return productsByCategory[category];
            }

            return new List<Product>();
        }


        // =========================
        // SẢN PHẨM SẮP HẾT
        // =========================
        public List<Product> LowStock(int limit = 5)
        {
            return products
                .Where(p => p.Quantity <= limit)
                .ToList();
        }


        // =========================
        // SẮP XẾP THEO GIÁ
        // =========================
        public List<Product> SortByPrice()
        {
            return products
                .OrderBy(p => p.Price)
                .ToList();
        }


        // =========================
        // TỔNG GIÁ TRỊ TỒN KHO
        // =========================
        public double TotalInventoryValue()
        {
            return products.Sum(p => p.Price * p.Quantity);
        }


        // =========================
        // THỐNG KÊ THEO DANH MỤC
        // =========================
        public void StatisticsByCategory()
        {
            foreach (var item in productsByCategory)
            {
                Console.WriteLine(
                    $"{item.Key}: {item.Value.Count} sản phẩm");
            }
        }


        // =========================
        // HIỂN THỊ TAG
        // =========================
        public void DisplayTags()
        {
            Console.WriteLine("\nDanh sách tag:");

            foreach (string tag in tags)
            {
                Console.WriteLine("- " + tag);
            }
        }


        // =========================
        // CẬP NHẬT LẠI HASHSET TAG
        // =========================
        private void RebuildTags()
        {
            tags.Clear();

            foreach (Product product in products)
            {
                foreach (string tag in product.Tags)
                {
                    tags.Add(tag);
                }
            }
        }
    }
}