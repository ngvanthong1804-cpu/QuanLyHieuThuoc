using ClosedXML.Excel;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyHieuThuoc
{
    public partial class frmThongKeSanPham : Form
    {
        ConnectData conn = new ConnectData();
        DataTable dt;

        public frmThongKeSanPham()
        {
            InitializeComponent();
            this.Load += frmThongKeSanPham_Load;
        }

        private void frmThongKeSanPham_Load(object sender, EventArgs e)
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
                        t.MaThuoc,
                        t.TenThuoc,
                        dvt.TenDVT,
                        SUM(ct.SoLuong) AS TongSoLuongBan,
                        SUM(ct.SoLuong * ct.DonGia) AS TongDoanhThu,
                        t.SoLuongTon AS SoLuongTonKho
                    FROM Thuoc t
                    LEFT JOIN DonViTinh dvt ON t.MaDVT = dvt.MaDVT
                    LEFT JOIN ChiTietHoaDon ct ON t.MaThuoc = ct.MaThuoc
                    LEFT JOIN HoaDon hd ON ct.MaHD = hd.MaHD
                    WHERE hd.NgayLap BETWEEN @TuNgay AND @DenNgay
                    GROUP BY t.MaThuoc, t.TenThuoc, dvt.TenDVT, t.SoLuongTon
                    ORDER BY TongDoanhThu DESC";

                SqlCommand cmd = new SqlCommand(query, conn.conn);
                cmd.Parameters.AddWithValue("@TuNgay", dtpTuNgay.Value.Date);
                cmd.Parameters.AddWithValue("@DenNgay", dtpDenNgay.Value.Date.AddDays(1).AddSeconds(-1));

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                dt = new DataTable();
                da.Fill(dt);

                dgvThongKe.DataSource = dt;

                // Đặt tên cột
                dgvThongKe.Columns["MaThuoc"].HeaderText = "Mã thuốc";
                dgvThongKe.Columns["TenThuoc"].HeaderText = "Tên thuốc";
                dgvThongKe.Columns["TenDVT"].HeaderText = "Đơn vị tính";
                dgvThongKe.Columns["TongSoLuongBan"].HeaderText = "Số lượng bán";
                dgvThongKe.Columns["TongDoanhThu"].HeaderText = "Doanh thu";
                dgvThongKe.Columns["SoLuongTonKho"].HeaderText = "Tồn kho";

                // Format các cột số
                dgvThongKe.Columns["TongDoanhThu"].DefaultCellStyle.Format = "N0";
                dgvThongKe.Columns["TongDoanhThu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvThongKe.Columns["TongSoLuongBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvThongKe.Columns["SoLuongTonKho"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                // Tính tổng
                decimal tongDoanhThu = 0;
                int tongSoLuongBan = 0;

                foreach (DataRow row in dt.Rows)
                {
                    tongSoLuongBan += Convert.ToInt32(row["TongSoLuongBan"]);
                    tongDoanhThu += Convert.ToDecimal(row["TongDoanhThu"]);
                }

                lblTongSoLuong.Text = tongSoLuongBan.ToString("N0");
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
                saveFileDialog.Title = "Xuất thống kê sản phẩm";
                saveFileDialog.FileName = $"ThongKeSanPham_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var workbook = new XLWorkbook())
                        {
                            var worksheet = workbook.Worksheets.Add("ThongKeSanPham");

                            // Tiêu đề
                            worksheet.Cell(1, 1).Value = "THỐNG KÊ DOANH THU THEO SẢN PHẨM";
                            worksheet.Cell(1, 1).Style.Font.Bold = true;
                            worksheet.Cell(1, 1).Style.Font.FontSize = 16;
                            worksheet.Range(1, 1, 1, 6).Merge();

                            // Thời gian thống kê
                            worksheet.Cell(2, 1).Value = $"Từ ngày: {dtpTuNgay.Value:dd/MM/yyyy} đến ngày: {dtpDenNgay.Value:dd/MM/yyyy}";
                            worksheet.Range(2, 1, 2, 6).Merge();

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