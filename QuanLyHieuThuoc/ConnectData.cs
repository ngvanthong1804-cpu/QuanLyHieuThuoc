using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyHieuThuoc
{
    internal class ConnectData
    {
        public SqlConnection conn;
        public ConnectData()
        {
            conn = null; // Khởi tạo ban đầu là null
        }
        public void connect()
        {
            string strCon = @"Data Source=.;Initial Catalog=QuanLyHieuThuoc;Integrated Security=True";
            try
            {
                conn = new SqlConnection(strCon);
                conn.Open();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi: " + ex.Message);
            }
        }

        public void disconnect()
        {
            if (conn != null)
            {
                if (conn.State == System.Data.ConnectionState.Open)
                {
                    conn.Close();
                }
                conn.Dispose();
                conn = null;
            }
        }
    }
}
