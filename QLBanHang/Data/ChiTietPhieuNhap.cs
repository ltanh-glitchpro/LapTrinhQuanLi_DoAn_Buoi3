using System;
using System.Collections.Generic;

namespace QLBanHang.Data
{
    public partial class ChiTietPhieuNhap
    {
        public int MaPhieuNhap { get; set; }
        public int MaSanPham { get; set; }
        public int SoLuongNhap { get; set; }
        public decimal DonGiaNhap { get; set; }

        public virtual PhieuNhapKho MaPhieuNhapNavigation { get; set; }
    }
}
