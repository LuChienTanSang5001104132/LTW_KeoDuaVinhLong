using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KhuyenMai
{
    public partial class frmNhanViencs : Form
    {
        DataBaseDataContext db;
        private string _sortColumn = "MaNhanVien"; 
        private SortOrder _sortOrder = SortOrder.Ascending;
        public frmNhanViencs()
        {
            InitializeComponent();
            dgvNhanVien.AutoGenerateColumns = false; 
            db = new DataBaseDataContext();
        }

        private void NhanViencs_Load(object sender, EventArgs e)
        {
            cbMaNV.DataSource = db.NhanViens.OrderBy(p => p.MaNhanVien);
            cbMaNV.DisplayMember = "MaNhanVien";
            cbMaNV.ValueMember = "MaNhanVien";
            cbMaNV.SelectedIndex = -1;

            cbMaQuyen.DataSource = db.PhanQuyens.OrderBy(q => q.MaQuyen);
            cbMaQuyen.DisplayMember = "MaQuyen"; 
            cbMaQuyen.ValueMember = "MaQuyen";
            cbMaQuyen.SelectedIndex = -1;
            cbGioi.Items.Clear(); 
            cbGioi.Items.Add("Nam");
            cbGioi.Items.Add("Nữ");

            LoadDataGrid();
        }
        private void LoadDataGrid(string timkiem = null)
        {
            var query = db.NhanViens.AsQueryable();
            if (!string.IsNullOrEmpty(timkiem))
            {
                query = query.Where(p => p.HoTen.Contains(timkiem) || p.MaNhanVien.Contains(timkiem));
            }
            var queryWithSelect = query.Select(p => new {
                p.MaNhanVien,
                p.HoTen,
                p.SoDienThoai,
                p.DiaChi,
                p.TenDangNhap,
                p.MatKhau,
                p.MaQuyen,
                p.GioiTinh,
                p.NgaySinh
            });
            switch (_sortColumn)
            {
                case "HoTen":
                    queryWithSelect = (_sortOrder == SortOrder.Ascending) ? queryWithSelect.OrderBy(p => p.HoTen) : queryWithSelect.OrderByDescending(p => p.HoTen);
                    break;
                case "SoDienThoai":
                    queryWithSelect = (_sortOrder == SortOrder.Ascending) ? queryWithSelect.OrderBy(p => p.SoDienThoai) : queryWithSelect.OrderByDescending(p => p.SoDienThoai);
                    break;
                case "DiaChi":
                    queryWithSelect = (_sortOrder == SortOrder.Ascending) ? queryWithSelect.OrderBy(p => p.DiaChi) : queryWithSelect.OrderByDescending(p => p.DiaChi);
                    break;
                case "TenDangNhap":
                    queryWithSelect = (_sortOrder == SortOrder.Ascending) ? queryWithSelect.OrderBy(p => p.TenDangNhap) : queryWithSelect.OrderByDescending(p => p.TenDangNhap);
                    break;
                case "MatKhau":
                    queryWithSelect = (_sortOrder == SortOrder.Ascending) ? queryWithSelect.OrderBy(p => p.MatKhau) : queryWithSelect.OrderByDescending(p => p.MatKhau);
                    break;
                case "MaQuyen":
                    queryWithSelect = (_sortOrder == SortOrder.Ascending) ? queryWithSelect.OrderBy(p => p.MaQuyen) : queryWithSelect.OrderByDescending(p => p.MaQuyen);
                    break;
                case "MaNhanVien":
                default:
                    queryWithSelect = (_sortOrder == SortOrder.Ascending) ? queryWithSelect.OrderBy(p => p.MaNhanVien) : queryWithSelect.OrderByDescending(p => p.MaNhanVien);
                    break;
            }
            dgvNhanVien.DataSource = queryWithSelect.ToList();
            foreach (DataGridViewColumn col in dgvNhanVien.Columns) { col.HeaderCell.SortGlyphDirection = SortOrder.None; }
            dgvNhanVien.Columns[_sortColumn].HeaderCell.SortGlyphDirection = _sortOrder;
            if (dgvNhanVien.Rows.Count > 0)
            {
                dgvNhanVien_CellClick(dgvNhanVien, new DataGridViewCellEventArgs(0, 0));
            }
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];

            cbMaNV.SelectedValue = row.Cells["MaNhanVien"].Value;
            txtHoTen.Text = row.Cells["HoTen"].Value?.ToString();
            mtbSDT.Text = row.Cells["SoDienThoai"].Value?.ToString();
            txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString();
            txtTenDangNhap.Text = row.Cells["TenDangNhap"].Value?.ToString();
            txtMatKhau.Text = row.Cells["MatKhau"].Value?.ToString();
            cbMaQuyen.SelectedValue = row.Cells["MaQuyen"].Value;
            cbGioi.Text = row.Cells["GioiTinh"].Value?.ToString();
            dtpNgaySinh.Value = row.Cells["NgaySinh"].Value != null ? Convert.ToDateTime(row.Cells["NgaySinh"].Value) : DateTime.Now;
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            string MaNhanVien = cbMaNV.Text;

            if (string.IsNullOrEmpty(MaNhanVien) || cbMaQuyen.SelectedValue == null)
            {
                MessageBox.Show("Mã Nhân viên và Mã Quyền không được trống!");
                return;
            }
            string MaQuyen = cbMaQuyen.SelectedValue.ToString();

            if (string.IsNullOrEmpty(txtTenDangNhap.Text))
            {
                MessageBox.Show("Tên đăng nhập không được trống!");
                txtTenDangNhap.Focus();
                return;
            }

            if (string.IsNullOrEmpty(txtMatKhau.Text))
            {
                MessageBox.Show("Mật khẩu không được trống!");
                txtMatKhau.Focus();
                return;
            }

            NhanVien nv = db.NhanViens.Where(p => p.MaNhanVien == MaNhanVien).SingleOrDefault();
            if (nv != null)
            {
                MessageBox.Show("Mã nhân viên đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cbMaNV.Focus();
                return;
            }
            else
            {
                MaHoa boMaHoa = new MaHoa();

                string matKhauGoc = txtMatKhau.Text;
                string matKhauDaBam = boMaHoa.MaHoaMatKhau(matKhauGoc);
                nv = new NhanVien();
                nv.MaNhanVien = MaNhanVien;
                nv.HoTen = txtHoTen.Text;
                nv.SoDienThoai = mtbSDT.Text;
                nv.MaQuyen = MaQuyen;
                nv.GioiTinh = cbGioi.Text;
                nv.NgaySinh = dtpNgaySinh.Value;

                nv.MatKhau = matKhauDaBam; 

                nv.TenDangNhap = txtTenDangNhap.Text;
                nv.DiaChi = txtDiaChi.Text;

                db.NhanViens.InsertOnSubmit(nv);
                db.SubmitChanges();
                LoadDataGrid();
                MessageBox.Show("Thêm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string MaNhanVien = cbMaNV.Text;
            if (cbMaQuyen.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Mã Quyền!");
                return;
            }
            string MaQuyen = cbMaQuyen.SelectedValue.ToString();

            NhanVien nv = db.NhanViens.Where(p => p.MaNhanVien == MaNhanVien).SingleOrDefault();
            if (nv == null)
            {
                MessageBox.Show("Mã nhân viên chưa tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                nv.HoTen = txtHoTen.Text;
                nv.SoDienThoai = mtbSDT.Text;
                nv.MaQuyen = MaQuyen;
                nv.TenDangNhap = txtTenDangNhap.Text;
                nv.DiaChi = txtDiaChi.Text;
                nv.GioiTinh = cbGioi.Text;
                nv.NgaySinh = dtpNgaySinh.Value;

                if (!string.IsNullOrEmpty(txtMatKhau.Text))
                {
                    MaHoa boMaHoa = new MaHoa();

                    string matKhauMoiDaBam = boMaHoa.MaHoaMatKhau(txtMatKhau.Text);

                    nv.MatKhau = matKhauMoiDaBam;
                }
                db.SubmitChanges();
                LoadDataGrid();
                MessageBox.Show("Sửa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            string MaNhanVien = cbMaNV.Text;

            NhanVien nv = db.NhanViens.Where(p => p.MaNhanVien == MaNhanVien).SingleOrDefault();
            if (nv == null)
            {
                MessageBox.Show("Mã nhân viên chưa tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                DialogResult rs = MessageBox.Show("Bạn có chắc muốn xóa nhân viên " + nv.HoTen + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (rs == DialogResult.No)
                    return;

                db.NhanViens.DeleteOnSubmit(nv);
                db.SubmitChanges();
                LoadDataGrid();
                MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string timkiem = txtSearch.Text;

            if (string.IsNullOrEmpty(timkiem))
            {
                LoadDataGrid(); 
            }
            else
            {
                var query = db.NhanViens
                             .Where(p => p.HoTen.Contains(timkiem) || p.MaNhanVien.Contains(timkiem))
                             .Select(p => new { 
                                 p.MaNhanVien,
                                 p.HoTen,
                                 p.SoDienThoai,
                                 p.DiaChi,
                                 p.TenDangNhap,
                                 p.MatKhau,
                                 p.MaQuyen,
                                 p.GioiTinh,
                                 p.NgaySinh
                             })
                             .OrderBy(p => p.MaNhanVien);

                dgvNhanVien.DataSource = query.ToList();
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmNhanVien_Closing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show(
               "Bạn có chắc chắn muốn đóng không?",
               "Xác nhận đóng",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question
           );

            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            frmInNhanVien inNhanVien = new frmInNhanVien();
            inNhanVien.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e) { }

        private void dgvNhanVien_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string newSortColumn = dgvNhanVien.Columns[e.ColumnIndex].DataPropertyName;

            if (_sortColumn == newSortColumn)
            {
                _sortOrder = (_sortOrder == SortOrder.Ascending) ? SortOrder.Descending : SortOrder.Ascending;
            }
            else
            {
                _sortColumn = newSortColumn;
                _sortOrder = SortOrder.Ascending;
            }

            LoadDataGrid(txtSearch.Text);
        }

        private void txtMatKhau_TextChanged(object sender, EventArgs e)
        {

        }
    }
}