using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLBanHang.UserControls
{
    public partial class UC_Dashboard : UserControl
    {
        string conn = @"Data Source=LAPTOP-TUANANH;Initial Catalog=QLBanHang;Integrated Security=True; TrustServerCertificate=True";
        public UC_Dashboard()
        {
            InitializeComponent();
        }

        private void UC_Dashboard_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        void LoadData()
        {
            using (SqlConnection cn = new SqlConnection(conn))
            {
                cn.Open();

                SqlCommand cmd1 = new SqlCommand(
                    "SELECT COUNT(*) FROM HoaDonBan WHERE CAST(NgayBan AS DATE)=CAST(GETDATE() AS DATE)", cn);
                lblHoaDon.Text = cmd1.ExecuteScalar().ToString();

                SqlCommand cmd2 = new SqlCommand(
                    "SELECT ISNULL(SUM(TongTien),0) FROM HoaDonBan WHERE CAST(NgayBan AS DATE)=CAST(GETDATE() AS DATE)", cn);
                lblDoanhThu.Text = cmd2.ExecuteScalar().ToString() + " VNĐ";

                SqlCommand cmd3 = new SqlCommand(
                    "SELECT ISNULL(SUM(SoLuong),0) FROM ChiTietHoaDonBan ct JOIN HoaDonBan hd ON ct.MaHoaDon=hd.MaHoaDon WHERE CAST(hd.NgayBan AS DATE)=CAST(GETDATE() AS DATE)", cn);
                lblSanPham.Text = cmd3.ExecuteScalar().ToString();
            }
        }
    }
}
