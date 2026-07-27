using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_3
{
    //định nghĩa lớp trừu tượng
    abstract class Shape
    {
        protected float radius, length, width;
        //khai báo phương thức trừu tượng
        public abstract float Area();
        public abstract float Circumference();
    }
}
