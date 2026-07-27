namespace lab1_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1
            Console.WriteLine(" ++++++++++++++++              ++     ++    ");
            Console.WriteLine("+++             ++             ++     ++    ");
            Console.WriteLine("+++                       ++++++++++++++++++");
            Console.WriteLine("+++                       ++++++++++++++++++");
            Console.WriteLine("+++                            ++     ++    ");
            Console.WriteLine("+++                            ++     ++    ");
            Console.WriteLine("+++                            ++     ++    ");
            Console.WriteLine("+++                       ++++++++++++++++++");
            Console.WriteLine("+++                       ++++++++++++++++++");
            Console.WriteLine("+++             ++             ++     ++    ");
            Console.WriteLine(" ++++++++++++++++              ++     ++    ");
            #endregion

            #region 2
            //Khai báo các biến
            int id = 1;
            string name = "Đạt";
            string date = "24-09-2004";
            string address = "Ha Noi";
            string phone = "0249049454";
            string email = "dat@gmail.com";

            //Hiển thị giá trị các biến và hằng số
            Console.WriteLine("ID: {0}", id);
            Console.WriteLine("Name: {0}", name);
            Console.WriteLine("Bỉthday: " + date);
            Console.WriteLine("Address: " + address);
            Console.WriteLine("PhoneNumber: {0}", phone);
            Console.WriteLine("Email: " + email);
            #endregion
        }
    }
}
