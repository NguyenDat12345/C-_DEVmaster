using System;
using System.Collections.Generic;

namespace QuanLySanPham
{
    public class Product
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
        public string Supplier { get; set; }
        public List<string> Tags { get; set; }
        public DateTime CreatedDate { get; set; }

        public Product()
        {
            Tags = new List<string>();
            CreatedDate = DateTime.Now;
        }

        public Product(
            string id,
            string name,
            string category,
            double price,
            int quantity,
            string supplier,
            List<string> tags)
        {
            Id = id;
            Name = name;
            Category = category;
            Price = price;
            Quantity = quantity;
            Supplier = supplier;
            Tags = tags;
            CreatedDate = DateTime.Now;
        }

        public void Display()
        {
            Console.WriteLine(
                $"Mã: {Id} | " +
                $"Tên: {Name} | " +
                $"Danh mục: {Category} | " +
                $"Giá: {Price:N0} | " +
                $"Tồn: {Quantity} | " +
                $"NCC: {Supplier} | " +
                $"Tag: {string.Join(", ", Tags)}"
            );
        }
    }
}