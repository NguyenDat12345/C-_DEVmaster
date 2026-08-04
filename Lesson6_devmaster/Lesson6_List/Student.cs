using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Leston6_ArrayListObject
{
    internal class Student
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        override public string ToString()
        {
            return $"Id: {ID}, Name: {Name}, Age: {Age}";
        }
    }
}
