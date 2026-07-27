namespace Lab7_3
{
    // định nghia lớp custom ngoại lệ chỉ cho nhập số nguyên dương
    public class InvalidInputNumber : Exception
    {
        public InvalidInputNumber()
            : base("Hay nhap mot so lon hon 0") { }
    }
    class Program
    {
        static void Main(string[] args)
        {
            int intCnt;
            int intNum = 0;
            Console.Write("Nhap 1 so: ");

            //nhập và tung ngoại lệ
            try
            {
                int Num = Convert.ToInt32(Console.ReadLine());
                if (Num <= 0)
                {
                    throw new InvalidInputNumber();
                }
            }
            catch (InvalidInputNumber objInvalidInput)
            {
                Console.WriteLine(objInvalidInput.Message);
            }
            catch (System.FormatException objInvalidException)
            {
                Console.WriteLine(objInvalidException.Message);
            }
            finally
            {
                if (intNum > 0)
                {
                    //in ra dãy số *100
                    for (intCnt = 1; intCnt <= 10; intCnt++)
                    {
                        Console.WriteLine(intCnt * intNum);
                    }
                }
            }
            Console.ReadLine();
        }
    }
}