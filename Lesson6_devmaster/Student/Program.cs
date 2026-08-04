using System.Collections;

namespace Leston6_ArrayListObject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ArrayList of Student objects");
            ArrayList studentList = new ArrayList()
            {
                new Student { Id = 1, Name = "Alice", Age = 20 },
                new Student { Id = 2, Name = "Bob", Age = 22 },
                new Student { Id = 3, Name = "Charlie", Age = 21 },
                new Student { Id = 4, Name = "Diana", Age = 23 },
                new Student { Id = 5, Name = "Ethan", Age = 20 }
            };
            studentList.Add(new Student { Id = 6, Name = "Fiona", Age = 22 });
            Console.WriteLine("Student list:");
            foreach (Student student in studentList)
            {
                Console.WriteLine(student.ToString());
            }

            //tìm kiếm theo tên (IndexOf, lastIndexOf, contains)
            Console.WriteLine("Search : (IndexOf)");
            foreach (Student student in studentList)
            {
                if (student.Name.Contains("Bob"))
                {
                    Console.WriteLine($"Found {student.Name} at index {studentList.IndexOf(student)}");
                }
            }

            //sắp xếp theo tuổi giảm dần
            Console.WriteLine("Sort by Age (Descending):");

            studentList.Sort(new StudentComparer());
            foreach (Student student in studentList)
            {
                Console.WriteLine(student.ToString());
            }

            //chèn một đối tượng Student vào vị trí index = 2
            Console.WriteLine("Insert a Student object at index 2:");
            studentList.Insert(2, new Student { Id = 7, Name = "George", Age = 24 });
            foreach (Student student in studentList)
            {
                Console.WriteLine(student.ToString());
            }

            //xoá một đối tượng Student theo ID
            Console.WriteLine("Remove a Student object by ID (ID = 3):");
            Student studentToRemove = null;
            foreach (Student student in studentList)
            {
                if (student.Id == 3)
                {
                    studentToRemove = student;
                    break;
                }
            }
            if (studentToRemove != null)
            {
                studentList.Remove(studentToRemove);
            }
            foreach (Student student in studentList)
            {
                Console.WriteLine(student.ToString());
            }
        }

        private class StudentComparer : IComparer
        {
            public int Compare(object? x, object? y)
            {
                Student a = x as Student;
                Student b = y as Student;

                if (a.Age > b.Age)
                {
                    return -1;
                }
                else if (a.Age < b.Age)
                {
                    return 1;
                }
                else
                {
                    return 0;
                }
            }
        }
    }
}
