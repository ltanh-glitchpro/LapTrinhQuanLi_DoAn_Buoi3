using System;
using System.Collections.Generic;

namespace QLBanHang.Data
{
    public partial class DoiTraHang
    {
        public int MaDoiTra { get; set; }
        public int MaHoaDon { get; set; }
        public DateTime? NgayDoiTra { get; set; }
        public string LyDoDoiTra { get; set; }
        public decimal? TongTienHoanTra { get; set; }

        public virtual HoaDonBan MaHoaDonNavigation { get; set; }
    }
}
