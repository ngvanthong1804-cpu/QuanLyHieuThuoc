using ClosedXML.Excel;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyHieuThuoc
{
    public partial class frmThuoc : Form
    {
        ConnectData conn = new ConnectData();
        SqlDataAdapter da;
        DataTable dt;

        public frmThuoc()
        {
            InitializeComponent();
            this.Load += frmThuoc_Load;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            this.dgvThuoc.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvThuoc_CellClick);
        }

        private void frmThuoc_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadDonViTinh();
            LoadNhaCungCap();
        }

        private void LoadDonViTinh()
        {
            try
            {
                conn.connect();
                string query = "SELECT MaDVT, TenDVT FROM DonViTinh";
                SqlCommand cmd = new SqlCommand(query, conn.conn);
                SqlDataReader reader = cmd.ExecuteReader();

                cboDonViTinh.Items.Clear();
                while (reader.Read())
                {
                    cboDonViTinh.Items.Add(new
                    {
                        Text = reader["TenDVT"].ToString(),
                        Value = reader["MaDVT"].ToString()
                    });
                }
                reader.Close();
                cboDonViTinh.DisplayMember = "Text";
                cboDonViTinh.ValueMember = "Value";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load đơn vị tính: " + ex.Message);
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

        private void LoadData()
        {
            try
            {
                conn.connect();
                string query = @"SELECT t.MaThuoc, t.TenThuoc, dvt.TenDVT, t.HanSuDung, 
                        t.GiaBan, t.SoLuongTon, ncc.TenNCC, t.GhiChu
                        FROM Thuoc t
                        LEFT JOIN DonViTinh dvt ON t.MaDVT = dvt.MaDVT
                        LEFT JOIN NhaCungCap ncc ON t.MaNCC = ncc.MaNCC
                        ORDER BY t.MaThuoc DESC";

                // TẠO MỚI DataTable và DataAdapter mỗi lần load
                DataTable newDt = new DataTable();
                SqlDataAdapter newDa = new SqlDataAdapter(query, conn.conn);
                newDa.Fill(newDt);

                // Gán DataTable mới vào DataGridView
                dgvThuoc.DataSource = newDt;
                dt = newDt; // Cập nhật lại biến dt

                // Đặt tên cột
                dgvThuoc.Columns["MaThuoc"].HeaderText = "Mã thuốc";
                dgvThuoc.Columns["TenThuoc"].HeaderText = "Tên thuốc";
                dgvThuoc.Columns["TenDVT"].HeaderText = "Đơn vị tính";
                dgvThuoc.Columns["HanSuDung"].HeaderText = "Hạn sử dụng";
                dgvThuoc.Columns["GiaBan"].HeaderText = "Giá bán";
                dgvThuoc.Columns["SoLuongTon"].HeaderText = "Số lượng tồn";
                dgvThuoc.Columns["TenNCC"].HeaderText = "Nhà cung cấp";
                dgvThuoc.Columns["GhiChu"].HeaderText = "Ghi chú";

                // Format cột giá bán
                dgvThuoc.Columns["GiaBan"].DefaultCellStyle.Format = "N0";
                dgvThuoc.Columns["GiaBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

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
                if (string.IsNullOrEmpty(txtTenThuoc.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên thuốc!");
                    return;
                }

                if (!decimal.TryParse(txtGiaBan.Text, out decimal giaBan))
                {
                    MessageBox.Show("Giá bán không hợp lệ!");
                    return;
                }

                conn.connect();
                string query = @"INSERT INTO Thuoc (TenThuoc, MaDVT, HanSuDung, GiaBan, SoLuongTon, MaNCC, GhiChu)
                               VALUES (@TenThuoc, @MaDVT, @HanSuDung, @GiaBan, @SoLuongTon, @MaNCC, @GhiChu)";

                SqlCommand cmd = new SqlCommand(query, conn.conn);
                cmd.Parameters.AddWithValue("@TenThuoc", txtTenThuoc.Text);

                if (cboDonViTinh.SelectedItem != null)
                    cmd.Parameters.AddWithValue("@MaDVT", ((dynamic)cboDonViTinh.SelectedItem).Value);
                else
                    cmd.Parameters.AddWithValue("@MaDVT", DBNull.Value);

                cmd.Parameters.AddWithValue("@HanSuDung", dtpHanSuDung.Value);
                cmd.Parameters.AddWithValue("@GiaBan", giaBan);
                cmd.Parameters.AddWithValue("@SoLuongTon", numSoLuongTon.Value);

                if (cboNhaCungCap.SelectedItem != null)
                    cmd.Parameters.AddWithValue("@MaNCC", ((dynamic)cboNhaCungCap.SelectedItem).Value);
                else
                    cmd.Parameters.AddWithValue("@MaNCC", DBNull.Value);

                cmd.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    MessageBox.Show("Thêm thuốc thành công!");
                    ClearForm();
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm thuốc: " + ex.Message);
            }
            finally
            {
                conn.disconnect();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvThuoc.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn thuốc cần sửa!");
                return;
            }

            try
            {
                if (!decimal.TryParse(txtGiaBan.Text, out decimal giaBan))
                {
                    MessageBox.Show("Giá bán không hợp lệ!");
                    return;
                }

                conn.connect();
                string query = @"UPDATE Thuoc SET TenThuoc=@TenThuoc, MaDVT=@MaDVT, HanSuDung=@HanSuDung,
                               GiaBan=@GiaBan, SoLuongTon=@SoLuongTon, MaNCC=@MaNCC, GhiChu=@GhiChu
                               WHERE MaThuoc=@MaThuoc";

                SqlCommand cmd = new SqlCommand(query, conn.conn);
                cmd.Parameters.AddWithValue("@TenThuoc", txtTenThuoc.Text);

                if (cboDonViTinh.SelectedItem != null)
                    cmd.Parameters.AddWithValue("@MaDVT", ((dynamic)cboDonViTinh.SelectedItem).Value);
                else
                    cmd.Parameters.AddWithValue("@MaDVT", DBNull.Value);

                cmd.Parameters.AddWithValue("@HanSuDung", dtpHanSuDung.Value);
                cmd.Parameters.AddWithValue("@GiaBan", giaBan);
                cmd.Parameters.AddWithValue("@SoLuongTon", numSoLuongTon.Value);

                if (cboNhaCungCap.SelectedItem != null)
                    cmd.Parameters.AddWithValue("@MaNCC", ((dynamic)cboNhaCungCap.SelectedItem).Value);
                else
                    cmd.Parameters.AddWithValue("@MaNCC", DBNull.Value);

                cmd.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text);
                cmd.Parameters.AddWithValue("@MaThuoc", dgvThuoc.CurrentRow.Cells["MaThuoc"].Value);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    MessageBox.Show("Sửa thuốc thành công!");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa thuốc: " + ex.Message);
            }
            finally
            {
                conn.disconnect();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvThuoc.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn thuốc cần xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa thuốc này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    conn.connect();
                    string query = "DELETE FROM Thuoc WHERE MaThuoc=@MaThuoc";
                    SqlCommand cmd = new SqlCommand(query, conn.conn);
                    cmd.Parameters.AddWithValue("@MaThuoc", dgvThuoc.CurrentRow.Cells["MaThuoc"].Value);

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Xóa thuốc thành công!");
                        ClearForm();
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa thuốc: " + ex.Message);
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
                    dv.RowFilter = $"TenThuoc LIKE '%{keyword}%' OR TenDVT LIKE '%{keyword}%' OR TenNCC LIKE '%{keyword}%'";
                    dgvThuoc.DataSource = dv.ToTable();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        private void dgvThuoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvThuoc.Rows[e.RowIndex];
                txtTenThuoc.Text = row.Cells["TenThuoc"].Value?.ToString();

                // Tìm và chọn đơn vị tính
                string tenDVT = row.Cells["TenDVT"].Value?.ToString();
                foreach (dynamic item in cboDonViTinh.Items)
                {
                    if (item.Text == tenDVT)
                    {
                        cboDonViTinh.SelectedItem = item;
                        break;
                    }
                }

                if (row.Cells["HanSuDung"].Value != DBNull.Value)
                    dtpHanSuDung.Value = Convert.ToDateTime(row.Cells["HanSuDung"].Value);

                txtGiaBan.Text = row.Cells["GiaBan"].Value?.ToString();
                numSoLuongTon.Value = Convert.ToDecimal(row.Cells["SoLuongTon"].Value ?? 0);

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

                txtGhiChu.Text = row.Cells["GhiChu"].Value?.ToString();
            }
        }

        private void ClearForm()
        {
            txtTenThuoc.Clear();
            cboDonViTinh.SelectedIndex = -1;
            dtpHanSuDung.Value = DateTime.Now;
            txtGiaBan.Clear();
            numSoLuongTon.Value = 0;
            cboNhaCungCap.SelectedIndex = -1;
            txtGhiChu.Clear();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearForm();
            txtTimKiem.Clear();
            LoadData();
        }

        private void txtGiaBan_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Chỉ cho phép nhập số và dấu chấm
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // Chỉ cho phép một dấu chấm
            if (e.KeyChar == '.' && ((TextBox)sender).Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvThuoc.Rows.Count > 0)
            {
                using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx" })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            using (XLWorkbook wb = new XLWorkbook())
                            {
                                var ws = wb.Worksheets.Add("Thuoc");

                                // Ghi header
                                for (int i = 0; i < dgvThuoc.Columns.Count; i++)
                                {
                                    ws.Cell(1, i + 1).Value = dgvThuoc.Columns[i].HeaderText;
                                }

                                // Ghi dữ liệu
                                for (int i = 0; i < dgvThuoc.Rows.Count; i++)
                                {
                                    for (int j = 0; j < dgvThuoc.Columns.Count; j++)
                                    {
                                        ws.Cell(i + 2, j + 1).Value = dgvThuoc.Rows[i].Cells[j].Value?.ToString();
                                    }
                                }

                                // Thêm border cho toàn bảng
                                var range = ws.Range(1, 1, dgvThuoc.Rows.Count + 1, dgvThuoc.Columns.Count);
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