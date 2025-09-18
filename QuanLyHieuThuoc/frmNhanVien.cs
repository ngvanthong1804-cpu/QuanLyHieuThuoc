using ClosedXML;
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyHieuThuoc
{
    public partial class frmNhanVien : Form
    {
        ConnectData conn = new ConnectData();
        SqlDataAdapter da;
        DataTable dt;
        public frmNhanVien()
        {
            InitializeComponent();
            this.Load += frmNhanVien_Load;
        }
        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadVaiTro();
        }
        private void LoadVaiTro()
        {
                conn.connect();
                string query = "SELECT MaVaiTro, TenVaiTro FROM VaiTro";
                SqlCommand cmd = new SqlCommand(query, conn.conn);
                SqlDataReader reader = cmd.ExecuteReader();

                cboVaiTro.Items.Clear();
                while (reader.Read())
                {
                    cboVaiTro.Items.Add(new
                    {
                        Text = reader["TenVaiTro"].ToString(),
                        Value = reader["MaVaiTro"].ToString()
                    });
                }
                reader.Close();
        }
        private void LoadData()
        {
                conn.connect();
                string query = @"SELECT nv.MaNV, nv.HoTenNV, nv.GioiTinhNV, nv.NgaySinhNV, 
                        nv.DiaChiNV, nv.SoDienThoaiNV, vt.TenVaiTro, nv.GhiChu
                        FROM NhanVien nv
                        LEFT JOIN VaiTro vt ON nv.MaVaiTro = vt.MaVaiTro
                        ORDER BY nv.MaNV DESC";

                da = new SqlDataAdapter(query, conn.conn);
                dt = new DataTable();
                da.Fill(dt);


                dgvNhanVien.DataSource = dt;

                // Đặt tên cột
                dgvNhanVien.Columns["MaNV"].HeaderText = "Mã NV";
                dgvNhanVien.Columns["HoTenNV"].HeaderText = "Họ tên";
                dgvNhanVien.Columns["GioiTinhNV"].HeaderText = "Giới tính";
                dgvNhanVien.Columns["NgaySinhNV"].HeaderText = "Ngày sinh";
                dgvNhanVien.Columns["DiaChiNV"].HeaderText = "Địa chỉ";
                dgvNhanVien.Columns["SoDienThoaiNV"].HeaderText = "SĐT";
                dgvNhanVien.Columns["TenVaiTro"].HeaderText = "Vai trò";
                dgvNhanVien.Columns["GhiChu"].HeaderText = "Ghi chú";


                dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            double a;
            if (txtHoTen.Text == "" || cboGioiTinh.Text == "" || dtpNgaySinh.Text == "" || txtDiaChi.Text == "" || txtSDT.Text == "" || cboVaiTro.Text == "")
                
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
                string query = @"INSERT INTO NhanVien (HoTenNV, GioiTinhNV, NgaySinhNV, DiaChiNV, SoDienThoaiNV, MaVaiTro, GhiChu)
                       VALUES (@HoTen, @GioiTinh, @NgaySinh, @DiaChi, @SDT, @MaVaiTro, @GhiChu)";

                SqlCommand cmd = new SqlCommand(query, conn.conn);
                cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text);
                cmd.Parameters.AddWithValue("@GioiTinh", cboGioiTinh.Text);
                cmd.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value);
                cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                cmd.Parameters.AddWithValue("@SDT", txtSDT.Text);

                if (cboVaiTro.SelectedItem != null)
                    cmd.Parameters.AddWithValue("@MaVaiTro", ((dynamic)cboVaiTro.SelectedItem).Value);
                else
                    cmd.Parameters.AddWithValue("@MaVaiTro", DBNull.Value);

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
            if (txtHoTen.Text == "" || cboGioiTinh.Text == "" || dtpNgaySinh.Text == "" || txtDiaChi.Text == "" || txtSDT.Text == "" || cboVaiTro.Text == "")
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
                string query = @"UPDATE NhanVien SET HoTenNV=@HoTen, GioiTinhNV=@GioiTinh, NgaySinhNV=@NgaySinh,
                               DiaChiNV=@DiaChi, SoDienThoaiNV=@SDT, MaVaiTro=@MaVaiTro, GhiChu=@GhiChu
                               WHERE MaNV=@MaNV";

                SqlCommand cmd = new SqlCommand(query, conn.conn);
                cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text);
                cmd.Parameters.AddWithValue("@GioiTinh", cboGioiTinh.SelectedItem?.ToString() ?? "");
                cmd.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value);
                cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                cmd.Parameters.AddWithValue("@SDT", txtSDT.Text);
                if (cboVaiTro.SelectedItem != null)
                    cmd.Parameters.AddWithValue("@MaVaiTro", ((dynamic)cboVaiTro.SelectedItem).Value);
                else
                    cmd.Parameters.AddWithValue("@MaVaiTro", DBNull.Value);
                cmd.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text);
                cmd.Parameters.AddWithValue("@MaNV", dgvNhanVien.CurrentRow.Cells["MaNV"].Value);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Sửa nhân viên thành công!");
                LoadData();
                ClearForm();
                conn.disconnect();
            }   
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
           if(dgvNhanVien.CurrentRow != null)
            {
                DialogResult result = MessageBox.Show("Bạn Có Chắc Chắn Muốn Xóa Không ?", "Thông Báo",
                    MessageBoxButtons.YesNo,MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    conn.connect();
                    int maNV = Convert.ToInt32(dgvNhanVien.CurrentRow.Cells["MaNV"].Value);
                    string sql = "delete NhanVien where MaNV=@MaNV";
                    SqlCommand cmd = new SqlCommand(sql,conn.conn);
                    cmd.Parameters.AddWithValue("@MaNV",maNV);
                    cmd.ExecuteNonQuery();
                    LoadData();
                    ClearForm() ;
                    MessageBox.Show("Xóa Thành Công");
                    conn.disconnect();
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    string keyword = txtTimKiem.Text.Trim();
                    DataView dv = dt.DefaultView;
                    dv.RowFilter = $"HoTenNV LIKE '%{keyword}%' OR SoDienThoaiNV LIKE '%{keyword}%'";
                    dgvNhanVien.DataSource = dv.ToTable();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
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
            cboVaiTro.SelectedIndex = -1;
            txtGhiChu.Clear();
        }
        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];
                txtHoTen.Text = row.Cells["HoTenNV"].Value?.ToString();
                cboGioiTinh.Text = row.Cells["GioiTinhNV"].Value?.ToString();

                if (row.Cells["NgaySinhNV"].Value != DBNull.Value)
                    dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinhNV"].Value);

                txtDiaChi.Text = row.Cells["DiaChiNV"].Value?.ToString();
                txtSDT.Text = row.Cells["SoDienThoaiNV"].Value?.ToString();

                string tenVaiTro = row.Cells["TenVaiTro"].Value?.ToString();
                foreach (dynamic item in cboVaiTro.Items)
                {
                    if (item.Text == tenVaiTro)
                    {
                        cboVaiTro.SelectedItem = item;
                        break;
                    }
                }

                txtGhiChu.Text = row.Cells["GhiChu"].Value?.ToString();
            }
        }
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearForm();
            txtTimKiem.Clear();
            LoadData();
        }


        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.Rows.Count > 0)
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
                                for (int i = 0; i < dgvNhanVien.Columns.Count; i++)
                                {
                                    ws.Cell(1, i + 1).Value = dgvNhanVien.Columns[i].HeaderText;
                                }

                                // Ghi dữ liệu
                                for (int i = 0; i < dgvNhanVien.Rows.Count; i++)
                                {
                                    for (int j = 0; j < dgvNhanVien.Columns.Count; j++)
                                    {
                                        ws.Cell(i + 2, j + 1).Value = dgvNhanVien.Rows[i].Cells[j].Value?.ToString();
                                    }
                                }

                                // Thêm border cho toàn bảng
                                var range = ws.Range(1, 1, dgvNhanVien.Rows.Count + 1, dgvNhanVien.Columns.Count);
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
