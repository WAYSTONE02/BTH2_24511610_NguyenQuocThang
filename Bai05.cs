using System;
using System.Collections.Generic;
namespace BTH2
{
class KhuDat
{
    public string DiaChi { get; set; }
    public double DienTich { get; set; }

    public virtual void Nhap()
    {
        Console.Write("Nhap dia chi: ");
        DiaChi = Console.ReadLine();
        Console.Write("Nhap dien tich: ");
        DienTich = double.Parse(Console.ReadLine());
    }

    public virtual void Xuat()
    {
        Console.WriteLine("Dia chi: {0}, Dien tich: {1}", DiaChi, DienTich);
    }
}

class NhaPho : KhuDat
{
    public int NamXayDung { get; set; }
    public int SoTang { get; set; }

    public override void Nhap()
    {
        base.Nhap();
        Console.Write("Nhap nam xay dung: ");
        NamXayDung = int.Parse(Console.ReadLine());
        Console.Write("Nhap so tang: ");
        SoTang = int.Parse(Console.ReadLine());
    }

    public override void Xuat()
    {
        Console.WriteLine("Nha pho - Dia chi: {0}, Dien tich: {1}, Nam: {2}, Tang: {3}", DiaChi, DienTich, NamXayDung, SoTang);
    }
}

class ChungCu : KhuDat
{
    public int Tang { get; set; }
    public double GiaBan { get; set; }

    public override void Nhap()
    {
        base.Nhap();
        Console.Write("Nhap tang: ");
        Tang = int.Parse(Console.ReadLine());
        Console.Write("Nhap gia ban: ");
        GiaBan = double.Parse(Console.ReadLine());
    }

    public override void Xuat()
    {
        Console.WriteLine("Chung cu - Dia chi: {0}, Dien tich: {1}, Tang: {2}, Gia: {3}", DiaChi, DienTich, Tang, GiaBan);
    }
}

internal class Bai05
{
    static public void Run()
    {
        List<KhuDat> ds = new List<KhuDat>();
        int chon;
        do
        {
            Console.WriteLine("\n1. Nhap khu dat");
            Console.WriteLine("2. Nhap nha pho");
            Console.WriteLine("3. Nhap chung cu");
            Console.WriteLine("0. Thoat nhap");
            Console.Write("Chon: ");
            chon = int.Parse(Console.ReadLine());

            KhuDat obj = null;
            if (chon == 1) obj = new KhuDat();
            else if (chon == 2) obj = new NhaPho();
            else if (chon == 3) obj = new ChungCu();

            if (obj != null)
            {
                obj.Nhap();
                ds.Add(obj);
            }
        } while (chon != 0);

        Console.WriteLine("\n--- Danh sach ---");
        foreach (var item in ds)
            item.Xuat();

        Console.WriteLine("\n--- Nha pho co dien tich > 60 va xay dung tu 2019 tro len ---");
        foreach (var item in ds)
        {
            NhaPho np = item as NhaPho;
            if (np != null && np.DienTich > 60 && np.NamXayDung >= 2019)
                np.Xuat();
        }

        Console.WriteLine("\n--- Khu dat (khong phai nha pho, khong phai chung cu) co dien tich > 100 ---");
        foreach (var item in ds)
        {
            if (!(item is NhaPho) && !(item is ChungCu) && item.DienTich > 100)
                item.Xuat();
        }
    }
}
}