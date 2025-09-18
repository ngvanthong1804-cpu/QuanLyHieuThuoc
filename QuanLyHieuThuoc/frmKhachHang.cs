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
using ClosedXML;

namespace QuanLyHieuThuoc
{
    public partial class frmKhachHang : Form
    {
        ConnectData conn = new ConnectData();
        SqlDataAdapter da;
        DataTable dt;
        public frmKhachHang()
        {
            InitializeComponent();
            this.Load += frmKhachHang_Load;
        }
        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
                conn.connect();
                string query = @"SELECT MaKH, HoTenKH, GioiTinhKH, NgaySinhKH, 
                                DiaChiKH, SoDienThoaiKH, GhiChu
                                FROM KhachHang
                                ORDER BY MaKH DESC";

                da = new SqlDataAdapter(query, conn.conn);
                dt = new DataTable();
                da.Fill(dt);

                dgvKhachHang.DataSource = dt;

                dgvKhachHang.Columns["MaKH"].HeaderText = "Mã KH";
                dgvKhachHang.Columns["HoTenKH"].HeaderText = "Họ tên";
                dgvKhachHang.Columns["GioiTinhKH"].HeaderText = "Giới tính";
                dgvKhachHang.Columns["NgaySinhKH"].HeaderText = "Ngày sinh";
                dgvKhachHang.Columns["DiaChiKH"].HeaderText = "Địa chỉ";
                dgvKhachHang.Columns["SoDienThoaiKH"].HeaderText = "SĐT";
                dgvKhachHang.Columns["GhiChu"].HeaderText = "Ghi chú";


                dgvKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtTimKiem.Text.Trim();
                if (dt != null)
                {
                    DataView dv = dt.DefaultView;
                    dv.RowFilter = $"HoTenKH LIKE '%{keyword}%' OR SoDienThoaiKH LIKE '%{keyword}%' OR DiaChiKH LIKE '%{keyword}%'";
                    dgvKhachHang.DataSource = dv.ToTable();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];
                txtHoTen.Text = row.Cells["HoTenKH"].Value?.ToString();
                cboGioiTinh.Text = row.Cells["GioiTinhKH"].Value?.ToString();

                if (row.Cells["NgaySinhKH"].Value != DBNull.Value)
                    dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinhKH"].Value);

                txtDiaChi.Text = row.Cells["DiaChiKH"].Value?.ToString();
                txtSDT.Text = row.Cells["SoDienThoaiKH"].Value?.ToString();
                txtGhiChu.Text = row.Cells["GhiChu"].Value?.ToString();
            }
        }


        private void btnThem_Click(object sender, EventArgs e)
        {
            double a;
            if (txtHoTen.Text == "" || cboGioiTinh.Text == "" || dtpNgaySinh.Text == "" || txtDiaChi.Text == "" || txtSDT.Text == "")
            {
                MessageBox.Show("Chưa nhập đủ thông tin", "Thông báo", MessageBoxButtons.OK);
            }
            else if (!double.TryParse(this.txtSDT.Text, out a))
            {
                MessageBox.Show("Điện thoại phải là số!!", "Thông báo", MessageBoxButtons.OK);
            }
            else
            {
                conn.connect();
                string query = @"INSERT INTO KhachHang (HoTenKH, GioiTinhKH, NgaySinhKH, DiaChiKH, SoDienThoaiKH, GhiChu)
                               VALUES (@HoTen, @GioiTinh, @NgaySinh, @DiaChi, @SDT, @GhiChu)";

                SqlCommand cmd = new SqlCommand(query, conn.conn);
                cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text);
                cmd.Parameters.AddWithValue("@GioiTinh", cboGioiTinh.SelectedItem?.ToString() ?? "");
                cmd.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value);
                cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                cmd.Parameters.AddWithValue("@SDT", txtSDT.Text);
                cmd.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Thêm thành công!!", "Thông báo", MessageBoxButtons.OK);
                LoadData();
                ClearForm();
                conn.disconnect();
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            double a;
            if (txtHoTen.Text == "" || cboGioiTinh.Text == "" || dtpNgaySinh.Text == "" || txtDiaChi.Text == "" || txtSDT.Text == "")
            {
                MessageBox.Show("Chưa nhập đủ thông tin", "Thông báo", MessageBoxButtons.OK);
            }
            else if (!double.TryParse(this.txtSDT.Text, out a))
            {
                MessageBox.Show("Điện thoại phải là số!!", "Thông báo", MessageBoxButtons.OK);
            }
            else
            {
                conn.connect();
                string query = @"UPDATE KhachHang SET HoTenKH=@HoTen, GioiTinhKH=@GioiTinh, NgaySinhKH=@NgaySinh,
                               DiaChiKH=@DiaChi, SoDienThoaiKH=@SDT, GhiChu=@GhiChu
                               WHERE MaKH=@MaKH";

                SqlCommand cmd = new SqlCommand(query, conn.conn);
                cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text);
                cmd.Parameters.AddWithValue("@GioiTinh", cboGioiTinh.SelectedItem?.ToString() ?? "");
                cmd.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value);
                cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                cmd.Parameters.AddWithValue("@SDT", txtSDT.Text);
                cmd.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text);
                cmd.Parameters.AddWithValue("@MaKH", dgvKhachHang.CurrentRow.Cells["MaKH"].Value);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Sửa thành công!!", "Thông báo", MessageBoxButtons.OK);
                LoadData();
                ClearForm();
                conn.disconnect();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            {
                if (dgvKhachHang.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn khách hàng cần xóa!");
                    return;
                }

                if (MessageBox.Show("Bạn có chắc muốn xóa khách hàng này?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        conn.connect();
                        string query = "DELETE FROM KhachHang WHERE MaKH=@MaKH";
                        SqlCommand cmd = new SqlCommand(query, conn.conn);
                        cmd.Parameters.AddWithValue("@MaKH", dgvKhachHang.CurrentRow.Cells["MaKH"].Value);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Xóa khách hàng thành công!");
                            ClearForm();
                            LoadData();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi xóa khách hàng: " + ex.Message);
                    }
                    finally
                    {
                        conn.disconnect();
                    }
                }
            }
        }
        private void ClearForm()
        {
            txtHoTen.Clear();
            cboGioiTinh.SelectedIndex = -1;
            dtpNgaySinh.Value = DateTime.Now;
            txtDiaChi.Clear();
            txtSDT.Clear();
            txtGhiChu.Clear();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearForm();
            txtTimKiem.Clear();
            LoadData();
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvKhachHang.Rows.Count > 0)
            {
                using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx" })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            using (XLWorkbook wb = new XLWorkbook())
                            {
                                var ws = wb.Worksheets.Add("NhanVien");

                                // Ghi header
                                for (int i = 0; i < dgvKhachHang.Columns.Count; i++)
                                {
                                    ws.Cell(1, i + 1).Value = dgvKhachHang.Columns[i].HeaderText;
                                }

                                // Ghi dữ liệu
                                for (int i = 0; i < dgvKhachHang.Rows.Count; i++)
                                {
                                    for (int j = 0; j < dgvKhachHang.Columns.Count; j++)
                                    {
                                        ws.Cell(i + 2, j + 1).Value = dgvKhachHang.Rows[i].Cells[j].Value?.ToString();
                                    }
                                }

                                // Thêm border cho toàn bảng
                                var range = ws.Range(1, 1, dgvKhachHang.Rows.Count + 1, dgvKhachHang.Columns.Count);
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
