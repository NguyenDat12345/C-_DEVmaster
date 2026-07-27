// See https://aka.ms/new-console-template for more information
using Lab3_2;

namespace Lab3_2
{
    public class Program
    {
        static void Main(string[] args)
        {
            //tao doi tuong
            Contact ct1 = new Contact();
            //gan gia tri
            ct1.Id = 1;
            ct1.Firstname = "An";
            ct1.Lastname = "Nguyen";
            ct1.Address = "123 Le Loi, HCM";
            ct1.Phone = "0123456789";
            ct1.Email = "AnNguyen@gmail.com";

            //tao doi tuong su dung contructor co tham so
            Contact ct2 = new Contact(2, "Binh", "Tran", "456 Tran Hung Dao, HCM", "0987654321", "TranBinh@gmail.com");

            //hien thi thong tin
            ct1.Display();
            ct2.Display();
        }
    }
}