using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5_3
{
    /// <summary>
    /// Lớp sinh viên
    /// </summary>
    class Student
    {
        //khai báo mảng tên
        string[] names;
        double[,] marks;

        //Constructor
        public Student(int n, int m)
        {
            names = new string[n];
            marks = new double[n, m];
        }

        //chỉ mục đơn
        public string this[int i]
        {
            get { return names[i]; }
            set { names[i] = value; }
        }

        //chỉ mục kép
        public double this[int i, int j]
        {
            get { return marks[i, j]; }
            set { marks[i, j] = value; }
        }
    }
}
