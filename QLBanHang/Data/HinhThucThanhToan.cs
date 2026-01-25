namespace QLBanHang.Data
{
    public partial class HinhThucThanhToan
    {
        public HinhThucThanhToan()
        {
            HoaDonBans = new HashSet<HoaDonBan>();
        }

        public int MaHttt { get; set; }
        public string TenHttt { get; set; }

        public virtual ICollection<HoaDonBan> HoaDonBans { get; set; }
    }
}
