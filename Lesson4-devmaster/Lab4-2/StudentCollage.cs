using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_2
{
    /// <summary>
    /// Lớp sinh viên cao đẳng kế thừa từ lớp sinh viên
    /// </summary>
    internal class StudentCollage: Student
    {
        protected double score1, score2, score3;
        //constructor
        public StudentCollage(string name, int year, double score1, double score2, double score3) : base(name, year)
        {
            this.score1 = score1;
            this.score2 = score2;
            this.score3 = score3;
        }

        //ghì đè phương thức Average
        public override double Average()
        {
            return (score1 + score2 + score3) / 3;
        }

        //hiển thị thông tin
        public override void Display()
        {
            base.Display();
            Console.WriteLine("Score 1: " + score1);
            Console.WriteLine("Score 2: " + score2);
            Console.WriteLine("Score 3: " + score3);
        }
    }
}
