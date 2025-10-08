using System;
namespace Bai2
{
    class Program
    {
        static bool KiemTraNguyenTo(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
                if (n % i == 0) return false;
            return true;
        }
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());
            int tong = 0;
            for (int i = 2; i < n; i++)
            {
                if (KiemTraNguyenTo(i))
                    tong += i;
            }
            Console.WriteLine( tong);
            Console.ReadLine();
        }
    }
}
