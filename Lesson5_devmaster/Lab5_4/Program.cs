namespace Lab5_4
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Lab 5.4: Indexers in C#");

            // Tạo sách với 4 chương 
            Book book = new Book("Programing with C#", 4);

            //nhập thông tin cho các chương
            book[0] = new Chapter("Chapter 1", "Introduction to C#");
            book[1] = new Chapter("Chapter 2", "Variables and Data Types");
            book[2] = new Chapter("Chapter 3", "Control Structures");
            book[3] = new Chapter("Chapter 4", "Object-Oriented Programming");

            //in ra thông tin sách và các chương
            Console.WriteLine($"Book Name: {book.Name}");
            for (int i = 0; i < 4; i++)
            {
                Console.WriteLine($"Chapter {i + 1}: {book[i].Name} - {book[i].Content}");
            }

        }
    }
}