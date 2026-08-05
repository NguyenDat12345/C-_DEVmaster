namespace BaiTap7_2
{
    //viết code minh họa sử dụng các ngoại lệ InvalidCastException, IndexOutOfRangeException, ArrayTypeMismatchException
    class Program
    {
        static void Main(string[] args)
        {
            // InvalidCastException
            Console.WriteLine("InvalidCastException:");
            try
            {
                object obj = "Hello";// Khởi tạo một đối tượng kiểu string
                int num = (int)obj; // Ép kiểu sang int, gây ra lỗi InvalidCastException
            }
            catch (InvalidCastException ex)
            {
                Console.WriteLine($"InvalidCastException: {ex.Message}");
            }

            // IndexOutOfRangeException
            Console.WriteLine("\nIndexOutOfRangeException:");
            try
            {
                int[] arr = new int[3];//tạo mảng có 3 phần tử 
                arr[5] = 10; // Thêm giá trị vào vị trí 5, gây ra lỗi IndexOutOfRangeException
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine($"IndexOutOfRangeException: {ex.Message}");
            }

            // ArrayTypeMismatchException
            Console.WriteLine("\nArrayTypeMismatchException:");
            try
            {
                object[] objArray = new string[3];// tạo mảng kiểu string nhưng khai báo kiểu object
                objArray[0] = 10; // Lỗi
            }
            catch (ArrayTypeMismatchException ex)
            {
                Console.WriteLine($"ArrayTypeMismatchException: {ex.Message}");
            }
        }
    }
}