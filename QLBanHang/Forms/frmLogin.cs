using QLBanHang.Data;
using Sunny.UI;

namespace QLBanHang.Forms
{
    public partial class frmLogin : UIForm
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void uibtnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = uitxtDangNhap.Text.Trim();
            string matKhau = uitxtPass.Text.Trim();

            // 1. HIỆU ỨNG CẢNH BÁO: Kiểm tra dữ liệu rỗng
            if (string.IsNullOrEmpty(tenDangNhap))
            {
                this.ShowWarningTip("Bạn quên nhập Tên đăng nhập rồi!");
                uitxtDangNhap.Focus(); // Đưa chuột về ô này
                return;
            }

            if (string.IsNullOrEmpty(matKhau))
            {
                this.ShowWarningTip("Mật khẩu không được để trống!");
                uitxtPass.Focus();
                return;
            }

            // 2. HIỆU ỨNG XỬ LÝ: Biến con chuột thành vòng tròn xoay xoay
            this.Cursor = Cursors.WaitCursor;

            try
            {
                using (var db = new QLBHDbContext())
                {
                    // Tìm tài khoản trong Database
                    var taiKhoan = db.TaiKhoans
                                     .FirstOrDefault(tk => tk.TenDangNhap == tenDangNhap && tk.MatKhau == matKhau);

                    // Trả con chuột về bình thường sau khi tìm xong
                    this.Cursor = Cursors.Default;

                    // 3. XỬ LÝ KẾT QUẢ
                    if (taiKhoan == null)
                    {
                        // Hiệu ứng Rung form (nếu muốn) hoặc báo lỗi đẹp
                        this.ShowErrorTip("Sai Tên đăng nhập hoặc Mật khẩu!");
                        uitxtPass.Clear(); // Xóa mật khẩu sai đi
                        uitxtPass.Focus();
                        return;
                    }

                    // Kiểm tra bị khóa (Nếu cột TrangThai = false là khóa)
                    if (taiKhoan.TrangThai == false)
                    {
                        this.ShowErrorTip("Tài khoản này đang bị KHÓA!\nVui lòng liên hệ Admin.");
                        return;
                    }

                    // 4. ĐĂNG NHẬP THÀNH CÔNG -> HIỆU ỨNG ĐẸP
                    // Hiện thông báo trượt màu xanh
                    this.ShowSuccessTip($"Chào mừng {taiKhoan.TenDangNhap} quay trở lại!");

                    // Đợi 0.5 giây cho người dùng đọc thông báo rồi mới chuyển trang (Tạo cảm giác mượt mà)
                    System.Threading.Thread.Sleep(500);

                    // --- MỞ FORM CHÍNH (DASHBOARD) ---
                    // Bạn nhớ bỏ comment 3 dòng dưới khi đã tạo frmMain nhé

                    // frmMain f = new frmMain();
                    // this.Hide(); // Ẩn form đăng nhập
                    // f.ShowDialog(); // Hiện form chính

                    // Khi tắt form chính thì hiện lại form đăng nhập (hoặc thoát luôn tùy bạn)
                    // this.Show(); 
                }
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                // Báo lỗi hệ thống (ví dụ mất mạng, sai chuỗi kết nối SQL)
                this.ShowErrorTip("Lỗi kết nối cơ sở dữ liệu!\n" + ex.Message);
            }
        }

        private void uiSymbolButtonThoat_Click(object sender, EventArgs e)
        {
            // Thoát ứng dụng
            Application.Exit();
        }

        private void uiSymbolButtonThuNho_Click(object sender, EventArgs e)
        {
            // Thu nhỏ cửa sổ
            this.WindowState = FormWindowState.Minimized;
        }

        private void uitxtPass_ButtonClick(object sender, EventArgs e)
        {
            if (uitxtPass.PasswordChar == '●')
            {
                // Nếu đang ẩn (*) -> Hiện mật khẩu lên
                uitxtPass.PasswordChar = '\0'; // '\0' nghĩa là không dùng ký tự che
                uitxtPass.ButtonSymbol = 61552; // Đổi icon thành "Mắt gạch chéo" (Eye Slash)
            }
            else
            {
                // Nếu đang hiện -> Ẩn mật khẩu đi
                uitxtPass.PasswordChar = '●';
                uitxtPass.ButtonSymbol = 61550; // Đổi lại icon "Con mắt" (Eye)
            }
        }
        private async void ShakeControl(Control obj)
        {
            // Kiểm tra và ép kiểu sang UITextBox của SunnyUI
            if (obj is Sunny.UI.UITextBox uiControl)
            {
                // Lưu lại màu viền và vị trí ban đầu từ thiết kế
                Color originalRectColor = uiControl.RectColor;
                Point originalLocation = uiControl.Location;
                Random rnd = new Random();

                // 1. Đổi màu viền sang Đỏ ngay lập tức
                uiControl.RectColor = Color.Red;

                // 2. Thực hiện rung qua lại
                for (int i = 0; i < 10; i++)
                {
                    uiControl.Location = new Point(originalLocation.X + rnd.Next(-5, 5), originalLocation.Y);
                    await Task.Delay(20);
                    uiControl.Location = new Point(originalLocation.X, originalLocation.Y);
                    await Task.Delay(20);
                }

                // 3. Trả về vị trí và màu viền gốc (thường là White)
                uiControl.Location = originalLocation;
                uiControl.RectColor = originalRectColor;
            }
        }

        private void uitxtDangNhap_TextChanged(object sender, EventArgs e)
        {
            // Nếu phát hiện có ký tự lạ (do Paste hoặc bộ gõ tiếng Việt)
            if (System.Text.RegularExpressions.Regex.IsMatch(uitxtDangNhap.Text, @"[^a-zA-Z0-9]"))
            {
                ShakeControl(uitxtDangNhap);
                // Xóa bỏ các ký tự không hợp lệ
                uitxtDangNhap.Text = System.Text.RegularExpressions.Regex.Replace(uitxtDangNhap.Text, @"[^a-zA-Z0-9]", "");
                uitxtDangNhap.SelectionStart = uitxtDangNhap.Text.Length;
            }
        }

        private void uitxtDangNhap_KeyPress(object sender, KeyPressEventArgs e)
        {// Chặn dấu cách và ký tự đặc biệt
            if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Ngăn không cho ký tự xuất hiện
                ShakeControl(uitxtDangNhap); // Truyền chính xác tên control vào đây
                this.ShowWarningTip("Tên đăng nhập: Chỉ dùng chữ cái và số!");
            }
        }

        private void uitxtDangNhap_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Nhấn Enter ở ô tài khoản thì nhảy xuống ô mật khẩu cho tiện
                uitxtPass.Focus();
            }
        }

        private void uitxtPass_KeyUp(object sender, KeyEventArgs e)
        {
            // Kiểm tra nếu phím vừa nhấn là Enter
            if (e.KeyCode == Keys.Enter)
            {
                // Kích hoạt sự kiện Click của nút Đăng nhập
                uibtnDangNhap_Click(sender, e);
            }
        }

        private void uiLinklblDangKy_Click(object sender, EventArgs e)
        {
            //frmDangKy f = new frmDangKy();
           // f.ShowDialog();
        }
    }
}
