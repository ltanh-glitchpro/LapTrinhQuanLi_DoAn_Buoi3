using System;
using System.Collections.Generic;
namespace QLBanHang.Data
{
    public partial class KhachHang
    {
        public KhachHang()
        {
            HoaDonBans = new HashSet<HoaDonBan>();
        }

        public int MaKhachHang { get; set; }
        public string HoTen { get; set; }
        public string DienThoai { get; set; }
        public int? DiemTichLuy { get; set; }

        public virtual ICollection<HoaDonBan> HoaDonBans { get; set; }
    }
}
