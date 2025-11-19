using KhuyenMai;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhieuNhapHang
{
    public partial class frmPhieuNH : Form
    {
        public frmPhieuNH()
        {
            InitializeComponent();
        }

        private void frmPhieuNH_Load(object sender, EventArgs e)
        {
            loadData();
        }

        private void dgvPhieuNhap_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }
        private void hienthiDuLieuDong(int idrow)
        {
            DataBaseDataContext db = new DataBaseDataContext();
            string maPhieuNhap = dgvPhieuNhap.Rows[idrow].Cells[0].Value.ToString();
            var dsChiTiet = db.ChiTietThuNhaps.Where(p => p.MaPhieuNhap == maPhieuNhap).ToList();

            if (dsChiTiet.Count > 0)
            {
                var ct = dsChiTiet[0];

                txtMaPhieuNhap.Text = ct.MaPhieuNhap;
                txtMaSP.Text = ct.MaSanPham;
                txtDonGiaNhap.Text = ct.DonGiaNhap.ToString();
                txtSoLuong.Text = ct.SoLuongNhap.ToString();
                txtThanhTien.Text = ct.ThanhTien.ToString();

                var pn = ct.PhieuNhapHang;
                if (pn != null)
                {
                    dtpNgayNhap.Value = pn.NgayNhap ?? DateTime.Now;
                    txtMaNhanVien.Text = pn.MaNhanVien;
                    txtMaNhaCungCap.Text = pn.MaNhaCungCap;
                    txtTongTien.Text = pn.TongTienNhap.ToString("N0");
                }
            }
            else
            {
                MessageBox.Show("Phiếu nhập trống");
            }
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string maPhieu = txtTimKiem.Text.Trim();

            DataBaseDataContext db = new DataBaseDataContext();

            var pn = db.PhieuNhapHangs.SingleOrDefault(p => p.MaPhieuNhap == maPhieu);
            if (pn == null)
            {
                MessageBox.Show("Không tìm thấy phiếu nhập!");
                return;
            }

            txtMaPhieuNhap.Text = pn.MaPhieuNhap;
            dtpNgayNhap.Value = pn.NgayNhap ?? DateTime.Now;
            txtMaNhanVien.Text = pn.MaNhanVien;
            txtMaNhaCungCap.Text = pn.MaNhaCungCap;
            txtTongTien.Text = pn.TongTienNhap.ToString("N0");

            var danhSachSP = from ct in db.ChiTietThuNhaps
                             join sp in db.SanPhams on ct.MaSanPham equals sp.MaSanPham
                             where ct.MaPhieuNhap == maPhieu
                             select new
                             {
                                 ct.MaPhieuNhap,
                                 ct.MaSanPham,
                                 TenSanPham = sp.TenSanPham,
                                 ct.DonGiaNhap,
                                 ct.SoLuongNhap,
                                 ct.ThanhTien
                             };

            dgvPhieuNhap.DataSource = danhSachSP.ToList();

            MessageBox.Show("Đã tìm thấy phiếu nhập và hiển thị đầy đủ thông tin!");
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            string maPhieu = txtMaPhieuNhap.Text;
            string maNV = txtMaNhanVien.Text;
            string maNCC = txtMaNhaCungCap.Text;
            DateTime ngayNhap = dtpNgayNhap.Value;

            DataBaseDataContext db = new DataBaseDataContext();

            KhuyenMai.PhieuNhapHang pn = db.PhieuNhapHangs.SingleOrDefault(p => p.MaPhieuNhap == maPhieu);
            if (pn != null)
            {
                MessageBox.Show("Phiếu nhập đã tồn tại!");
                return;
            }

            KhuyenMai.PhieuNhapHang pMoi = new KhuyenMai.PhieuNhapHang();
            pMoi.MaPhieuNhap = maPhieu;
            pMoi.NgayNhap = ngayNhap;
            pMoi.MaNhanVien = maNV;
            pMoi.MaNhaCungCap = maNCC;
            pMoi.TongTienNhap = 0;

            db.PhieuNhapHangs.InsertOnSubmit(pMoi);
            db.SubmitChanges();

            MessageBox.Show("Thêm phiếu nhập thành công!");
            loadData();
        }

        private void btnXoaPhieuNhap_Click(object sender, EventArgs e)
        {
            string maPhieu = txtMaPhieuNhap.Text;

            DataBaseDataContext db = new DataBaseDataContext();

            KhuyenMai.PhieuNhapHang pn = db.PhieuNhapHangs.SingleOrDefault(p => p.MaPhieuNhap == maPhieu);
            if (pn == null)
            {
                MessageBox.Show("Không tìm thấy phiếu nhập!");
                return;
            }

            db.ChiTietThuNhaps.DeleteAllOnSubmit(pn.ChiTietThuNhaps);

            db.PhieuNhapHangs.DeleteOnSubmit(pn);
            db.SubmitChanges();

            MessageBox.Show("Xóa phiếu nhập thành công!");

            loadData();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string maPhieu = txtMaPhieuNhap.Text;
            string maNV = txtMaNhanVien.Text;
            string maNCC = txtMaNhaCungCap.Text;
            DateTime ngayNhap = dtpNgayNhap.Value;

            DataBaseDataContext db = new DataBaseDataContext();

            KhuyenMai.PhieuNhapHang pn = db.PhieuNhapHangs.SingleOrDefault(p => p.MaPhieuNhap == maPhieu);
            if (pn == null)
            {
                MessageBox.Show("Không tìm thấy phiếu nhập!");
                return;
            }

            pn.NgayNhap = ngayNhap;
            pn.MaNhanVien = maNV;
            pn.MaNhaCungCap = maNCC;

            db.SubmitChanges();
            MessageBox.Show("Sửa phiếu nhập thành công!");
            loadData();
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            string maPhieu = txtMaPhieuNhap.Text.Trim();
            frmPrinter frm = new frmPrinter(maPhieu);
            frm.Show();
        }
        private void btnThemSP_Click(object sender, EventArgs e)
        {
            string maPhieu = txtMaPhieuNhap.Text;
            string maSP = txtMaSP.Text;
            int donGia = int.Parse(txtDonGiaNhap.Text);
            int soLuong = int.Parse(txtSoLuong.Text);
            int thanhTien = donGia * soLuong;

            DataBaseDataContext db = new DataBaseDataContext();

            KhuyenMai.PhieuNhapHang pn = db.PhieuNhapHangs.SingleOrDefault(p => p.MaPhieuNhap == maPhieu);
            if (pn == null)
            {
                MessageBox.Show("Phiếu nhập chưa tồn tại!");
                return;
            }

            ChiTietThuNhap ct = db.ChiTietThuNhaps.SingleOrDefault(p => p.MaPhieuNhap == maPhieu && p.MaSanPham == maSP);
            if (ct != null)
            {
                MessageBox.Show("Sản phẩm đã có trong phiếu nhập!");
                return;
            }

            ChiTietThuNhap ctMoi = new ChiTietThuNhap();
            ctMoi.MaPhieuNhap = maPhieu;
            ctMoi.MaSanPham = maSP;
            ctMoi.DonGiaNhap = donGia;
            ctMoi.SoLuongNhap = soLuong;
            ctMoi.ThanhTien = thanhTien;

            db.ChiTietThuNhaps.InsertOnSubmit(ctMoi);

            pn.TongTienNhap += thanhTien;

            db.SubmitChanges();
            MessageBox.Show("Thêm sản phẩm thành công!");
            loadData();
        }

        private void btnXoaSP_Click(object sender, EventArgs e)
        {
            string maPhieu = txtMaPhieuNhap.Text;
            string maSP = txtMaSP.Text;

            DataBaseDataContext db = new DataBaseDataContext();

            ChiTietThuNhap ct = db.ChiTietThuNhaps.SingleOrDefault(p => p.MaPhieuNhap == maPhieu && p.MaSanPham == maSP);
            if (ct == null)
            {
                MessageBox.Show("Không tìm thấy sản phẩm để xóa!");
                return;
            }

            KhuyenMai.PhieuNhapHang pn = db.PhieuNhapHangs.Single(p => p.MaPhieuNhap == maPhieu);
            pn.TongTienNhap -= ct.ThanhTien;

            db.ChiTietThuNhaps.DeleteOnSubmit(ct);
            db.SubmitChanges();

            MessageBox.Show("Xóa sản phẩm thành công!");
            txtMaPhieuNhap.Text = "";
            txtMaSP.Text = "";
            txtDonGiaNhap.Text = "";
            txtSoLuong.Text = "";
            txtThanhTien.Text = "";
            loadData();
        }

        private void btnSuaSP_Click(object sender, EventArgs e)
        {
            string maPhieu = txtMaPhieuNhap.Text;
            string maSP = txtMaSP.Text;
            int donGia = int.Parse(txtDonGiaNhap.Text);
            int soLuong = int.Parse(txtSoLuong.Text);
            int thanhTienMoi = donGia * soLuong;

            DataBaseDataContext db = new DataBaseDataContext();

            ChiTietThuNhap ct = db.ChiTietThuNhaps.SingleOrDefault(p => p.MaPhieuNhap == maPhieu && p.MaSanPham == maSP);
            if (ct == null)
            {
                MessageBox.Show("Không tìm thấy sản phẩm trong phiếu nhập!");
                return;
            }

            int thanhTienCu = ct.ThanhTien;
            ct.DonGiaNhap = donGia;
            ct.SoLuongNhap = soLuong;
            ct.ThanhTien = thanhTienMoi;

            KhuyenMai.PhieuNhapHang pn = db.PhieuNhapHangs.Single(p => p.MaPhieuNhap == maPhieu);
            pn.TongTienNhap = pn.TongTienNhap - thanhTienCu + thanhTienMoi;

            db.SubmitChanges();
            MessageBox.Show("Sửa sản phẩm thành công!");
            loadData();
        }
        private void loadData()
        {
            DataBaseDataContext db = new DataBaseDataContext();
            var data = from ct in db.ChiTietThuNhaps
                       join sp in db.SanPhams on ct.MaSanPham equals sp.MaSanPham
                       select new
                       {
                           ct.MaPhieuNhap,
                           ct.MaSanPham,
                           TenSanPham = sp.TenSanPham,
                           ct.DonGiaNhap,
                           ct.SoLuongNhap,
                           ct.ThanhTien
                       };
            dgvPhieuNhap.DataSource = data.ToList();
        }

        private void dgvPhieuNhap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int idrow = e.RowIndex;
            if (idrow == -1) return;
            hienthiDuLieuDong(idrow);
        }
    }
}
