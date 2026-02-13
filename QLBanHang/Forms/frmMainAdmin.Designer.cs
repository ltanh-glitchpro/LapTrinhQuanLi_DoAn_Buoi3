using Sunny.UI;

namespace QLBanHang.Forms
{
    partial class frmMainAdmin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            sidebar = new Sunny.UI.UIPanel();
            panelMain = new Sunny.UI.UIPanel();

            btnTrangChu = new Sunny.UI.UISymbolButton();
            btnHoaDon = new Sunny.UI.UISymbolButton();
            btnSanPham = new Sunny.UI.UISymbolButton();
            btnKhachHang = new Sunny.UI.UISymbolButton();
            btnNhapKho = new Sunny.UI.UISymbolButton();
            btnNhanVien = new Sunny.UI.UISymbolButton();
            btnTaiKhoan = new Sunny.UI.UISymbolButton();

            sidebar.Dock = DockStyle.Left;
            sidebar.Width = 240;
            sidebar.FillColor = System.Drawing.Color.FromArgb(30, 35, 60);

            panelMain.Dock = DockStyle.Fill;

            InitButton(btnTrangChu, "Trang chủ", btnTrangChu_Click);
            InitButton(btnHoaDon, "Đơn hàng", btnHoaDon_Click);
            InitButton(btnSanPham, "Sản phẩm", btnSanPham_Click);
            InitButton(btnKhachHang, "Khách hàng", btnKhachHang_Click);
            InitButton(btnNhapKho, "Nhập hàng", btnNhapKho_Click);
            InitButton(btnNhanVien, "Nhân viên", btnNhanVien_Click);
            InitButton(btnTaiKhoan, "Tài khoản", btnTaiKhoan_Click);

            sidebar.Controls.Add(btnTaiKhoan);
            sidebar.Controls.Add(btnNhanVien);
            sidebar.Controls.Add(btnNhapKho);
            sidebar.Controls.Add(btnKhachHang);
            sidebar.Controls.Add(btnSanPham);
            sidebar.Controls.Add(btnHoaDon);
            sidebar.Controls.Add(btnTrangChu);

            Controls.Add(panelMain);
            Controls.Add(sidebar);

            Load += frmMainAdmin_Load;
        }
        void InitButton(UISymbolButton btn, string text, EventHandler click)
        {
            btn.Text = text;
            btn.Dock = DockStyle.Top;
            btn.Height = 60;
            btn.FillColor = System.Drawing.Color.FromArgb(45, 50, 80);
            btn.Click += click;
        }
        #endregion

        private Sunny.UI.UIPanel sidebar;
        private Sunny.UI.UIPanel panelMain;
        private Sunny.UI.UISymbolButton btnTrangChu;
        private Sunny.UI.UISymbolButton btnHoaDon;
        private Sunny.UI.UISymbolButton btnSanPham;
        private Sunny.UI.UISymbolButton btnKhachHang;
        private Sunny.UI.UISymbolButton btnNhapKho;
        private Sunny.UI.UISymbolButton btnNhanVien;
        private Sunny.UI.UISymbolButton btnTaiKhoan;
    }
}