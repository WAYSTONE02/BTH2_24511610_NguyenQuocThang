using System;

namespace BTH2
{
    internal class Bai03
    {
        static public void Run()
        {
            Console.Write("Nhap so dong: ");
            int rows = int.Parse(Console.ReadLine());
            Console.Write("Nhap so cot: ");
            int cols = int.Parse(Console.ReadLine());

            int[,] a = new int[rows, cols];
            Console.WriteLine("\nNhap cac phan tu cua ma tran:");
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write($"a[{i},{j}] = ");
                    a[i, j] = int.Parse(Console.ReadLine());
                }
            }

            Console.WriteLine("\nMa tran vua nhap:");
            PrintMatrix(a);
            Console.Write("\nNhap gia tri can tim: ");
            int x = int.Parse(Console.ReadLine());
            FindElement(a, x);

            Console.WriteLine("\nCac phan tu la so nguyen to:");
            PrintPrimes(a);

            int bestRow = RowWithMostPrimes(a);
            Console.WriteLine($"\nDong co nhieu so nguyen to nhat la dong {bestRow}");
        }

        static void PrintMatrix(int[,] a)
        {
            int rows = a.GetLength(0);
            int cols = a.GetLength(1);
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                    Console.Write($"{a[i, j],5}");
                Console.WriteLine();
            }
        }

        static bool IsPrime(int n)
        {
            if (n <= 1) return false;
            if (n == 2) return true;
            if (n % 2 == 0) return false;
            int limit = (int)Math.Sqrt(n);
            for (int i = 3; i <= limit; i += 2)
                if (n % i == 0) return false;
            return true;
        }

        static void FindElement(int[,] a, int x)
        {
            bool found = false;
            for (int i = 0; i < a.GetLength(0); i++)
            {
                for (int j = 0; j < a.GetLength(1); j++)
                {
                    if (a[i, j] == x)
                    {
                        Console.WriteLine($"Tim thay {x} tai vi tri [{i},{j}]");
                        found = true;
                    }
                }
            }
            if (!found)
                Console.WriteLine($"Khong tim thay {x} trong ma tran.");
        }

        static void PrintPrimes(int[,] a)
        {
            bool any = false;
            for (int i = 0; i < a.GetLength(0); i++)
            {
                for (int j = 0; j < a.GetLength(1); j++)
                {
                    if (IsPrime(a[i, j]))
                    {
                        Console.Write($"{a[i, j]} ");
                        any = true;
                    }
                }
            }
            if (!any)
                Console.WriteLine("Khong co so nguyen to nao trong ma tran.");
            else
                Console.WriteLine();
        }

        static int RowWithMostPrimes(int[,] a)
        {
            int rows = a.GetLength(0);
            int cols = a.GetLength(1);
            int bestRow = 0;
            int maxCount = 0;

            for (int i = 0; i < rows; i++)
            {
                int count = 0;
                for (int j = 0; j < cols; j++)
                    if (IsPrime(a[i, j])) count++;

                if (count > maxCount)
                {
                    maxCount = count;
                    bestRow = i;
                }
            }

            return bestRow;
        }
    }
}
