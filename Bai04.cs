using System;
using System.Collections.Generic;

namespace BTH2
{
    class PhanSo
    {
        public int Tu { get; set; }
        public int Mau { get; set; }

        public PhanSo() { }

        public PhanSo(int tu, int mau)
        {
            Tu = tu;
            Mau = mau == 0 ? 1 : mau;
            RutGon();
        }

        public void Xuat()
        {
            Console.Write("{0}/{1}", Tu, Mau);
        }

        private static int UCLN(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (b != 0)
            {
                int r = a % b;
                a = b;
                b = r;
            }
            return a;
        }

        public void RutGon()
        {
            int uc = UCLN(Tu, Mau);
            Tu /= uc;
            Mau /= uc;
            if (Mau < 0)
            {
                Tu = -Tu;
                Mau = -Mau;
            }
        }

        public static PhanSo operator +(PhanSo a, PhanSo b)
        {
            return new PhanSo(a.Tu * b.Mau + b.Tu * a.Mau, a.Mau * b.Mau);
        }

        public static PhanSo operator -(PhanSo a, PhanSo b)
        {
            return new PhanSo(a.Tu * b.Mau - b.Tu * a.Mau, a.Mau * b.Mau);
        }

        public static PhanSo operator *(PhanSo a, PhanSo b)
        {
            return new PhanSo(a.Tu * b.Tu, a.Mau * b.Mau);
        }

        public static PhanSo operator /(PhanSo a, PhanSo b)
        {
            return new PhanSo(a.Tu * b.Mau, a.Mau * b.Tu);
        }

        public double GiaTri()
        {
            return (double)Tu / Mau;
        }
    }

    internal class Bai04
    {
        static public void Run()
        {
            Random rd = new Random();

            PhanSo a = new PhanSo(rd.Next(-110, 111), rd.Next(1, 111));
            PhanSo b = new PhanSo(rd.Next(-110, 111), rd.Next(1, 111));

            Console.Write("Phan so A: "); a.Xuat(); Console.WriteLine();
            Console.Write("Phan so B: "); b.Xuat(); Console.WriteLine();

            Console.Write("Tong: "); (a + b).Xuat(); Console.WriteLine();
            Console.Write("Hieu: "); (a - b).Xuat(); Console.WriteLine();
            Console.Write("Tich: "); (a * b).Xuat(); Console.WriteLine();
            Console.Write("Thuong: "); (a / b).Xuat(); Console.WriteLine();

            Console.Write("\nNhap so luong phan so muon tao: ");
            int n = int.Parse(Console.ReadLine());
            List<PhanSo> ds = new List<PhanSo>();

            for (int i = 0; i < n; i++)
            {
                PhanSo p = new PhanSo(rd.Next(-210, 211), rd.Next(1, 211));
                ds.Add(p);
            }

            Console.WriteLine("\nDanh sach phan so:");
            foreach (var p in ds)
            {
                p.Xuat();
                Console.Write("  ");
            }
            Console.WriteLine();

            PhanSo max = ds[0];
            foreach (var p in ds)
                if (p.GiaTri() > max.GiaTri()) max = p;

            Console.Write("\nPhan so lon nhat: ");
            max.Xuat(); Console.WriteLine();

            ds.Sort((x, y) => x.GiaTri().CompareTo(y.GiaTri()));
            Console.WriteLine("\nDanh sach phan so tang dan:");
            foreach (var p in ds)
            {
                p.Xuat();
                Console.Write("  ");
            }
            Console.WriteLine();
        }
    }
}
