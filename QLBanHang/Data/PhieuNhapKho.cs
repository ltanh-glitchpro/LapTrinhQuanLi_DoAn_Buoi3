using System;
using System.Collections.Generic;


namespace QLBanHang.Data
{
    public partial class PhieuNhapKho
    {
        public PhieuNhapKho()
        {
            ChiTietPhieuNhaps = new HashSet<ChiTietPhieuNhap>();
        }

        public int MaPhieuNhap { get; set; }
        public int MaNcc { get; set; }
        public int MaNhanVien { get; set; }
        public DateTime? NgayNhap { get; set; }
        public decimal? TongTienNhap { get; set; }

        public virtual NhaCungCap MaNccNavigation { get; set; }
        public virtual NhanVien MaNhanVienNavigation { get; set; }
        public virtual ICollection<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; }
    }
}
