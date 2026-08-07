using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Lab8_2
{
    class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    class Order
    {
        public int Id { get; set; }
        public string Product { get; set; }
    }
    class Program
    {
        static void Main(string[] args)
        {
            //khởi tạo Customer
            var customers = new List<Customer>
            {
                new Customer { Id = 5, Name = "John" },
                new Customer { Id = 6, Name = "Jane" },
                new Customer { Id = 7, Name = "Bob" },
                new Customer { Id = 8, Name = "Alice" }
            };
            //khởi tạo Order
            var orders = new List<Order>
            {
                new Order { Id = 5, Product = "Book" },
                new Order { Id = 6, Product = "Game" },
                new Order { Id = 7, Product = "Computer" },
                new Order { Id = 8, Product = "Shirt" }
            };
            //Sử dụng truy van va join 2 tap du lieu dua trên Id
            var query = from c in customers
                        join o in orders on c.Id equals o.Id
                        select new
                        {
                            c.Name,
                            o.Product
                        };
            //hiển thị ten khach hang va san pham tuong ung
            foreach (var item in query)
            {
                Console.WriteLine($"{item.Name} bought {item.Product}");
            }
        }
    }
}
