using System;
using System.Collections.Generic;

namespace QLBanHang.Data
{
    public partial class ChiTietHoaDonBan
    {
        public int MaHoaDon { get; set; }
        public int MaSanPham { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGiaBan { get; set; }
        public decimal? ThanhTien { get; set; }

        public virtual HoaDonBan MaHoaDonNavigation { get; set; }
        public virtual SanPham MaSanPhamNavigation { get; set; }
    }
}
