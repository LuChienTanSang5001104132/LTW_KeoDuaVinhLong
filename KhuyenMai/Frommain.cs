using KhuyenMai;
using PhieuNhapHang;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FromMain
{
    public partial class Frommain : Form
    {
        private string loaiTaiKhoan;
        public Frommain()
        {
            InitializeComponent();
            
        }
        string infor = "Bạn chưa đăng nhập!!!";
        
        public Frommain(string _infor)
        {
            InitializeComponent();
            infor = _infor;
            this.loaiTaiKhoan = _infor;
        }
        private void From_Load(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            lblInformation.Text = infor;
            PhanQuyen();
        }
        private void PhanQuyen()
        {
            MessageBox.Show("Giá trị quyền nhận được là: '" + this.loaiTaiKhoan + "'");
            // Lấy tên các nút menu của bạn (ví dụ: danhMụcToolStripMenuItem...)

            // 1. Kiểm tra quyền (Nên dùng ToLower() để tránh lỗi Admin/admin)
            if (this.loaiTaiKhoan == "Admin")
            {
                
                // QUYỀN ADMIN: Hiển thị tất cả
                danhMụcToolStripMenuItem.Visible = true;
                txtKhachHang.Visible = true;
                txtNhanVien.Visible = true;
                nhậpHàngToolStripMenuItem.Visible = true;
                phânQuyềnToolStripMenuItem.Visible = true; // Hiện nút "Phân quyền"
            }
            else // Ví dụ: Quyền "Nhân viên"
            {
                // QUYỀN NHÂN VIÊN: Ẩn bớt
                danhMụcToolStripMenuItem.Visible = true; // Nhân viên có thể xem Danh mục
                txtNhanVien.Visible = true; // Nhân viên được bán Hóa đơn

                // Ẩn các chức năng quản lý cao
                txtKhachHang.Visible = true;
                txtNhanVien.Visible = false;
                nhậpHàngToolStripMenuItem.Visible = false;
                phânQuyềnToolStripMenuItem.Visible = false; // Ẩn nút "Phân quyền"
                nhàCungCấpToolStripMenuItem.Visible = false;
                khoToolStripMenuItem.Visible = false;
            }

            // 2. Xử lý logic Đăng nhập / Đăng xuất
            // Vì đã đăng nhập rồi, nên luôn ẨN nút Đăng nhập và HIỆN nút Đăng xuất
            txtThoat.Visible = false;
            đăngXuấtToolStripMenuItem.Visible = true;
        }
        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            toolStripStatusLabel1.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void danhThuThángToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChartThongKe chart = new ChartThongKe();
            chart.Show();

        }

        private void nhậpHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPhieuNH nh = new frmPhieuNH();
            nh.Show();
        }

        private void txtNhanVien_Click(object sender, EventArgs e)
        {
            frmNhanViencs nv= new frmNhanViencs();
            nv.Show();
        }

        private void txtKhachHang_Click(object sender, EventArgs e)
        {
            frmLoaiSP lsp= new frmLoaiSP();
            lsp.Show();
        }

        private void txtHangHoa_Click(object sender, EventArgs e)
        {
            frmSanPham sp= new frmSanPham();
            sp.Show();
        }

        private void nhàCungCấpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNhaCungCap ncc= new frmNhaCungCap();
            ncc.Show();
        }

        private void tàiKhoảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmKhachHang kh= new frmKhachHang();
            kh.Show();
        }

        private void phânQuyềnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPhanQuyen pq = new frmPhanQuyen();
            pq.Show();
        }

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "Bạn có chắc chắn muốn đăng xuất (và thoát chương trình) không?",
            "Xác nhận Đăng xuất", 
            MessageBoxButtons.YesNo, 
            MessageBoxIcon.Question 
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void lblInformation_Click(object sender, EventArgs e)
        {

        }

        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void tìmKiếmToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            
        }

        private void hóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmHoaDon hd = new frmHoaDon();
            hd.Show();
        }
    }
}
