namespace QLBanHang.UserControls
{
    partial class UC_Dashboard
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            card1 = new Sunny.UI.UIPanel();
            lblHoaDon = new Label();
            card2 = new Sunny.UI.UIPanel();
            lblDoanhThu = new Label();
            card3 = new Sunny.UI.UIPanel();
            lblSanPham = new Label();
            card1.SuspendLayout();
            card2.SuspendLayout();
            card3.SuspendLayout();
            SuspendLayout();
            // 
            // card1
            // 
            card1.Controls.Add(lblHoaDon);
            card1.FillColor = Color.MediumPurple;
            card1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            card1.Location = new Point(40, 30);
            card1.Margin = new Padding(4, 5, 4, 5);
            card1.MinimumSize = new Size(1, 1);
            card1.Name = "card1";
            card1.Size = new Size(260, 120);
            card1.TabIndex = 0;
            card1.Text = null;
            card1.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblHoaDon
            // 
            lblHoaDon.Font = new Font("Segoe UI", 20F);
            lblHoaDon.ForeColor = Color.White;
            lblHoaDon.Location = new Point(30, 40);
            lblHoaDon.Name = "lblHoaDon";
            lblHoaDon.Size = new Size(100, 23);
            lblHoaDon.TabIndex = 0;
            // 
            // card2
            // 
            card2.Controls.Add(lblDoanhThu);
            card2.FillColor = Color.Orange;
            card2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            card2.Location = new Point(340, 30);
            card2.Margin = new Padding(4, 5, 4, 5);
            card2.MinimumSize = new Size(1, 1);
            card2.Name = "card2";
            card2.Size = new Size(260, 120);
            card2.TabIndex = 1;
            card2.Text = null;
            card2.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblDoanhThu
            // 
            lblDoanhThu.Font = new Font("Segoe UI", 16F);
            lblDoanhThu.ForeColor = Color.White;
            lblDoanhThu.Location = new Point(30, 40);
            lblDoanhThu.Name = "lblDoanhThu";
            lblDoanhThu.Size = new Size(100, 23);
            lblDoanhThu.TabIndex = 0;
            // 
            // card3
            // 
            card3.Controls.Add(lblSanPham);
            card3.FillColor = Color.MediumTurquoise;
            card3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            card3.Location = new Point(640, 30);
            card3.Margin = new Padding(4, 5, 4, 5);
            card3.MinimumSize = new Size(1, 1);
            card3.Name = "card3";
            card3.Size = new Size(260, 120);
            card3.TabIndex = 2;
            card3.Text = null;
            card3.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblSanPham
            // 
            lblSanPham.Font = new Font("Segoe UI", 20F);
            lblSanPham.ForeColor = Color.White;
            lblSanPham.Location = new Point(30, 40);
            lblSanPham.Name = "lblSanPham";
            lblSanPham.Size = new Size(100, 23);
            lblSanPham.TabIndex = 0;
            // 
            // UC_Dashboard
            // 
            Controls.Add(card1);
            Controls.Add(card2);
            Controls.Add(card3);
            Name = "UC_Dashboard";
            Size = new Size(1045, 320);
            Load += UC_Dashboard_Load;
            card1.ResumeLayout(false);
            card2.ResumeLayout(false);
            card3.ResumeLayout(false);
            ResumeLayout(false);
        }
        private Sunny.UI.UIPanel card1;
        private Sunny.UI.UIPanel card2;
        private Sunny.UI.UIPanel card3;
        private System.Windows.Forms.Label lblHoaDon;
        private System.Windows.Forms.Label lblDoanhThu;
        private System.Windows.Forms.Label lblSanPham;
        #endregion
    }
}
