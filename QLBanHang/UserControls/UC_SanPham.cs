using Microsoft.Data.SqlClient;
using QLBanHang.Data;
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
    public partial class UC_SanPham : UserControl
    {
        string conn = @"Data Source=LAPTOP-TUANANH;Initial Catalog=QLBanHang;Integrated Security=True; TrustServerCertificate=True";
        public UC_SanPham()
        {
            InitializeComponent();
        }

        private void UC_SanPham_Load(object sender, EventArgs e)
        {
            LoadChatLieu();
            LoadData();
        }
        void LoadChatLieu()
        {
            using (SqlConnection cn = new SqlConnection(conn))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM ChatLieu", cn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cbChatLieu.DataSource = dt;
                cbChatLieu.DisplayMember = "TenChatLieu";
                cbChatLieu.ValueMember = "MaChatLieu";
            }
        }
        void LoadData()
        {
            using (SqlConnection cn = new SqlConnection(conn))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM SanPham", cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvSanPham.DataSource = dt;
            }
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            using (SqlConnection cn = new SqlConnection(conn))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO SanPham(TenSanPham,MaChatLieu,SoLuongTon,GiaNhap,GiaBan,DonViTinh) VALUES(@ten,@cl,@sl,@gn,@gb,@dvt)", cn);
                cmd.Parameters.AddWithValue("@ten", txtTen.Text);
                cmd.Parameters.AddWithValue("@cl", cbChatLieu.SelectedValue);
                cmd.Parameters.AddWithValue("@sl", txtSoLuong.Text);
                cmd.Parameters.AddWithValue("@gn", txtGiaNhap.Text);
                cmd.Parameters.AddWithValue("@gb", txtGiaBan.Text);
                cmd.Parameters.AddWithValue("@dvt", txtDonVi.Text);
                cmd.ExecuteNonQuery();
            }
            LoadData();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            using (SqlConnection cn = new SqlConnection(conn))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("UPDATE SanPham SET TenSanPham=@ten,MaChatLieu=@cl,SoLuongTon=@sl,GiaNhap=@gn,GiaBan=@gb,DonViTinh=@dvt WHERE MaSanPham=@id", cn);
                cmd.Parameters.AddWithValue("@id", txtID.Text);
                cmd.Parameters.AddWithValue("@ten", txtTen.Text);
                cmd.Parameters.AddWithValue("@cl", cbChatLieu.SelectedValue);
                cmd.Parameters.AddWithValue("@sl", txtSoLuong.Text);
                cmd.Parameters.AddWithValue("@gn", txtGiaNhap.Text);
                cmd.Parameters.AddWithValue("@gb", txtGiaBan.Text);
                cmd.Parameters.AddWithValue("@dvt", txtDonVi.Text);
                cmd.ExecuteNonQuery();
            }
            LoadData();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            using (SqlConnection cn = new SqlConnection(conn))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM SanPham WHERE MaSanPham=@id", cn);
                cmd.Parameters.AddWithValue("@id", txtID.Text);
                cmd.ExecuteNonQuery();
            }
            LoadData();
        }

        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtID.Text = dgvSanPham.CurrentRow.Cells["MaSanPham"].Value.ToString();
            txtTen.Text = dgvSanPham.CurrentRow.Cells["TenSanPham"].Value.ToString();
            txtSoLuong.Text = dgvSanPham.CurrentRow.Cells["SoLuongTon"].Value.ToString();
            txtGiaNhap.Text = dgvSanPham.CurrentRow.Cells["GiaNhap"].Value.ToString();
            txtGiaBan.Text = dgvSanPham.CurrentRow.Cells["GiaBan"].Value.ToString();
            txtDonVi.Text = dgvSanPham.CurrentRow.Cells["DonViTinh"].Value.ToString();
            cbChatLieu.SelectedValue = dgvSanPham.CurrentRow.Cells["MaChatLieu"].Value;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            using (SqlConnection cn = new SqlConnection(conn))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM SanPham WHERE TenSanPham LIKE N'%'+@k+'%'", cn);
                da.SelectCommand.Parameters.AddWithValue("@k", txtSearch.Text);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvSanPham.DataSource = dt;
            }
        }
    }
}
