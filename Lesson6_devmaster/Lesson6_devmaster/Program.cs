using System;
using System.Collections;

namespace BookManage
{

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Array List");
            ArrayList arrayList = new ArrayList();
            Console.WriteLine("Thuoc tinh");
            Console.WriteLine($"Capacity: {arrayList.Capacity}");
            Console.WriteLine($"Count: {arrayList.Count}");
            Console.WriteLine("===================================");
            // Add elements to the ArrayList
            arrayList.Add("1");
            arrayList.Add("D");
            arrayList.Add("3.14");
            Console.WriteLine($"Capacity: {arrayList.Capacity}");
            Console.WriteLine($"Count: {arrayList.Count}");
            Console.WriteLine("===================================");

            arrayList.Add("4");
            arrayList.Add("5");
            Console.WriteLine($"Capacity: {arrayList.Capacity}");
            Console.WriteLine($"Count: {arrayList.Count}");
            Console.WriteLine("===================================");

            //duyêt mảng
            Console.WriteLine("Duyet mang");
            Console.WriteLine("\nForeach: ");
            foreach (var item in arrayList)
            {
                Console.Write(item + ", ");
            }
            Console.WriteLine("===================================");

            Console.WriteLine("\nGetEnumerator: ");
            IEnumerator enumerator = arrayList.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Console.Write(enumerator.Current + ", ");
            }
            Console.WriteLine("===================================");

            //add range
            Console.WriteLine("\nAddRange: ");
            string[] arrNames = { "Anh", "Dat", "Trinh" };
            arrayList.AddRange(arrNames);
            Console.WriteLine("Duyet mang sau khi AddRange");
            foreach (var item in arrayList)
            {
                Console.Write(item + ", ");
            }
            Console.WriteLine("\n===================================");

            //Insert
            Console.WriteLine("\nInsert: ");
            arrayList.Insert(1, true);
            Console.WriteLine("Duyet mang sau khi Insert");
            foreach (var item in arrayList)
            {
                Console.Write(item + ", ");
            }
            Console.WriteLine("\n===================================");

            //remove
            Console.WriteLine("\nRemove: ");
            arrayList.Remove("D");
            arrayList.RemoveAt(0);
            Console.WriteLine("Duyet mang sau khi Remove/RemoveAt");
            foreach (var item in arrayList)
            {
                Console.Write(item + ", ");
            }
            Console.WriteLine("\n===================================");

            //Sort
            //Console.WriteLine("\nSort: ");
            //arrayList.Sort();
            //Console.WriteLine("Duyet mang sau khi Sort");
            //foreach (var item in arrayList)
            //{
            //    Console.Write(item + ", ");
            //}
            //Console.WriteLine("\n===================================");
            arrayList.Clear();

            //tạo mảng
            ArrayList arrayList2 = new ArrayList() { 3, 7, 8, 1, 9, 4, 2};
            arrayList2.Sort();
            Console.WriteLine("Duyet mang sau khi Sort");
            foreach (var item in arrayList2)
            {
                Console.Write(item + ", ");
            }
            Console.WriteLine("\n===================================");

            arrayList = new ArrayList() { "Anh", "Dat", "Trinh", "Trong" };
            arrayList.Sort();
            Console.WriteLine("\nDuyet mang sau khi Sort");
            foreach (var item in arrayList)
            {
                Console.Write(item + ", ");
            }
            Console.WriteLine("\n===================================");

        }
    }
}