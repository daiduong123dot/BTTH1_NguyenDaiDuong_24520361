using System;
namespace Bai3
{
    class Program
    {
        static void Main(string[] args)
        {
            int ngay = int.Parse(Console.ReadLine());
            int thang = int.Parse(Console.ReadLine());
            int nam = int.Parse(Console.ReadLine());
            bool hopLe = DateTime.TryParse($"{nam}-{thang}-{ngay}", out _);
            if (hopLe)