using System;

namespace Lab8_1
{
    class Program
    {
        /// <summary>
        /// chương trình dùng một số thao tác trên dữ liệu sử dụng LINQ
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            //khởi tạo tập dữ liệu
            string[] data = { "Bill", "Steve", "James", "Mohan", "John" };

            //truy vấn dữ liệu
            IEnumerable<string> result1 = from m in data select m;

            //hiển thị kết quả
            Console.WriteLine("Danh sách tên trong mảng data:");
            foreach (var item in result1)
            {
                Console.WriteLine(item + " ");
            }

            //truy vấn theo điều kiện lấy các từ là Bill
            IEnumerable<string> result2 = from m in data where m.Equals("Bill") select m;

            //hiển thị kết quả
            Console.WriteLine("\nDanh sách tên trong mảng data bằng 'Bill':");
            foreach (var item in result2)
            {
                Console.WriteLine(item + " ");
            }

            //sắp xếp dữ liệu
            IEnumerable<string> result3 = from m in data orderby m select m;

            //hiển thị kết quả
            Console.WriteLine("\nDanh sách tên trong mảng data sau khi sắp xếp:");
            foreach (var item in result3)
            {
                Console.WriteLine(item + " ");
            }

            //lấy tập dữ liệu mới
            var result4 = from m in data select new { Thuong = m.ToLower(), Hoa = m.ToUpper() };

            //hiển thị kết quả
            Console.WriteLine("\nDanh sách tên trong mảng data sau khi chuyển đổi:");
            foreach (var item in result4)
            {
                Console.WriteLine("Thường: " + item.Thuong + ", Hoa: " + item.Hoa);
            }
        }
    }
}