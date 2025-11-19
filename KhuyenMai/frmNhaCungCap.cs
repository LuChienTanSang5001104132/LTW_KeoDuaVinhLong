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
    public partial class frmNhaCungCap : Form
    {
        public frmNhaCungCap()
        {
            InitializeComponent();
        }

        private void frmNhaCungCap_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        private void LoadData()
        {
            DataBaseDataContext db = new DataBaseDataContext();
            dgvNCC.DataSource = db.NhaCungCaps.OrderBy(p => p.MaNhaCungCap);
            if (db.NhaCungCaps.ToList().Count > 0)
            {
                hienthiDuLieuDong(0);
            }
        }
        private void dgvNCC_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowid = e.RowIndex;
            if (rowid == -1) return;
            hienthiDuLieuDong(rowid);
        }
        private void hienthiDuLieuDong(int rowid)
        {
            DataBaseDataContext db = new DataBaseDataContext();
            string mancc = dgvNCC.Rows[rowid].Cells[0].Value.ToString();
            // hien thi du lieu
            NhaCungCap ncc = db.NhaCungCaps.Where(p => p.MaNhaCungCap == mancc).SingleOrDefault();
            if (ncc != null)
            {
                txtMaNCC.Text = ncc.MaNhaCungCap;
                txtTenNCC.Text = ncc.TenNhaCungCap;
                txtSoDienThoai.Text = ncc.SoDienThoai;
                txtDiaChi.Text = ncc.DiaChi;
                txtEmail.Text = ncc.Email;
            }
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            string mancc = txtMaNCC.Text;
            DataBaseDataContext db = new DataBaseDataContext();
            NhaCungCap ncc = db.NhaCungCaps.Where(p => p.MaNhaCungCap == mancc).SingleOrDefault();
            if (ncc == null)
            {
                MessageBox.Show("Nhà cung cấp không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMaNCC.Focus();
                return;
            }
            else
            {
                db.NhaCungCaps.DeleteOnSubmit(ncc);
                db.SubmitChanges();
                LoadData();
                MessageBox.Show("Xóa nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            string mancc = txtMaNCC.Text;
            string tenncc = txtTenNCC.Text;
            string sodienthoai = txtSoDienThoai.Text;
            string diachi = txtDiaChi.Text;
            string email = txtEmail.Text;
            DataBaseDataContext db = new DataBaseDataContext();
            NhaCungCap ncc = db.NhaCungCaps.Where(p => p.MaNhaCungCap == mancc).SingleOrDefault();
            if (ncc == null)
            {
                MessageBox.Show("Nhà cung cấp không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMaNCC.Focus();
                return;
            }
            else
            {
                ncc.TenNhaCungCap = tenncc;
                ncc.SoDienThoai = sodienthoai;
                ncc.DiaChi = diachi;
                ncc.Email = email;
                db.SubmitChanges();
                LoadData();
                MessageBox.Show("Cập nhật nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            string mancc = txtMaNCC.Text;
            string tenncc = txtTenNCC.Text;
            string sodienthoai = txtSoDienThoai.Text;
            string diachi = txtDiaChi.Text;
            string email = txtEmail.Text;
            DataBaseDataContext db = new DataBaseDataContext();
            NhaCungCap ncc = db.NhaCungCaps.Where(p => p.MaNhaCungCap == mancc).SingleOrDefault();
            if (ncc != null)
            {
                MessageBox.Show("Mã nhà cung cấp đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMaNCC.Focus();
                return;
            }
            else
            {
                ncc = new NhaCungCap();
                ncc.MaNhaCungCap = mancc;
                ncc.TenNhaCungCap = tenncc;
                ncc.SoDienThoai = sodienthoai;
                ncc.DiaChi = diachi;
                ncc.Email = email;
                db.NhaCungCaps.InsertOnSubmit(ncc);
                db.SubmitChanges();
                LoadData();
                MessageBox.Show("Thêm nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dgvNCC_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                hienthiDuLieuDong(e.RowIndex);
            }
        }

        private void btnThoat_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
