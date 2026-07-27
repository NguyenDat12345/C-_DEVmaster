using System;

class Program
{
    static void Main()
    {
        string[] can =
        {
            "Giáp", "Ất", "Bính", "Đinh", "Mậu",
            "Kỷ", "Canh", "Tân", "Nhâm", "Quý"
        };

        string[] chi =
        {
            "Tí", "Sửu", "Dần", "Mão", "Thìn",
            "Tỵ", "Ngọ", "Mùi", "Thân", "Dậu",
            "Tuất", "Hợi"
        };

        Console.Write("Nhập năm: ");
        int year = int.Parse(Console.ReadLine());

        // Mốc: 2010 = Canh Dần
        int canIndex = (6 + (year - 2010)) % 10;
        int chiIndex = (2 + (year - 2010)) % 12;

        if (canIndex < 0)
            canIndex += 10;

        if (chiIndex < 0)
            chiIndex += 12;

        Console.WriteLine($"Năm âm lịch: {can[canIndex]} {chi[chiIndex]}");
    }
}