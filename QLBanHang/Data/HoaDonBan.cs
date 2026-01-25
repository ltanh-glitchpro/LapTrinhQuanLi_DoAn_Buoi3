using System;
using System.Collections.Generic;
namespace QLBanHang.Data
{
    public partial class HoaDonBan
    {
        public HoaDonBan()
        {
            ChiTietHoaDonBans = new HashSet<ChiTietHoaDonBan>();
            DoiTraHangs = new HashSet<DoiTraHang>();
        }

        public int MaHoaDon { get; set; }
        public int MaNhanVien { get; set; }
        public int? MaKhachHang { get; set; }
        public string MaKhuyenMai { get; set; }
        public int? MaHttt { get; set; }
        public DateTime? NgayBan { get; set; }
        public decimal? TongTien { get; set; }

        public virtual HinhThucThanhToan MaHtttNavigation { get; set; }
        public virtual KhachHang MaKhachHangNavigation { get; set; }
        public virtual KhuyenMai MaKhuyenMaiNavigation { get; set; }
        public virtual NhanVien MaNhanVienNavigation { get; set; }
        public virtual ICollection<ChiTietHoaDonBan> ChiTietHoaDonBans { get; set; }
        public virtual ICollection<DoiTraHang> DoiTraHangs { get; set; }
    }
}
