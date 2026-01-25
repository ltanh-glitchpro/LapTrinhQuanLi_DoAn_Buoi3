using System;
using System.Collections.Generic;

namespace QLBanHang.Data
{
    public partial class ChatLieu
    {
        public ChatLieu()
        {
            SanPhams = new HashSet<SanPham>();
        }
        public int MaChatLieu { get; set; }
        public string TenChatLieu { get; set; }

        public virtual ICollection<SanPham> SanPhams { get; set; }
    }
}
