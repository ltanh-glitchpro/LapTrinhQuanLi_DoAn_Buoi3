using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLBanHang.Data
{
    [Table("TaiKhoan")]
    public class TaiKhoan
    {
        [Key]
        public int MaTaiKhoan { get; set; } // Khớp với IDENTITY PRIMARY KEY trong SQL

        public int? MaNhanVien { get; set; } //

        [Required]
        public string TenDangNhap { get; set; } //

        [Required]
        public string MatKhau { get; set; } //

        public int PhanQuyen { get; set; } //

        public bool TrangThai { get; set; } //

        [ForeignKey("MaNhanVien")]
        public virtual NhanVien MaNhanVienNavigation { get; set; } //
    }
}