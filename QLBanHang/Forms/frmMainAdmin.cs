using System;
using System.Windows.Forms;
using Sunny.UI;
using QLBanHang.UserControls;

namespace QLBanHang.Forms
{
    public partial class frmMainAdmin : UIForm
    {
        UC_Dashboard ucDashboard = new UC_Dashboard();
        UC_SanPham ucSanPham = new UC_SanPham();
        UC_KhachHang ucKhachHang = new UC_KhachHang();
        UC_HoaDon ucHoaDon = new UC_HoaDon();
        UC_NhanVien ucNhanVien = new UC_NhanVien();
        UC_NhapKho ucNhapKho = new UC_NhapKho();
        UC_TaiKhoan ucTaiKhoan = new UC_TaiKhoan();

        public frmMainAdmin()
        {
            InitializeComponent();
            WindowState = FormWindowState.Maximized;
        }

        private void frmMainAdmin_Load(object sender, EventArgs e)
        {
            LoadUC(ucDashboard);
        }

        void LoadUC(UserControl uc)
        {
            panelMain.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panelMain.Controls.Add(uc);
        }

        private void btnTrangChu_Click(object sender, EventArgs e) => LoadUC(ucDashboard);
        private void btnSanPham_Click(object sender, EventArgs e) => LoadUC(ucSanPham);
        private void btnKhachHang_Click(object sender, EventArgs e) => LoadUC(ucKhachHang);
        private void btnHoaDon_Click(object sender, EventArgs e) => LoadUC(ucHoaDon);
        private void btnNhanVien_Click(object sender, EventArgs e) => LoadUC(ucNhanVien);
        private void btnNhapKho_Click(object sender, EventArgs e) => LoadUC(ucNhapKho);
        private void btnTaiKhoan_Click(object sender, EventArgs e) => LoadUC(ucTaiKhoan);
    }
}
