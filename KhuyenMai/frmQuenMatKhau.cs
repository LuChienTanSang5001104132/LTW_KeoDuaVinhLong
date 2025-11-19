using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KhuyenMai // Đảm bảo namespace này đúng với project của bạn
{
    public partial class frmQuenMatKhau : Form
    {
        // 1. Khai báo DataContext MỘT LẦN, dùng chung cho cả Form
        DataBaseDataContext db;
        string usernameToReset;
        // 2. Biến để lưu trữ nhân viên đang được reset (để dùng chung)

        public frmQuenMatKhau()
        {
            InitializeComponent();

            // 3. Khởi tạo DataContext
            db = new DataBaseDataContext();

        }

        // 4. Hàm chạy khi Form được tải lên -> Ẩn các bước 2 & 3
        private void frmQuenMatKhau_Load(object sender, EventArgs e)
        {
            LoadComboBoxCauHoi();
            // Ẩn phần Câu hỏi (Bước 2)
            lblCauHoiBiMat.Visible = true;
            txtTraLoi.Visible = true;
            btnXacNhanTraLoi.Visible = true;

            // Ẩn phần Đổi mật khẩu (Bước 3)
            lblMatKhauMoi.Visible = true;
            txtMatKhauMoi.Visible = true;

            // *** SỬA LỖI TYPO TẠI ĐÂY ***
            // (Giả sử tên control của bạn là lblXacNhanMK và txtXacNhanMK)
            lblXacNhanMatKhau.Visible = true;
            txtXacNhanMatKhau.Visible = true;

            btnDoiMatKhau.Visible = true;
        }
        private void LoadComboBoxCauHoi()
        {
            // Dùng LINQ để lấy danh sách câu hỏi
            // (Dùng biến 'db' đã khai báo chung)
            var danhSachCauHoi = db.ThongTinBaoMats
                                   .OrderBy(t => t.MaCH)
                                   .ToList();

            // (Giả sử ComboBox của bạn tên là cbMaCauHoi)
            cbMaCauHoi.DataSource = danhSachCauHoi;
            cbMaCauHoi.DisplayMember = "MaCH"; // Hiển thị MaCH
            cbMaCauHoi.ValueMember = "MaCH";   // Giá trị cũng là MaCH
            cbMaCauHoi.SelectedItem = null;
            cbMaCauHoi.Text = "--Chọn mã--";
        }
        private void txtTraLoi_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblMatKhauMoi_Click(object sender, EventArgs e)
        {

        }

        private void cbMaCauHoi_SelectedIndexChanged(object sender, EventArgs e)
        {
            ThongTinBaoMat cauHoiDuocChon = cbMaCauHoi.SelectedItem as ThongTinBaoMat;

            if (cauHoiDuocChon != null)
            {
                // (Giả sử TextBox câu hỏi tên là txtCauHoi)
                txtCauHoi.Text = cauHoiDuocChon.CauHoi;
            }
            else
            {
                txtCauHoi.Text = "";
            }
        }

        private void txtTenDangNhap_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCauHoi_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMatKhauMoi_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtXacNhanMatKhau_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnXacNhanTraLoi_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(usernameToReset))
            {
                MessageBox.Show("Bạn phải nhấn 'Tìm tài khoản' trước!");
                return;
            }

            string cauTraLoi = txtTraLoi.Text;
            if (string.IsNullOrEmpty(cauTraLoi))
            {
                MessageBox.Show("Vui lòng nhập câu trả lời!");
                return;
            }
            bool dapAnTonTai = db.ThongTinBaoMats.Any(t => t.DapAn == cauTraLoi);

            if (!dapAnTonTai)
            {
                MessageBox.Show("Sai câu trả lời bí mật!");
                return;
            }

            // ĐÚNG CÂU TRẢ LỜI (vì nó tồn tại) -> Hiển thị Bước 3
            MessageBox.Show("Xác thực thành công! Vui lòng nhập mật khẩu mới.");
            lblMatKhauMoi.Visible = true;
            txtMatKhauMoi.Visible = true;
            lblXacNhanMatKhau.Visible = true;
            txtXacNhanMatKhau.Visible = true;
            btnDoiMatKhau.Visible = true;

            // Khóa Bước 2 lại
            txtTraLoi.Enabled = false;
            btnXacNhanTraLoi.Enabled = false;
        }

        private void btnTimTaiKhoan_Click_1(object sender, EventArgs e)
        {
            string username = txtTenDangNhap.Text;
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!");
                return;
            }

            // Dùng LINQ để KIỂM TRA TỒN TẠI user
            var userExists = db.NhanViens.Any(nv => nv.TenDangNhap == username);

            if (!userExists)
            {
                MessageBox.Show("Tên đăng nhập không tồn tại!");
                return;
            }

            // TÌM THẤY! -> Lưu tên lại và cho phép nhập câu trả lời
            usernameToReset = username; // Lưu tên user
            MessageBox.Show("Đã tìm thấy tài khoản. Vui lòng nhập câu trả lời bí mật bên dưới.");

            // Khóa Bước 1 lại
            txtTenDangNhap.Enabled = false;
            btnTimTaiKhoan.Enabled = false;
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            string matKhauMoi_plaintext = txtMatKhauMoi.Text;
            string xacNhanMK = txtXacNhanMatKhau.Text;

            // Kiểm tra mật khẩu
            if (string.IsNullOrEmpty(matKhauMoi_plaintext))
            {
                MessageBox.Show("Mật khẩu không được để trống!");
                return;
            }
            if (matKhauMoi_plaintext != xacNhanMK)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!");
                return;
            }
            MaHoa toolMaHoa = new MaHoa();
            string matKhauMoi_hashed = toolMaHoa.MaHoaMatKhau(matKhauMoi_plaintext);

            try
            {
                NhanVien userToUpdate = db.NhanViens.SingleOrDefault(nv => nv.TenDangNhap == usernameToReset);

                if (userToUpdate != null)
                {
                    userToUpdate.MatKhau = matKhauMoi_hashed;
                    db.SubmitChanges(); // Lưu vào CSDL

                    MessageBox.Show("Đổi mật khẩu thành công! Vui lòng đăng nhập lại.");
                    this.Close(); // Đóng form Quên Mật Khẩu
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật mật khẩu: " + ex.Message);
            }
        }

        private void frmQuenMatKhau_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    } 
}