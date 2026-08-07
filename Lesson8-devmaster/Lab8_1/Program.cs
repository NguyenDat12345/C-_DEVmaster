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
            //khởi tạo dư liệu
            string[] data = { "To", "ve", "hon", "nguoi", "thi", "se",
                "tro", "thanh", "ke", "thu", "cua", "ta", "Chiu", "nhuong", "nguoi", "thi", 
                "nguoi", "se", "la", "ban", "cua", "ta"};
            //truy vấn dữ liệu
            IEnumerable<string> result1 = from m in data select m;
            //hiển thị kết quả
            Console.WriteLine("Hien thi tat ca ket qua: ");
            foreach (var item in result1)
            {
                Console.WriteLine(item);
            }
            //truy van dữ liệu theo dieu kien lay cac tu là "nguoi"
            IEnumerable<string> result2 = from m in data 
                                          where m.Equals("nguoi") 
                                          select m;
            //hiển thị kết quả
            Console.WriteLine("\nHien thi cac tu la 'nguoi': ");
            foreach (var item in result2)
            {
                Console.WriteLine(item);
            }
            //sap xep du lieu 
            IEnumerable<string> result3 = from m in data orderby m select m;
            //hiển thị kết quả
            Console.WriteLine("\nHien thi tat ca ket qua sap xep: ");
            foreach (var item in result3)
            {
                Console.WriteLine(item + " ");
            }
            //lay tap du lieu moi
            var result4 = from m in data
                          select new
                          { Thuong = m.ToLower(), Hoa = m.ToUpper() };
            //hiển thị kết quả
            Console.WriteLine("\nHien thi tat ca ket qua moi: ");
            foreach (var item in result4)
            {
                Console.WriteLine(item.Thuong + " - " + item.Hoa);
            }

        }
    }
}