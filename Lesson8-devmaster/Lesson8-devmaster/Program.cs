using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson8_devmaster
{
    class Program
    {
        static void Main(string[] args)
        {
            //khởi tạo mảng 10 quyển sách
            List<Book> books = new List<Book>
                {
                    new Book { ID = "001", Name = "C# Programming", Author = "John Doe", Price = 250, Publisher = "O'Reilly Media", Year = 2022 },
                    new Book { ID = "002", Name = "Learning LINQ", Author = "Jane Smith", Price = 200, Publisher = "Packt Publishing", Year = 2020 },
                    new Book { ID = "003", Name = "ASP.NET Core", Author = "Mike Johnson", Price = 300, Publisher = "Apress", Year = 2023 },
                    new Book { ID = "004", Name = "Entity Framework", Author = "Emily Davis", Price = 220, Publisher = "Packt Publishing", Year = 2021 },
                    new Book { ID = "005", Name = "Design Patterns", Author = "Chris Brown", Price = 280, Publisher = "Addison-Wesley", Year = 2019 },
                    new Book { ID = "006", Name = "Clean Code", Author = "Robert C. Martin", Price = 350, Publisher = "Prentice Hall", Year = 2008 },
                    new Book { ID = "007", Name = "Refactoring", Author = "Martin Fowler", Price = 320, Publisher = "Addison-Wesley", Year = 2018 },
                    new Book { ID = "008", Name = "The Pragmatic Programmer", Author = "Andrew Hunt & David Thomas", Price = 270, Publisher = "Addison-Wesley", Year = 2019 },
                    new Book { ID = "009", Name = "Code Complete", Author = "Steve McConnell", Price = 330, Publisher = "Microsoft Press", Year = 2004 },
                    new Book { ID = "010", Name = "Head First Design Patterns", Author = "Eric Freeman & Elisabeth Robson", Price = 240, Publisher = "O'Reilly Media", Year = 2020 }
                };

            //dung linq để để hiển thị các quyển sách
            var query = from b in books select b;
            foreach (var group in query)
            {
                Console.WriteLine("{0} _ {1} _ {2}", group.ID, group.Name, group.Author);
            }

            //dùng linq để lọc các quyển sách có giá > 250
            var expensiveBooks = from b in books where b.Price > 250 select b;
            Console.WriteLine("\nDanh sách sách có giá > 250:");
            foreach (var book in expensiveBooks)
            {
                Console.WriteLine("{0} - {1} - {2} - {3}", book.ID, book.Name, book.Author, book.Price);
            }

            // dùng linq để lấy sách xuất bản năm 2020
            var bookYear = from b in books where b.Year == 2020 select b;
            Console.WriteLine("\nSách xuất bản năm 2020:");
            foreach (var book in bookYear)
            {
                Console.WriteLine("{0} - {1} - {2} - {3}", book.ID, book.Name, book.Author, book.Year);
            }

            // lấy sách có tên chứa từ "Code"
            var bookname = from b in books where b.Name.Contains("Code") select b;
            Console.WriteLine("\nSách có tên chứa từ 'Code':");
            foreach (var book in bookname)
            {
                Console.WriteLine("{0} - {1} - {2}", book.ID, book.Name, book.Author);
            }

            // lấy những quyển nhà xuất bản "Addison-Wesley"
            var publisherBooks = from b in books where b.Publisher == "Addison-Wesley" select b;
            Console.WriteLine("\nSách của nhà xuất bản 'Addison-Wesley':");
            foreach (var book in publisherBooks)
            {
                Console.WriteLine("{0} - {1} - {2} - {3}", book.ID, book.Name, book.Author, book.Publisher);
            }
        }
    }
}