using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sunny.UI;
using QLBanHang.Data; // Để gọi DbContext của bạn

namespace QLBanHang.Forms
{
    public partial class frmSplash : UIForm
    {
        public frmSplash()
        {
            InitializeComponent();
            this.DoubleBuffered = true; // Chống nhấp nháy giao diện

            // Thiết lập SunnyUI để mượt hơn
            this.AllowShowTitle = false; // Ẩn thanh tiêu đề cho đẹp
            this.uiProcessBarSplash.Step = 1;
        }
        private async void frmSplash_Load(object sender, EventArgs e)
        {
            // 1. Khởi chạy tiến trình Loading mượt mà
            await StartLoadingProcess();

            // 2. Sau khi xong, chuyển sang Form Đăng nhập
            frmLogin login = new frmLogin();
            login.Show();

            this.Hide();
        }

        private async Task StartLoadingProcess()
        {
            uiProcessBarSplash.Value = 0;

            // Chạy song song: vừa tăng thanh Progress, vừa kết nối Database
            var databaseTask = Task.Run(() =>
            {
                try
                {
                    using (var db = new QLBHDbContext())
                    {
                        // "Làm nóng" Entity Framework bằng cách truy vấn thử 1 bản ghi
                        var warmUp = db.SanPhams.FirstOrDefault();
                    }
                }
                catch { /* Xử lý lỗi kết nối nếu cần */ }
            });

            // Vòng lặp tăng thanh tiến trình mượt mà
            while (uiProcessBarSplash.Value < 100)
            {
                uiProcessBarSplash.Value += 1;

                // Cập nhật trạng thái thông minh hơn
                UpdateStatusLabel(uiProcessBarSplash.Value);

                // Delay cực ngắn để tạo cảm giác mượt (30ms)
                await Task.Delay(30);

                // Nếu thanh chạy đến 80% mà Database chưa xong, ta chờ thêm tí
                if (uiProcessBarSplash.Value == 90)
                {
                    await databaseTask;
                }
            }
        }

        private void UpdateStatusLabel(int value)
        {
            if (value < 30) uiLblSplash.Text = "Đang khởi tạo hệ thống...";
            else if (value < 60) uiLblSplash.Text = "Đang kết nối Database SQL Server..."; //
            else if (value < 90) uiLblSplash.Text = "Đang tải danh mục sản phẩm..."; //
            else uiLblSplash.Text = "Hệ thống đã sẵn sàng!";
        }

        
    }
}