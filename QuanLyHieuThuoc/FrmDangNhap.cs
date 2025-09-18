using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace QuanLyHieuThuoc
{
    public partial class FrmDangNhap : Form
    {
        public FrmDangNhap()
        {
            InitializeComponent();
        }
        ConnectData c = new ConnectData();
      

        private void id_dangnhap_Click(object sender, EventArgs e)
        {
                  c.connect();
                string tk = id_taikhoan.Text;
                string mk = id_matkhau.Text;
                SqlCommand cmd = new SqlCommand("select * from TaiKhoan where TenDangNhap = '" + tk + "' " +
                    "and Matkhau = '" + mk + "'", c.conn);
                SqlDataReader reader = cmd.ExecuteReader();
               
                if (id_matkhau.Text == "" || id_taikhoan.Text == "")
                {
                    MessageBox.Show("Bạn điền tài khoản và mật khẩu để đăng nhâp", "Thông báo",
                        MessageBoxButtons.OK,MessageBoxIcon.Question);
                }
                else if (reader.Read() == true)
                {
                    this.Hide();
                    F_main f_Main = new F_main();
                    f_Main.ShowDialog();
                    f_Main = null;
                    id_matkhau.Text = "";
                    this.Show();
                }
                else
                {
                    MessageBox.Show("Tài khoản hoặc mật khẩu không đúng? Vui lòng nhập lại tài khoản hoặc mật khẩu",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Question);
                    id_matkhau.Text = "";
                }
            c.disconnect();
        }

        private void id_thoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
