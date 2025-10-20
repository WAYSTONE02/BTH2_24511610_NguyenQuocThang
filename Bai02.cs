using System;
using System.IO;
using System.Text;

namespace BTH2
{
    internal class Bai02
    {
        static public void Run()
        {
            Console.OutputEncoding = Encoding.Unicode;
            Console.Write("Nhap duong dan thu muc: ");
            string path = Console.ReadLine();

            if (!Directory.Exists(path))
            {
                Console.WriteLine("Thu muc khong ton tai.");
                return;
            }

            DirectoryInfo dir = new DirectoryInfo(path);
            Console.WriteLine($"\n Directory of {dir.FullName}\n");

            FileSystemInfo[] items = dir.GetFileSystemInfos();

            int fileCount = 0, dirCount = 0;
            long totalSize = 0;

            foreach (var item in items)
            {
                string date = item.LastWriteTime.ToString("dd/MM/yyyy hh:mm tt");
                string type = "";
                string size = "";

                if (item is DirectoryInfo)
                {
                    type = "<DIR>";
                    dirCount++;
                }
                else if (item is FileInfo f)
                {
                    size = f.Length.ToString("N0");
                    totalSize += f.Length;
                    fileCount++;
                }

                Console.WriteLine($"{date,-20} {type,-8} {size,15} {item.Name}");
            }

            Console.WriteLine($"\n {fileCount} File(s) {totalSize:N0} bytes");
            Console.WriteLine($" {dirCount} Dir(s) {GetDriveFreeSpace(path):N0} bytes free");
        }

        static long GetDriveFreeSpace(string path)
        {
            DriveInfo drive = new DriveInfo(Path.GetPathRoot(path));
            return drive.AvailableFreeSpace;
        }
    }
}
