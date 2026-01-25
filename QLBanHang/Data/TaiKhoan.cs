using System;
using System.Collections.Generic;

namespace QLBanHang.Data
{
    public partial class TaiKhoan
    {
        public int MaTaiKhoan { get; set; }
        public int? MaNhanVien { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public int PhanQuyen { get; set; }
        public bool? TrangThai { get; set; }

        public virtual NhanVien MaNhanVienNavigation { get; set; }
    }
}
