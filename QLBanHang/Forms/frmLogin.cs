using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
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
            // Xử lý đăng nhập ở đây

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
    }
}
