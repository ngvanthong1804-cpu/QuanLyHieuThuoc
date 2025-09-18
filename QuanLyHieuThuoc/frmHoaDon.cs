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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace QuanLyHieuThuoc
{
    public partial class frmHoaDon : Form
    {
        ConnectData conn = new ConnectData();
        SqlDataAdapter da;
        DataTable dt;

        // Định nghĩa lớp ThuocItem bên trong frmHoaDon
        public class ThuocItem
        {
            public string Text { get; set; }
            public string Value { get; set; }
            public string GiaBan { get; set; }

            public override string ToString()
            {
                return Text;
            }
        }

        public frmHoaDon()
        {
            InitializeComponent();
            this.Load += frmHoaDon_Load;
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadNhanVien();
            LoadKhachHang();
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

        private void LoadKhachHang()
        {
            try
            {
                conn.connect();
                string query = "SELECT MaKH, HoTenKH FROM KhachHang";
                SqlCommand cmd = new SqlCommand(query, conn.conn);
                SqlDataReader reader = cmd.ExecuteReader();

                cboKhachHang.Items.Clear();
                while (reader.Read())
                {
                    cboKhachHang.Items.Add(new
                    {
                        Text = reader["HoTenKH"].ToString(),
                        Value = reader["MaKH"].ToString()
                    });
                }
                reader.Close();
                cboKhachHang.DisplayMember = "Text";
                cboKhachHang.ValueMember = "Value";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load khách hàng: " + ex.Message);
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
                string query = "SELECT MaThuoc, TenThuoc, GiaBan FROM Thuoc WHERE SoLuongTon > 0";
                SqlCommand cmd = new SqlCommand(query, conn.conn);
                SqlDataReader reader = cmd.ExecuteReader();

                cboThuoc.Items.Clear();
                while (reader.Read())
                {
                    // Tạo đối tượng ThuocItem và thêm vào ComboBox
                    ThuocItem thuoc = new ThuocItem
                    {
                        Text = reader["TenThuoc"].ToString(),
                        Value = reader["MaThuoc"].ToString(),
                        GiaBan = reader["GiaBan"].ToString()
                    };
                    cboThuoc.Items.Add(thuoc);
                }
                reader.Close();

                // Gán DisplayMember
                cboThuoc.DisplayMember = "Text";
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
                                hd.MaHD,
                                hd.NgayLap,
                                nv.HoTenNV as TenNV,
                                kh.HoTenKH as TenKH,
                                ct.MaThuoc,
                                t.TenThuoc,
                                dvt.TenDVT,
                                ct.SoLuong,
                                ct.DonGia,
                                (ct.SoLuong * ct.DonGia) as ThanhTien,
                                hd.GhiChu
                            FROM HoaDon hd
                            LEFT JOIN NhanVien nv ON hd.MaNV = nv.MaNV
                            LEFT JOIN KhachHang kh ON hd.MaKH = kh.MaKH
                            LEFT JOIN ChiTietHoaDon ct ON hd.MaHD = ct.MaHD
                            LEFT JOIN Thuoc t ON ct.MaThuoc = t.MaThuoc
                            LEFT JOIN DonViTinh dvt ON t.MaDVT = dvt.MaDVT
                            ORDER BY hd.MaHD DESC, ct.MaCTHD DESC";

                da = new SqlDataAdapter(query, conn.conn);
                dt = new DataTable();
                da.Fill(dt);

                dgvHoaDon.DataSource = dt;

                // Đặt tên cột
                dgvHoaDon.Columns["MaHD"].HeaderText = "Mã HD";
                dgvHoaDon.Columns["NgayLap"].HeaderText = "Ngày lập";
                dgvHoaDon.Columns["TenNV"].HeaderText = "Nhân viên";
                dgvHoaDon.Columns["TenKH"].HeaderText = "Khách hàng";
                dgvHoaDon.Columns["MaThuoc"].HeaderText = "Mã thuốc";
                dgvHoaDon.Columns["TenThuoc"].HeaderText = "Tên thuốc";
                dgvHoaDon.Columns["TenDVT"].HeaderText = "ĐVT";
                dgvHoaDon.Columns["SoLuong"].HeaderText = "Số lượng";
                dgvHoaDon.Columns["DonGia"].HeaderText = "Đơn giá";
                dgvHoaDon.Columns["ThanhTien"].HeaderText = "Thành tiền";
                dgvHoaDon.Columns["GhiChu"].HeaderText = "Ghi chú";

                // Format các cột số
                dgvHoaDon.Columns["DonGia"].DefaultCellStyle.Format = "N0";
                dgvHoaDon.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
                dgvHoaDon.Columns["DonGia"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvHoaDon.Columns["ThanhTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvHoaDon.Columns["SoLuong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                // Format cột ngày
                dgvHoaDon.Columns["NgayLap"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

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
                if (cboNhanVien.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn nhân viên!");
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

                conn.connect();

                // Kiểm tra số lượng tồn
                string checkTonKho = "SELECT SoLuongTon FROM Thuoc WHERE MaThuoc = @MaThuoc";
                SqlCommand cmdCheck = new SqlCommand(checkTonKho, conn.conn);
                cmdCheck.Parameters.AddWithValue("@MaThuoc", ((ThuocItem)cboThuoc.SelectedItem).Value);
                int soLuongTon = Convert.ToInt32(cmdCheck.ExecuteScalar());

                if (soLuong > soLuongTon)
                {
                    MessageBox.Show($"Số lượng tồn không đủ! Chỉ còn {soLuongTon} sản phẩm.");
                    return;
                }

                // Bắt đầu transaction
                SqlTransaction transaction = conn.conn.BeginTransaction();

                try
                {
                    // Thêm hóa đơn
                    string queryHoaDon = @"INSERT INTO HoaDon (NgayLap, MaNV, MaKH, GhiChu)
                                         VALUES (GETDATE(), @MaNV, @MaKH, @GhiChu);
                                         SELECT SCOPE_IDENTITY();";

                    SqlCommand cmdHoaDon = new SqlCommand(queryHoaDon, conn.conn, transaction);
                    cmdHoaDon.Parameters.AddWithValue("@MaNV", ((dynamic)cboNhanVien.SelectedItem).Value);

                    if (cboKhachHang.SelectedItem != null)
                        cmdHoaDon.Parameters.AddWithValue("@MaKH", ((dynamic)cboKhachHang.SelectedItem).Value);
                    else
                        cmdHoaDon.Parameters.AddWithValue("@MaKH", DBNull.Value);

                    cmdHoaDon.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text);

                    int maHD = Convert.ToInt32(cmdHoaDon.ExecuteScalar());

                    // Thêm chi tiết hóa đơn
                    string queryCTHD = @"INSERT INTO ChiTietHoaDon (MaHD, MaThuoc, SoLuong, DonGia)
                                       VALUES (@MaHD, @MaThuoc, @SoLuong, @DonGia)";

                    SqlCommand cmdCTHD = new SqlCommand(queryCTHD, conn.conn, transaction);
                    cmdCTHD.Parameters.AddWithValue("@MaHD", maHD);
                    cmdCTHD.Parameters.AddWithValue("@MaThuoc", ((ThuocItem)cboThuoc.SelectedItem).Value);
                    cmdCTHD.Parameters.AddWithValue("@SoLuong", soLuong);
                    cmdCTHD.Parameters.AddWithValue("@DonGia", decimal.Parse(((ThuocItem)cboThuoc.SelectedItem).GiaBan));

                    cmdCTHD.ExecuteNonQuery();

                    // Cập nhật số lượng tồn kho
                    string updateTonKho = "UPDATE Thuoc SET SoLuongTon = SoLuongTon - @SoLuong WHERE MaThuoc = @MaThuoc";
                    SqlCommand cmdUpdate = new SqlCommand(updateTonKho, conn.conn, transaction);
                    cmdUpdate.Parameters.AddWithValue("@SoLuong", soLuong);
                    cmdUpdate.Parameters.AddWithValue("@MaThuoc", ((ThuocItem)cboThuoc.SelectedItem).Value);
                    cmdUpdate.ExecuteNonQuery();

                    transaction.Commit();

                    MessageBox.Show("Thêm hóa đơn thành công!");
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
                MessageBox.Show("Lỗi thêm hóa đơn: " + ex.Message);
            }
            finally
            {
                conn.disconnect();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần sửa!");
                return;
            }

            try
            {
                conn.connect();
                string query = @"UPDATE ChiTietHoaDon SET SoLuong = @SoLuong 
                               WHERE MaHD = @MaHD AND MaThuoc = @MaThuoc";

                SqlCommand cmd = new SqlCommand(query, conn.conn);
                cmd.Parameters.AddWithValue("@SoLuong", txtSoLuong.Text);
                cmd.Parameters.AddWithValue("@MaHD", dgvHoaDon.CurrentRow.Cells["MaHD"].Value);
                cmd.Parameters.AddWithValue("@MaThuoc", dgvHoaDon.CurrentRow.Cells["MaThuoc"].Value);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    MessageBox.Show("Sửa hóa đơn thành công!");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa hóa đơn: " + ex.Message);
            }
            finally
            {
                conn.disconnect();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa hóa đơn này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    conn.connect();

                    // Bắt đầu transaction
                    SqlTransaction transaction = conn.conn.BeginTransaction();

                    try
                    {
                        int maHD = Convert.ToInt32(dgvHoaDon.CurrentRow.Cells["MaHD"].Value);

                        // Lấy thông tin chi tiết hóa đơn để hoàn lại số lượng tồn
                        string getInfoQuery = "SELECT MaThuoc, SoLuong FROM ChiTietHoaDon WHERE MaHD = @MaHD";
                        SqlCommand cmdGetInfo = new SqlCommand(getInfoQuery, conn.conn, transaction);
                        cmdGetInfo.Parameters.AddWithValue("@MaHD", maHD);

                        List<(int MaThuoc, int SoLuong)> chiTietList = new List<(int, int)>();

                        using (SqlDataReader reader = cmdGetInfo.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int maThuoc = Convert.ToInt32(reader["MaThuoc"]);
                                int soLuong = Convert.ToInt32(reader["SoLuong"]);
                                chiTietList.Add((maThuoc, soLuong));
                            }
                        }

                        // Hoàn lại số lượng tồn kho cho từng thuốc
                        foreach (var chiTiet in chiTietList)
                        {
                            string updateTonKho = "UPDATE Thuoc SET SoLuongTon = SoLuongTon + @SoLuong WHERE MaThuoc = @MaThuoc";
                            SqlCommand cmdUpdate = new SqlCommand(updateTonKho, conn.conn, transaction);
                            cmdUpdate.Parameters.AddWithValue("@SoLuong", chiTiet.SoLuong);
                            cmdUpdate.Parameters.AddWithValue("@MaThuoc", chiTiet.MaThuoc);
                            cmdUpdate.ExecuteNonQuery();
                        }

                        // Xóa chi tiết hóa đơn trước
                        string deleteCTHD = "DELETE FROM ChiTietHoaDon WHERE MaHD = @MaHD";
                        SqlCommand cmdDeleteCTHD = new SqlCommand(deleteCTHD, conn.conn, transaction);
                        cmdDeleteCTHD.Parameters.AddWithValue("@MaHD", maHD);
                        cmdDeleteCTHD.ExecuteNonQuery();

                        // Xóa hóa đơn
                        string deleteHD = "DELETE FROM HoaDon WHERE MaHD = @MaHD";
                        SqlCommand cmdDeleteHD = new SqlCommand(deleteHD, conn.conn, transaction);
                        cmdDeleteHD.Parameters.AddWithValue("@MaHD", maHD);
                        int hdDeleted = cmdDeleteHD.ExecuteNonQuery();

                        if (hdDeleted > 0)
                        {
                            transaction.Commit();
                            MessageBox.Show("Xóa hóa đơn thành công!");
                            ClearForm();
                            LoadData();
                        }
                        else
                        {
                            transaction.Rollback();
                            MessageBox.Show("Không tìm thấy hóa đơn để xóa!");
                        }
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Lỗi khi xóa hóa đơn: " + ex.Message);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối: " + ex.Message);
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
                    dv.RowFilter = $"TenNV LIKE '%{keyword}%' OR TenKH LIKE '%{keyword}%' OR TenThuoc LIKE '%{keyword}%' OR MaHD = '{keyword}'";
                    dgvHoaDon.DataSource = dv.ToTable();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        private void dgvHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvHoaDon.Rows[e.RowIndex];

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

                // Tìm và chọn khách hàng
                string tenKH = row.Cells["TenKH"].Value?.ToString();
                foreach (dynamic item in cboKhachHang.Items)
                {
                    if (item.Text == tenKH)
                    {
                        cboKhachHang.SelectedItem = item;
                        break;
                    }
                }

                // Tìm và chọn thuốc
                string tenThuoc = row.Cells["TenThuoc"].Value?.ToString();
                foreach (ThuocItem item in cboThuoc.Items)
                {
                    if (item.Text == tenThuoc)
                    {
                        cboThuoc.SelectedItem = item;
                        break;
                    }
                }

                txtSoLuong.Text = row.Cells["SoLuong"].Value?.ToString();
                txtGhiChu.Text = row.Cells["GhiChu"].Value?.ToString();
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearForm();
            txtTimKiem.Clear();
            LoadData();
        }

        private void ClearForm()
        {
            cboNhanVien.SelectedIndex = -1;
            cboKhachHang.SelectedIndex = -1;
            cboThuoc.SelectedIndex = -1;
            txtSoLuong.Clear();
            txtGhiChu.Clear();
        }

        private void cboThuoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboThuoc.SelectedItem != null)
            {
                ThuocItem selectedThuoc = (ThuocItem)cboThuoc.SelectedItem;
                // Có thể hiển thị giá bán nếu cần
                // MessageBox.Show($"Tên thuốc: {selectedThuoc.Text}, Giá bán: {selectedThuoc.GiaBan}");
            }
        }

        private void txtSoLuong_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất Excel!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Excel Files|*.xlsx";
                saveFileDialog.Title = "Xuất dữ liệu Excel";
                saveFileDialog.FileName = $"HoaDon_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var workbook = new XLWorkbook())
                        {
                            var worksheet = workbook.Worksheets.Add("HoaDon");

                            // Tiêu đề
                            worksheet.Cell(1, 1).Value = "DANH SÁCH HÓA ĐƠN";
                            worksheet.Cell(1, 1).Style.Font.Bold = true;
                            worksheet.Cell(1, 1).Style.Font.FontSize = 16;
                            worksheet.Range(1, 1, 1, dgvHoaDon.Columns.Count).Merge();

                            // Header
                            for (int i = 0; i < dgvHoaDon.Columns.Count; i++)
                            {
                                worksheet.Cell(3, i + 1).Value = dgvHoaDon.Columns[i].HeaderText;
                                worksheet.Cell(3, i + 1).Style.Font.Bold = true;
                                worksheet.Cell(3, i + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
                            }

                            // Dữ liệu
                            for (int i = 0; i < dgvHoaDon.Rows.Count; i++)
                            {
                                for (int j = 0; j < dgvHoaDon.Columns.Count; j++)
                                {
                                    worksheet.Cell(i + 4, j + 1).Value = dgvHoaDon.Rows[i].Cells[j].Value?.ToString();

                                    // Format số
                                    if (dgvHoaDon.Columns[j].HeaderText == "Đơn giá" ||
                                        dgvHoaDon.Columns[j].HeaderText == "Thành tiền")
                                    {
                                        worksheet.Cell(i + 4, j + 1).Style.NumberFormat.Format = "#,##0";
                                    }
                                }
                            }

                            // Tự động điều chỉnh độ rộng cột
                            worksheet.Columns().AdjustToContents();

                            workbook.SaveAs(saveFileDialog.FileName);
                        }

                        MessageBox.Show("Xuất Excel thành công!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi xuất Excel: {ex.Message}", "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}