using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoQLHS
{
    class HocSinh
    {
        // Thuộc tính của lớp HocSinh
        public string hoTen { get; set; }
        public string lop { get; set; }
        public double diemVan { get; set; }
        public double diemToan { get; set; }

        // Phương thức khởi tạo không tham số
        public HocSinh()
        {
            hoTen = "";
            lop = "";
            diemVan = 0.0;
            diemToan = 0.0;
        }

        // Phương thức khởi tạo có tham số
        public HocSinh(string hoTen, string lop, double diemVan, double diemToan)
        {
            this.hoTen = hoTen;
            this.lop = lop;
            this.diemVan = diemVan;
            this.diemToan = diemToan;
        }

        // Phương thức nhập thông tin từ bàn phím
        public void NhapThongTin()
        {
            Console.Write("Nhap ho ten: ");
            hoTen = Console.ReadLine();

            Console.Write("Nhap lop: ");
            lop = Console.ReadLine();

            Console.Write("Nhap diem Van: ");
            diemVan = double.Parse(Console.ReadLine());

            Console.Write("Nhap diem Toan: ");
            diemToan = double.Parse(Console.ReadLine());
        }

        // Phương thức xuất thông tin ra màn hình console
        public void XuatThongTin()
        {
            Console.WriteLine("Ho ten: {0}", hoTen);
            Console.WriteLine("Lop: {0}", lop);
            Console.WriteLine("Diem Van: {0}", diemVan);
            Console.WriteLine("Diem Toan: {0}", diemToan);
        }
    }
}
