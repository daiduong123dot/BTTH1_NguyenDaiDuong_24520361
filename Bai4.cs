using System;

namespace Bai4
{
    class Program
    {
        static void Main(string[] args)
        {
            int thang = int.Parse(Console.ReadLine());
            int nam = int.Parse(Console.ReadLine());
            int soNgay = DateTime.DaysInMonth(nam, thang);
            Console.WriteLine("Thang " + thang + "/" + nam + " co " + soNgay + " ngay.");

            Console.ReadLine();
        }