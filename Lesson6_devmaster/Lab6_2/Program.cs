namespace Lab6_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //tạo sortedList generic
            SortedList<string, string> listEm = new SortedList<string, string>();

            //đưa dữ liệu vào
            listEm.Add("A01", "Tran Van Thoai");
            listEm.Add("A02", "Le Thi An");
            listEm.Add("A03", "Nguyen Van Chien");
            listEm.Add("A04", "Pham Thi Dung");
            listEm.Add("A05", "Hoang Van Anh");

            //in danh sách
            Console.WriteLine("Employee list:");
            foreach (var key in listEm.Keys)
            {
                Console.WriteLine(key + ":" + listEm[key]);
            }

            //tìm kiếm nhân viên tên bắt đầu bằng Th
            Console.WriteLine("\nEmployees with names starting with 'Th':");
            foreach (var key in listEm.Keys)
            {
                if (listEm[key].StartsWith("Th"))
                    Console.WriteLine(key + ":" + listEm[key]);
            }

            //xoá nhân viên mã A03
            listEm.Remove("A03");

            //kiêm tra nếu chưa có mã A06 thì thêm vào
            if (!listEm.ContainsKey("A06"))
                listEm.Add("A06", "Vu Thi Hoa");

            //in lại danh sách
            Console.WriteLine("\nUpdated Employee list:");
            foreach (var key in listEm.Keys)
            {
                Console.WriteLine(key + ":" + listEm[key]);
            }
        }
    }
}