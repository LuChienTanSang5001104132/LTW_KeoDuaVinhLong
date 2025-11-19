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
    public partial class frmPhanQuyen : Form
    {
        public frmPhanQuyen()
        {
            InitializeComponent();
        }

        private void frmPhanQuyen_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        private void LoadData()
        {
            DataBaseDataContext db = new DataBaseDataContext();
            dgvPhanQuyen.DataSource = db.PhanQuyens.OrderBy(p => p.MaQuyen);
            if (db.PhanQuyens.ToList().Count > 0)
            {
                hienthiDuLieuDong(0);
            }
        }

        private void dgvPhanQuyen_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowid = e.RowIndex;
            if (rowid == -1) return;
            hienthiDuLieuDong(rowid);
        }
        private void hienthiDuLieuDong(int rowid)
        {
            DataBaseDataContext db = new DataBaseDataContext();
            string maquyen = dgvPhanQuyen.Rows[rowid].Cells[0].Value.ToString();
            // hien thi du lieu
            PhanQuyen pq = db.PhanQuyens.Where(p => p.MaQuyen == maquyen).SingleOrDefault();
            if (pq != null)
            {
                txtMaQuyen.Text = pq.MaQuyen;
                txtTenQuyen.Text = pq.TenQuyen;
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string maquyen = txtMaQuyen.Text;
            string tenquyen = txtTenQuyen.Text;
            DataBaseDataContext db = new DataBaseDataContext();
            PhanQuyen pq = db.PhanQuyens.Where(p => p.MaQuyen == maquyen).SingleOrDefault();
            if (pq != null)
            {
                MessageBox.Show("Mã quyền đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaQuyen.Focus();
                return;
            }

            else
            {
                pq=new PhanQuyen();
                pq.MaQuyen = maquyen;   
                pq.TenQuyen = tenquyen;
                db.PhanQuyens.InsertOnSubmit(pq);
                db.SubmitChanges();
                LoadData();
                MessageBox.Show("Thêm quyền thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string maquyen = txtMaQuyen.Text;
            string tenquyen = txtTenQuyen.Text;
            DataBaseDataContext db = new DataBaseDataContext();
            PhanQuyen pq = db.PhanQuyens.Where(p => p.MaQuyen == maquyen).SingleOrDefault();
            if (pq == null)
            {
                MessageBox.Show("Mã quyền không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaQuyen.Focus();
                return;
            }

            else
            {
                //pq = new PhanQuyen();
                //pq.MaQuyen = maquyen;
                pq.TenQuyen = tenquyen;
                db.PhanQuyens.InsertOnSubmit(pq);
                db.SubmitChanges();
                LoadData();
                MessageBox.Show("Thêm quyền thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maquyen = txtMaQuyen.Text;
            DataBaseDataContext db = new DataBaseDataContext();
            PhanQuyen pq = db.PhanQuyens.Where(p => p.MaQuyen == maquyen).SingleOrDefault();
            if (pq == null)
            {
                MessageBox.Show("Mã quyền không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaQuyen.Focus();
                return;
            }
            else
            {
                db.PhanQuyens.DeleteOnSubmit(pq);
                db.SubmitChanges();
                LoadData();
                MessageBox.Show("Xóa quyền thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string timkiem = txtTimKiem.Text;  
            DataBaseDataContext db = new DataBaseDataContext();
            if(timkiem=="") LoadData();
            else
            {
                dgvPhanQuyen.DataSource = db.PhanQuyens.Where(p => p.TenQuyen.Contains(timkiem) || p.MaQuyen.Contains(timkiem)).ToList();
            }
        }

        private void txtMaQuyen_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTenQuyen_TextChanged(object sender, EventArgs e)
        {

        }
    }   
}
