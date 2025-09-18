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
    public partial class frmNhapThuoc : Form
    {
        ConnectData conn = new ConnectData();
        SqlDataAdapter da;
        DataTable dt;
        public frmNhapThuoc()
        {
            InitializeComponent();
            this.Load += frmNhapThuoc_Load;
        }
        private void frmNhapThuoc_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadNhanVien();
            LoadNhaCungCap();
            LoadThuoc();
        }

        private void LoadNhanVien()
        {
            try
            {
                conn.connect();
                string query = "SELECT MaNV, HoTenNV FROM NhanVien";
                SqlCommand cmd = new SqlCommand(query, conn.conn);
                SqlDataReader reader = cmd.ExecuteReader();

                cboNhanVien.Items.Clear();
                while (reader.Read())
                {
                    cboNhanVien.Items.Add(new
                    {
                        Text = reader["HoTenNV"].ToString(),
                        Value = reader["MaNV"].ToString()
                    });
                }
                reader.Close();
                cboNhanVien.DisplayMember = "Text";
                cboNhanVien.ValueMember = "Value";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load nhân viên: " + ex.Message);
            }
            finally
            {
                conn.disconnect();
            }
        }

        private void LoadNhaCungCap()
        {
            try
            {
                conn.connect();
                string query = "SELECT MaNCC, TenNCC FROM NhaCungCap";
                SqlCommand cmd = new SqlCommand(query, conn.conn);
                SqlDataReader reader = cmd.ExecuteReader();

                cboNhaCungCap.Items.Clear();
                while (reader.Read())
                {
                    cboNhaCungCap.Items.Add(new
                    {
                        Text = reader["TenNCC"].ToString(),
                        Value = reader["MaNCC"].ToString()
                    });
                }
                reader.Close();
                cboNhaCungCap.DisplayMember = "Text";
                cboNhaCungCap.ValueMember = "Value";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load nhà cung cấp: " + ex.Message);
            }
            finally
            {
                conn.disconnect();
            }
        }

        private void LoadThuoc()
        {
            try
            {
                conn.connect();
                string query = "SELECT MaThuoc, TenThuoc FROM Thuoc";
                SqlCommand cmd = new SqlCommand(query, conn.conn);
                SqlDataReader reader = cmd.ExecuteReader();

                cboThuoc.Items.Clear();
                while (reader.Read())
                {
                    cboThuoc.Items.Add(new
                    {
                        Text = reader["TenThuoc"].ToString(),
                        Value = reader["MaThuoc"].ToString()
                    });
                }
                reader.Close();
                cboThuoc.DisplayMember = "Text";
                cboThuoc.ValueMember = "Value";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load thuốc: " + ex.Message);
            }
            finally
            {
                conn.disconnect();
            }
        }

        private void LoadData()
        {
            try
            {
                conn.connect();
                string query = @"SELECT 
                                nt.MaPhieuNhap,
                                nt.NgayNhap,
                                nv.HoTenNV as TenNV,
                                ncc.TenNCC,
                                ct.MaThuoc,
                                t.TenThuoc,
                                ct.SoLuong,
                                ct.DonGiaNhap,
                                (ct.SoLuong * ct.DonGiaNhap) as ThanhTien,
                                nt.GhiChu
                            FROM NhapThuoc nt
                            LEFT JOIN NhanVien nv ON nt.MaNV = nv.MaNV
                            LEFT JOIN NhaCungCap ncc ON nt.MaNCC = ncc.MaNCC
                            LEFT JOIN ChiTietNhap ct ON nt.MaPhieuNhap = ct.MaPhieuNhap
                            LEFT JOIN Thuoc t ON ct.MaThuoc = t.MaThuoc
                            ORDER BY nt.MaPhieuNhap DESC, ct.MaCTN DESC";

                da = new SqlDataAdapter(query, conn.conn);
                dt = new DataTable();
                da.Fill(dt);

                dgvNhapThuoc.DataSource = dt;

                // Đặt tên cột
                dgvNhapThuoc.Columns["MaPhieuNhap"].HeaderText = "Mã PN";
                dgvNhapThuoc.Columns["NgayNhap"].HeaderText = "Ngày nhập";
                dgvNhapThuoc.Columns["TenNV"].HeaderText = "Nhân viên";
                dgvNhapThuoc.Columns["TenNCC"].HeaderText = "Nhà cung cấp";
                dgvNhapThuoc.Columns["MaThuoc"].HeaderText = "Mã thuốc";
                dgvNhapThuoc.Columns["TenThuoc"].HeaderText = "Tên thuốc";
                dgvNhapThuoc.Columns["SoLuong"].HeaderText = "Số lượng";
                dgvNhapThuoc.Columns["DonGiaNhap"].HeaderText = "Đơn giá nhập";
                dgvNhapThuoc.Columns["ThanhTien"].HeaderText = "Thành tiền";
                dgvNhapThuoc.Columns["GhiChu"].HeaderText = "Ghi chú";

                // Format các cột số
                dgvNhapThuoc.Columns["DonGiaNhap"].DefaultCellStyle.Format = "N0";
                dgvNhapThuoc.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
                dgvNhapThuoc.Columns["DonGiaNhap"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvNhapThuoc.Columns["ThanhTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvNhapThuoc.Columns["SoLuong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                // Format cột ngày
                dgvNhapThuoc.Columns["NgayNhap"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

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

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboNhanVien.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn nhân viên!");
                    return;
                }

                if (cboNhaCungCap.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn nhà cung cấp!");
                    return;
                }

                if (cboThuoc.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn thuốc!");
                    return;
                }

                if (!int.TryParse(txtSoLuong.Text, out int soLuong) || soLuong <= 0)
                {
                    MessageBox.Show("Số lượng không hợp lệ!");
                    return;
                }

                if (!decimal.TryParse(txtDonGiaNhap.Text, out decimal donGiaNhap) || donGiaNhap <= 0)
                {
                    MessageBox.Show("Đơn giá nhập không hợp lệ!");
                    return;
                }

                conn.connect();

                // Bắt đầu transaction
                SqlTransaction transaction = conn.conn.BeginTransaction();

                try
                {
                    // Thêm phiếu nhập
                    string queryPhieuNhap = @"INSERT INTO NhapThuoc (NgayNhap, MaNV, MaNCC, GhiChu)
                                            VALUES (GETDATE(), @MaNV, @MaNCC, @GhiChu);
                                            SELECT SCOPE_IDENTITY();";

                    SqlCommand cmdPhieuNhap = new SqlCommand(queryPhieuNhap, conn.conn, transaction);
                    cmdPhieuNhap.Parameters.AddWithValue("@MaNV", ((dynamic)cboNhanVien.SelectedItem).Value);
                    cmdPhieuNhap.Parameters.AddWithValue("@MaNCC", ((dynamic)cboNhaCungCap.SelectedItem).Value);
                    cmdPhieuNhap.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text);

                    int maPhieuNhap = Convert.ToInt32(cmdPhieuNhap.ExecuteScalar());

                    // Thêm chi tiết nhập
                    string queryCTN = @"INSERT INTO ChiTietNhap (MaPhieuNhap, MaThuoc, SoLuong, DonGiaNhap)
                                      VALUES (@MaPhieuNhap, @MaThuoc, @SoLuong, @DonGiaNhap)";

                    SqlCommand cmdCTN = new SqlCommand(queryCTN, conn.conn, transaction);
                    cmdCTN.Parameters.AddWithValue("@MaPhieuNhap", maPhieuNhap);
                    cmdCTN.Parameters.AddWithValue("@MaThuoc", ((dynamic)cboThuoc.SelectedItem).Value);
                    cmdCTN.Parameters.AddWithValue("@SoLuong", soLuong);
                    cmdCTN.Parameters.AddWithValue("@DonGiaNhap", donGiaNhap);

                    cmdCTN.ExecuteNonQuery();

                    // Cập nhật số lượng tồn kho và giá bán (nếu cần)
                    string updateThuoc = @"UPDATE Thuoc 
                                         SET SoLuongTon = SoLuongTon + @SoLuong,
                                             GiaBan = @DonGiaNhap * 1.2 -- Ví dụ: giá bán = giá nhập * 1.2
                                         WHERE MaThuoc = @MaThuoc";
                    SqlCommand cmdUpdate = new SqlCommand(updateThuoc, conn.conn, transaction);
                    cmdUpdate.Parameters.AddWithValue("@SoLuong", soLuong);
                    cmdUpdate.Parameters.AddWithValue("@DonGiaNhap", donGiaNhap);
                    cmdUpdate.Parameters.AddWithValue("@MaThuoc", ((dynamic)cboThuoc.SelectedItem).Value);
                    cmdUpdate.ExecuteNonQuery();

                    transaction.Commit();

                    MessageBox.Show("Thêm phiếu nhập thành công!");
                    ClearForm();
                    LoadData();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw ex;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm phiếu nhập: " + ex.Message);
            }
            finally
            {
                conn.disconnect();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvNhapThuoc.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn phiếu nhập cần sửa!");
                return;
            }

            try
            {
                if (!int.TryParse(txtSoLuong.Text, out int soLuong) || soLuong <= 0)
                {
                    MessageBox.Show("Số lượng không hợp lệ!");
                    return;
                }

                if (!decimal.TryParse(txtDonGiaNhap.Text, out decimal donGiaNhap) || donGiaNhap <= 0)
                {
                    MessageBox.Show("Đơn giá nhập không hợp lệ!");
                    return;
                }

                conn.connect();

                // Bắt đầu transaction
                SqlTransaction transaction = conn.conn.BeginTransaction();

                try
                {
                    int maPhieuNhap = Convert.ToInt32(dgvNhapThuoc.CurrentRow.Cells["MaPhieuNhap"].Value);
                    int maThuoc = Convert.ToInt32(dgvNhapThuoc.CurrentRow.Cells["MaThuoc"].Value);
                    int soLuongCu = Convert.ToInt32(dgvNhapThuoc.CurrentRow.Cells["SoLuong"].Value);

                    // Cập nhật chi tiết nhập
                    string queryCTN = @"UPDATE ChiTietNhap 
                                      SET SoLuong = @SoLuong, DonGiaNhap = @DonGiaNhap
                                      WHERE MaPhieuNhap = @MaPhieuNhap AND MaThuoc = @MaThuoc";

                    SqlCommand cmdCTN = new SqlCommand(queryCTN, conn.conn, transaction);
                    cmdCTN.Parameters.AddWithValue("@SoLuong", soLuong);
                    cmdCTN.Parameters.AddWithValue("@DonGiaNhap", donGiaNhap);
                    cmdCTN.Parameters.AddWithValue("@MaPhieuNhap", maPhieuNhap);
                    cmdCTN.Parameters.AddWithValue("@MaThuoc", maThuoc);

                    cmdCTN.ExecuteNonQuery();

                    // Cập nhật số lượng tồn kho
                    int soLuongThayDoi = soLuong - soLuongCu;
                    string updateThuoc = "UPDATE Thuoc SET SoLuongTon = SoLuongTon + @SoLuongThayDoi WHERE MaThuoc = @MaThuoc";
                    SqlCommand cmdUpdate = new SqlCommand(updateThuoc, conn.conn, transaction);
                    cmdUpdate.Parameters.AddWithValue("@SoLuongThayDoi", soLuongThayDoi);
                    cmdUpdate.Parameters.AddWithValue("@MaThuoc", maThuoc);
                    cmdUpdate.ExecuteNonQuery();

                    transaction.Commit();

                    MessageBox.Show("Sửa phiếu nhập thành công!");
                    LoadData();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw ex;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa phiếu nhập: " + ex.Message);
            }
            finally
            {
                conn.disconnect();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvNhapThuoc.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn phiếu nhập cần xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa phiếu nhập này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    conn.connect();

                    // Bắt đầu transaction
                    SqlTransaction transaction = conn.conn.BeginTransaction();

                    try
                    {
                        int maPhieuNhap = Convert.ToInt32(dgvNhapThuoc.CurrentRow.Cells["MaPhieuNhap"].Value);
                        int maThuoc = Convert.ToInt32(dgvNhapThuoc.CurrentRow.Cells["MaThuoc"].Value);
                        int soLuong = Convert.ToInt32(dgvNhapThuoc.CurrentRow.Cells["SoLuong"].Value);

                        // Hoàn lại số lượng tồn kho
                        string updateThuoc = "UPDATE Thuoc SET SoLuongTon = SoLuongTon - @SoLuong WHERE MaThuoc = @MaThuoc";
                        SqlCommand cmdUpdate = new SqlCommand(updateThuoc, conn.conn, transaction);
                        cmdUpdate.Parameters.AddWithValue("@SoLuong", soLuong);
                        cmdUpdate.Parameters.AddWithValue("@MaThuoc", maThuoc);
                        cmdUpdate.ExecuteNonQuery();

                        // Xóa chi tiết nhập trước
                        string deleteCTN = "DELETE FROM ChiTietNhap WHERE MaPhieuNhap = @MaPhieuNhap";
                        SqlCommand cmdDeleteCTN = new SqlCommand(deleteCTN, conn.conn, transaction);
                        cmdDeleteCTN.Parameters.AddWithValue("@MaPhieuNhap", maPhieuNhap);
                        cmdDeleteCTN.ExecuteNonQuery();

                        // Xóa phiếu nhập
                        string deletePN = "DELETE FROM NhapThuoc WHERE MaPhieuNhap = @MaPhieuNhap";
                        SqlCommand cmdDeletePN = new SqlCommand(deletePN, conn.conn, transaction);
                        cmdDeletePN.Parameters.AddWithValue("@MaPhieuNhap", maPhieuNhap);
                        int result = cmdDeletePN.ExecuteNonQuery();

                        if (result > 0)
                        {
                            transaction.Commit();
                            MessageBox.Show("Xóa phiếu nhập thành công!");
                            ClearForm();
                            LoadData();
                        }
                        else
                        {
                            transaction.Rollback();
                            MessageBox.Show("Không tìm thấy phiếu nhập để xóa!");
                        }
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw ex;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa phiếu nhập: " + ex.Message);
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
                    dv.RowFilter = $"TenNV LIKE '%{keyword}%' OR TenNCC LIKE '%{keyword}%' OR TenThuoc LIKE '%{keyword}%' OR MaPhieuNhap = '{keyword}'";
                    dgvNhapThuoc.DataSource = dv.ToTable();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        private void dgvNhapThuoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNhapThuoc.Rows[e.RowIndex];

                // Tìm và chọn nhân viên
                string tenNV = row.Cells["TenNV"].Value?.ToString();
                foreach (dynamic item in cboNhanVien.Items)
                {
                    if (item.Text == tenNV)
                    {
                        cboNhanVien.SelectedItem = item;
                        break;
                    }
                }

                // Tìm và chọn nhà cung cấp
                string tenNCC = row.Cells["TenNCC"].Value?.ToString();
                foreach (dynamic item in cboNhaCungCap.Items)
                {
                    if (item.Text == tenNCC)
                    {
                        cboNhaCungCap.SelectedItem = item;
                        break;
                    }
                }

                // Tìm và chọn thuốc
                string tenThuoc = row.Cells["TenThuoc"].Value?.ToString();
                foreach (dynamic item in cboThuoc.Items)
                {
                    if (item.Text == tenThuoc)
                    {
                        cboThuoc.SelectedItem = item;
                        break;
                    }
                }

                txtSoLuong.Text = row.Cells["SoLuong"].Value?.ToString();
                txtDonGiaNhap.Text = row.Cells["DonGiaNhap"].Value?.ToString();
                txtGhiChu.Text = row.Cells["GhiChu"].Value?.ToString();
            }
        }
        private void ClearForm()
        {
            cboNhanVien.SelectedIndex = -1;
            cboNhaCungCap.SelectedIndex = -1;
            cboThuoc.SelectedIndex = -1;
            txtSoLuong.Clear();
            txtDonGiaNhap.Clear();
            txtGhiChu.Clear();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearForm();
            txtTimKiem.Clear();
            LoadData();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvNhapThuoc.Rows.Count > 0)
            {
                using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx" })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            using (XLWorkbook wb = new XLWorkbook())
                            {
                                var ws = wb.Worksheets.Add("NhapThuoc");

                                // Ghi header
                                for (int i = 0; i < dgvNhapThuoc.Columns.Count; i++)
                                {
                                    ws.Cell(1, i + 1).Value = dgvNhapThuoc.Columns[i].HeaderText;
                                }

                                // Ghi dữ liệu
                                for (int i = 0; i < dgvNhapThuoc.Rows.Count; i++)
                                {
                                    for (int j = 0; j < dgvNhapThuoc.Columns.Count; j++)
                                    {
                                        ws.Cell(i + 2, j + 1).Value = dgvNhapThuoc.Rows[i].Cells[j].Value?.ToString();
                                    }
                                }

                                // Thêm border cho toàn bảng
                                var range = ws.Range(1, 1, dgvNhapThuoc.Rows.Count + 1, dgvNhapThuoc.Columns.Count);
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
