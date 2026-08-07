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
                    new Book { ID = "001", Name = "C# Programming", Author = "John Doe", Price = 3500, Publisher = "O'Reilly Media", Year = 2022 },
                    new Book { ID = "002", Name = "Learning LINQ", Author = "Jane Smith", Price = 6000, Publisher = "Packt Publishing", Year = 2015 },
                    new Book { ID = "003", Name = "ASP.NET Core", Author = "Mike Johnson", Price = 5000, Publisher = "Apress", Year = 2023 },
                    new Book { ID = "004", Name = "Entity Framework", Author = "Emily Davis", Price = 2200, Publisher = "Packt Publishing", Year = 2021 },
                    new Book { ID = "005", Name = "Design Patterns", Author = "Chris Brown", Price = 1800, Publisher = "Addison-Wesley", Year = 2015 },
                    new Book { ID = "006", Name = "Clean Code", Author = "Robert C. Martin", Price = 3500, Publisher = "Prentice Hall", Year = 2008 },
                    new Book { ID = "007", Name = "Refactoring", Author = "Martin Fowler", Price = 900, Publisher = "Addison-Wesley", Year = 2018 },
                    new Book { ID = "008", Name = "The Pragmatic Programmer", Author = "Andrew Hunt & David Thomas", Price = 950, Publisher = "Addison-Wesley", Year = 2015 },
                    new Book { ID = "009", Name = "Code Complete", Author = "Steve McConnell", Price = 4500, Publisher = "Microsoft Press", Year = 2004 },
                    new Book { ID = "010", Name = "Head First Design Patterns", Author = "Eric Freeman & Elisabeth Robson", Price = 2400, Publisher = "O'Reilly Media", Year = 2020 }
                };
            //hiển thị tất cả các quyển sách
            var allBooks = from b in books
                           select b;
            Console.WriteLine("All of books:");
            foreach (var book in allBooks)
            {
                Console.WriteLine($"{book.ID} - {book.Name} - {book.Author} - {book.Price} - {book.Publisher} - {book.Year}");
            }

            //hiển thị các quyển sách có giá từ 1000 đến 5000
            var booksInRange = from b in books
                               where b.Price >= 1000 && b.Price <= 5000
                               select b;
            Console.WriteLine("\n Books priced between 1000 and 5000 :");
            foreach (var book in booksInRange)
            {
                Console.WriteLine($"{book.ID} - {book.Name} - {book.Author} - {book.Price} - {book.Publisher} - {book.Year}");
            }

            //hiển thị các quyển sách xuất bản từ năm 2015
            var books2015 = from b in books
                            where b.Year >= 2015
                            select b;
            Console.WriteLine("\n Books published after 2015 :");
            foreach (var book in books2015)
            {
                Console.WriteLine($"{book.ID} - {book.Name} - {book.Author} - {book.Price} - {book.Publisher} - {book.Year}");
            }
            //hiển thị các quyển sách có tên chứa từ "code"
            var booksCode = from b in books
                            where b.Name.ToLower().Contains("code")
                            select b;
            Console.WriteLine("\n Books with 'code' in the name :");
            foreach (var book in booksCode)
            {
                Console.WriteLine($"{book.ID} - {book.Name} - {book.Author} - {book.Price} - {book.Publisher} - {book.Year}");
            }
            //đếm tât cả các quyển sách cuẩ nhà xuất bản "O'Reilly Media"
            var count = (from b in books
                         where b.Publisher == "O'Reilly Media"
                         select b).Count();
            Console.WriteLine($"\n Number of books published by O'Reilly Media: {count}");

        }
    }
}