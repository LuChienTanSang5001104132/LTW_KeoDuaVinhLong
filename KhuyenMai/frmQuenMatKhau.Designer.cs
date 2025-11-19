namespace KhuyenMai
{
    partial class frmQuenMatKhau
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmQuenMatKhau));
            this.txtTenDangNhap = new System.Windows.Forms.TextBox();
            this.lblCauHoiBiMat = new System.Windows.Forms.Label();
            this.txtTraLoi = new System.Windows.Forms.TextBox();
            this.btnTimTaiKhoan = new System.Windows.Forms.Button();
            this.btnXacNhanTraLoi = new System.Windows.Forms.Button();
            this.lblMatKhauMoi = new System.Windows.Forms.Label();
            this.txtMatKhauMoi = new System.Windows.Forms.TextBox();
            this.lblXacNhanMatKhau = new System.Windows.Forms.Label();
            this.txtXacNhanMatKhau = new System.Windows.Forms.TextBox();
            this.btnDoiMatKhau = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblDapAn = new System.Windows.Forms.Label();
            this.cbMaCauHoi = new System.Windows.Forms.ComboBox();
            this.lblCauHoi = new System.Windows.Forms.Label();
            this.txtCauHoi = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtTenDangNhap
            // 
            this.txtTenDangNhap.Location = new System.Drawing.Point(184, 279);
            this.txtTenDangNhap.Name = "txtTenDangNhap";
            this.txtTenDangNhap.Size = new System.Drawing.Size(168, 22);
            this.txtTenDangNhap.TabIndex = 0;
            this.txtTenDangNhap.TextChanged += new System.EventHandler(this.txtTenDangNhap_TextChanged);
            // 
            // lblCauHoiBiMat
            // 
            this.lblCauHoiBiMat.AutoSize = true;
            this.lblCauHoiBiMat.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblCauHoiBiMat.Location = new System.Drawing.Point(36, 284);
            this.lblCauHoiBiMat.Name = "lblCauHoiBiMat";
            this.lblCauHoiBiMat.Size = new System.Drawing.Size(109, 17);
            this.lblCauHoiBiMat.TabIndex = 2;
            this.lblCauHoiBiMat.Text = "Tên đăng nhập:";
            // 
            // txtTraLoi
            // 
            this.txtTraLoi.Location = new System.Drawing.Point(184, 410);
            this.txtTraLoi.Name = "txtTraLoi";
            this.txtTraLoi.Size = new System.Drawing.Size(168, 22);
            this.txtTraLoi.TabIndex = 3;
            this.txtTraLoi.TextChanged += new System.EventHandler(this.txtTraLoi_TextChanged);
            // 
            // btnTimTaiKhoan
            // 
            this.btnTimTaiKhoan.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnTimTaiKhoan.ForeColor = System.Drawing.Color.DarkBlue;
            this.btnTimTaiKhoan.Location = new System.Drawing.Point(364, 269);
            this.btnTimTaiKhoan.Name = "btnTimTaiKhoan";
            this.btnTimTaiKhoan.Size = new System.Drawing.Size(117, 32);
            this.btnTimTaiKhoan.TabIndex = 1;
            this.btnTimTaiKhoan.Text = "Tìm kiếm";
            this.btnTimTaiKhoan.UseVisualStyleBackColor = true;
            this.btnTimTaiKhoan.Click += new System.EventHandler(this.btnTimTaiKhoan_Click_1);
            // 
            // btnXacNhanTraLoi
            // 
            this.btnXacNhanTraLoi.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnXacNhanTraLoi.ForeColor = System.Drawing.Color.DarkBlue;
            this.btnXacNhanTraLoi.Location = new System.Drawing.Point(364, 402);
            this.btnXacNhanTraLoi.Name = "btnXacNhanTraLoi";
            this.btnXacNhanTraLoi.Size = new System.Drawing.Size(117, 32);
            this.btnXacNhanTraLoi.TabIndex = 4;
            this.btnXacNhanTraLoi.Text = "Xác nhận";
            this.btnXacNhanTraLoi.UseVisualStyleBackColor = true;
            this.btnXacNhanTraLoi.Click += new System.EventHandler(this.btnXacNhanTraLoi_Click_1);
            // 
            // lblMatKhauMoi
            // 
            this.lblMatKhauMoi.AutoSize = true;
            this.lblMatKhauMoi.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblMatKhauMoi.Location = new System.Drawing.Point(36, 468);
            this.lblMatKhauMoi.Name = "lblMatKhauMoi";
            this.lblMatKhauMoi.Size = new System.Drawing.Size(139, 17);
            this.lblMatKhauMoi.TabIndex = 5;
            this.lblMatKhauMoi.Text = "Nhập mật khẩu mới:";
            this.lblMatKhauMoi.Click += new System.EventHandler(this.lblMatKhauMoi_Click);
            // 
            // txtMatKhauMoi
            // 
            this.txtMatKhauMoi.Location = new System.Drawing.Point(184, 463);
            this.txtMatKhauMoi.Name = "txtMatKhauMoi";
            this.txtMatKhauMoi.Size = new System.Drawing.Size(253, 22);
            this.txtMatKhauMoi.TabIndex = 6;
            this.txtMatKhauMoi.TextChanged += new System.EventHandler(this.txtMatKhauMoi_TextChanged);
            // 
            // lblXacNhanMatKhau
            // 
            this.lblXacNhanMatKhau.AutoSize = true;
            this.lblXacNhanMatKhau.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblXacNhanMatKhau.Location = new System.Drawing.Point(36, 512);
            this.lblXacNhanMatKhau.Name = "lblXacNhanMatKhau";
            this.lblXacNhanMatKhau.Size = new System.Drawing.Size(136, 17);
            this.lblXacNhanMatKhau.TabIndex = 7;
            this.lblXacNhanMatKhau.Text = "Xác nhận mật khẩu:";
            // 
            // txtXacNhanMatKhau
            // 
            this.txtXacNhanMatKhau.Location = new System.Drawing.Point(184, 507);
            this.txtXacNhanMatKhau.Name = "txtXacNhanMatKhau";
            this.txtXacNhanMatKhau.Size = new System.Drawing.Size(253, 22);
            this.txtXacNhanMatKhau.TabIndex = 8;
            this.txtXacNhanMatKhau.TextChanged += new System.EventHandler(this.txtXacNhanMatKhau_TextChanged);
            // 
            // btnDoiMatKhau
            // 
            this.btnDoiMatKhau.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnDoiMatKhau.ForeColor = System.Drawing.Color.DarkBlue;
            this.btnDoiMatKhau.Location = new System.Drawing.Point(204, 565);
            this.btnDoiMatKhau.Name = "btnDoiMatKhau";
            this.btnDoiMatKhau.Size = new System.Drawing.Size(160, 38);
            this.btnDoiMatKhau.TabIndex = 9;
            this.btnDoiMatKhau.Text = "Đổi mật khẩu";
            this.btnDoiMatKhau.UseVisualStyleBackColor = true;
            this.btnDoiMatKhau.Click += new System.EventHandler(this.btnDoiMatKhau_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::KhuyenMai.Properties.Resources.fotgotpassword;
            this.pictureBox1.Location = new System.Drawing.Point(132, 53);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(336, 159);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(57, 328);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 16);
            this.label1.TabIndex = 11;
            this.label1.Text = "Mã câu hỏi:";
            // 
            // lblDapAn
            // 
            this.lblDapAn.AutoSize = true;
            this.lblDapAn.Location = new System.Drawing.Point(57, 418);
            this.lblDapAn.Name = "lblDapAn";
            this.lblDapAn.Size = new System.Drawing.Size(104, 16);
            this.lblDapAn.TabIndex = 12;
            this.lblDapAn.Text = "Đáp án của bạn:";
            // 
            // cbMaCauHoi
            // 
            this.cbMaCauHoi.FormattingEnabled = true;
            this.cbMaCauHoi.Location = new System.Drawing.Point(184, 320);
            this.cbMaCauHoi.Name = "cbMaCauHoi";
            this.cbMaCauHoi.Size = new System.Drawing.Size(168, 24);
            this.cbMaCauHoi.TabIndex = 13;
            this.cbMaCauHoi.SelectedIndexChanged += new System.EventHandler(this.cbMaCauHoi_SelectedIndexChanged);
            // 
            // lblCauHoi
            // 
            this.lblCauHoi.AutoSize = true;
            this.lblCauHoi.Location = new System.Drawing.Point(57, 371);
            this.lblCauHoi.Name = "lblCauHoi";
            this.lblCauHoi.Size = new System.Drawing.Size(55, 16);
            this.lblCauHoi.TabIndex = 14;
            this.lblCauHoi.Text = "Câu hỏi:";
            // 
            // txtCauHoi
            // 
            this.txtCauHoi.Location = new System.Drawing.Point(184, 368);
            this.txtCauHoi.Name = "txtCauHoi";
            this.txtCauHoi.Size = new System.Drawing.Size(297, 22);
            this.txtCauHoi.TabIndex = 15;
            this.txtCauHoi.TextChanged += new System.EventHandler(this.txtCauHoi_TextChanged);
            // 
            // frmQuenMatKhau
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.ClientSize = new System.Drawing.Size(582, 653);
            this.Controls.Add(this.txtCauHoi);
            this.Controls.Add(this.lblCauHoi);
            this.Controls.Add(this.cbMaCauHoi);
            this.Controls.Add(this.lblDapAn);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnDoiMatKhau);
            this.Controls.Add(this.txtXacNhanMatKhau);
            this.Controls.Add(this.lblXacNhanMatKhau);
            this.Controls.Add(this.txtMatKhauMoi);
            this.Controls.Add(this.lblMatKhauMoi);
            this.Controls.Add(this.btnXacNhanTraLoi);
            this.Controls.Add(this.txtTraLoi);
            this.Controls.Add(this.lblCauHoiBiMat);
            this.Controls.Add(this.btnTimTaiKhoan);
            this.Controls.Add(this.txtTenDangNhap);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmQuenMatKhau";
            this.Text = "frmQuenMatKhau";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmQuenMatKhau_FormClosing);
            this.Load += new System.EventHandler(this.frmQuenMatKhau_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtTenDangNhap;
        private System.Windows.Forms.Label lblCauHoiBiMat;
        private System.Windows.Forms.TextBox txtTraLoi;
        private System.Windows.Forms.Button btnTimTaiKhoan;
        private System.Windows.Forms.Button btnXacNhanTraLoi;
        private System.Windows.Forms.Label lblMatKhauMoi;
        private System.Windows.Forms.TextBox txtMatKhauMoi;
        private System.Windows.Forms.Label lblXacNhanMatKhau;
        private System.Windows.Forms.TextBox txtXacNhanMatKhau;
        private System.Windows.Forms.Button btnDoiMatKhau;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblDapAn;
        private System.Windows.Forms.ComboBox cbMaCauHoi;
        private System.Windows.Forms.Label lblCauHoi;
        private System.Windows.Forms.TextBox txtCauHoi;
    }
}