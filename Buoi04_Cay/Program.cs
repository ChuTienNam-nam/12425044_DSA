using System;
using System.Collections.Generic;
using System.Text;

namespace Buoi04_Cay
{
    class Node
    {
        public int Data;
        public Node Left;
        public Node Right;

        public Node(int data)
        {
            Data = data;
            Left = null;
            Right = null;
        }
    }

    class CayNhiPhan
    {
        public Node Root;

        public void TaoCayMau()
        {
            Root = new Node(10);
            Root.Left = new Node(5);
            Root.Right = new Node(16);
            Root.Left.Left = new Node(2);
            Root.Left.Right = new Node(8);
            Root.Right.Left = new Node(13);
            Root.Right.Right = new Node(20);
            Root.Left.Right.Left = new Node(7);
        }

        public Node ThemBST(Node node, int val)
        {
            if (node == null) return new Node(val);
            if (val < node.Data) node.Left = ThemBST(node.Left, val);
            else if (val > node.Data) node.Right = ThemBST(node.Right, val);
            return node;
        }

        public int DemSoNut(Node node)
        {
            if (node == null) return 0;
            return 1 + DemSoNut(node.Left) + DemSoNut(node.Right);
        }

        public int TinhTong(Node node)
        {
            if (node == null) return 0;
            return node.Data + TinhTong(node.Left) + TinhTong(node.Right);
        }

        public void HienThiTatCaNut(Node node)
        {
            if (node == null) return;
            Console.Write(node.Data + " ");
            HienThiTatCaNut(node.Left);
            HienThiTatCaNut(node.Right);
        }

        public void HienThiNutChan(Node node)
        {
            if (node == null) return;
            if (node.Data % 2 == 0) Console.Write(node.Data + " ");
            HienThiNutChan(node.Left);
            HienThiNutChan(node.Right);
        }

        public int DemNutChan(Node node)
        {
            if (node == null) return 0;
            int count = (node.Data % 2 == 0) ? 1 : 0;
            return count + DemNutChan(node.Left) + DemNutChan(node.Right);
        }

        public Node TimNut(Node node, int x)
        {
            if (node == null) return null;
            if (node.Data == x) return node;
            Node left = TimNut(node.Left, x);
            if (left != null) return left;
            return TimNut(node.Right, x);
        }

        public int DemSoConTrucTiep(int x)
        {
            Node target = TimNut(Root, x);
            if (target == null) return -1;
            int con = 0;
            if (target.Left != null) con++;
            if (target.Right != null) con++;
            return con;
        }

        public void DuyetNLR(Node node)
        {
            if (node == null) return;
            Console.Write(node.Data + " ");
            DuyetNLR(node.Left);
            DuyetNLR(node.Right);
        }

        public void DuyetLNR(Node node)
        {
            if (node == null) return;
            DuyetLNR(node.Left);
            Console.Write(node.Data + " ");
            DuyetLNR(node.Right);
        }

        public void DuyetLRN(Node node)
        {
            if (node == null) return;
            DuyetLRN(node.Left);
            DuyetLRN(node.Right);
            Console.Write(node.Data + " ");
        }

        public void DuyetTheoMuc()
        {
            if (Root == null) return;
            Queue<Node> q = new Queue<Node>();
            q.Enqueue(Root);
            while (q.Count > 0)
            {
                Node curr = q.Dequeue();
                Console.Write(curr.Data + " ");
                if (curr.Left != null) q.Enqueue(curr.Left);
                if (curr.Right != null) q.Enqueue(curr.Right);
            }
        }

        public void InCauTrucCay(Node node, string indent = "", bool last = true)
        {
            if (node == null) return;
            Console.Write(indent);
            if (last)
            {
                Console.Write("└─");
                indent += "  ";
            }
            else
            {
                Console.Write("├─");
                indent += "│ ";
            }
            Console.WriteLine(node.Data);
            if (node.Left != null || node.Right != null)
            {
                if (node.Left != null) InCauTrucCay(node.Left, indent, node.Right == null);
                if (node.Right != null) InCauTrucCay(node.Right, indent, true);
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            CayNhiPhan cay = new CayNhiPhan();
            cay.TaoCayMau();

            while (true)
            {
                Console.WriteLine("\n================ BUỔI 04: CÂY NHỊ PHÂN ================");
                Console.WriteLine("Cấu trúc cây hiện tại:");
                cay.InCauTrucCay(cay.Root);
                Console.WriteLine("-------------------------------------------------------");
                Console.WriteLine("1. Bài tập 1: Đếm số nút trên cây nhị phân");
                Console.WriteLine("2. Bài tập 2: Tính tổng giá trị các nút trên cây nhị phân");
                Console.WriteLine("3. Bài tập 3: Hiển thị giá trị các nút trên cây nhị phân");
                Console.WriteLine("4. Bài tập 4: Hiển thị giá trị các nút chẵn trên cây");
                Console.WriteLine("5. Bài tập 5: Đếm số lượng nút có giá trị chẵn trên cây");
                Console.WriteLine("6. Bài tập 6: Đếm số con của một nút trên cây nhị phân");
                Console.WriteLine("7. Bài tập 7: Hiển thị giá trị các nút trên cây con trái");
                Console.WriteLine("8. Bài tập 8: Duyệt cây nhị phân theo các thứ tự (NLR, LNR, LRN, Level)");
                Console.WriteLine("9. Nhập thêm nút mới vào cây (hoặc reset cây mẫu)");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn chức năng (0 -> 9): ");

                switch (Console.ReadLine())
                {
                    case "1":
                        Console.WriteLine($"-> Tổng số nút trên cây: {cay.DemSoNut(cay.Root)}");
                        break;
                    case "2":
                        Console.WriteLine($"-> Tổng giá trị các nút trên cây: {cay.TinhTong(cay.Root)}");
                        break;
                    case "3":
                        Console.Write("-> Giá trị các nút trên cây: ");
                        cay.HienThiTatCaNut(cay.Root);
                        Console.WriteLine();
                        break;
                    case "4":
                        Console.Write("-> Các nút có giá trị chẵn: ");
                        cay.HienThiNutChan(cay.Root);
                        Console.WriteLine();
                        break;
                    case "5":
                        Console.WriteLine($"-> Số lượng nút có giá trị chẵn: {cay.DemNutChan(cay.Root)}");
                        break;
                    case "6":
                        Console.Write("Nhập giá trị nút cần kiểm tra số con: ");
                        int x = int.Parse(Console.ReadLine());
                        int soCon = cay.DemSoConTrucTiep(x);
                        if (soCon == -1)
                            Console.WriteLine($"-> Không tìm thấy nút {x} trên cây!");
                        else
                        {
                            Node target = cay.TimNut(cay.Root, x);
                            int tongConChau = cay.DemSoNut(target) - 1;
                            Console.WriteLine($"-> Nút {x} có {soCon} con trực tiếp (và tổng {tongConChau} nút con cháu).");
                        }
                        break;
                    case "7":
                        if (cay.Root == null || cay.Root.Left == null)
                            Console.WriteLine("-> Cây con trái rỗng!");
                        else
                        {
                            Console.Write("-> Các nút trên cây con trái của gốc: ");
                            cay.HienThiTatCaNut(cay.Root.Left);
                            Console.WriteLine();
                        }
                        break;
                    case "8":
                        Console.Write("-> Duyệt tiền thứ tự (NLR): ");
                        cay.DuyetNLR(cay.Root);
                        Console.Write("\n-> Duyệt trung thứ tự (LNR): ");
                        cay.DuyetLNR(cay.Root);
                        Console.Write("\n-> Duyệt hậu thứ tự (LRN): ");
                        cay.DuyetLRN(cay.Root);
                        Console.Write("\n-> Duyệt theo mức (BFS): ");
                        cay.DuyetTheoMuc();
                        Console.WriteLine();
                        break;
                    case "9":
                        Console.Write("1. Thêm nút mới | 2. Khôi phục cây mẫu: ");
                        string sub = Console.ReadLine();
                        if (sub == "1")
                        {
                            Console.Write("Nhập số nguyên cần thêm: ");
                            int val = int.Parse(Console.ReadLine());
                            cay.Root = cay.ThemBST(cay.Root, val);
                            Console.WriteLine("Đã thêm thành công!");
                        }
                        else if (sub == "2")
                        {
                            cay.TaoCayMau();
                            Console.WriteLine("Đã khôi phục cây mẫu!");
                        }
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