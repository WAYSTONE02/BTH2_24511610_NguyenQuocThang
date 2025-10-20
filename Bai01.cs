using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTH2
{
    internal class Bai01
    {
 
        public static void Run()
        {
            Console.Write("Enter month: ");
            int month = int.Parse(Console.ReadLine());
            Console.Write("Enter Year: ");
            int year = int.Parse(Console.ReadLine());
            Console.WriteLine();
            Console.WriteLine($"Calender {month}/{year}");
            Console.WriteLine("Su Mo Tu We Th Fr Sa");

            DateTime firstDay = new DateTime(year, month, 1);
            int daysInMonth = DateTime.DaysInMonth(year, month);
            int startDay = (int)firstDay.DayOfWeek;

            for (int i = 0; i < startDay; i++)
            {
                Console.Write("   ");
            }

            for (int day = 1; day <= daysInMonth; day++)
            {
                Console.Write($"{day,2} ");
                if ((day + startDay) % 7 == 0)
                    Console.WriteLine();
            }

            Console.WriteLine("\n");
            Console.ReadKey();
        }
    }
}
