using System;
using System.Collections.Generic;
namespace QLBanHang.Data
{
    public partial class KhuyenMai
    {
        public KhuyenMai()
        {
            HoaDonBans = new HashSet<HoaDonBan>();
        }

        public string MaKhuyenMai { get; set; }
        public string TenChuongTrinh { get; set; }
        public int? PhanTramGiam { get; set; }
        public DateTime? NgayBatDau { get; set; }
        public DateTime? NgayKetThuc { get; set; }

        public virtual ICollection<HoaDonBan> HoaDonBans { get; set; }
    }
}
