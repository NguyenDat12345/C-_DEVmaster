using DongVat.AnCo;

namespace DongVat
{
    namespace AnCo
    {
        class Bo
        {
            public string ID { get; set; }
            public string Name { get; set; }
            public string Weight { get; set; }
        }
        class Trau
        {
            public string ID { get; set; }
            public string Name { get; set; }
            public string Weight { get; set; }
        }
        class De
        {
            public string ID { get; set; }
            public string Name { get; set; }
            public string Weight { get; set; }
        }
    }

    namespace AnThit
    {
        class CaSau
        {
            public string ID { get; set; }
            public string Name { get; set; }
            public string Weight { get; set; }
        }
        class Ho
        {
            public string ID { get; set; }
            public string Name { get; set; }
            public string Weight { get; set; }
        }
        class SuTu
        {
            public string ID { get; set; }
            public string Name { get; set; }
            public string Weight { get; set; }
        }
    }

    namespace AnTap
    {

    }
    static class Program
    {
        static void Main(string[] args)
        {
            Bo bo = new Bo();
            bo.ID = "B001";
            bo.Name = "Bo sua";
            bo.Weight = "500kg";

            Trau trau = new Trau();
            trau.ID = "T001";
            trau.Name = "Trau nuoi";
            trau.Weight = "600kg";

            De de = new De();
            de.ID = "D001";
            de.Name = "De sua";
            de.Weight = "400kg";

            AnThit.CaSau caSau = new AnThit.CaSau();
            caSau.ID = "CS001";
            caSau.Name = "Ca sau nuoi";
            caSau.Weight = "300kg";

            AnThit.Ho ho = new AnThit.Ho();
            ho.ID = "H001";
            ho.Name = "Ho nuoi";
            ho.Weight = "200kg";

            AnThit.SuTu suTu = new AnThit.SuTu();
            suTu.ID = "ST001";
            suTu.Name = "Su tu nuoi";
            suTu.Weight = "250kg";

            Console.WriteLine("Danh sach dong vat an co:");
            Console.WriteLine($"ID: {bo.ID}, Ten: {bo.Name}, Can nang: {bo.Weight}");
            Console.WriteLine($"ID: {trau.ID}, Ten: {trau.Name}, Can nang: {trau.Weight}");
            Console.WriteLine($"ID: {de.ID}, Ten: {de.Name}, Can nang: {de.Weight}");

            Console.WriteLine("\nDanh sach dong vat an thit:");
            Console.WriteLine($"ID: {caSau.ID}, Ten: {caSau.Name}, Can nang: {caSau.Weight}");
            Console.WriteLine($"ID: {ho.ID}, Ten: {ho.Name}, Can nang: {ho.Weight}");
            Console.WriteLine($"ID: {suTu.ID}, Ten: {suTu.Name}, Can nang: {suTu.Weight}");

            Console.ReadLine();
        }
    }
}