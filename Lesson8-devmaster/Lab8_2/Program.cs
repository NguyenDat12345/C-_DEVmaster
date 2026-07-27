using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Lab8_2
{
    class Program
    {
        static void Main(string[] args)
        {
            //khởi tạo customers
            var customers = new List<Customer>
            {
                new Customer { ID = 1, Name = "Bill" },
                new Customer { ID = 2, Name = "Steve" },
                new Customer { ID = 3, Name = "James" },
                new Customer { ID = 4, Name = "John" }
            };

            //khởi tạo orders
            var orders = new List<Order>
            {
                new Order { ID = 1, Product = "Laptop" },
                new Order { ID = 2, Product = "Tablet" },
                new Order { ID = 3, Product = "Smartphone" },
                new Order { ID = 4, Product = "Desktop" }
            };

            //sử dụng truy vấn, join 2 tập dữ liệu dựa trên ID
            var query = from c in customers join o in orders on c.ID equals o.ID
                        select new { c.Name, o.Product };

            //hiển thị kết quả
            foreach (var group in query)
            {
                Console.WriteLine("{0} bought {1}", group.Name, group.Product);
            }
        }
    }
}
