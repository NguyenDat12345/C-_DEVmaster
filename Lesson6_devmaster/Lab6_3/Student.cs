using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6_3
{
    class Student
    {
        //khai báo các thuộc tính tự động
        public string StudentID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public bool Gender { get; set; }
        public double Avg { get; set; }

        public override string ToString()
        {
            return "\nId: " + StudentID +
                   "\nFullName: " + FirstName + " " + LastName +
                   "\nGender: " + (Gender ? "Male" : "Female") +
                   "\nAverage Score: " + Avg;

        }
    }
}
