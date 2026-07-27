using System;
using System.Collections;

namespace BookManage
{

    class Arr
    {
       
    }
    //class Book
    //{
    //    public int ID { get; set; }
    //    public string Title { get; set; }
    //    public string Author { get; set; }
    //    public string Publisher { get; set; }
    //    public int Year { get; set; }
    //    public double Price { get; set; }
    //}

    class Program
    {
        static void Main(string[] args)
        {
            //Console.OutputEncoding = System.Text.Encoding.UTF8;
            //// Khai báo và khởi tạo danh sách sách sử dụng List<Book>
            //List<Book> books = new List<Book>()
            //{
            //    new Book { ID = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Publisher = "Scribner", Year = 1925, Price = 10.99 },
            //    new Book { ID = 2, Title = "1984", Author = "George Orwell", Publisher = "Secker & Warburg", Year = 1949, Price = 8.99 },
            //    new Book { ID = 3, Title = "To Kill a Mockingbird", Author = "Harper Lee", Publisher = "J.B. Lippincott & Co.", Year = 1960, Price = 12.99 },
            //    new Book { ID = 4, Title = "Pride and Prejudice", Author = "Jane Austen", Publisher = "T. Egerton", Year = 1813, Price = 9.99 },
            //    new Book { ID = 5, Title = "The Catcher in the Rye", Author = "J.D. Salinger", Publisher = "Little, Brown and Company", Year = 1951, Price = 11.99 },
            //    new Book { ID = 6, Title = "The Hobbit", Author = "J.R.R. Tolkien", Publisher = "George Allen & Unwin", Year = 1937, Price = 14.99 },
            //    new Book { ID = 7, Title = "Fahrenheit 451", Author = "Ray Bradbury", Publisher = "Ballantine Books", Year = 1953, Price = 7.99 },
            //    new Book { ID = 8, Title = "The Godfather", Author = "Mario Puzo", Publisher = "G.P. Putnam's Sons", Year = 1969, Price = 13.99 },
            //    new Book { ID = 9, Title = "Chí Phèo", Author = "Nam Cao", Publisher = "Nhà xuất bản Văn học", Year = 1941, Price = 5.99 },
            //    new Book { ID = 10, Title = "Truyện Kiều", Author = "Nguyễn Du", Publisher = "Kim Đồng", Year = 1820, Price = 6.99 }
            //};

            //// In danh sách sách sắp xếp giá tăng dần
            //Console.WriteLine("Books sorted by price (ascending):");
            //var sortedBooks = books.OrderBy(b => b.Price).ToList();
            //foreach (var book in sortedBooks)
            //{
            //    Console.WriteLine($"{book.Title} by {book.Author}, Price: {book.Price:C}");
            //}

            ////tìm sách theo tittle nhập từ bàn phím
            //Console.WriteLine("\nEnter book title to search:");
            //string searchTitle = Console.ReadLine();
            //var foundBooks = books.Where(b => b.Title.IndexOf(searchTitle, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            //if (foundBooks.Count > 0)
            //{
            //    Console.WriteLine("Search results:");
            //    foreach (var book in foundBooks)
            //    {
            //        Console.WriteLine($"{book.Title} by {book.Author}, Price: {book.Price:C}");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("No books found with that title.");
            //}

            ////in sách có năm xuất bản trước 2000
            //Console.WriteLine("\nBooks published before the year 2000:");
            //var oldBooks = books.Where(b => b.Year < 2000).ToList();
            //foreach (var book in oldBooks)
            //{
            //    Console.WriteLine($"{book.Title} by {book.Author}, Year: {book.Year}");
            //}

            ////xóa sách nhà xuất bản "Kim Đồng"
            //books.RemoveAll(b => b.Publisher.Equals("Kim Đồng", StringComparison.OrdinalIgnoreCase));
            //Console.WriteLine("\nBooks after removing those published by 'Kim Đồng':");
            //foreach (var book in books)
            //{
            //    Console.WriteLine($"{book.Title} by {book.Author}, Publisher: {book.Publisher}");
            //}

            //Console.ReadLine();

            //tạo mảng
            ArrayList arr = new ArrayList();

            //thêm gia tri chuoi
            arr.Add("Xin chao");

            for (int i = 0; i < arr.Count; i++)
            {
                Console.WriteLine(arr[i]);
            }
            Console.WriteLine("-------------------");
            //Them so
            arr.Add(123);
            for (int i = 0; i < arr.Count; i++)
            {
                Console.WriteLine(arr[i]);
            }
            Console.WriteLine("-------------------");
            //chen gia tri bool
            arr.Insert(1, true);
            for (int i = 0; i < arr.Count; i++)
            {
                Console.WriteLine(arr[i]);
            }
            Console.WriteLine("-------------------");
            //tao mang name
            string[] names = { "An", "Binh", "Chi", "Dung", "Yen", "Phong" };

            //them mang name vao arr
            arr.AddRange(names);
            for (int i = 0; i < arr.Count; i++)
            {
                Console.WriteLine(arr[i]);
            }
            Console.WriteLine("-------------------");

            //xoa gia tri
            arr.Remove("Xin chao");
            for (int i = 0; i < arr.Count; i++)
            {
                Console.WriteLine(arr[i]);
            }
            Console.WriteLine("-------------------");

            //xoa gia tri theo vi tri
            arr.RemoveAt(1);
            for (int i = 0; i < arr.Count; i++)
            {
                Console.WriteLine(arr[i]);
            }
            Console.WriteLine("-------------------");

            //xoa 3 phan tu tu vi tri 1
            arr.RemoveRange(1, 3);
            for (int i = 0; i < arr.Count; i++)
            {
                Console.WriteLine(arr[i]);
            }
            Console.WriteLine("-------------------");

            ////xoa het
            //arr.Clear();
            //for (int i = 0; i < arr.Count; i++)
            //{
            //    Console.WriteLine(arr[i]);
            //}
            //Console.WriteLine("-------------------");

            //tim gia tri trong arr
            if (arr.Contains("Phong"))
            {
                int pos = arr.IndexOf("Phong");
                Console.WriteLine("Gia tri can tim o vi tri: " + pos);
            }
            else
            {
                Console.WriteLine("Khong co gia tri can tim");
            }
            Console.WriteLine("-------------------");

            //tao doi tuong arr2
            Hashtable arr2 = new Hashtable();

            //them 3 ptu
            arr2.Add("A", "An");
            arr2.Add("B", "Binh");
            arr2.Add("C", "Chi");
            arr2["D"]= "Dung";


            foreach (var key in arr2)
            {
                Console.WriteLine(key + ":" + arr2[key]);
            }
            Console.WriteLine("-------------------");

            //xoa ptu co key = "B"
            arr2.Remove("B");
            foreach (var key in arr2)
            {
                Console.WriteLine(key);
            }
            Console.WriteLine("-------------------");

            //xoa het
            arr2.Clear();
            foreach (var key in arr2)
            {
                Console.WriteLine(key + ":" + arr2[key]);
            }
            Console.WriteLine("-------------------");
        }
    }
}