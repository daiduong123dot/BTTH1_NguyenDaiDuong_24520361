using System;

namespace MaTranSoNguyen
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
            Random rd = new Random();
            Console.Write("Nhap so dong: ");
            int n = int.Parse(Console.ReadLine());
            Console.Write("Nhap so cot: ");
            int m = int.Parse(Console.ReadLine());

            int[,] a = new int[n, m];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    a[i, j] = rd.Next(1, 50);

            Console.WriteLine("Ma tran:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                    Console.Write(a[i, j] + "\t");
                Console.WriteLine();
            }

            int max = a[0, 0], min = a[0, 0];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                {
                    if (a[i, j] > max) max = a[i, j];
                    if (a[i, j] < min) min = a[i, j];
                }
            Console.WriteLine("Lon nhat: " + max + ", Nho nhat: " + min);
            int dongMax = 0;
            int tongMax = int.MinValue;
            for (int i = 0; i < n; i++)
            {
                int tong = 0;
                for (int j = 0; j < m; j++)
                    tong += a[i, j];
                if (tong > tongMax)
                {
                    tongMax = tong;
                    dongMax = i;
                }
            }
            Console.WriteLine("Dong co tong lon nhat la: " + (dongMax + 1));

            int tongKoNT = 0;
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    if (!KiemTraNguyenTo(a[i, j]))
                        tongKoNT += a[i, j];
            Console.WriteLine("Tong cac so khong phai nguyen to: " + tongKoNT);
            Console.Write("Nhap dong can xoa (bat dau tu 1): ");
            int k = int.Parse(Console.ReadLine()) - 1;
            if (k >= 0 && k < n)
            {
                for (int i = k; i < n - 1; i++)
                    for (int j = 0; j < m; j++)
                        a[i, j] = a[i + 1, j];
                n--;
            }
            Console.WriteLine("Ma tran sau khi xoa dong:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                    Console.Write(a[i, j] + "\t");
                Console.WriteLine();
            }
            int cotMax = 0;
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    if (a[i, j] == max)
                        cotMax = j;
            Console.WriteLine("Cot chua phan tu lon nhat la: " + (cotMax + 1));
            Console.ReadLine();
        }
    }
}
