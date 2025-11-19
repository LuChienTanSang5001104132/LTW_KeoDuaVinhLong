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
    public partial class frmSanPham : Form
    {
        private string _sortColumn = "MaSanPham"; // Cột sort mặc định
        private SortOrder _sortOrder = SortOrder.Ascending; // Hướng sort mặc định
        public frmSanPham()
        {
            InitializeComponent();
            dgvSanPham.AutoGenerateColumns = false;
            
        }

        private void frmSanPham_Load(object sender, EventArgs e)
        {
            DataBaseDataContext db = new DataBaseDataContext();
            cbMaLoaiSP.DataSource = db.LoaiSanPhams.OrderBy(lsp => lsp.TenLoaiSP);
            cbMaLoaiSP.DisplayMember = "TenLoaiSP";
            cbMaLoaiSP.ValueMember = "MaLoaiSP";
            cbMaLoaiSP.SelectedItem = null;

            LoadData();
        }
        private void LoadData()
        {
            DataBaseDataContext db = new DataBaseDataContext();

            // Lấy dữ liệu (BỎ OrderBy gốc)
            var query = db.SanPhams
                          .Select(sp => new {
                              sp.MaSanPham,
                              sp.TenSanPham,
                              sp.DonGia,
                              sp.SoLuongTon,
                              sp.HanSuDung,
                              sp.MaLoaiSP,
                              TenLoaiSP = sp.LoaiSanPham.TenLoaiSP
                          }); // <-- Bỏ .OrderBy() ở đây

            // --- Thêm logic Sort động (100% LINQ) ---
            // (Đảm bảo tên case khớp 100% DataPropertyName)
            switch (_sortColumn)
            {
                case "TenSanPham":
                    query = (_sortOrder == SortOrder.Ascending) ? query.OrderBy(p => p.TenSanPham) : query.OrderByDescending(p => p.TenSanPham);
                    break;
                case "DonGia":
                    query = (_sortOrder == SortOrder.Ascending) ? query.OrderBy(p => p.DonGia) : query.OrderByDescending(p => p.DonGia);
                    break;
                case "SoLuongTon":
                    query = (_sortOrder == SortOrder.Ascending) ? query.OrderBy(p => p.SoLuongTon) : query.OrderByDescending(p => p.SoLuongTon);
                    break;
                case "HanSuDung":
                    query = (_sortOrder == SortOrder.Ascending) ? query.OrderBy(p => p.HanSuDung) : query.OrderByDescending(p => p.HanSuDung);
                    break;
                case "TenLoaiSP":
                    query = (_sortOrder == SortOrder.Ascending) ? query.OrderBy(p => p.TenLoaiSP) : query.OrderByDescending(p => p.TenLoaiSP);
                    break;
                case "MaSanPham": // Sort mặc định
                default:
                    query = (_sortOrder == SortOrder.Ascending) ? query.OrderBy(p => p.MaSanPham) : query.OrderByDescending(p => p.MaSanPham);
                    break;
            }
            // --- Hết logic Sort ---

            dgvSanPham.DataSource = query.ToList();

            // (Tùy chọn) Xóa các mũi tên sort cũ
            foreach (DataGridViewColumn col in dgvSanPham.Columns)
            {
                col.HeaderCell.SortGlyphDirection = SortOrder.None;
            }
            // (Tùy chọn) Hiển thị mũi tên sort trên cột hiện tại
            dgvSanPham.Columns[_sortColumn].HeaderCell.SortGlyphDirection = _sortOrder;


            if (dgvSanPham.Rows.Count > 0)
            {
                hienthiDuLieuDong(0); // Gọi hàm hiển thị
            }
        }
        private void hienthiDuLieuDong(int rowid)
        {
            DataBaseDataContext db = new DataBaseDataContext();
            string maSP = dgvSanPham.Rows[rowid].Cells["MaSanPham"].Value.ToString();
            SanPham sp = db.SanPhams.Where(p => p.MaSanPham == maSP).SingleOrDefault();
            if (sp != null)
            {
                txtMaSP.Text = sp.MaSanPham;
                txtTenSP.Text = sp.TenSanPham;
                txtDonGia.Text = sp.DonGia.ToString();
                txtSoLuong.Text = sp.SoLuongTon.ToString();
                if (sp.HanSuDung.HasValue)
                    dtpHanSuDung.Value = sp.HanSuDung.Value;
                cbMaLoaiSP.SelectedValue = sp.MaLoaiSP;
            }
        }
        private void dgvSanPham_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void txtMaSanPham_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMaSP_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDonGia_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtHanSuDung_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMaLoaiSP_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string maSP = txtMaSP.Text;

            DataBaseDataContext db = new DataBaseDataContext();

            // Kiểm tra khóa chính
            SanPham sp = db.SanPhams.SingleOrDefault(p => p.MaSanPham == maSP);
            if (sp != null)
            {
                MessageBox.Show("Mã sản phẩm đã tồn tại!");
                return;
            }

            try
            {
                SanPham newSP = new SanPham();
                newSP.MaSanPham = maSP;
                newSP.TenSanPham = txtTenSP.Text;
                newSP.DonGia = int.Parse(txtDonGia.Text);
                newSP.SoLuongTon = int.Parse(txtSoLuong.Text);
                newSP.HanSuDung = dtpHanSuDung.Value;
                newSP.MaLoaiSP = cbMaLoaiSP.SelectedValue.ToString();

                db.SanPhams.InsertOnSubmit(newSP);
                db.SubmitChanges();

                LoadData();
                MessageBox.Show("Thêm sản phẩm thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maSP = txtMaSP.Text;

            DataBaseDataContext db = new DataBaseDataContext();

            SanPham sp = db.SanPhams.SingleOrDefault(p => p.MaSanPham == maSP);
            if (sp == null)
            {
                MessageBox.Show("Mã sản phẩm không tồn tại!");
                return;
            }

            DialogResult rs = MessageBox.Show("Bạn có chắc muốn xóa " + sp.TenSanPham + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (rs == DialogResult.No)
                return;

            db.SanPhams.DeleteOnSubmit(sp);
            db.SubmitChanges();

            LoadData();
            MessageBox.Show("Xóa thành công!");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string maSP = txtMaSP.Text;

            DataBaseDataContext db = new DataBaseDataContext();

            SanPham sp = db.SanPhams.SingleOrDefault(p => p.MaSanPham == maSP);
            if (sp == null)
            {
                MessageBox.Show("Mã sản phẩm không tồn tại!");
                return;
            }

            try
            {
                // Cập nhật thuộc tính cho đối tượng 'sp'
                sp.TenSanPham = txtTenSP.Text;
                sp.DonGia = int.Parse(txtDonGia.Text);
                sp.SoLuongTon = int.Parse(txtSoLuong.Text);
                sp.HanSuDung = dtpHanSuDung.Value;
                sp.MaLoaiSP = cbMaLoaiSP.SelectedValue.ToString();

                // *** SỬA LỖI LOGIC: Không gọi InsertOnSubmit() ở đây ***
                // db.SanPhams.InsertOnSubmit(sp); // <-- LỖI TRONG CODE GỐC

                db.SubmitChanges(); // Chỉ cần SubmitChanges

                LoadData();
                MessageBox.Show("Sửa sản phẩm thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                hienthiDuLieuDong(e.RowIndex);
            }
        }

        private void dgvSanPham_ColumnHeaderMouseClick_1(object sender, DataGridViewCellMouseEventArgs e)
        {
            string newSortColumn = dgvSanPham.Columns[e.ColumnIndex].DataPropertyName;

            // Kiểm tra xem có nhấn lại cột cũ không
            if (_sortColumn == newSortColumn)
            {
                // Nếu có -> Đảo chiều sort
                _sortOrder = (_sortOrder == SortOrder.Ascending) ? SortOrder.Descending : SortOrder.Ascending;
            }
            else
            {
                // Nếu nhấn cột mới -> Sort tăng dần
                _sortColumn = newSortColumn;
                _sortOrder = SortOrder.Ascending;
            }

            // Tải lại dữ liệu với thiết lập sort mới
            LoadData();
        }
    }
}
