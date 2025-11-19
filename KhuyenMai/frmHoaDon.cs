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
    public partial class frmHoaDon : Form
    {
        public frmHoaDon()
        {
            InitializeComponent();
            dgvHoaDon.AutoGenerateColumns = false;
        }
        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            loadDuLieu();
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            string maHD = txtMaHoaDon.Text.Trim();
            string maNV = txtMaNV.Text.Trim();
            string maKH = txtMaKhachHang.Text.Trim();
            DateTime ngayLap = dtpNgayBan.Value;

            if (string.IsNullOrEmpty(maHD))
            {
                MessageBox.Show("Vui lòng nhập Mã hóa đơn!");
                return;
            }

            DataBaseDataContext db = new DataBaseDataContext();

            // Kiểm tra trùng mã
            HoaDon hd = db.HoaDons.SingleOrDefault(h => h.MaHoaDon == maHD);
            if (hd != null)
            {
                MessageBox.Show("Hóa đơn đã tồn tại!");
                return;
            }
            KiemTraVaThemKhachHangMoi();
            HoaDon hdMoi = new HoaDon
            {
                MaHoaDon = maHD,
                NgayLap = ngayLap,
                MaNhanVien = maNV,
                MaKhachHang = maKH,
                TongThanhToan = 0,
                ThanhToan = "Chưa thanh toán"
            };

            db.HoaDons.InsertOnSubmit(hdMoi);
            db.SubmitChanges();

            MessageBox.Show("Thêm hóa đơn thành công!");

            loadDuLieu();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maHD = txtMaHoaDon.Text.Trim();
            if (string.IsNullOrEmpty(maHD))
            {
                MessageBox.Show("Vui lòng chọn mã hóa đơn để xóa!");
                return;
            }

            DataBaseDataContext db = new DataBaseDataContext();
            var hd = db.HoaDons.SingleOrDefault(h => h.MaHoaDon == maHD);
            if (hd == null)
            {
                MessageBox.Show("Không tìm thấy hóa đơn!");
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa hóa đơn '{maHD}' và toàn bộ chi tiết?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
            {
                return;
            }

            db.ChiTietHoaDons.DeleteAllOnSubmit(hd.ChiTietHoaDons);
            db.HoaDons.DeleteOnSubmit(hd);
            db.SubmitChanges();

            MessageBox.Show("Xóa hóa đơn thành công!");
            loadDuLieu();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string maHD = txtMaHoaDon.Text.Trim();
            if (string.IsNullOrEmpty(maHD))
            {
                MessageBox.Show("Vui lòng chọn mã hóa đơn để sửa!");
                return;
            }

            DataBaseDataContext db = new DataBaseDataContext();
            var hd = db.HoaDons.SingleOrDefault(h => h.MaHoaDon == maHD);
            if (hd == null)
            {
                MessageBox.Show("Không tìm thấy hóa đơn!");
                return;
            }

            hd.NgayLap = dtpNgayBan.Value;
            hd.MaNhanVien = txtMaNV.Text;
            hd.MaKhachHang = txtMaKhachHang.Text;

            db.SubmitChanges();
            MessageBox.Show("Sửa thông tin hóa đơn thành công!");
        }

        private void btnThemSP_Click(object sender, EventArgs e)
        {
            string maHD = txtMaHoaDon.Text;
            string maSP = txtMaSP.Text;

            if (string.IsNullOrEmpty(maHD) || string.IsNullOrEmpty(maSP))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã hóa đơn và Mã sản phẩm!");
                return;
            }

            if (!int.TryParse(txtDonGia.Text, out int donGia) ||
                !int.TryParse(txtSoLuong.Text, out int soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Đơn giá hoặc số lượng không hợp lệ!");
                return;
            }

            int thanhTien = donGia * soLuong;

            DataBaseDataContext db = new DataBaseDataContext();
            var hd = db.HoaDons.SingleOrDefault(h => h.MaHoaDon == maHD);
            if (hd == null)
            {
                MessageBox.Show("Hóa đơn chưa tồn tại!");
                return;
            }

            var ct = db.ChiTietHoaDons.SingleOrDefault(p => p.MaHoaDon == maHD && p.MaSanPham == maSP);
            if (ct != null)
            {
                MessageBox.Show("Sản phẩm đã có trong hóa đơn!");
                return;
            }

            ChiTietHoaDon ctMoi = new ChiTietHoaDon
            {
                MaHoaDon = maHD,
                MaSanPham = maSP,
                DonGiaBan = donGia,
                SoLuong = soLuong,
                ThanhTien = thanhTien
            };

            db.ChiTietHoaDons.InsertOnSubmit(ctMoi);
            hd.TongThanhToan += thanhTien;
            db.SubmitChanges();

            MessageBox.Show("Thêm sản phẩm thành công!");
            loadDuLieu();
        }

        private void btnXoaSP_Click(object sender, EventArgs e)
        {
            string maHD = txtMaHoaDon.Text;
            string maSP = txtMaSP.Text;

            DataBaseDataContext db = new DataBaseDataContext();

            var ct = db.ChiTietHoaDons.SingleOrDefault(p => p.MaHoaDon == maHD && p.MaSanPham == maSP);
            if (ct == null)
            {
                MessageBox.Show("Không tìm thấy sản phẩm để xóa!");
                return;
            }

            var hd = db.HoaDons.Single(h => h.MaHoaDon == maHD);
            hd.TongThanhToan -= ct.ThanhTien;

            db.ChiTietHoaDons.DeleteOnSubmit(ct);
            db.SubmitChanges();

            MessageBox.Show("Xóa sản phẩm thành công!");
            txtDonGia.Text = "";
            txtSoLuong.Text = "";
            txtThanhTien.Text = "";
            loadDuLieu();
        }

        private void btnSuaSP_Click(object sender, EventArgs e)
        {
            string maHD = txtMaHoaDon.Text;
            string maSP = txtMaSP.Text;
            int donGia = int.Parse(txtDonGia.Text);
            int soLuong = int.Parse(txtSoLuong.Text);
            int thanhTienMoi = donGia * soLuong;

            DataBaseDataContext db = new DataBaseDataContext();

            var ct = db.ChiTietHoaDons.SingleOrDefault(p => p.MaHoaDon == maHD && p.MaSanPham == maSP);
            if (ct == null)
            {
                MessageBox.Show("Không tìm thấy sản phẩm trong hóa đơn!");
                return;
            }

            int thanhTienCu = ct.ThanhTien;
            ct.DonGiaBan = donGia;
            ct.SoLuong = soLuong;
            ct.ThanhTien = thanhTienMoi;

            var hd = db.HoaDons.Single(h => h.MaHoaDon == maHD);
            hd.TongThanhToan = hd.TongThanhToan - thanhTienCu + thanhTienMoi;

            db.SubmitChanges();
            MessageBox.Show("Sửa sản phẩm thành công!");
            loadDuLieu();
        }
        private void btnTim_Click(object sender, EventArgs e)
        {
            string maHD = txtTimKiem.Text.Trim();
            if (string.IsNullOrEmpty(maHD))
            {
                MessageBox.Show("Vui lòng nhập mã hóa đơn cần tìm!");
                return;
            }

            DataBaseDataContext db = new DataBaseDataContext();
            var hd = db.HoaDons.SingleOrDefault(h => h.MaHoaDon == maHD);
            if (hd == null)
            {
                MessageBox.Show("Không tìm thấy hóa đơn!");
                return;
            }

            txtMaHoaDon.Text = hd.MaHoaDon;
            dtpNgayBan.Value = hd.NgayLap ?? DateTime.Now;
            txtMaNV.Text = hd.MaNhanVien;
            txtMaKhachHang.Text = hd.MaKhachHang;
            txtTongThanhToan.Text = hd.TongThanhToan.ToString("N0");
            var danhSachSP = from ct in db.ChiTietHoaDons
                             join sp in db.SanPhams on ct.MaSanPham equals sp.MaSanPham
                             where ct.MaHoaDon == maHD
                             select new
                             {
                                 ct.MaHoaDon,
                                 ct.MaSanPham,
                                 TenSanPham = sp.TenSanPham,
                                 ct.DonGiaBan,
                                 ct.SoLuong,
                                 ct.ThanhTien
                             };

            dgvHoaDon.DataSource = danhSachSP.ToList();

            MessageBox.Show("Đã tìm thấy hóa đơn và hiển thị đầy đủ thông tin!");
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            string maHD = txtMaHoaDon.Text.Trim();
            if (string.IsNullOrEmpty(maHD))
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn để in!");
                return;
            }
            frmInHoaDon frmHD = new frmInHoaDon(maHD);
            frmHD.Show();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dtpNgayBan_ValueChanged(object sender, EventArgs e) { }
        private void dgvHoaDon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
        private void hienthiDuLieuDong(int idrow)
        {
            DataBaseDataContext db = new DataBaseDataContext();

            string maHoaDon = dgvHoaDon.Rows[idrow].Cells["MaHoaDon"].Value.ToString();
            var dsChiTiet = db.ChiTietHoaDons.Where(p => p.MaHoaDon == maHoaDon).ToList();

            if (dsChiTiet.Count > 0)
            {
                var ct = dsChiTiet[0];

                txtMaHoaDon.Text = ct.MaHoaDon;
                txtMaSP.Text = ct.MaSanPham;
                txtDonGia.Text = ct.DonGiaBan.ToString();
                txtSoLuong.Text = ct.SoLuong.ToString();
                txtThanhTien.Text = ct.ThanhTien.ToString("N0");

                var hd = ct.HoaDon;
                if (hd != null)
                {
                    dtpNgayBan.Value = hd.NgayLap ?? DateTime.Now;
                    txtMaNV.Text = hd.MaNhanVien;
                    txtMaKhachHang.Text = hd.MaKhachHang;
                    txtTongThanhToan.Text = hd.TongThanhToan.ToString("N0");
                }
            }
            else
            {
                MessageBox.Show("Hóa đơn trống");
            }
        }
        private void loadDuLieu()
        {
            DataBaseDataContext db = new DataBaseDataContext();

            var data = from ct in db.ChiTietHoaDons
                       join sp in db.SanPhams on ct.MaSanPham equals sp.MaSanPham
                       select new
                       {
                           ct.MaHoaDon,
                           ct.MaSanPham,
                           TenSanPham = sp.TenSanPham,
                           ct.DonGiaBan,
                           ct.SoLuong,
                           ct.ThanhTien
                       };

            dgvHoaDon.DataSource = data.ToList();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e) { }

        private void txtDonGia_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMaSP_TextChanged(object sender, EventArgs e)
        {
            string maSP = txtMaSP.Text.Trim();
            if (string.IsNullOrEmpty(maSP)) return;

            DataBaseDataContext db = new DataBaseDataContext();
            var sp = db.SanPhams.SingleOrDefault(s => s.MaSanPham == maSP);
            if (sp != null)
            {
                txtTenSanPham.Text = sp.TenSanPham;
                txtDonGia.Text = sp.DonGia.ToString();
            }
            else
            {
                txtTenSanPham.Text = "";
                txtDonGia.Text = "";
            }
        }

        private void txtSoLuong_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(txtDonGia.Text, out int donGia) &&
        int.TryParse(txtSoLuong.Text, out int soLuong))
            {
                int thanhTien = donGia * soLuong;
                txtThanhTien.Text = thanhTien.ToString("N0");
            }
            else
            {
                txtThanhTien.Text = "";
            }
        }

        private void txtMaNV_TextChanged(object sender, EventArgs e)
        {
            string maNV = txtMaNV.Text.Trim();
            if (string.IsNullOrEmpty(maNV)) return;

            DataBaseDataContext db = new DataBaseDataContext();
            var nv = db.NhanViens.SingleOrDefault(n => n.MaNhanVien == maNV);
            txtTenNV.Text = nv != null ? nv.HoTen : "";
        }

        private void txtMaKhachHang_TextChanged(object sender, EventArgs e)
        {
            string maKH = txtMaKhachHang.Text.Trim();
            if (string.IsNullOrEmpty(maKH)) return;

            DataBaseDataContext db = new DataBaseDataContext();
            var kh = db.KhachHangs.SingleOrDefault(k => k.MaKhachHang == maKH);

            if (kh != null)
            {
                txtTenKhachHang.Text = kh.HoTen;
                txtDiaChi.Text = kh.DiaChi;
                mktSDT.Text = kh.SoDienThoai;
            }
            else
            {
                txtTenKhachHang.Text = "";
                txtDiaChi.Text = "";
                mktSDT.Text = "";

            }
        }
        private void KiemTraVaThemKhachHangMoi()
        {
            string maKH = txtMaKhachHang.Text.Trim();
            if (string.IsNullOrEmpty(maKH)) return;

            DataBaseDataContext db = new DataBaseDataContext();
            var kh = db.KhachHangs.SingleOrDefault(k => k.MaKhachHang == maKH);
            if (kh == null)
            {
                KhachHang khMoi = new KhachHang
                {
                    MaKhachHang = maKH,
                    HoTen = txtTenKhachHang.Text.Trim(),
                    DiaChi = txtDiaChi.Text.Trim(),
                    SoDienThoai = mktSDT.Text.Trim()
                };

                db.KhachHangs.InsertOnSubmit(khMoi);
                db.SubmitChanges();
                MessageBox.Show("Đã thêm khách hàng mới vào hệ thống!");
            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            frmInHoaDon inNV= new frmInHoaDon(txtMaHoaDon.Text.Trim());
            inNV.Show();
        }

        private void dgvHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int idrow = e.RowIndex;
            if (idrow == -1) return;
            hienthiDuLieuDong(idrow);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}