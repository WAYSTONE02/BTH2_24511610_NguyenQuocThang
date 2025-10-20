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
        }

        public void Nhap()
        {
            Console.Write("Nhap tu so: ");
            Tu = int.Parse(Console.ReadLine());
            Console.Write("Nhap mau so: ");
            Mau = int.Parse(Console.ReadLine());
            if (Mau == 0) Mau = 1;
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
            PhanSo kq = new PhanSo
            {
                Tu = a.Tu * b.Mau + b.Tu * a.Mau,
                Mau = a.Mau * b.Mau
            };
            kq.RutGon();
            return kq;
        }

        public static PhanSo operator -(PhanSo a, PhanSo b)
        {
            PhanSo kq = new PhanSo
            {
                Tu = a.Tu * b.Mau - b.Tu * a.Mau,
                Mau = a.Mau * b.Mau
            };
            kq.RutGon();
            return kq;
        }

        public static PhanSo operator *(PhanSo a, PhanSo b)
        {
            PhanSo kq = new PhanSo(a.Tu * b.Tu, a.Mau * b.Mau);
            kq.RutGon();
            return kq;
        }

        public static PhanSo operator /(PhanSo a, PhanSo b)
        {
            PhanSo kq = new PhanSo(a.Tu * b.Mau, a.Mau * b.Tu);
            kq.RutGon();
            return kq;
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
            Console.WriteLine("Nhap phan so thu nhat:");
            PhanSo a = new PhanSo();
            a.Nhap();
            Console.WriteLine("Nhap phan so thu hai:");
            PhanSo b = new PhanSo();
            b.Nhap();

            Console.Write("Tong: "); (a + b).Xuat(); Console.WriteLine();
            Console.Write("Hieu: "); (a - b).Xuat(); Console.WriteLine();
            Console.Write("Tich: "); (a * b).Xuat(); Console.WriteLine();
            Console.Write("Thuong: "); (a / b).Xuat(); Console.WriteLine();

            Console.Write("\nNhap so luong phan so: ");
            int n = int.Parse(Console.ReadLine());
            List<PhanSo> ds = new List<PhanSo>();
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Phan so thu {0}:", i + 1);
                PhanSo p = new PhanSo();
                p.Nhap();
                p.RutGon();
                ds.Add(p);
            }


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