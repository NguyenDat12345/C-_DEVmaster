using System;

namespace Lesson5_devmaster
{
    internal class Program
    {
        public class ArrayClass
        {
            
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Lesson 5: Mang trong C#");
            #region mảng 1 chiều
            ////khai báo mảng
            //int[] a;
            ////khai báo mảng và khởi tạo số phần tử của mảng
            //int[] b = new int[5];
            ////khai báo mảng và khởi tạo giá trị cho các phần tử của mảng
            //int[] c = new int[] { 1, 2, 3, 4, 5 };
            //string[] d = new string[] { "Devmaster", "C#", "ASP.NET" };

            ////truy cạp tới 1 phần tử trong mảng
            //Console.WriteLine(c[0]);

            ////lấy số lượng các phần tử trong mảng
            //Console.WriteLine(c.Length);

            ////duyệt mảng 
            //Console.WriteLine("Duyet mang su dung for");
            //for (int i = 0; i < c.Length; i++)
            //{
            //    Console.WriteLine(c[i]);
            //}

            //Console.WriteLine("Duyet mang su dung foreach");
            //foreach (int m in c)
            //{
            //    Console.WriteLine(m);
            //}

            #endregion

            #region mảng 2 chiều
            //khai báo mảng 2 chiều
            //int[,] e = new int[3, 4]; //3 hàng 4 cột

            ////khai báo mảng 2 chiều và khởi tạo giá trị cho các phần tử của mảng
            //int[,] f =
            //{
            //    {1,2,3,4 },
            //    {5,6,7,8 },
            //    {9,10,11,12 }
            //};

            ////duyệt mảng 2 chiều
            //for (int i = 0; i < 3; i++) //duyệt hàng
            //{
            //    for (int j = 0; j < 4; j++) //duyệt cột
            //    {
            //        Console.Write(f[i, j] + "\t");
            //    }
            //    Console.WriteLine();
            //}
            #endregion

            #region mảng zic zac
            //Console.WriteLine("Mang zic zac");
            ////khai báo mảng zic zac (Jagged array)
            //string[][] g = new string[3][];
            //g[0] = new string[] { "Devmaster", "C#" };
            //g[1] = new string[] { "ASP.NET", "Core", "MVC" };
            //g[2] = new string[] { "Entity", "Framework", "LINQ", "Blazor" };
            ////duyệt mảng zic zac
            //for (int i = 0; i < g.GetLength(0); i++)
            //{
            //    for (int j = 0; j < g[i].GetLength(0); j++)
            //    {
            //        Console.Write(g[i][j] + "\t");
            //    }
            //    Console.WriteLine();
            //}
            #endregion

            #region Array Class
            //// Khai báo mảng
            //int[] arr = new int[] { 1, 3, 5, 2, 5, 6, 9 };
            ////Săp xếp mảng
            //Array.Sort(arr);
            //Console.WriteLine("Mang sau khi sap xep: ");
            //foreach (int m in arr)
            //{
            //    Console.Write(m + "\t");
            //}

            ////Đảo ngược mảng
            //Array.Reverse(arr);
            //Console.WriteLine("\nMang sau khi dao nguoc: ");
            //foreach (int m in arr)
            //{
            //    Console.Write(m + "\t");
            //}

            ////tìm kiếm phần tử trong mảng
            //int index = Array.IndexOf(arr, 5);
            //if (index >= 0)
            //{
            //    Console.WriteLine($"\nPhan tu 5 co trong mang tai vi tri: {index}");
            //}
            //else
            //{
            //    Console.WriteLine("\nPhan tu 5 khong co trong mang");
            //}

            ////thay đổi kích thước mảng
            //Array.Resize(ref arr, 10);

            #endregion

            #region Indexer

            Indexer st = new Indexer(3);
            st[0] = "Nam";
            st[1] = "Trang";
            st[2] = "Long";

            Console.WriteLine("Thong tin sinh vien: ");

            #endregion
        }
    }
}