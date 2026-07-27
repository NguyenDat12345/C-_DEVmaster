using System;

namespace Lesson2_CSharp_devmaster
{
    /// <summary>
    /// phân biệt nguyên âm và phụ âm
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            //khai báo biến
            char ch;
            //nhập ký tự từ bàn phím
            Console.WriteLine("Nhap ki tu: ");
            ch = (char)Console.Read();

            //kiểm tra ký tự nhập vào là nguyên âm hay phụ âm
            switch (ch)
            {
                case 'a':
                case 'e':
                case 'i':
                case 'o':
                case 'u':
                    Console.WriteLine("{0} la nguyen am", ch);
                    break;
                default:
                    Console.WriteLine("{0} la phu am", ch);
                    break;
            }
                
        }
    }
}