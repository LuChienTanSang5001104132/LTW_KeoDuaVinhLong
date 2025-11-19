using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KhuyenMai
{
    public partial class frmKhachHang : Form
    {
        public frmKhachHang()
        {
            InitializeComponent();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        private void LoadData()
        {
            DataBaseDataContext db = new DataBaseDataContext();
            dgvKhachHang.DataSource = db.KhachHangs.OrderBy(p => p.MaKhachHang);
            if (db.KhachHangs.ToList().Count > 0)
            {
                hienthiDuLieuDong(0);
            }
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowid = e.RowIndex;
            if (rowid == -1) return;
            hienthiDuLieuDong(rowid);
        }
        private void hienthiDuLieuDong(int rowid)
        {
            DataBaseDataContext db = new DataBaseDataContext();
            string makh = dgvKhachHang.Rows[rowid].Cells[0].Value.ToString();
            // hien thi du lieu
            KhachHang kh = db.KhachHangs.Where(p => p.MaKhachHang == makh).SingleOrDefault();
            if (kh != null)
            {
                txtMaKH.Text = kh.MaKhachHang;
                txtHoTen.Text = kh.HoTen;
                txtDiaChi.Text = kh.DiaChi;
                txtSDT.Text = kh.SoDienThoai;
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void bntThem_Click(object sender, EventArgs e)
        {
            string makh = txtMaKH.Text;
            string hoten = txtHoTen.Text;
            string diachi = txtDiaChi.Text;
            string sdt = txtSDT.Text;
            DataBaseDataContext db = new DataBaseDataContext();
            KhachHang kh = db.KhachHangs.Where(p => p.MaKhachHang == makh).SingleOrDefault();
            if (kh != null)
            {
                MessageBox.Show("Mã khách hàng đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMaKH.Focus();
                return;
            }
            else
            {
                kh = new KhachHang();
                kh.MaKhachHang = makh;
                kh.HoTen = hoten;
                kh.DiaChi = diachi;
                kh.SoDienThoai = sdt;
                db.KhachHangs.InsertOnSubmit(kh);
                db.SubmitChanges();
                LoadData();
                MessageBox.Show("Thêm khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string makh = txtMaKH.Text;
            string hoten = txtHoTen.Text;
            string diachi = txtDiaChi.Text;
            string sdt = txtSDT.Text;
            DataBaseDataContext db = new DataBaseDataContext();
            KhachHang kh = db.KhachHangs.Where(p => p.MaKhachHang == makh).SingleOrDefault();
            if (kh == null)
            {
                MessageBox.Show("Mã khách hàng không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMaKH.Focus();
                return;
            }
            else
            {
                
                //kh.MaKhachHang = makh;
                kh.HoTen = hoten;
                kh.DiaChi = diachi;
                kh.SoDienThoai = sdt;
                db.KhachHangs.InsertOnSubmit(kh);
                db.SubmitChanges();
                LoadData();
                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string makh = txtMaKH.Text;
            DataBaseDataContext db = new DataBaseDataContext();
            KhachHang kh = db.KhachHangs.Where(p => p.MaKhachHang == makh).SingleOrDefault();
            if (kh == null)
            {
                MessageBox.Show("Mã khách hàng không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMaKH.Focus();
                return;
            }
            else
            {
                db.KhachHangs.DeleteOnSubmit(kh);
                db.SubmitChanges();
                LoadData();
                MessageBox.Show("Xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string timkiem = txtTim.Text;
            DataBaseDataContext db = new DataBaseDataContext();
            if(timkiem=="") LoadData();
            else
            {
                dgvKhachHang.DataSource = db.KhachHangs.Where(p => p.HoTen.Contains(timkiem) || p.MaKhachHang.Contains(timkiem)).ToList();
            }
                
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
    }
}
