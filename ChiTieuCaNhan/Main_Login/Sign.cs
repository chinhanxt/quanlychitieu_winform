using System;
using System.Linq; // Bắt buộc
using System.Windows.Forms;
using ChiTieuCaNhan.Data;
using ChiTieuCaNhan.Models;
// Không cần using System.Data.SqlClient nữa

namespace ChiTieuCaNhan
{
    public partial class Sign : Form
    {
        public Sign()
        {
            InitializeComponent();
        }

        // Bỏ hàm checkConnection vì EF tự quản lý kết nối

        private void btn_Sign_Click(object sender, EventArgs e)
        {
            // 1. Validate dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(txbUsername_sign.Text) ||
                string.IsNullOrWhiteSpace(txbPassword_sign.Text) ||
                string.IsNullOrWhiteSpace(txbPassword_sign2.Text))
            {
                //MessageBox.Show("Vui Lòng Nhập Đầy Đủ !!!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                FormThongBao.Show("Vui lòng nhập đầy đủ thông tin", FormThongBao.Type.Warning);
                return;
            }

            if (txbPassword_sign.Text.Length < 8)
            {
                //MessageBox.Show("Mật khẩu phải từ 8 kí tự trở lên", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                FormThongBao.Show("Mật khẩu phải từ 8 kí tự trở lên", FormThongBao.Type.Warning);
                return;
            }

            if (txbPassword_sign.Text != txbPassword_sign2.Text)
            {
                //MessageBox.Show("Mật khẩu không khớp", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                FormThongBao.Show("Mật khẩu không khớp", FormThongBao.Type.Warning);
                return;
            }

            // 2. Xử lý logic với Database
            try
            {
                using (var db = new MyDbContext())
                {
                    string usernameInput = txbUsername_sign.Text.Trim();

                    // Kiểm tra user đã tồn tại chưa bằng LINQ (Hàm Any trả về true/false)
                    bool isExist = db.Users.Any(u => u.Username == usernameInput);

                    if (isExist)
                    {
                        string tempUsern = usernameInput.Substring(0, 1).ToUpper() + usernameInput.Substring(1);
                        //MessageBox.Show(tempUsern + " Đã tồn tại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        FormThongBao.Show(tempUsern + " đã tồn tại!", FormThongBao.Type.Warning);
                    }
                    else
                    {
                        // Tạo đối tượng User mới
                        var newUser = new User
                        {
                            Username = usernameInput,
                            //Password = txbPassword_sign.Text.Trim(), // Lưu ý: Thực tế nên mã hóa password (MD5/BCrypt)

                            Password = SecurityHelper.HashPassword(txbPassword_sign.Text.Trim()),
                            // ------------------------------------------------------
                            DateCreate = DateTime.Now
                            // Không cần gán Id vì nó tự tăng
                        };

                        // Thêm vào DbSet và Lưu xuống DB
                        db.Users.Add(newUser);
                        db.SaveChanges(); // Lệnh này tương đương ExecuteNonQuery

                        //MessageBox.Show("Đăng kí thành công !!!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        FormThongBao.Show("Đăng kí thành công", FormThongBao.Type.Success);

                        // Chuyển về màn hình đăng nhập
                        FormMain login = new FormMain();
                        login.Show();
                        this.Hide();
                    }
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                FormThongBao.Show("Có lỗi xảy ra:" + ex.Message, FormThongBao.Type.Warning);

            }
        }

        // --- Các sự kiện giao diện khác ---

        private void btn_Login_Click(object sender, EventArgs e)
        {
            FormMain loginForm = new FormMain();
            loginForm.Show();
            this.Hide();
        }

        private void check_ShowSign_CheckedChanged(object sender, EventArgs e)
        {
            txbPassword_sign.PasswordChar = check_ShowSign.Checked ? '\0' : '*';
            txbPassword_sign2.PasswordChar = check_ShowSign.Checked ? '\0' : '*';
        }

        private void close_Click(object sender, EventArgs e)
        {
            if (FormThongBao.Show("Bạn chắc chắn muốn thoát?", FormThongBao.Type.Question) == DialogResult.Yes)
                Application.Exit();
        }

        // Các hàm rỗng giữ nguyên...
        private void txbPassword_login_TextChanged(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void txbUsername_login_TextChanged(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
    }
}