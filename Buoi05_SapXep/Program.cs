using System;
using System.Collections.Generic;
using System.Text;

namespace Buoi05_SapXep
{
    class SinhVien
    {
        public string MaSV;
        public string HoTen;
        public double Diem1;
        public double Diem2;
        public double Diem3;

        public SinhVien(string maSV, string hoTen, double d1, double d2, double d3)
        {
            MaSV = maSV;
            HoTen = hoTen;
            Diem1 = d1;
            Diem2 = d2;
            Diem3 = d3;
        }

        public double TinhDiemTB()
        {
            return (Diem1 + Diem2 + Diem3) / 3.0;
        }
    }

    class QuanLySinhVien
    {
        public List<SinhVien> DanhSach = new List<SinhVien>();

        public void TaoDuLieuMau()
        {
            DanhSach.Clear();
            DanhSach.Add(new SinhVien("SV01", "Nguyễn Văn An", 7.5, 8.0, 7.0));
            DanhSach.Add(new SinhVien("SV02", "Trần Thị Bình", 9.0, 8.5, 9.5));
            DanhSach.Add(new SinhVien("SV03", "Lê Trí Trường", 6.5, 7.0, 6.0));
            DanhSach.Add(new SinhVien("SV04", "Phạm Minh Hùng", 8.0, 8.5, 8.0));
            DanhSach.Add(new SinhVien("SV05", "Lê Thị Hằng", 7.0, 7.5, 8.0));
        }

        public void NhapDanhSach()
        {
            DanhSach.Clear();
            Console.Write("Nhập số lượng sinh viên: ");
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($" Nhập sinh viên thứ {i + 1} ");
                Console.Write("Mã sinh viên: ");
                string ma = Console.ReadLine();
                Console.Write("Họ tên sinh viên: ");
                string ten = Console.ReadLine();
                Console.Write("Điểm môn 1: ");
                double d1 = double.Parse(Console.ReadLine());
                Console.Write("Điểm môn 2: ");
                double d2 = double.Parse(Console.ReadLine());
                Console.Write("Điểm môn 3: ");
                double d3 = double.Parse(Console.ReadLine());
                DanhSach.Add(new SinhVien(ma, ten, d1, d2, d3));
            }
        }

        public void InDanhSach()
        {
            Console.WriteLine("{0,-10}  {1,-22}  {2,6}  {3,6}  {4,6}  {5,8}", "Mã SV", "Họ Tên", "Môn 1", "Môn 2", "Môn 3", "ĐTB");
            foreach (var sv in DanhSach)
            {
                Console.WriteLine("{0,-10}  {1,-22}  {2,6:F1}  {3,6:F1}  {4,6:F1}  {5,8:F2}",
                    sv.MaSV, sv.HoTen, sv.Diem1, sv.Diem2, sv.Diem3, sv.TinhDiemTB());
            }
        }

        public void SelectionSortDiemTBGiamDan()
        {
            int n = DanhSach.Count;
            for (int i = 0; i < n - 1; i++)
            {
                int maxIdx = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (DanhSach[j].TinhDiemTB() > DanhSach[maxIdx].TinhDiemTB())
                        maxIdx = j;
                }
                if (maxIdx != i)
                {
                    SinhVien temp = DanhSach[i];
                    DanhSach[i] = DanhSach[maxIdx];
                    DanhSach[maxIdx] = temp;
                }
            }
        }

        public void BubbleSortDiemTBGiamDan()
        {
            int n = DanhSach.Count;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (DanhSach[j].TinhDiemTB() < DanhSach[j + 1].TinhDiemTB())
                    {
                        SinhVien temp = DanhSach[j];
                        DanhSach[j] = DanhSach[j + 1];
                        DanhSach[j + 1] = temp;
                    }
                }
            }
        }

        public void SelectionSortHoTenTangDan()
        {
            int n = DanhSach.Count;
            for (int i = 0; i < n - 1; i++)
            {
                int minIdx = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (string.Compare(DanhSach[j].HoTen, DanhSach[minIdx].HoTen, StringComparison.OrdinalIgnoreCase) < 0)
                        minIdx = j;
                }
                if (minIdx != i)
                {
                    SinhVien temp = DanhSach[i];
                    DanhSach[i] = DanhSach[minIdx];
                    DanhSach[minIdx] = temp;
                }
            }
        }

        public void BubbleSortHoTenTangDan()
        {
            int n = DanhSach.Count;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (DanhSach[j].HoTen.CompareTo(DanhSach[j + 1].HoTen) > 0)
                    {
                        SinhVien temp = DanhSach[j];
                        DanhSach[j] = DanhSach[j + 1];
                        DanhSach[j + 1] = temp;
                    }
                }
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            QuanLySinhVien ql = new QuanLySinhVien();
            ql.TaoDuLieuMau();

            while (true)
            {
                Console.WriteLine("\n BUỔI 05: THUẬT TOÁN SẮP XẾP ");
                Console.WriteLine("1. Hiển thị danh sách sinh viên hiện tại");
                Console.WriteLine("2. Nhập danh sách sinh viên mới (hoặc khôi phục dữ liệu mẫu)");
                Console.WriteLine("3. Bài tập 1: Sắp xếp điểm trung bình từ cao xuống thấp (Selection Sort)");
                Console.WriteLine("4. Bài tập 1: Sắp xếp điểm trung bình từ cao xuống thấp (Bubble Sort)");
                Console.WriteLine("5. Bài tập 2: Sắp xếp danh sách theo họ tên A -> Z (Selection Sort)");
                Console.WriteLine("6. Bài tập 2: Sắp xếp danh sách theo họ tên A -> Z (Bubble Sort - CompareTo)");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn chức năng (0 -> 6): ");

                switch (Console.ReadLine())
                {
                    case "1":
                        ql.InDanhSach();
                        break;
                    case "2":
                        Console.Write("1. Nhập mới từ bàn phím | 2. Khôi phục danh sách mẫu: ");
                        string sub = Console.ReadLine();
                        if (sub == "1") ql.NhapDanhSach();
                        else if (sub == "2")
                        {
                            ql.TaoDuLieuMau();
                            Console.WriteLine("Đã khôi phục danh sách sinh viên mẫu!");
                        }
                        break;
                    case "3":
                        ql.SelectionSortDiemTBGiamDan();
                        Console.WriteLine("-> Đã sắp xếp Điểm TB giảm dần bằng Selection Sort:");
                        ql.InDanhSach();
                        break;
                    case "4":
                        ql.BubbleSortDiemTBGiamDan();
                        Console.WriteLine("-> Đã sắp xếp Điểm TB giảm dần bằng Bubble Sort:");
                        ql.InDanhSach();
                        break;
                    case "5":
                        ql.SelectionSortHoTenTangDan();
                        Console.WriteLine("-> Đã sắp xếp theo Họ tên tăng dần bằng Selection Sort:");
                        ql.InDanhSach();
                        break;
                    case "6":
                        ql.BubbleSortHoTenTangDan();
                        Console.WriteLine("-> Đã sắp xếp theo Họ tên tăng dần bằng Bubble Sort (CompareTo):");
                        ql.InDanhSach();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ!");
                        break;
                }
            }
        }
    }
}