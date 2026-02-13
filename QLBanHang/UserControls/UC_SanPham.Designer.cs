namespace QLBanHang.UserControls
{
    partial class UC_SanPham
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
            dgvSanPham = new DataGridView();
            txtID = new TextBox();
            txtTen = new TextBox();
            txtGiaNhap = new TextBox();
            txtGiaBan = new TextBox();
            txtSoLuong = new TextBox();
            txtDonVi = new TextBox();
            txtSearch = new TextBox();
            cbChatLieu = new ComboBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSanPham).BeginInit();
            SuspendLayout();
            // 
            // dgvSanPham
            // 
            dgvSanPham.ColumnHeadersHeight = 29;
            dgvSanPham.Location = new Point(20, 200);
            dgvSanPham.Name = "dgvSanPham";
            dgvSanPham.RowHeadersWidth = 51;
            dgvSanPham.Size = new Size(900, 300);
            dgvSanPham.TabIndex = 0;
            // 
            // txtID
            // 
            txtID.Location = new Point(20, 20);
            txtID.Name = "txtID";
            txtID.Size = new Size(100, 27);
            txtID.TabIndex = 1;
            // 
            // txtTen
            // 
            txtTen.Location = new Point(150, 20);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(100, 27);
            txtTen.TabIndex = 2;
            // 
            // txtGiaNhap
            // 
            txtGiaNhap.Location = new Point(280, 20);
            txtGiaNhap.Name = "txtGiaNhap";
            txtGiaNhap.Size = new Size(100, 27);
            txtGiaNhap.TabIndex = 3;
            // 
            // txtGiaBan
            // 
            txtGiaBan.Location = new Point(410, 20);
            txtGiaBan.Name = "txtGiaBan";
            txtGiaBan.Size = new Size(100, 27);
            txtGiaBan.TabIndex = 4;
            // 
            // txtSoLuong
            // 
            txtSoLuong.Location = new Point(540, 20);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(100, 27);
            txtSoLuong.TabIndex = 5;
            // 
            // txtDonVi
            // 
            txtDonVi.Location = new Point(670, 20);
            txtDonVi.Name = "txtDonVi";
            txtDonVi.Size = new Size(100, 27);
            txtDonVi.TabIndex = 6;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(250, 60);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 27);
            txtSearch.TabIndex = 8;
            // 
            // cbChatLieu
            // 
            cbChatLieu.Location = new Point(20, 60);
            cbChatLieu.Name = "cbChatLieu";
            cbChatLieu.Size = new Size(200, 28);
            cbChatLieu.TabIndex = 7;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(20, 110);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 34);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "Thêm";
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(120, 110);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 34);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Sửa";
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(220, 110);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(95, 34);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "Xóa";
            // 
            // UC_SanPham
            // 
            Controls.Add(dgvSanPham);
            Controls.Add(txtID);
            Controls.Add(txtTen);
            Controls.Add(txtGiaNhap);
            Controls.Add(txtGiaBan);
            Controls.Add(txtSoLuong);
            Controls.Add(txtDonVi);
            Controls.Add(cbChatLieu);
            Controls.Add(txtSearch);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Name = "UC_SanPham";
            Size = new Size(1091, 672);
            ((System.ComponentModel.ISupportInitialize)dgvSanPham).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        private System.Windows.Forms.DataGridView dgvSanPham;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.TextBox txtGiaNhap;
        private System.Windows.Forms.TextBox txtGiaBan;
        private System.Windows.Forms.TextBox txtSoLuong;
        private System.Windows.Forms.TextBox txtDonVi;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cbChatLieu;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;

        #endregion
    }
}
