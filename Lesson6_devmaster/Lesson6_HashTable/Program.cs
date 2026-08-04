using System.Collections;

namespace Lesson6_HashTable
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("HashTable");
            Hashtable psTable = new Hashtable();
            psTable.Add("1", "chung");
            psTable.Add("2", "dai");
            psTable.Add("3", "trong");
            psTable.Add("4", "tuan");
            psTable.Add("5", "thanh");

            if (psTable.ContainsKey("3"))
            {
                Console.WriteLine($"Key 3 ton tai");
            }
            else
            {
                psTable.Add("3", "ABC");
            }
            //key trùng sẽ báo lỗi

            //duyêt hashtable
            Console.WriteLine("Duyệt hashtable:");
            for (int i = 0; i < psTable.Count; i++) 
            {
                Console.WriteLine($"Key: {i}, value: {psTable[i]}");
            }
            Console.WriteLine("foreach(Key)");
            foreach (int key in psTable.Keys)
            {
                Console.WriteLine("{0}  {1}", key, psTable[key]);
            }

            Console.WriteLine("foreach(value)");
            foreach (int value in psTable.Values)
            {
                Console.WriteLine(value);
            }

            //xóa 1 phần tử theo key
            psTable.Remove(3);
            Console.WriteLine("duyet hashtable sau khi xoa");
            foreach (int key in psTable.Keys)
            {
                Console.WriteLine("{0}  {1}", key, psTable[key]);
            }


            //SortedList 
            SortedList staff = new SortedList();
            //thêm
            staff.Add("Long", "Administrator");
            staff.Add("Hung", "Human Resources");
            staff.Add("Thuy", "Finance");
            staff.Add("dung", "Marketing");
            staff.Add("Thang", "Manager");

            Console.WriteLine("Danh sach nhan vien sap xep theo ten: ");
            //duyệt danh sách truy cập theo chỉ số
            for (int i = 0; i < psTable.Count; i++) 
            {
                Console.WriteLine("Key: " + staff.GetKey(i) + "/ Value" + staff.GetByIndex(i));
            }
            //tìm kiếm
            if (!staff.ContainsKey("Hoang"))
                staff.Add("Hoang", "Support");
            Console.WriteLine("Danh sach nhan vien sap xep theo ten");
            //duyệt danh sách truy cập theo key
            foreach(int key in staff.Keys)
            {
                Console.WriteLine("Key: " + key + "/ Value: " + staff[key]);
            }
        }
    }
}