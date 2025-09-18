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
    public partial class frmQLTK : Form
    {
        private ConnectData connData;
        private DataTable dataTable;
        private SqlDataAdapter dataAdapter;
        private int currentIndex = -1;
        private bool isAdding = false;
        private DataTable nhanVienTable; // Lưu trữ danh sách nhân viên

        public frmQLTK()
        {
            InitializeComponent();
            connData = new ConnectData();
        }

        private void frmQLTK_Load(object sender, EventArgs e)
        {
            LoadData();
            SetupDataGridView();
            LockControls(true);
            btnHuy.Enabled = false;
        }

        private void LoadData()
        {
            try
            {
                connData.connect();
                string query = @"
                    SELECT 
                        tk.MaTK, 
                        tk.TenDangNhap, 
                        tk.MatKhau, 
                        tk.MaNV, 
                        nv.HoTenNV 
                    FROM TaiKhoan tk 
                    INNER JOIN NhanVien nv ON tk.MaNV = nv.MaNV
                    ORDER BY tk.MaTK";

                dataAdapter = new SqlDataAdapter(query, connData.conn);
                SqlCommandBuilder commandBuilder = new SqlCommandBuilder(dataAdapter);
                dataTable = new DataTable();
                dataAdapter.Fill(dataTable);

                dgvTaiKhoan.DataSource = dataTable;
                dgvTaiKhoan.Columns["MaTK"].HeaderText = "Mã TK";
                dgvTaiKhoan.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";
                dgvTaiKhoan.Columns["MatKhau"].HeaderText = "Mật khẩu";
                dgvTaiKhoan.Columns["MaNV"].HeaderText = "Mã NV";
                dgvTaiKhoan.Columns["HoTenNV"].HeaderText = "Họ tên NV";

                // Load danh sách nhân viên
                LoadNhanVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connData.disconnect();
            }
        }

        private void LoadNhanVien()
        {
            try
            {
                connData.connect();
                string query = @"
                    SELECT nv.MaNV, nv.HoTenNV,
                           CASE WHEN tk.MaTK IS NULL THEN 0 ELSE 1 END as DaCoTK
                    FROM NhanVien nv 
                    LEFT JOIN TaiKhoan tk ON nv.MaNV = tk.MaNV
                    ORDER BY nv.HoTenNV";

                SqlCommand cmd = new SqlCommand(query, connData.conn);
                SqlDataReader reader = cmd.ExecuteReader();

                nhanVienTable = new DataTable();
                nhanVienTable.Load(reader);

                // Cập nhật combobox
                UpdateNhanVienComboBox();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connData.disconnect();
            }
        }

        private void UpdateNhanVienComboBox()
        {
            // Nếu đang thêm mới, chỉ hiển thị nhân viên chưa có tài khoản
            if (isAdding)
            {
                var nhanVienChuaCoTK = nhanVienTable.Select("DaCoTK = 0").CopyToDataTable();
                cboMaNV.DataSource = nhanVienChuaCoTK;
            }
            else // Nếu đang sửa, hiển thị tất cả nhân viên
            {
                cboMaNV.DataSource = nhanVienTable;
            }

            cboMaNV.DisplayMember = "HoTenNV";
            cboMaNV.ValueMember = "MaNV";
        }

        private void SetupDataGridView()
        {
            dgvTaiKhoan.AutoGenerateColumns = false;
            dgvTaiKhoan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTaiKhoan.AllowUserToAddRows = false;
            dgvTaiKhoan.ReadOnly = true;
        }

        private void LockControls(bool locked)
        {
            txtTenDangNhap.Enabled = !locked;
            txtMatKhau.Enabled = !locked;
            cboMaNV.Enabled = !locked;
            btnLuu.Enabled = !locked;
        }

        private void ClearControls()
        {
            txtMaTK.Text = "";
            txtTenDangNhap.Text = "";
            txtMatKhau.Text = "";
            if (cboMaNV.Items.Count > 0)
                cboMaNV.SelectedIndex = 0;
        }

        private void dgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !isAdding)
            {
                currentIndex = e.RowIndex;
                DataGridViewRow row = dgvTaiKhoan.Rows[e.RowIndex];

                txtMaTK.Text = row.Cells["MaTK"].Value.ToString();
                txtTenDangNhap.Text = row.Cells["TenDangNhap"].Value.ToString();
                txtMatKhau.Text = row.Cells["MatKhau"].Value.ToString();

                // Tìm và chọn nhân viên tương ứng trong combobox
                int maNV = Convert.ToInt32(row.Cells["MaNV"].Value);
                for (int i = 0; i < cboMaNV.Items.Count; i++)
                {
                    DataRowView drv = (DataRowView)cboMaNV.Items[i];
                    if (Convert.ToInt32(drv["MaNV"]) == maNV)
                    {
                        cboMaNV.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            isAdding = true;
            ClearControls();
            LockControls(false);
            txtTenDangNhap.Focus();
            btnHuy.Enabled = true;

            // Cập nhật combobox chỉ hiển thị nhân viên chưa có tài khoản
            UpdateNhanVienComboBox();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (currentIndex >= 0)
            {
                isAdding = false;
                LockControls(false);
                btnHuy.Enabled = true;

                // Cập nhật combobox hiển thị tất cả nhân viên
                UpdateNhanVienComboBox();

                // Đảm bảo chọn đúng nhân viên hiện tại
                int maNV = Convert.ToInt32(dgvTaiKhoan.Rows[currentIndex].Cells["MaNV"].Value);
                for (int i = 0; i < cboMaNV.Items.Count; i++)
                {
                    DataRowView drv = (DataRowView)cboMaNV.Items[i];
                    if (Convert.ToInt32(drv["MaNV"]) == maNV)
                    {
                        cboMaNV.SelectedIndex = i;
                        break;
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần sửa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (currentIndex >= 0)
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa tài khoản này?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        connData.connect();
                        string query = "DELETE FROM TaiKhoan WHERE MaTK = @MaTK";
                        SqlCommand cmd = new SqlCommand(query, connData.conn);
                        cmd.Parameters.AddWithValue("@MaTK", Convert.ToInt32(txtMaTK.Text));

                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Xóa tài khoản thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                            LoadNhanVien(); // Tải lại danh sách nhân viên
                            ClearControls();
                            currentIndex = -1;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        connData.disconnect();
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text) ||
                string.IsNullOrWhiteSpace(txtMatKhau.Text) ||
                cboMaNV.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                connData.connect();

                if (isAdding)
                {
                    // Kiểm tra tên đăng nhập đã tồn tại chưa
                    string checkQuery = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, connData.conn);
                    checkCmd.Parameters.AddWithValue("@TenDangNhap", txtTenDangNhap.Text);

                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (count > 0)
                    {
                        MessageBox.Show("Tên đăng nhập đã tồn tại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string insertQuery = @"
                        INSERT INTO TaiKhoan (TenDangNhap, MatKhau, MaNV) 
                        VALUES (@TenDangNhap, @MatKhau, @MaNV)";

                    SqlCommand cmd = new SqlCommand(insertQuery, connData.conn);
                    cmd.Parameters.AddWithValue("@TenDangNhap", txtTenDangNhap.Text);
                    cmd.Parameters.AddWithValue("@MatKhau", txtMatKhau.Text);
                    cmd.Parameters.AddWithValue("@MaNV", Convert.ToInt32(cboMaNV.SelectedValue));

                    int result = cmd.ExecuteNonQuery();
                    if (result > 0)
                    {
                        MessageBox.Show("Thêm tài khoản thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    // Kiểm tra tên đăng nhập đã tồn tại (trừ tài khoản hiện tại)
                    string checkQuery = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap AND MaTK != @MaTK";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, connData.conn);
                    checkCmd.Parameters.AddWithValue("@TenDangNhap", txtTenDangNhap.Text);
                    checkCmd.Parameters.AddWithValue("@MaTK", Convert.ToInt32(txtMaTK.Text));

                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (count > 0)
                    {
                        MessageBox.Show("Tên đăng nhập đã tồn tại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string updateQuery = @"
                        UPDATE TaiKhoan 
                        SET TenDangNhap = @TenDangNhap, MatKhau = @MatKhau, MaNV = @MaNV 
                        WHERE MaTK = @MaTK";

                    SqlCommand cmd = new SqlCommand(updateQuery, connData.conn);
                    cmd.Parameters.AddWithValue("@TenDangNhap", txtTenDangNhap.Text);
                    cmd.Parameters.AddWithValue("@MatKhau", txtMatKhau.Text);
                    cmd.Parameters.AddWithValue("@MaNV", Convert.ToInt32(cboMaNV.SelectedValue));
                    cmd.Parameters.AddWithValue("@MaTK", Convert.ToInt32(txtMaTK.Text));

                    int result = cmd.ExecuteNonQuery();
                    if (result > 0)
                    {
                        MessageBox.Show("Cập nhật tài khoản thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                LoadData();
                LoadNhanVien(); // Tải lại danh sách nhân viên
                LockControls(true);
                btnHuy.Enabled = false;
                isAdding = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connData.disconnect();
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            LockControls(true);
            if (currentIndex >= 0 && !isAdding)
            {
                DataGridViewRow row = dgvTaiKhoan.Rows[currentIndex];
                txtMaTK.Text = row.Cells["MaTK"].Value.ToString();
                txtTenDangNhap.Text = row.Cells["TenDangNhap"].Value.ToString();
                txtMatKhau.Text = row.Cells["MatKhau"].Value.ToString();

                int maNV = Convert.ToInt32(row.Cells["MaNV"].Value);
                for (int i = 0; i < cboMaNV.Items.Count; i++)
                {
                    DataRowView drv = (DataRowView)cboMaNV.Items[i];
                    if (Convert.ToInt32(drv["MaNV"]) == maNV)
                    {
                        cboMaNV.SelectedIndex = i;
                        break;
                    }
                }
            }
            else
            {
                ClearControls();
            }
            btnHuy.Enabled = false;
            isAdding = false;

            // Cập nhật lại combobox về trạng thái ban đầu
            UpdateNhanVienComboBox();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (dataTable != null)
            {
                string filter = string.Format("TenDangNhap LIKE '%{0}%' OR HoTenNV LIKE '%{0}%'", txtTimKiem.Text);
                dataTable.DefaultView.RowFilter = filter;
            }
        }

        private void frmQLTK_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (connData != null)
            {
                connData.disconnect();
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {

        }
    }
}