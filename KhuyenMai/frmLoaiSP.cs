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
    public partial class frmLoaiSP : Form
    {
        public frmLoaiSP()
        {
            InitializeComponent();
        }

        private void frmLoaiSP_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        private void LoadData()
        {
            DataBaseDataContext db = new DataBaseDataContext();
            dgvLoaiSP.DataSource = db.LoaiSanPhams.OrderBy(p => p.MaLoaiSP);
            if (db.LoaiSanPhams.ToList().Count > 0)
            {
                hienthiDuLieuDong(0);
            }
        }

        private void dgvLoaiSP_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowid = e.RowIndex;
            if (rowid == -1) return;
            hienthiDuLieuDong(rowid);
        }
        private void hienthiDuLieuDong(int rowid)
        {
            DataBaseDataContext db = new DataBaseDataContext();
            string malsp = dgvLoaiSP.Rows[rowid].Cells[0].Value.ToString();
            // hien thi du lieu
            LoaiSanPham lsp = db.LoaiSanPhams.Where(p => p.MaLoaiSP == malsp).SingleOrDefault();
            if (lsp != null)
            {
                txtMaLSP.Text = lsp.MaLoaiSP;
                txtTenLSP.Text = lsp.TenLoaiSP;
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string malsp = txtMaLSP.Text;
            string tenlsp = txtTenLSP.Text;
            DataBaseDataContext db = new DataBaseDataContext();
            LoaiSanPham lsp = db.LoaiSanPhams.Where(p => p.MaLoaiSP == malsp).SingleOrDefault();
            if (lsp != null)
            {
                MessageBox.Show("Mã loại sản phẩm đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaLSP.Focus();
                return;
            }
            else
            {
                lsp= new LoaiSanPham();
                lsp.MaLoaiSP = malsp;
                lsp.TenLoaiSP = tenlsp;
                db.LoaiSanPhams.InsertOnSubmit(lsp);
                db.SubmitChanges();
                LoadData();
                MessageBox.Show("Thêm loại sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string malsp = txtMaLSP.Text;
            string tenlsp = txtTenLSP.Text;
            DataBaseDataContext db = new DataBaseDataContext();
            LoaiSanPham lsp = db.LoaiSanPhams.Where(p => p.MaLoaiSP == malsp).SingleOrDefault();
            if (lsp == null)
            {
                MessageBox.Show("Mã loại sản phẩm không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaLSP.Focus();
                return;
            }
            else
            {
                lsp.TenLoaiSP = tenlsp;
                db.SubmitChanges();
                LoadData();
                MessageBox.Show("Cập nhật loại sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string malsp = txtMaLSP.Text;
            DataBaseDataContext db = new DataBaseDataContext();
            LoaiSanPham lsp = db.LoaiSanPhams.Where(p => p.MaLoaiSP == malsp).SingleOrDefault();
            if (lsp == null)
            {
                MessageBox.Show("Mã loại sản phẩm không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaLSP.Focus();
                return;
            }
            else
            {
                db.LoaiSanPhams.DeleteOnSubmit(lsp);
                db.SubmitChanges();
                LoadData();
                MessageBox.Show("Xóa loại sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string timkiem = txtTimKiem.Text;
            DataBaseDataContext db = new DataBaseDataContext();
            if (timkiem == "") LoadData();
            else
            {
                dgvLoaiSP.DataSource = db.LoaiSanPhams.Where(p => p.MaLoaiSP.Contains(timkiem) || p.TenLoaiSP.Contains(timkiem)).ToList();
            }
        }
    }
}
