using System;
using System.Collections.Generic;
using System.Text;

namespace Buoi03_Stack_Queue
{
    class Bai1
    {
        static bool KiemTraBieuThuc(string expr)
        {
            Stack<char> stack = new Stack<char>();
            foreach (char c in expr)
            {
                if (c == '(' || c == '[' || c == '{')
                {
                    stack.Push(c);
                }
                else if (c == ')' || c == ']' || c == '}')
                {
                    if (stack.Count == 0) return false;
                    char top = stack.Pop();
                    if ((c == ')' && top != '(') ||
                        (c == ']' && top != '[') ||
                        (c == '}' && top != '{'))
                    {
                        return false;
                    }
                }
            }
            return stack.Count == 0;
        }

        public static void Run()
        {
            Console.WriteLine("\n--- BÀI TẬP 1: KIỂM TRA DẤU NGOẶC BIỂU THỨC (STACK) ---");
            string[] mau = { "{[a + (b * c)] - d}", "[(a + b) * (c - d]", "((a + b))" };
            foreach (string s in mau)
            {
                Console.WriteLine($"Biểu thức mẫu: {s,-25} -> {(KiemTraBieuThuc(s) ? "Hợp lệ" : "Không hợp lệ")}");
            }

            Console.Write("\nNhập biểu thức của bạn để kiểm tra (Enter để bỏ qua): ");
            string inp = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(inp))
            {
                Console.WriteLine($"Kết quả: {(KiemTraBieuThuc(inp) ? "Biểu thức hợp lệ" : "Biểu thức sai")}");
            }
        }
    }

    class Bai2
    {
        public static void Run()
        {
            Console.WriteLine("\n--- BÀI TẬP 2: MÔ PHỎNG LỊCH SỬ TRÌNH DUYỆT WEB (2 STACK) ---");
            Stack<string> backStack = new Stack<string>();
            Stack<string> forwardStack = new Stack<string>();
            string current = "https://google.com";

            void Visit(string url)
            {
                backStack.Push(current);
                current = url;
                forwardStack.Clear();
                Console.WriteLine($"Đã truy cập: {current}");
            }

            Visit("https://github.com");
            Visit("https://utehy.edu.vn");

            while (true)
            {
                Console.WriteLine($"\nTrang hiện tại: [{current}] (Back: {backStack.Count} | Forward: {forwardStack.Count})");
                Console.WriteLine("1. Truy cập trang mới | 2. Back | 3. Forward | 0. Quay lại");
                Console.Write("Chọn: ");
                string c = Console.ReadLine();
                if (c == "1")
                {
                    Console.Write("Nhập URL mới: ");
                    Visit(Console.ReadLine());
                }
                else if (c == "2")
                {
                    if (backStack.Count > 0)
                    {
                        forwardStack.Push(current);
                        current = backStack.Pop();
                        Console.WriteLine($"Back -> {current}");
                    }
                    else Console.WriteLine("Không có trang trước đó!");
                }
                else if (c == "3")
                {
                    if (forwardStack.Count > 0)
                    {
                        backStack.Push(current);
                        current = forwardStack.Pop();
                        Console.WriteLine($"Forward -> {current}");
                    }
                    else Console.WriteLine("Không có trang kế tiếp!");
                }
                else if (c == "0") return;
            }
        }
    }

    class Bai3
    {
        static Stack<string> callStack = new Stack<string>();

        static void HienThiStack()
        {
            Console.WriteLine("   [Call Stack hiện tại]: " + (callStack.Count == 0 ? "Rỗng" : string.Join(" <- ", callStack)));
        }

        static void CallFunction(string frame)
        {
            Console.WriteLine($"-> Gọi hàm: {frame}");
            callStack.Push(frame);
            HienThiStack();
        }

        static void ReturnFunction()
        {
            if (callStack.Count > 0)
            {
                string frame = callStack.Pop();
                Console.WriteLine($"<- Kết thúc và trả về từ hàm: {frame}");
                HienThiStack();
            }
        }

        public static void Run()
        {
            Console.WriteLine("\n--- BÀI TẬP 3: MÔ PHỎNG FUNCTION CALL STACK ---");
            callStack.Clear();
            CallFunction("Main()");
            CallFunction("TinhTong(a=5, b=10)");
            CallFunction("KiemTraSo(x=5)");
            ReturnFunction();
            ReturnFunction();
            CallFunction("InKetQua(15)");
            ReturnFunction();
            ReturnFunction();
        }
    }

    class Bai4
    {
        public static void Run()
        {
            Console.WriteLine("\n--- BÀI TẬP 4: MÔ PHỎNG HỆ THỐNG IN ẤN (QUEUE - FIFO) ---");
            Queue<string> printQueue = new Queue<string>();
            printQueue.Enqueue("TaiLieu_BaoCaoDSA.pdf");
            printQueue.Enqueue("DeThi_LapTrinh.docx");
            printQueue.Enqueue("AnhThe_12425044.png");

            while (true)
            {
                Console.WriteLine($"\nSố tài liệu đang chờ in: {printQueue.Count}");
                Console.WriteLine("1. Thêm yêu cầu in (Enqueue) | 2. Thực hiện in tài liệu đầu hàng đợi (Dequeue) | 3. Xem danh sách chờ | 0. Quay lại");
                Console.Write("Chọn: ");
                string c = Console.ReadLine();
                if (c == "1")
                {
                    Console.Write("Nhập tên tài liệu cần in: ");
                    string doc = Console.ReadLine();
                    printQueue.Enqueue(doc);
                    Console.WriteLine($"Đã thêm '{doc}' vào hàng đợi in.");
                }
                else if (c == "2")
                {
                    if (printQueue.Count > 0)
                        Console.WriteLine($"Đang in và hoàn tất: {printQueue.Dequeue()}");
                    else
                        Console.WriteLine("Hàng đợi in đang trống!");
                }
                else if (c == "3")
                {
                    Console.WriteLine("Hàng đợi: " + (printQueue.Count == 0 ? "Trống" : string.Join(" -> ", printQueue)));
                }
                else if (c == "0") return;
            }
        }
    }

    class Bai5
    {
        public static void Run()
        {
            Console.WriteLine("\n--- BÀI TẬP 5: MÔ PHỎNG ĐƯỜNG TRUYỀN DỮ LIỆU MẠNG (QUEUE) ---");
            Queue<string> packetQueue = new Queue<string>();
            string[] packets = { "Packet_01 [SYN]", "Packet_02 [ACK]", "Packet_03 [DATA: Hello]", "Packet_04 [FIN]" };

            Console.WriteLine("1. Gửi các gói tin vào đường truyền:");
            foreach (string p in packets)
            {
                packetQueue.Enqueue(p);
                Console.WriteLine($"   + Gửi vào Queue: {p}");
            }

            Console.WriteLine("\n2. Bộ định tuyến xử lý gói tin theo thứ tự đến:");
            while (packetQueue.Count > 0)
            {
                string currentPacket = packetQueue.Dequeue();
                Console.WriteLine($"   -> Đã nhận và xử lý: {currentPacket}");
            }
        }
    }

    class Bai6
    {
        class KhachHang
        {
            public int SoThuTu;
            public string HoTen;
            public string DichVu;
            public string ThoiGianDen;

            public override string ToString()
            {
                return $"[STT {SoThuTu:D2}] {HoTen} - DV: {DichVu} (Đến lúc: {ThoiGianDen})";
            }
        }

        public static void Run()
        {
            Console.WriteLine("\n--- BÀI TẬP 6: QUẢN LÝ HÀNG ĐỢI NGÂN HÀNG / DỊCH VỤ KHÁCH HÀNG ---");
            Queue<KhachHang> hangDoi = new Queue<KhachHang>();
            int stt = 1;

            hangDoi.Enqueue(new KhachHang { SoThuTu = stt++, HoTen = "Nguyễn Văn An", DichVu = "Mở thẻ", ThoiGianDen = "08:05" });
            hangDoi.Enqueue(new KhachHang { SoThuTu = stt++, HoTen = "Trần Thị Bình", DichVu = "Gửi tiết kiệm", ThoiGianDen = "08:10" });
            hangDoi.Enqueue(new KhachHang { SoThuTu = stt++, HoTen = "Lê Hoàng Cường", DichVu = "Chuyển tiền", ThoiGianDen = "08:12" });

            while (true)
            {
                Console.WriteLine($"\nSố khách đang chờ: {hangDoi.Count}");
                Console.WriteLine("1. Khách hàng mới đến (Enqueue) | 2. Phục vụ khách tiếp theo (Dequeue) | 3. Xem hàng đợi | 0. Quay lại");
                Console.Write("Chọn: ");
                string c = Console.ReadLine();
                if (c == "1")
                {
                    Console.Write("Họ tên khách hàng: ");
                    string ten = Console.ReadLine();
                    Console.Write("Loại dịch vụ: ");
                    string dv = Console.ReadLine();
                    hangDoi.Enqueue(new KhachHang
                    {
                        SoThuTu = stt++,
                        HoTen = ten,
                        DichVu = dv,
                        ThoiGianDen = DateTime.Now.ToString("HH:mm")
                    });
                    Console.WriteLine("Đã cấp số và thêm khách vào hàng đợi!");
                }
                else if (c == "2")
                {
                    if (hangDoi.Count > 0)
                        Console.WriteLine($"Mời khách hàng vào quầy: {hangDoi.Dequeue()}");
                    else
                        Console.WriteLine("Hiện không có khách hàng nào đang chờ!");
                }
                else if (c == "3")
                {
                    if (hangDoi.Count == 0) Console.WriteLine("Hàng đợi trống.");
                    else foreach (var kh in hangDoi) Console.WriteLine(" - " + kh);
                }
                else if (c == "0") return;
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            while (true)
            {
                Console.WriteLine("\n================ BUỔI 03: STACK VÀ QUEUE ================");
                Console.WriteLine("1. Bài tập 1: Kiểm tra tính đúng đắn của biểu thức toán học (Stack)");
                Console.WriteLine("2. Bài tập 2: Mô phỏng lịch sử trình duyệt web Back/Forward (2 Stack)");
                Console.WriteLine("3. Bài tập 3: Mô phỏng quá trình thực thi chương trình (Function Call Stack)");
                Console.WriteLine("4. Bài tập 4: Mô phỏng hệ thống in ấn FIFO (Queue)");
                Console.WriteLine("5. Bài tập 5: Mô phỏng đường truyền dữ liệu mạng (Queue)");
                Console.WriteLine("6. Bài tập 6: Quản lý hàng đợi tại Ngân hàng / Dịch vụ khách hàng (Queue)");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn bài tập muốn chạy (0 -> 6): ");

                switch (Console.ReadLine())
                {
                    case "1": Bai1.Run(); break;
                    case "2": Bai2.Run(); break;
                    case "3": Bai3.Run(); break;
                    case "4": Bai4.Run(); break;
                    case "5": Bai5.Run(); break;
                    case "6": Bai6.Run(); break;
                    case "0": return;
                    default: Console.WriteLine("Lựa chọn không hợp lệ!"); break;
                }
            }
        }
    }
}