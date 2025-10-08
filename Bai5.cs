using System;
using System.Globalization;

namespace Bai5
    class Program
    {
        static void Main(string[] args)
        {
            int ngay = int.Parse(Console.ReadLine());
            int thang = int.Parse(Console.ReadLine());
            int nam = int.Parse(Console.ReadLine());
            DateTime d = new DateTime(nam, thang, ngay);
            string thu = d.ToString("dddd", new CultureInfo("vi-VN"));
            Console.WriteLine(thu);
            Console.ReadLine();
        }
    }
}
