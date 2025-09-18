namespace QuanLyHieuThuoc
{
    partial class FrmDangNhap
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelUser = new System.Windows.Forms.Label();
            this.labelPass = new System.Windows.Forms.Label();
            this.id_taikhoan = new System.Windows.Forms.TextBox();
            this.id_matkhau = new System.Windows.Forms.TextBox();
            this.id_dangnhap = new System.Windows.Forms.Button();
            this.id_thoat = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.DarkBlue;
            this.labelTitle.Location = new System.Drawing.Point(120, 30);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(388, 46);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "ĐĂNG NHẬP HỆ THỐNG";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelUser
            // 
            this.labelUser.AutoSize = true;
            this.labelUser.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelUser.Location = new System.Drawing.Point(80, 120);
            this.labelUser.Name = "labelUser";
            this.labelUser.Size = new System.Drawing.Size(98, 23);
            this.labelUser.TabIndex = 1;
            this.labelUser.Text = "Tài khoản:";
            // 
            // labelPass
            // 
            this.labelPass.AutoSize = true;
            this.labelPass.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelPass.Location = new System.Drawing.Point(80, 180);
            this.labelPass.Name = "labelPass";
            this.labelPass.Size = new System.Drawing.Size(91, 23);
            this.labelPass.TabIndex = 2;
            this.labelPass.Text = "Mật khẩu:";
            // 
            // id_taikhoan
            // 
            this.id_taikhoan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.id_taikhoan.Location = new System.Drawing.Point(200, 117);
            this.id_taikhoan.Name = "id_taikhoan";
            this.id_taikhoan.Size = new System.Drawing.Size(280, 30);
            this.id_taikhoan.TabIndex = 3;
            // 
            // id_matkhau
            // 
            this.id_matkhau.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.id_matkhau.Location = new System.Drawing.Point(200, 177);
            this.id_matkhau.Name = "id_matkhau";
            this.id_matkhau.PasswordChar = '*';
            this.id_matkhau.Size = new System.Drawing.Size(280, 30);
            this.id_matkhau.TabIndex = 4;
            // 
            // id_dangnhap
            // 
            this.id_dangnhap.BackColor = System.Drawing.Color.LightSkyBlue;
            this.id_dangnhap.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.id_dangnhap.Location = new System.Drawing.Point(200, 240);
            this.id_dangnhap.Name = "id_dangnhap";
            this.id_dangnhap.Size = new System.Drawing.Size(120, 35);
            this.id_dangnhap.TabIndex = 5;
            this.id_dangnhap.Text = "Đăng nhập";
            this.id_dangnhap.UseVisualStyleBackColor = false;
            this.id_dangnhap.Click += new System.EventHandler(this.id_dangnhap_Click);
            // 
            // id_thoat
            // 
            this.id_thoat.BackColor = System.Drawing.Color.LightCoral;
            this.id_thoat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.id_thoat.Location = new System.Drawing.Point(360, 240);
            this.id_thoat.Name = "id_thoat";
            this.id_thoat.Size = new System.Drawing.Size(120, 35);
            this.id_thoat.TabIndex = 6;
            this.id_thoat.Text = "Thoát";
            this.id_thoat.UseVisualStyleBackColor = false;
            this.id_thoat.Click += new System.EventHandler(this.id_thoat_Click);
            // 
            // FrmDangNhap
            // 
            this.AcceptButton = this.id_dangnhap;
            this.CancelButton = this.id_thoat;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 320);
            this.Controls.Add(this.id_thoat);
            this.Controls.Add(this.id_dangnhap);
            this.Controls.Add(this.id_matkhau);
            this.Controls.Add(this.id_taikhoan);
            this.Controls.Add(this.labelPass);
            this.Controls.Add(this.labelUser);
            this.Controls.Add(this.labelTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmDangNhap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng nhập hệ thống";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelUser;
        private System.Windows.Forms.Label labelPass;
        private System.Windows.Forms.TextBox id_taikhoan;
        private System.Windows.Forms.TextBox id_matkhau;
        private System.Windows.Forms.Button id_dangnhap;
        private System.Windows.Forms.Button id_thoat;
    }
}
