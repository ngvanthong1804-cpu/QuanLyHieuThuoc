using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyHieuThuoc
{
    public partial class DonViTinh : Form
    {
        ConnectData conn = new ConnectData();
        SqlDataAdapter da;
        DataTable dt;
        public DonViTinh()
        {
            InitializeComponent();
            this.Load += DonViTinh_Load;
        }
        private void DonViTinh_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                conn.connect();
                string query = @"SELECT MaDVT, TenDVT 
                                FROM DonViTinh
                                ORDER BY MaDVT DESC";

                da = new SqlDataAdapter(query, conn.conn);
                dt = new DataTable();
                da.Fill(dt);

                dgvDonViTinh.DataSource = dt;

                // Đặt tên cột
                dgvDonViTinh.Columns["MaDVT"].HeaderText = "Mã ĐVT";
                dgvDonViTinh.Columns["TenDVT"].HeaderText = "Tên đơn vị tính";

                // Auto resize columns
                dgvDonViTinh.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message, "Lỗi",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.disconnect();
            }
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtTenDVT.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên đơn vị tính!");
                    return;
                }

                conn.connect();
                string query = @"INSERT INTO DonViTinh (TenDVT)
                               VALUES (@TenDVT)";

                SqlCommand cmd = new SqlCommand(query, conn.conn);
                cmd.Parameters.AddWithValue("@TenDVT", txtTenDVT.Text);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    MessageBox.Show("Thêm đơn vị tính thành công!");
                    ClearForm();
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm đơn vị tính: " + ex.Message);
            }
            finally
            {
                conn.disconnect();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvDonViTinh.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn đơn vị tính cần sửa!");
                return;
            }

            try
            {
                if (string.IsNullOrEmpty(txtTenDVT.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên đơn vị tính!");
                    return;
                }

                conn.connect();
                string query = @"UPDATE DonViTinh SET TenDVT = @TenDVT
                               WHERE MaDVT = @MaDVT";

                SqlCommand cmd = new SqlCommand(query, conn.conn);
                cmd.Parameters.AddWithValue("@TenDVT", txtTenDVT.Text);
                cmd.Parameters.AddWithValue("@MaDVT", dgvDonViTinh.CurrentRow.Cells["MaDVT"].Value);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    MessageBox.Show("Sửa đơn vị tính thành công!");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa đơn vị tính: " + ex.Message);
            }
            finally
            {
                conn.disconnect();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dgvDonViTinh.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn đơn vị tính cần xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa đơn vị tính này?\n\nLưu ý: Không thể xóa nếu đơn vị tính đã được sử dụng trong thuốc.",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    conn.connect();
                    string query = "DELETE FROM DonViTinh WHERE MaDVT = @MaDVT";
                    SqlCommand cmd = new SqlCommand(query, conn.conn);
                    cmd.Parameters.AddWithValue("@MaDVT", dgvDonViTinh.CurrentRow.Cells["MaDVT"].Value);

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Xóa đơn vị tính thành công!");
                        ClearForm();
                        LoadData();
                    }
                }
                catch (SqlException ex) when (ex.Number == 547) // Foreign key constraint
                {
                    MessageBox.Show("Không thể xóa đơn vị tính này vì đã được sử dụng trong danh mục thuốc!",
                                  "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa đơn vị tính: " + ex.Message);
                }
                finally
                {
                    conn.disconnect();
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtTimKiem.Text.Trim();
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataView dv = new DataView(dt);
                    dv.RowFilter = $"TenDVT LIKE '%{keyword}%'";
                    dgvDonViTinh.DataSource = dv;
                }
                else
                {
                    MessageBox.Show("Không có dữ liệu để tìm kiếm!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }
        private void dgvDonViTinh_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDonViTinh.Rows[e.RowIndex];
                txtTenDVT.Text = row.Cells["TenDVT"].Value?.ToString();
            }
        }

        private void ClearForm()
        {
            txtTenDVT.Clear();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearForm();
            txtTimKiem.Clear();
            LoadData();
        }
    }
}
