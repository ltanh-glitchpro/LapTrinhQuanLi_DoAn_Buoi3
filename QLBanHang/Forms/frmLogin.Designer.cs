namespace QLBanHang.Forms
{
    partial class frmLogin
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
            uipnlLeft = new Sunny.UI.UIPanel();
            uilblTieude = new Sunny.UI.UILabel();
            uipnlPicture = new Sunny.UI.UIPanel();
            uilblTieuderight = new Sunny.UI.UILabel();
            uitxtDangNhap = new Sunny.UI.UITextBox();
            uitxtPass = new Sunny.UI.UITextBox();
            uibtnDangNhap = new Sunny.UI.UIButton();
            uiLinklblDangKy = new Sunny.UI.UILinkLabel();
            uiLinklblQMT = new Sunny.UI.UILinkLabel();
            uiSymbolButtonThoat = new Sunny.UI.UISymbolButton();
            uiSymbolButtonThuNho = new Sunny.UI.UISymbolButton();
            uipnlLeft.SuspendLayout();
            SuspendLayout();
            // 
            // uipnlLeft
            // 
            uipnlLeft.Controls.Add(uilblTieude);
            uipnlLeft.Controls.Add(uipnlPicture);
            uipnlLeft.Dock = DockStyle.Left;
            uipnlLeft.FillColor = Color.Pink;
            uipnlLeft.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uipnlLeft.Location = new Point(0, 0);
            uipnlLeft.Margin = new Padding(4, 5, 4, 5);
            uipnlLeft.MinimumSize = new Size(1, 1);
            uipnlLeft.Name = "uipnlLeft";
            uipnlLeft.RadiusSides = Sunny.UI.UICornerRadiusSides.LeftTop | Sunny.UI.UICornerRadiusSides.LeftBottom;
            uipnlLeft.RectColor = Color.Pink;
            uipnlLeft.Size = new Size(595, 550);
            uipnlLeft.TabIndex = 0;
            uipnlLeft.Text = null;
            uipnlLeft.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uilblTieude
            // 
            uilblTieude.BackColor = Color.Transparent;
            uilblTieude.Font = new Font("Arial Rounded MT Bold", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uilblTieude.ForeColor = Color.White;
            uilblTieude.Location = new Point(28, 28);
            uilblTieude.Name = "uilblTieude";
            uilblTieude.Size = new Size(384, 99);
            uilblTieude.TabIndex = 1;
            uilblTieude.Text = "PHẦN MỀM\r\nQUẢN LÝ BÁN HÀNG";
            // 
            // uipnlPicture
            // 
            uipnlPicture.BackColor = Color.Transparent;
            uipnlPicture.BackgroundImage = Properties.Resources.Background;
            uipnlPicture.BackgroundImageLayout = ImageLayout.Stretch;
            uipnlPicture.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uipnlPicture.Location = new Point(0, 179);
            uipnlPicture.Margin = new Padding(4, 5, 4, 5);
            uipnlPicture.MinimumSize = new Size(1, 1);
            uipnlPicture.Name = "uipnlPicture";
            uipnlPicture.RectColor = Color.Pink;
            uipnlPicture.Size = new Size(591, 341);
            uipnlPicture.TabIndex = 0;
            uipnlPicture.Text = null;
            uipnlPicture.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uilblTieuderight
            // 
            uilblTieuderight.BackColor = Color.Transparent;
            uilblTieuderight.Font = new Font("Arial Rounded MT Bold", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uilblTieuderight.ForeColor = Color.Pink;
            uilblTieuderight.Location = new Point(597, 90);
            uilblTieuderight.Name = "uilblTieuderight";
            uilblTieuderight.Size = new Size(311, 102);
            uilblTieuderight.TabIndex = 1;
            uilblTieuderight.Text = "CHÀO MỪNG\r\nTRỞ LẠI VỚI PHẦN MỀM";
            uilblTieuderight.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // uitxtDangNhap
            // 
            uitxtDangNhap.Font = new Font("Microsoft Sans Serif", 7.8F);
            uitxtDangNhap.Location = new Point(603, 217);
            uitxtDangNhap.Margin = new Padding(4, 5, 4, 5);
            uitxtDangNhap.MinimumSize = new Size(1, 16);
            uitxtDangNhap.Name = "uitxtDangNhap";
            uitxtDangNhap.Padding = new Padding(5);
            uitxtDangNhap.RectColor = Color.White;
            uitxtDangNhap.ShowText = false;
            uitxtDangNhap.Size = new Size(284, 47);
            uitxtDangNhap.Symbol = 61447;
            uitxtDangNhap.SymbolColor = Color.Black;
            uitxtDangNhap.TabIndex = 2;
            uitxtDangNhap.TextAlignment = ContentAlignment.MiddleLeft;
            uitxtDangNhap.Watermark = "TÊN ĐĂNG NHẬP";
            uitxtDangNhap.TextChanged += uitxtDangNhap_TextChanged;
            uitxtDangNhap.KeyUp += uitxtDangNhap_KeyUp;
            uitxtDangNhap.KeyPress += uitxtDangNhap_KeyPress;
            // 
            // uitxtPass
            // 
            uitxtPass.ButtonFillColor = Color.White;
            uitxtPass.ButtonForeColor = Color.Black;
            uitxtPass.ButtonRectColor = Color.White;
            uitxtPass.ButtonStyleInherited = false;
            uitxtPass.ButtonSymbol = 61550;
            uitxtPass.ButtonSymbolOffset = new Point(0, 0);
            uitxtPass.ButtonSymbolSize = 22;
            uitxtPass.Font = new Font("Microsoft Sans Serif", 7.8F);
            uitxtPass.Location = new Point(603, 274);
            uitxtPass.Margin = new Padding(4, 5, 4, 5);
            uitxtPass.MinimumSize = new Size(1, 16);
            uitxtPass.Name = "uitxtPass";
            uitxtPass.Padding = new Padding(5);
            uitxtPass.PasswordChar = '●';
            uitxtPass.RectColor = Color.White;
            uitxtPass.ShowButton = true;
            uitxtPass.ShowText = false;
            uitxtPass.Size = new Size(284, 47);
            uitxtPass.Symbol = 61475;
            uitxtPass.SymbolColor = Color.Black;
            uitxtPass.TabIndex = 3;
            uitxtPass.TextAlignment = ContentAlignment.MiddleLeft;
            uitxtPass.Watermark = "MẬT KHẨU";
            uitxtPass.ButtonClick += uitxtPass_ButtonClick;
            uitxtPass.KeyUp += uitxtPass_KeyUp;
            // 
            // uibtnDangNhap
            // 
            uibtnDangNhap.FillColor = Color.FromArgb(248, 164, 175);
            uibtnDangNhap.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            uibtnDangNhap.Location = new Point(603, 401);
            uibtnDangNhap.MinimumSize = new Size(1, 1);
            uibtnDangNhap.Name = "uibtnDangNhap";
            uibtnDangNhap.RectColor = Color.FromArgb(248, 164, 175);
            uibtnDangNhap.Size = new Size(284, 47);
            uibtnDangNhap.TabIndex = 4;
            uibtnDangNhap.Text = "ĐĂNG NHẬP";
            uibtnDangNhap.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uibtnDangNhap.Click += uibtnDangNhap_Click;
            // 
            // uiLinklblDangKy
            // 
            uiLinklblDangKy.ActiveLinkColor = Color.FromArgb(80, 160, 255);
            uiLinklblDangKy.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 163);
            uiLinklblDangKy.ForeColor = Color.Black;
            uiLinklblDangKy.LinkBehavior = LinkBehavior.AlwaysUnderline;
            uiLinklblDangKy.LinkColor = Color.White;
            uiLinklblDangKy.Location = new Point(597, 451);
            uiLinklblDangKy.Name = "uiLinklblDangKy";
            uiLinklblDangKy.Size = new Size(72, 29);
            uiLinklblDangKy.TabIndex = 5;
            uiLinklblDangKy.TabStop = true;
            uiLinklblDangKy.Text = "ĐĂNG KÝ";
            uiLinklblDangKy.TextAlign = ContentAlignment.MiddleCenter;
            uiLinklblDangKy.VisitedLinkColor = Color.Red;
            uiLinklblDangKy.Click += uiLinklblDangKy_Click;
            // 
            // uiLinklblQMT
            // 
            uiLinklblQMT.ActiveLinkColor = Color.FromArgb(80, 160, 255);
            uiLinklblQMT.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 163);
            uiLinklblQMT.ForeColor = Color.White;
            uiLinklblQMT.LinkBehavior = LinkBehavior.AlwaysUnderline;
            uiLinklblQMT.LinkColor = Color.White;
            uiLinklblQMT.Location = new Point(773, 451);
            uiLinklblQMT.Name = "uiLinklblQMT";
            uiLinklblQMT.Size = new Size(124, 29);
            uiLinklblQMT.TabIndex = 6;
            uiLinklblQMT.TabStop = true;
            uiLinklblQMT.Text = "QUÊN MẬT KHẨU";
            uiLinklblQMT.TextAlign = ContentAlignment.MiddleCenter;
            uiLinklblQMT.VisitedLinkColor = Color.Red;
            // 
            // uiSymbolButtonThoat
            // 
            uiSymbolButtonThoat.FillColor = Color.Transparent;
            uiSymbolButtonThoat.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiSymbolButtonThoat.Location = new Point(854, 12);
            uiSymbolButtonThoat.MinimumSize = new Size(1, 1);
            uiSymbolButtonThoat.Name = "uiSymbolButtonThoat";
            uiSymbolButtonThoat.RectColor = Color.Transparent;
            uiSymbolButtonThoat.Size = new Size(33, 31);
            uiSymbolButtonThoat.Symbol = 61453;
            uiSymbolButtonThoat.TabIndex = 7;
            uiSymbolButtonThoat.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiSymbolButtonThoat.Click += uiSymbolButtonThoat_Click;
            // 
            // uiSymbolButtonThuNho
            // 
            uiSymbolButtonThuNho.FillColor = Color.Transparent;
            uiSymbolButtonThuNho.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiSymbolButtonThuNho.Location = new Point(815, 12);
            uiSymbolButtonThuNho.MinimumSize = new Size(1, 1);
            uiSymbolButtonThuNho.Name = "uiSymbolButtonThuNho";
            uiSymbolButtonThuNho.RectColor = Color.Transparent;
            uiSymbolButtonThuNho.Size = new Size(33, 31);
            uiSymbolButtonThuNho.Symbol = 61544;
            uiSymbolButtonThuNho.TabIndex = 8;
            uiSymbolButtonThuNho.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiSymbolButtonThuNho.Click += uiSymbolButtonThuNho_Click;
            // 
            // frmLogin
            // 
            AllowShowTitle = false;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(30, 30, 35);
            ClientSize = new Size(900, 550);
            ControlBox = false;
            Controls.Add(uiSymbolButtonThuNho);
            Controls.Add(uiSymbolButtonThoat);
            Controls.Add(uiLinklblQMT);
            Controls.Add(uiLinklblDangKy);
            Controls.Add(uibtnDangNhap);
            Controls.Add(uitxtPass);
            Controls.Add(uitxtDangNhap);
            Controls.Add(uilblTieuderight);
            Controls.Add(uipnlLeft);
            ForeColor = Color.White;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmLogin";
            Padding = new Padding(0);
            RectColor = Color.FromArgb(30, 30, 35);
            ShowTitle = false;
            ZoomScaleRect = new Rectangle(19, 19, 800, 450);
            uipnlLeft.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UIPanel uipnlLeft;
        private Sunny.UI.UIPanel uipnlPicture;
        private Sunny.UI.UILabel uilblTieude;
        private Sunny.UI.UILabel uilblTieuderight;
        private Sunny.UI.UITextBox uitxtDangNhap;
        private Sunny.UI.UITextBox uitxtPass;
        private Sunny.UI.UIButton uibtnDangNhap;
        private Sunny.UI.UILinkLabel uiLinklblDangKy;
        private Sunny.UI.UILinkLabel uiLinklblQMT;
        private Sunny.UI.UISymbolButton uiSymbolButtonThoat;
        private Sunny.UI.UISymbolButton uiSymbolButtonThuNho;
    }
}