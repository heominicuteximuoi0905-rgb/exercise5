using System;
using System.Linq;

class Program
{
    // ===== Các hàm =====

    static int TinhTong(int a, int b) => a + b;

    static bool KiemTraChan(int n) => n % 2 == 0;

    static int TimMax(int a, int b, int c)
        => Math.Max(Math.Max(a, b), c);

    static long TinhGiaiThua(int n)
    {
        long gt = 1;
        for (int i = 1; i <= n; i++)
            gt *= i;
        return gt;
    }

    static string DaoNguocChuoi(string s)
    {
        char[] arr = s.ToCharArray();
        Array.Reverse(arr);
        return new string(arr);
    }

    static bool KiemTraNguyenTo(int n)
    {
        if (n < 2) return false;

        for (int i = 2; i <= Math.Sqrt(n); i++)
            if (n % i == 0)
                return false;

        return true;
    }

    static void InFibonacci(int n)
    {
        int a = 0, b = 1;

        for (int i = 0; i < n; i++)
        {
            Console.Write(a + " ");
            int c = a + b;
            a = b;
            b = c;
        }
    }

    static int DemNguyenAm(string s)
    {
        int dem = 0;

        foreach (char c in s.ToLower())
            if ("aeiou".Contains(c))
                dem++;

        return dem;
    }

    static double TinhLuyThua(double x, int y)
    {
        double kq = 1;

        for (int i = 1; i <= y; i++)
            kq *= x;

        return kq;
    }

    static double TinhTrungBinh(int[] arr)
        => arr.Average();

    static bool KiemTraDoiXung(string s)
        => s == DaoNguocChuoi(s);

    static double CelsiusToFahrenheit(double c)
        => c * 9 / 5 + 32;

    static int TimMin(int[] arr)
        => arr.Min();

    static int TongCacChuSo(int n)
    {
        int tong = 0;

        while (n > 0)
        {
            tong += n % 10;
            n /= 10;
        }

        return tong;
    }

    static void SapXepMang(int[] arr)
    {
        Array.Sort(arr);

        foreach (int x in arr)
            Console.Write(x + " ");
    }

    static string XoaTrungLap(string s)
    {
        string kq = "";

        foreach (char c in s)
            if (!kq.Contains(c))
                kq += c;

        return kq;
    }

    static int UCLN(int a, int b)
    {
        while (b != 0)
        {
            int t = b;
            b = a % b;
            a = t;
        }

        return a;
    }

    static string DecimalToBinary(int n)
    {
        string kq = "";

        while (n > 0)
        {
            kq = (n % 2) + kq;
            n /= 2;
        }

        return kq;
    }

    static bool KiemTraNamNhuan(int year)
    {
        return year % 400 == 0 ||
               (year % 4 == 0 && year % 100 != 0);
    }

    static int DemSoTu(string s)
    {
        return s.Split(
            ' ',
            StringSplitOptions.RemoveEmptyEntries
            ).Length;
    }


    // ===== MAIN =====

    static void Main()
    {
        int chon;

        do
        {
            Console.Clear();

            Console.WriteLine("===== MENU 20 BAI TAP =====");
            Console.WriteLine("1. Tinh tong");
            Console.WriteLine("2. Kiem tra chan le");
            Console.WriteLine("3. Tim max");
            Console.WriteLine("4. Tinh giai thua");
            Console.WriteLine("5. Dao nguoc chuoi");
            Console.WriteLine("6. So nguyen to");
            Console.WriteLine("7. Fibonacci");
            Console.WriteLine("8. Dem nguyen am");
            Console.WriteLine("9. Tinh luy thua");
            Console.WriteLine("10. Tinh trung binh");
            Console.WriteLine("11. Kiem tra doi xung");
            Console.WriteLine("12. Celsius -> Fahrenheit");
            Console.WriteLine("13. Tim Min");
            Console.WriteLine("14. Tong chu so");
            Console.WriteLine("15. Sap xep mang");
            Console.WriteLine("16. Xoa trung lap");
            Console.WriteLine("17. UCLN");
            Console.WriteLine("18. Decimal -> Binary");
            Console.WriteLine("19. Kiem tra nam nhuan");
            Console.WriteLine("20. Dem so tu");
            Console.WriteLine("0. Thoat");

            Console.Write("\nNhap lua chon: ");
            chon = int.Parse(Console.ReadLine());

            Console.WriteLine();

            switch (chon)
            {
                case 1:
                    Console.WriteLine(
                    TinhTong(5, 7));
                    break;

                case 2:
                    Console.WriteLine(
                    KiemTraChan(8));
                    break;

                case 3:
                    Console.WriteLine(
                    TimMax(3, 9, 5));
                    break;

                case 4:
                    Console.WriteLine(
                    TinhGiaiThua(5));
                    break;

                case 5:
                    Console.WriteLine(
                    DaoNguocChuoi("Hello"));
                    break;

                case 6:
                    Console.WriteLine(
                    KiemTraNguyenTo(7));
                    break;

                case 7:
                    InFibonacci(6);
                    break;

                case 8:
                    Console.WriteLine(
                    DemNguyenAm("Hello World"));
                    break;

                case 9:
                    Console.WriteLine(
                    TinhLuyThua(2, 3));
                    break;

                case 10:
                    Console.WriteLine(
                    TinhTrungBinh(
                    new int[] { 4, 5, 6, 7 }));
                    break;

                case 11:
                    Console.WriteLine(
                    KiemTraDoiXung("radar"));
                    break;

                case 12:
                    Console.WriteLine(
                    CelsiusToFahrenheit(25));
                    break;

                case 13:
                    Console.WriteLine(
                    TimMin(
                    new int[] { 10, 5, 8, 2, 9 }));
                    break;

                case 14:
                    Console.WriteLine(
                    TongCacChuSo(1234));
                    break;

                case 15:
                    SapXepMang(
                    new int[] { 3, 1, 4, 2 });
                    break;

                case 16:
                    Console.WriteLine(
                    XoaTrungLap("programming"));
                    break;

                case 17:
                    Console.WriteLine(
                    UCLN(12, 18));
                    break;

                case 18:
                    Console.WriteLine(
                    DecimalToBinary(10));
                    break;

                case 19:
                    Console.WriteLine(
                    KiemTraNamNhuan(2024));
                    break;

                case 20:
                    Console.WriteLine(
                    DemSoTu(
                    "Hoc lap trinh C# rat thu vi"));
                    break;

                case 0:
                    Console.WriteLine("Tam biet!");
                    break;

                default:
                    Console.WriteLine(
                    "Lua chon khong hop le");
                    break;
            }

            Console.WriteLine("\nNhan phim bat ky...");
            Console.ReadKey();

        } while (chon != 0);
    }
}