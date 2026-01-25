using System;
using System.Collections.Generic;
namespace QLBanHang.Data
{
    public partial class NhaCungCap
    {
        public NhaCungCap()
        {
            PhieuNhapKhos = new HashSet<PhieuNhapKho>();
        }

        public int MaNcc { get; set; }
        public string TenNcc { get; set; }
        public string DiaChi { get; set; }
        public string DienThoai { get; set; }

        public virtual ICollection<PhieuNhapKho> PhieuNhapKhos { get; set; }
    }
}
