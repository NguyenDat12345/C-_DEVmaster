namespace Lab5_1
{
    internal class Program
    {
        ///<summary>
        ///Một số thao tác với mảng 1 chiều
        ///</summary>
        ///
        static void Main(string[] args)
        {
            Console.WriteLine("Khởi tạo mảng");
            int[] ar = new int[] { 1, 2, 3, 4, 5 };

            //in các phần tử của mảng(duyệt mảng)
            Console.WriteLine("Các phần tử trong mảng");
            for (int i = 0; i < ar.Length; i++)
            {
                Console.WriteLine(ar[i]);
            }
            //tìm phần tử nhỏ nhất trong mảng
            int min = ar[0];
            for (int i = 1; i < ar.Length; i++)
            {
                if (ar[i] < min)
                {
                    min = ar[i];
                }
            }
            Console.WriteLine("Phần tử nhỏ nhất trong mảng là: " + min);

            //kiểm tra đối xứng
            bool kt = true;
            for (int i=0; i<ar.Length / 2; i++)
            {
                if (ar[i] != ar[ar.Length - 1 - i])
                {
                    kt = false;
                    break;
                }
            }
            if (kt)
            {
                Console.WriteLine("Mảng đối xứng");
            }
            else
            {
                Console.WriteLine("Mảng không đối xứng");
            }
        }
    }
}