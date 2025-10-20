using System;
namespace BTH2
{
    internal class Program
    {
        static void Main()
        { Console.WriteLine("Nhap so de chon bai tap : ");
            int n = int.Parse(Console.ReadLine());
            switch (n)
            {
                case 1:
                    Bai01.Run();
                    break;
                case 2:
                    Bai02.Run();
                    break;
                case 3:
                    Bai03.Run();
                    break;
                case 4:
                    Bai04.Run();
                    break;
                case 5:
                    Bai05.Run();
                    break;
            }
        }
    }
}
