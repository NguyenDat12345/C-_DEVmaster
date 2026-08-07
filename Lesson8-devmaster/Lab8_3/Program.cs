using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab8_3;

namespace Lab8_3
{
    class Film
    {
        public string FilmID { get; set; }
        public string FilmName { get; set; }
        public int Price { get; set; }
        public override string ToString()
        {
            return FilmID + ":" + FilmName + ":" + Price;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            //khai báo chung
            int[] Numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            string[] Words = {"Chỉ", "trích", "phê", "phán", "người", "khác",
                              "giống", "như", "con", "chim", "bồ", "câu", "đưa", "thư",
                              "bao", "giờ", "cũng", "quay", "về", "nơi", "xuất", "phát"};

            List<Film> films = new List<Film>
            {
                new Film { FilmID = "F001", FilmName = "Inception", Price = 150 },
                new Film { FilmID = "F002", FilmName = "The Matrix", Price = 120 },
                new Film { FilmID = "F003", FilmName = "Interstellar", Price = 180 },
                new Film { FilmID = "F004", FilmName = "The Godfather", Price = 200 },
                new Film { FilmID = "F005", FilmName = "Pulp Fiction", Price = 130 },
                new Film { FilmID = "F006", FilmName = "The Dark Knight", Price = 170 },
                new Film { FilmID = "F007", FilmName = "Fight Club", Price = 110 }
            };

            //lọc các số chẵn
            IEnumerable<int> queryNumbers = Numbers.Where(n => n % 2 == 0);
            Show<int>(queryNumbers, "Loc cac so chan: ");

            //lọc các từ có độ dài lớn hơn 4
            IEnumerable<string> queryWord = Words.Where(w => w.Length > 4);
            Show<string>(queryWord, "Loc cac tu co do dai lon hon 4: ");

            //lọc các phim có tên bắt đầu bằng T
            IEnumerable<string> queryT = Words.Where(w => w.StartsWith("t"));
            Show<string>(queryT, "Loc cac tu bat dau bang chu 't': ");

            //lọc các số duy nhất trong tập số
            var uniqueNumbers = Numbers.Distinct();
            Show<int>(uniqueNumbers, "Cac so duy nhat: ");

            //Đếm xem có bao nhiêu từ không trùng nhau
            var CountDistinct = Words.Distinct().Count();
            Console.WriteLine("So luong tu khong trung nhau: " + CountDistinct);

            //Lấy 4 số đầu tiên
            var fourNumbers = Numbers.Take(4);
            Show<int>(fourNumbers, "4 so dau tien: ");

            //lấy 2 chữ đầu tiên trong câu
            var twoWords = Words.Take(2);
            Show<string>(twoWords, "2 chu dau tien trong cau: ");

            //lấy những từ đầu tiên có chữ t
            var searchwords = Words.TakeWhile(w => !w.StartsWith("t"));
            Show<string>(searchwords, "Cac tu dau tien khong co chu 't': ");

            //sắp xếp theo đơn giá, lấy nhưng phim đấu tiên có đơn giá < 130
            var queryFilm = films.OrderBy(f => f.Price)
                .Select(x => new {x.FilmID, x.FilmName, x.Price})
                .ToList().TakeWhile(t => t.Price < 130);

            //bỏ qua 3 phần tử đầu tiên, lấy các phần tử còn lại
            var skipNumbers = Numbers.Skip(3);
            Show<int>(skipNumbers, "Bo qua 3 so dau tien: ");

            //bỏ qua 4 phần tử đầu tiên , lấy 3 phần tử kế tiếp
            var skipTakeNumber = Numbers.Skip(4).Take(3);
            Show<int>(skipTakeNumber, "Bo qua 4 so dau tien, lay 3 so ke tiep: ");

            //bỏ qua 3 phim đầu tiên, lấy 3 phim kế tiếp(có thể áp dụng để phân trang)
            var skipTakeFilm = films.Skip(3).Take(3);
            Show<Film>(skipTakeFilm, "Bo qua 3 phim dau tien, lay 3 phim ke tiep: ");

            //sắp xếp giảm dần, sau đó lấy các phần tử < 5
            var sortNum = Numbers.OrderByDescending(x => x).SkipWhile(x => x > 5);
            Show<int>(sortNum, "Sap xep giam dan, lay cac phan tu < 5: ");

        }
        //dinh nghia phuong thuc Generic hien thi du lieu
        static void Show<T>(IEnumerable<T> data, string message)
        {
            Console.WriteLine(message);
            foreach (var item in data)
            {
                Console.WriteLine(item);
            }
        }
    }
}