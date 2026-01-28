namespace QLBanHang.Forms
{
    partial class frmSplash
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
            uiProcessBarSplash = new Sunny.UI.UIProcessBar();
            uiLblSplash = new Sunny.UI.UILabel();
            SuspendLayout();
            // 
            // uiProcessBarSplash
            // 
            uiProcessBarSplash.Dock = DockStyle.Bottom;
            uiProcessBarSplash.FillColor = Color.FromArgb(235, 243, 255);
            uiProcessBarSplash.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiProcessBarSplash.Location = new Point(0, 319);
            uiProcessBarSplash.MinimumSize = new Size(3, 3);
            uiProcessBarSplash.Name = "uiProcessBarSplash";
            uiProcessBarSplash.Size = new Size(600, 31);
            uiProcessBarSplash.TabIndex = 0;
            // 
            // uiLblSplash
            // 
            uiLblSplash.BackColor = Color.Transparent;
            uiLblSplash.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            uiLblSplash.ForeColor = Color.FromArgb(48, 48, 48);
            uiLblSplash.Location = new Point(210, 287);
            uiLblSplash.Name = "uiLblSplash";
            uiLblSplash.Size = new Size(233, 29);
            uiLblSplash.TabIndex = 1;
            uiLblSplash.Text = "Đang khởi tạo hệ thống...";
            // 
            // frmSplash
            // 
            AllowShowTitle = false;
            AutoScaleMode = AutoScaleMode.None;
            BackgroundImage = Properties.Resources.Background_Loading;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(600, 350);
            Controls.Add(uiLblSplash);
            Controls.Add(uiProcessBarSplash);
            Name = "frmSplash";
            Padding = new Padding(0);
            ShowInTaskbar = false;
            ShowTitle = false;
            Text = "FormSplash";
            ZoomScaleRect = new Rectangle(19, 19, 800, 450);
            Load += frmSplash_Load;
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UIProcessBar uiProcessBarSplash;
        private Sunny.UI.UILabel uiLblSplash;
    }
}