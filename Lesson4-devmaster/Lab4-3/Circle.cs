using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_3
{
    class Circle: Shape
    {
        //phương thức nhập liệu
        public void InputData()
        {
            Console.Write("Nhap Ban Kinh: ");
            radius = float.Parse(Console.ReadLine());
        }
        //ghì đè phương thức tính diện tích
        public override float Area()
        {
            return (float)(Math.PI * radius * radius);
        }
        //ghì đè phương thức tính chu vi
        public override float Circumference()
        {
            return (float)(2 * Math.PI * radius);
        }
    }
}
