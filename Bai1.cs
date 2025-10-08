using System;

namespace Bai1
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

        static bool KiemTraChinhPhuong(int n)
        {
            int can = (int)Math.Sqrt(n);
            return can * can == n;
        }
        static void Main(string[] args)
        {
            Random rd = new Random();
            Console.Write("Nhap so phan tu n: ");
            int n = int.Parse(Console.ReadLine());

            int[] a = new int[n];
            for (int i = 0; i < n; i++)
            {
                a[i] = rd.Next(1, 50);
            }
            for (int i = 0; i < n; i++)
                Console.Write(a[i] + " ");
            Console.WriteLine();
            int tongLe = 0;
            for (int i = 0; i < n; i++)
                if (a[i] % 2 != 0)
                    tongLe += a[i];
            Console.WriteLine( tongLe);
            int demNT = 0;
            for (int i = 0; i < n; i++)
                if (KiemTraNguyenTo(a[i]))
                    demNT++;
            Console.WriteLine( demNT);
            int minCP = int.MaxValue;
            bool coCP = false;
            for (int i = 0; i < n; i++)
            {
                if (KiemTraChinhPhuong(a[i]))
                {
                    coCP = true;
                    if (a[i] < minCP)
                        minCP = a[i];
                }
            }
            if (coCP)
                Console.WriteLine( minCP);
            else
                Console.WriteLine( -1");

            Console.ReadLine();
        }
    }
}
