using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_3
{
    class Rectangle: Shape
    {
        //phương thức nhập liệu
        public void InputData()
        {
            Console.Write("Nhap Chieu Dai: ");
            length = float.Parse(Console.ReadLine());
            Console.Write("Nhap Chieu Rong: ");
            width = float.Parse(Console.ReadLine());
        }
        //ghì đè phương thức tính diện tích
        public override float Area()
        {
            return length * width;
        }
        //ghì đè phương thức tính chu vi
        public override float Circumference()
        {
            return 2 * (length + width);
        }
    }
}
