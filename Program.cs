using System;
using System.Collections.Generic;

namespace ThuatToanDeXuatThayTheNguyenLieu
{
    class NguyenLieu
    {
        public int Ma { get; set; }
        public string Ten { get; set; }
        public string Loai { get; set; }

        public NguyenLieu(int ma, string ten, string loai)
        {
            Ma = ma;
            Ten = ten;
            Loai = loai;
        }
    }

    class MonAn
    {
        public int Ma { get; set; }
        public string Ten { get; set; }
        public List<int> NguyenLieuIds { get; set; }

        public MonAn(int ma, string ten, List<int> nl)
        {
            Ma = ma;
            Ten = ten;
            NguyenLieuIds = nl;
        }
    }

    class Program
    {
        static List<NguyenLieu> dsNguyenLieu = new List<NguyenLieu>()
        {
            new NguyenLieu(101, "Thit bo", "thit"),
            new NguyenLieu(201, "Thit heo bam", "thit"),
            new NguyenLieu(301, "Thit ga", "thit"),

            new NguyenLieu(102, "Ca rot", "rau cu"),
            new NguyenLieu(202, "Hanh la", "rau cu"),
            new NguyenLieu(302, "Khoai tay", "rau cu"),

            new NguyenLieu(104, "Hanh tay", "gia vi"),
            new NguyenLieu(303, "Toi", "gia vi"),

            new NguyenLieu(105, "Muoi", "gia vi"),
            new NguyenLieu(203, "Nuoc mam", "gia vi"),
            new NguyenLieu(304, "Nuoc tuong", "gia vi"),

            new NguyenLieu(401, "Mi Y", "tinh bot"),
            new NguyenLieu(402, "Banh pho", "tinh bot")
        };

        static List<MonAn> dsMonAn = new List<MonAn>()
        {
            new MonAn(1, "Bo ham rau cu", new List<int>{101, 102, 302, 104, 105}),
            new MonAn(2, "Canh thit bam khoai tay", new List<int>{201, 302, 202, 105, 203}),
            new MonAn(3, "Mi Y sot ca chua", new List<int>{401, 102, 104, 303, 304})
        };

        static string TenNguyenLieu(int ma)
        {
            var nl = dsNguyenLieu.Find(x => x.Ma == ma);
            return nl != null ? nl.Ten : "Khong xac dinh";
        }

        static NguyenLieu TimNguyenLieu(int ma)
        {
            return dsNguyenLieu.Find(x => x.Ma == ma);
        }

        static void DeXuatThayThe(int maNL, MonAn mon)
        {
            var nlGoc = TimNguyenLieu(maNL);
            if (nlGoc == null)
            {
                Console.WriteLine("Nguyen lieu khong ton tai.");
                return;
            }

            if (!mon.NguyenLieuIds.Contains(maNL))
            {
                Console.WriteLine($"Nguyen lieu \"{nlGoc.Ten}\" khong co trong mon \"{mon.Ten}\".");
                return;
            }

            Console.WriteLine($"\nDang tim thay the cho \"{nlGoc.Ten}\" trong mon \"{mon.Ten}\"...");

            var goiY = dsNguyenLieu.FindAll(x => x.Loai == nlGoc.Loai && x.Ma != nlGoc.Ma);
            if (goiY.Count == 0)
            {
                Console.WriteLine($"Khong co nguyen lieu thay the hop ly cho \"{nlGoc.Ten}\".");
            }
            else
            {
                Console.WriteLine("Cac goi y thay the:");
                foreach (var g in goiY)
                {
                    Console.WriteLine($"- {g.Ten}");
                }
            }
        }

        static void Main()
        {
            Console.WriteLine("=== HE THONG DE XUAT NGUYEN LIEU THAY THE ===\n");

            Console.WriteLine("Chon mon an ban dang xem:");
            foreach (var mon in dsMonAn)
            {
                Console.WriteLine($"{mon.Ma}. {mon.Ten}");
            }

            Console.Write("Nhap lua chon: ");
            if (!int.TryParse(Console.ReadLine(), out int chonMon))
            {
                Console.WriteLine("Loi: Vui long nhap mot so!");
                return;
            }

            var monChon = dsMonAn.Find(x => x.Ma == chonMon);
            if (monChon == null)
            {
                Console.WriteLine("Mon an khong ton tai!");
                return;
            }

            Console.WriteLine($"\nNguyen lieu cua mon \"{monChon.Ten}\":");
            for (int i = 0; i < monChon.NguyenLieuIds.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {TenNguyenLieu(monChon.NguyenLieuIds[i])}");
            }

            Console.Write("Chon nguyen lieu ban muon thay the (nhap so thu tu): ");
            if (!int.TryParse(Console.ReadLine(), out int chonNL))
            {
                Console.WriteLine("Vui long nhap mot so hop le!");
                return;
            }

            if (chonNL < 1 || chonNL > monChon.NguyenLieuIds.Count)
            {
                Console.WriteLine("Lua chon khong hop le!");
                return;
            }

            int maNL_Goc = monChon.NguyenLieuIds[chonNL - 1];
            DeXuatThayThe(maNL_Goc, monChon);
        }
    }
}
