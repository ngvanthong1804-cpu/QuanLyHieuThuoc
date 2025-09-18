using ClosedXML.Excel;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyHieuThuoc
{
    public partial class frmThongKeNhanVien : Form
    {
        ConnectData conn = new ConnectData();
        DataTable dt;

        public frmThongKeNhanVien()
        {
            InitializeComponent();
            this.Load += frmThongKeNhanVien_Load;
        }

        private void frmThongKeNhanVien_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Now.AddMonths(-1);
            dtpDenNgay.Value = DateTime.Now;
            LoadThongKe();
        }

        private void LoadThongKe()
        {
            try
            {
                conn.connect();
                string query = @"
                    SELECT 
                        nv.MaNV,
                        nv.HoTenNV,
                        COUNT(hd.MaHD) AS SoHoaDon,
                        SUM(ct.SoLuong) AS TongSoLuong,
                        SUM(ct.SoLuong * ct.DonGia) AS TongDoanhThu
                    FROM NhanVien nv
                    LEFT JOIN HoaDon hd ON nv.MaNV = hd.MaNV
                    LEFT JOIN ChiTietHoaDon ct ON hd.MaHD = ct.MaHD
                    WHERE hd.NgayLap BETWEEN @TuNgay AND @DenNgay
                    GROUP BY nv.MaNV, nv.HoTenNV
                    ORDER BY TongDoanhThu DESC";

                SqlCommand cmd = new SqlCommand(query, conn.conn);
                cmd.Parameters.AddWithValue("@TuNgay", dtpTuNgay.Value.Date);
                cmd.Parameters.AddWithValue("@DenNgay", dtpDenNgay.Value.Date.AddDays(1).AddSeconds(-1));

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                dt = new DataTable();
                da.Fill(dt);

                dgvThongKe.DataSource = dt;

                // Đặt tên cột
                dgvThongKe.Columns["MaNV"].HeaderText = "Mã NV";
                dgvThongKe.Columns["HoTenNV"].HeaderText = "Họ tên NV";
                dgvThongKe.Columns["SoHoaDon"].HeaderText = "Số hóa đơn";
                dgvThongKe.Columns["TongSoLuong"].HeaderText = "Tổng số lượng";
                dgvThongKe.Columns["TongDoanhThu"].HeaderText = "Tổng doanh thu";

                // Format các cột số
                dgvThongKe.Columns["TongDoanhThu"].DefaultCellStyle.Format = "N0";
                dgvThongKe.Columns["TongDoanhThu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvThongKe.Columns["SoHoaDon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvThongKe.Columns["TongSoLuong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                // Tính tổng
                decimal tongDoanhThu = 0;
                int tongHoaDon = 0;
                int tongSoLuong = 0;

                foreach (DataRow row in dt.Rows)
                {
                    tongHoaDon += Convert.ToInt32(row["SoHoaDon"]);
                    tongSoLuong += Convert.ToInt32(row["TongSoLuong"]);
                    tongDoanhThu += Convert.ToDecimal(row["TongDoanhThu"]);
                }

                lblTongHoaDon.Text = tongHoaDon.ToString("N0");
                lblTongSoLuong.Text = tongSoLuong.ToString("N0");
                lblTongDoanhThu.Text = tongDoanhThu.ToString("N0");

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load thống kê: " + ex.Message, "Lỗi",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.disconnect();
            }
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            if (dtpTuNgay.Value > dtpDenNgay.Value)
            {
                MessageBox.Show("Từ ngày không được lớn hơn đến ngày!", "Lỗi",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            LoadThongKe();
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvThongKe.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất Excel!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Excel Files|*.xlsx";
                saveFileDialog.Title = "Xuất thống kê nhân viên";
                saveFileDialog.FileName = $"ThongKeNhanVien_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var workbook = new XLWorkbook())
                        {
                            var worksheet = workbook.Worksheets.Add("ThongKeNhanVien");

                            // Tiêu đề
                            worksheet.Cell(1, 1).Value = "THỐNG KÊ DOANH THU THEO NHÂN VIÊN";
                            worksheet.Cell(1, 1).Style.Font.Bold = true;
                            worksheet.Cell(1, 1).Style.Font.FontSize = 16;
                            worksheet.Range(1, 1, 1, 5).Merge();

                            // Thời gian thống kê
                            worksheet.Cell(2, 1).Value = $"Từ ngày: {dtpTuNgay.Value:dd/MM/yyyy} đến ngày: {dtpDenNgay.Value:dd/MM/yyyy}";
                            worksheet.Range(2, 1, 2, 5).Merge();

                            // Header
                            for (int i = 0; i < dgvThongKe.Columns.Count; i++)
                            {
                                worksheet.Cell(4, i + 1).Value = dgvThongKe.Columns[i].HeaderText;
                                worksheet.Cell(4, i + 1).Style.Font.Bold = true;
                                worksheet.Cell(4, i + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
                            }

                            // Dữ liệu
                            for (int i = 0; i < dgvThongKe.Rows.Count; i++)
                            {
                                for (int j = 0; j < dgvThongKe.Columns.Count; j++)
                                {
                                    worksheet.Cell(i + 5, j + 1).Value = dgvThongKe.Rows[i].Cells[j].Value?.ToString();
                                }
                            }

                            // Format số
                            worksheet.Column(5).Style.NumberFormat.Format = "#,##0";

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

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Now.AddMonths(-1);
            dtpDenNgay.Value = DateTime.Now;
            LoadThongKe();
        }
    }
}