using FromMain; // Giữ nguyên, vì bạn cần gọi Frommain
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
    public partial class frmLogin : Form
    {
        // 1. Khai báo DataContext MỘT LẦN, dùng chung cho cả Form
        DataBaseDataContext db;

        public frmLogin()
        {
            InitializeComponent();

            db = new DataBaseDataContext();
        }
        private void picHiddenPass_Click(object sender, EventArgs e)
        {
            if (txtPass.PasswordChar == '*')
            {
                txtPass.PasswordChar = '\0';
                picHiddenPass.Image = Properties.Resources.show; 
            }
            else
            {
                txtPass.PasswordChar = '*';
                picHiddenPass.Image = Properties.Resources.invisible;
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text;
            string password_plaintext = txtPass.Text; // Đây là "1234"

            // Kiểm tra nhập liệu
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password_plaintext))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin !!!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MaHoa toolMaHoa = new MaHoa();
            string password_hashed = toolMaHoa.MaHoaMatKhau(password_plaintext);

            try
            {
                var user = db.NhanViens.SingleOrDefault(nv =>
                    nv.TenDangNhap == username &&
                    nv.MatKhau == password_hashed 
                );

                if (user != null)
                {
                    string maQuyen = user.MaQuyen;
                    string tenNhanVien = user.HoTen;

                    MessageBox.Show("Đăng nhập thành công! Xin chào " + tenNhanVien, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Hide();

                    Frommain main = new Frommain(maQuyen);
                    main.ShowDialog();
                    this.Show();
                }
                else
                {
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không chính xác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtUser.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

            txtPass.PasswordChar = '*';
            picHiddenPass.Image = Properties.Resources.invisible;
        }

        private void btnQuenMatKhau_Click(object sender, EventArgs e)
        {
            frmQuenMatKhau formQuenMatKhau = new frmQuenMatKhau();
            formQuenMatKhau.Show();
            this.Hide();
        }
    }
}