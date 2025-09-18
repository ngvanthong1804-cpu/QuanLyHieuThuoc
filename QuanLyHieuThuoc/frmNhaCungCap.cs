using ClosedXML;
using ClosedXML.Excel;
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
    public partial class frmNhaCungCap : Form
    {
        ConnectData conn = new ConnectData();
        SqlDataAdapter da;
        DataTable dt;

        public frmNhaCungCap()
        {
            InitializeComponent();
            this.Load += frmNhaCungCap_Load;
        }
        private void frmNhaCungCap_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
                conn.connect();
                string query = @"SELECT MaNCC, TenNCC, DiaChi, SoDienThoai, Email, GhiChu
                                FROM NhaCungCap
                                ORDER BY MaNCC DESC";

                da = new SqlDataAdapter(query,conn.conn);
                dt = new DataTable();
                da.Fill(dt);

                dgvNhaCungCap.DataSource = dt;


                dgvNhaCungCap.Columns["MaNCC"].HeaderText = "Mã NCC";
                dgvNhaCungCap.Columns["TenNCC"].HeaderText = "Tên NCC";
                dgvNhaCungCap.Columns["DiaChi"].HeaderText = "Địa chỉ";
                dgvNhaCungCap.Columns["SoDienThoai"].HeaderText = "SĐT";
                dgvNhaCungCap.Columns["Email"].HeaderText = "Email";
                dgvNhaCungCap.Columns["GhiChu"].HeaderText = "Ghi chú";


                dgvNhaCungCap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                conn.disconnect();
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            double a;
            if (txtTenNCC.Text == "" || txtDiaChi.Text == "" || txtSoDienThoai.Text == "" || txtEmail.Text == "" ||txtGhiChu.Text == "")
            {
                MessageBox.Show("Chưa nhập đủ thông tin", "Thông báo", MessageBoxButtons.OK);
            }
            else if (!double.TryParse(this.txtSoDienThoai.Text, out a))
            {
                MessageBox.Show("Điện thoại phải là số!!", "Thông báo", MessageBoxButtons.OK);
            }
            else
            {
                conn.connect();
                string query = @"INSERT INTO NhaCungCap (TenNCC, DiaChi, SoDienThoai, Email, GhiChu)
                               VALUES (@TenNCC, @DiaChi, @SoDienThoai, @Email, @GhiChu)";

                SqlCommand cmd = new SqlCommand(query, conn.conn);
                cmd.Parameters.AddWithValue("@TenNCC", txtTenNCC.Text);
                cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                cmd.Parameters.AddWithValue("@SoDienThoai", txtSoDienThoai.Text);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Thêm thành công!!", "Thông báo", MessageBoxButtons.OK);
                LoadData();
                ClearForm();
                conn.disconnect();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            double a;
            if (txtTenNCC.Text == "" || txtDiaChi.Text == "" || txtSoDienThoai.Text == "" || txtEmail.Text == "" || txtGhiChu.Text == "")
            {
                MessageBox.Show("Chưa nhập đủ thông tin", "Thông báo", MessageBoxButtons.OK);
            }
            else if (!double.TryParse(this.txtSoDienThoai.Text, out a))
            {
                MessageBox.Show("Điện thoại phải là số!!", "Thông báo", MessageBoxButtons.OK);
            }
            else
            {
                conn.connect();
                string query = @"UPDATE NhaCungCap SET TenNCC=@TenNCC, DiaChi=@DiaChi, 
                               SoDienThoai=@SoDienThoai, Email=@Email, GhiChu=@GhiChu
                               WHERE MaNCC=@MaNCC";

                SqlCommand cmd = new SqlCommand(query, conn.conn);
                cmd.Parameters.AddWithValue("@TenNCC", txtTenNCC.Text);
                cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                cmd.Parameters.AddWithValue("@SoDienThoai", txtSoDienThoai.Text);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text);
                cmd.Parameters.AddWithValue("@MaNCC", dgvNhaCungCap.CurrentRow.Cells["MaNCC"].Value);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Sửa thành công!!", "Thông báo", MessageBoxButtons.OK);
                LoadData();
                ClearForm();
                conn.disconnect();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvNhaCungCap.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa nhà cung cấp này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    conn.connect();
                    string query = "DELETE FROM NhaCungCap WHERE MaNCC=@MaNCC";
                    SqlCommand cmd = new SqlCommand(query, conn.conn);
                    cmd.Parameters.AddWithValue("@MaNCC", dgvNhaCungCap.CurrentRow.Cells["MaNCC"].Value);

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Xóa nhà cung cấp thành công!");
                        ClearForm();
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa nhà cung cấp: " + ex.Message);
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
                if (dt != null)
                {
                    DataView dv = dt.DefaultView;
                    dv.RowFilter = $"TenNCC LIKE '%{keyword}%' OR SoDienThoai LIKE '%{keyword}%' OR DiaChi LIKE '%{keyword}%' OR Email LIKE '%{keyword}%'";
                    dgvNhaCungCap.DataSource = dv.ToTable();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        private void dgvNhaCungCap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNhaCungCap.Rows[e.RowIndex];
                txtTenNCC.Text = row.Cells["TenNCC"].Value?.ToString();
                txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString();
                txtSoDienThoai.Text = row.Cells["SoDienThoai"].Value?.ToString();
                txtEmail.Text = row.Cells["Email"].Value?.ToString();
                txtGhiChu.Text = row.Cells["GhiChu"].Value?.ToString();
            }
        }

        private void ClearForm()
        {
            txtTenNCC.Clear();
            txtDiaChi.Clear();
            txtSoDienThoai.Clear();
            txtEmail.Clear();
            txtGhiChu.Clear();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearForm();
            txtTimKiem.Clear();
            LoadData();
        }

        private void txtSoDienThoai_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvNhaCungCap.Rows.Count > 0)
            {
                using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx" })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            using (XLWorkbook wb = new XLWorkbook())
                            {
                                var ws = wb.Worksheets.Add("NhaCungCap");

                                // Ghi header
                                for (int i = 0; i < dgvNhaCungCap.Columns.Count; i++)
                                {
                                    ws.Cell(1, i + 1).Value = dgvNhaCungCap.Columns[i].HeaderText;
                                }

                                // Ghi dữ liệu
                                for (int i = 0; i < dgvNhaCungCap.Rows.Count; i++)
                                {
                                    for (int j = 0; j < dgvNhaCungCap.Columns.Count; j++)
                                    {
                                        ws.Cell(i + 2, j + 1).Value = dgvNhaCungCap.Rows[i].Cells[j].Value?.ToString();
                                    }
                                }

                                // Thêm border cho toàn bảng
                                var range = ws.Range(1, 1, dgvNhaCungCap.Rows.Count + 1, dgvNhaCungCap.Columns.Count);
                                range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                                range.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                                // Tự động co giãn cột
                                ws.Columns().AdjustToContents();

                                // Lưu file
                                wb.SaveAs(sfd.FileName);
                            }

                            MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
