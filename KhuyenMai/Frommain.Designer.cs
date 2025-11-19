namespace FromMain
{
    partial class Frommain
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frommain));
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.txtFile = new System.Windows.Forms.ToolStripMenuItem();
            this.txtThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.đăngXuấtToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.phânQuyềnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.danhMụcToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.txtNhanVien = new System.Windows.Forms.ToolStripMenuItem();
            this.txtKhachHang = new System.Windows.Forms.ToolStripMenuItem();
            this.txtHangHoa = new System.Windows.Forms.ToolStripMenuItem();
            this.nhàCungCấpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tàiKhoảnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tìmKiếmToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.hỗTrợToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.danhThuThángToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.khoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nhậpHàngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tìmKiếmToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblInformation = new System.Windows.Forms.ToolStripStatusLabel();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.hóaĐơnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip2.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip2
            // 
            this.menuStrip2.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.txtFile,
            this.danhMụcToolStripMenuItem,
            this.tìmKiếmToolStripMenuItem1,
            this.hỗTrợToolStripMenuItem,
            this.khoToolStripMenuItem});
            this.menuStrip2.Location = new System.Drawing.Point(0, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Padding = new System.Windows.Forms.Padding(5, 2, 0, 2);
            this.menuStrip2.Size = new System.Drawing.Size(882, 28);
            this.menuStrip2.TabIndex = 1;
            this.menuStrip2.Text = "menuStrip2";
            // 
            // txtFile
            // 
            this.txtFile.BackColor = System.Drawing.SystemColors.Info;
            this.txtFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.txtThoat,
            this.đăngXuấtToolStripMenuItem,
            this.phânQuyềnToolStripMenuItem});
            this.txtFile.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFile.Image = global::KhuyenMai.Properties.Resources.Win_HeThong;
            this.txtFile.Name = "txtFile";
            this.txtFile.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.D4)));
            this.txtFile.Size = new System.Drawing.Size(110, 24);
            this.txtFile.Text = "&Hệ thống";
            // 
            // txtThoat
            // 
            this.txtThoat.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.txtThoat.Image = global::KhuyenMai.Properties.Resources.Win_DangNhap;
            this.txtThoat.Name = "txtThoat";
            this.txtThoat.Size = new System.Drawing.Size(176, 26);
            this.txtThoat.Text = "&Đăng nhập";
            // 
            // đăngXuấtToolStripMenuItem
            // 
            this.đăngXuấtToolStripMenuItem.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.đăngXuấtToolStripMenuItem.Image = global::KhuyenMai.Properties.Resources.Win_DangXuat;
            this.đăngXuấtToolStripMenuItem.Name = "đăngXuấtToolStripMenuItem";
            this.đăngXuấtToolStripMenuItem.Size = new System.Drawing.Size(176, 26);
            this.đăngXuấtToolStripMenuItem.Text = "&Đăng xuất";
            this.đăngXuấtToolStripMenuItem.Click += new System.EventHandler(this.đăngXuấtToolStripMenuItem_Click);
            // 
            // phânQuyềnToolStripMenuItem
            // 
            this.phânQuyềnToolStripMenuItem.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.phânQuyềnToolStripMenuItem.Image = global::KhuyenMai.Properties.Resources.Win_Thoat;
            this.phânQuyềnToolStripMenuItem.Name = "phânQuyềnToolStripMenuItem";
            this.phânQuyềnToolStripMenuItem.Size = new System.Drawing.Size(176, 26);
            this.phânQuyềnToolStripMenuItem.Text = "&Phân quyền";
            this.phânQuyềnToolStripMenuItem.Click += new System.EventHandler(this.phânQuyềnToolStripMenuItem_Click);
            // 
            // danhMụcToolStripMenuItem
            // 
            this.danhMụcToolStripMenuItem.BackColor = System.Drawing.SystemColors.Info;
            this.danhMụcToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.txtNhanVien,
            this.txtKhachHang,
            this.txtHangHoa,
            this.nhàCungCấpToolStripMenuItem,
            this.tàiKhoảnToolStripMenuItem});
            this.danhMụcToolStripMenuItem.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.danhMụcToolStripMenuItem.Image = global::KhuyenMai.Properties.Resources.Win_DanhMuc;
            this.danhMụcToolStripMenuItem.Name = "danhMụcToolStripMenuItem";
            this.danhMụcToolStripMenuItem.Size = new System.Drawing.Size(116, 24);
            this.danhMụcToolStripMenuItem.Text = "&Danh mục";
            // 
            // txtNhanVien
            // 
            this.txtNhanVien.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.txtNhanVien.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtNhanVien.Image = global::KhuyenMai.Properties.Resources.Win_NhanVienMain;
            this.txtNhanVien.Name = "txtNhanVien";
            this.txtNhanVien.Size = new System.Drawing.Size(198, 26);
            this.txtNhanVien.Text = "&Nhân viên";
            this.txtNhanVien.Click += new System.EventHandler(this.txtNhanVien_Click);
            // 
            // txtKhachHang
            // 
            this.txtKhachHang.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.txtKhachHang.Image = global::KhuyenMai.Properties.Resources.Win_LoaiSanPham;
            this.txtKhachHang.Name = "txtKhachHang";
            this.txtKhachHang.Size = new System.Drawing.Size(198, 26);
            this.txtKhachHang.Text = "Loại sản phẩm";
            this.txtKhachHang.Click += new System.EventHandler(this.txtKhachHang_Click);
            // 
            // txtHangHoa
            // 
            this.txtHangHoa.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.txtHangHoa.Image = global::KhuyenMai.Properties.Resources.Win_SanPham;
            this.txtHangHoa.Name = "txtHangHoa";
            this.txtHangHoa.Size = new System.Drawing.Size(198, 26);
            this.txtHangHoa.Text = "Sản phẩm";
            this.txtHangHoa.Click += new System.EventHandler(this.txtHangHoa_Click);
            // 
            // nhàCungCấpToolStripMenuItem
            // 
            this.nhàCungCấpToolStripMenuItem.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.nhàCungCấpToolStripMenuItem.Image = global::KhuyenMai.Properties.Resources.Win_NhaCungCap;
            this.nhàCungCấpToolStripMenuItem.Name = "nhàCungCấpToolStripMenuItem";
            this.nhàCungCấpToolStripMenuItem.Size = new System.Drawing.Size(198, 26);
            this.nhàCungCấpToolStripMenuItem.Text = "Nhà cung cấp";
            this.nhàCungCấpToolStripMenuItem.Click += new System.EventHandler(this.nhàCungCấpToolStripMenuItem_Click);
            // 
            // tàiKhoảnToolStripMenuItem
            // 
            this.tàiKhoảnToolStripMenuItem.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.tàiKhoảnToolStripMenuItem.Image = global::KhuyenMai.Properties.Resources.Win_KhachHang;
            this.tàiKhoảnToolStripMenuItem.Name = "tàiKhoảnToolStripMenuItem";
            this.tàiKhoảnToolStripMenuItem.Size = new System.Drawing.Size(198, 26);
            this.tàiKhoảnToolStripMenuItem.Text = "Khách hàng";
            this.tàiKhoảnToolStripMenuItem.Click += new System.EventHandler(this.tàiKhoảnToolStripMenuItem_Click);
            // 
            // tìmKiếmToolStripMenuItem1
            // 
            this.tìmKiếmToolStripMenuItem1.BackColor = System.Drawing.SystemColors.Info;
            this.tìmKiếmToolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.hóaĐơnToolStripMenuItem});
            this.tìmKiếmToolStripMenuItem1.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tìmKiếmToolStripMenuItem1.Image = global::KhuyenMai.Properties.Resources.Win_HoaDon;
            this.tìmKiếmToolStripMenuItem1.Name = "tìmKiếmToolStripMenuItem1";
            this.tìmKiếmToolStripMenuItem1.Size = new System.Drawing.Size(104, 24);
            this.tìmKiếmToolStripMenuItem1.Text = "Hóa đơn";
            this.tìmKiếmToolStripMenuItem1.Click += new System.EventHandler(this.tìmKiếmToolStripMenuItem1_Click);
            // 
            // hỗTrợToolStripMenuItem
            // 
            this.hỗTrợToolStripMenuItem.BackColor = System.Drawing.SystemColors.Info;
            this.hỗTrợToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.danhThuThángToolStripMenuItem});
            this.hỗTrợToolStripMenuItem.Image = global::KhuyenMai.Properties.Resources.Win_BaoCao;
            this.hỗTrợToolStripMenuItem.Name = "hỗTrợToolStripMenuItem";
            this.hỗTrợToolStripMenuItem.Size = new System.Drawing.Size(97, 24);
            this.hỗTrợToolStripMenuItem.Text = "Báo cáo";
            // 
            // danhThuThángToolStripMenuItem
            // 
            this.danhThuThángToolStripMenuItem.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.danhThuThángToolStripMenuItem.Image = global::KhuyenMai.Properties.Resources.Win_DanhThuThang;
            this.danhThuThángToolStripMenuItem.Name = "danhThuThángToolStripMenuItem";
            this.danhThuThángToolStripMenuItem.Size = new System.Drawing.Size(194, 26);
            this.danhThuThángToolStripMenuItem.Text = "Danh thu tháng";
            this.danhThuThángToolStripMenuItem.Click += new System.EventHandler(this.danhThuThángToolStripMenuItem_Click);
            // 
            // khoToolStripMenuItem
            // 
            this.khoToolStripMenuItem.BackColor = System.Drawing.SystemColors.Info;
            this.khoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.nhậpHàngToolStripMenuItem});
            this.khoToolStripMenuItem.Image = global::KhuyenMai.Properties.Resources.Win_NhapHang;
            this.khoToolStripMenuItem.Name = "khoToolStripMenuItem";
            this.khoToolStripMenuItem.Size = new System.Drawing.Size(116, 24);
            this.khoToolStripMenuItem.Text = "Nhập hàng";
            // 
            // nhậpHàngToolStripMenuItem
            // 
            this.nhậpHàngToolStripMenuItem.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.nhậpHàngToolStripMenuItem.Image = global::KhuyenMai.Properties.Resources.Win_NhapHang;
            this.nhậpHàngToolStripMenuItem.Name = "nhậpHàngToolStripMenuItem";
            this.nhậpHàngToolStripMenuItem.Size = new System.Drawing.Size(165, 26);
            this.nhậpHàngToolStripMenuItem.Text = "Nhập hàng";
            this.nhậpHàngToolStripMenuItem.Click += new System.EventHandler(this.nhậpHàngToolStripMenuItem_Click);
            // 
            // tìmKiếmToolStripMenuItem
            // 
            this.tìmKiếmToolStripMenuItem.Name = "tìmKiếmToolStripMenuItem";
            this.tìmKiếmToolStripMenuItem.Size = new System.Drawing.Size(65, 20);
            this.tìmKiếmToolStripMenuItem.Text = "Hóa đơn";
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.lblInformation});
            this.statusStrip1.Location = new System.Drawing.Point(0, 413);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 12, 0);
            this.statusStrip1.Size = new System.Drawing.Size(882, 26);
            this.statusStrip1.TabIndex = 3;
            this.statusStrip1.Text = "statusStrip1";
            this.statusStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.statusStrip1_ItemClicked);
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(151, 20);
            this.toolStripStatusLabel1.Text = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Click += new System.EventHandler(this.toolStripStatusLabel1_Click);
            // 
            // lblInformation
            // 
            this.lblInformation.Name = "lblInformation";
            this.lblInformation.Size = new System.Drawing.Size(161, 20);
            this.lblInformation.Text = "Bạn chưa đăng nhập !!!";
            this.lblInformation.Click += new System.EventHandler(this.lblInformation_Click);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // hóaĐơnToolStripMenuItem
            // 
            this.hóaĐơnToolStripMenuItem.Name = "hóaĐơnToolStripMenuItem";
            this.hóaĐơnToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.hóaĐơnToolStripMenuItem.Text = "Hóa đơn";
            this.hóaĐơnToolStripMenuItem.Click += new System.EventHandler(this.hóaĐơnToolStripMenuItem_Click);
            // 
            // Frommain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(882, 439);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip2);
            this.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "Frommain";
            this.Text = "Chương trình quản lý bán hàng";
            this.Load += new System.EventHandler(this.From_Load);
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.ToolStripMenuItem txtFile;
        private System.Windows.Forms.ToolStripMenuItem txtThoat;
        private System.Windows.Forms.ToolStripMenuItem đăngXuấtToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem phânQuyềnToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem danhMụcToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem txtNhanVien;
        private System.Windows.Forms.ToolStripMenuItem txtKhachHang;
        private System.Windows.Forms.ToolStripMenuItem txtHangHoa;
        private System.Windows.Forms.ToolStripMenuItem tìmKiếmToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem hỗTrợToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem danhThuThángToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem khoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem nhậpHàngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem nhàCungCấpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tìmKiếmToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tàiKhoảnToolStripMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ToolStripStatusLabel lblInformation;
        private System.Windows.Forms.ToolStripMenuItem hóaĐơnToolStripMenuItem;
    }
}

