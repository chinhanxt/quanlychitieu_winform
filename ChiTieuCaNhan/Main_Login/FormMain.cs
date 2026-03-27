using System;
using System.Linq;
using System.Threading.Tasks; // Cần thêm cái này để dùng Task
using System.Windows.Forms;
using ChiTieuCaNhan.Data;
using ChiTieuCaNhan.Models;
using MaterialSkin.Controls;

namespace ChiTieuCaNhan
{
    public partial class FormMain : Form
    {
        public static User CurrentUser;

        public FormMain()
        {
            InitializeComponent();
            lblLoading.Visible = false;
        }

        // 1. Thêm từ khóa 'async' vào đây
        private async void btn_Login_Click(object sender, EventArgs e)
        {
            // Lấy dữ liệu từ TextBox TRƯỚC khi vào luồng phụ (Task.Run không được đụng vào TextBox)
            string usernameInput = txbUsername_login.Text.Trim();
            string passwordInput = txbPassword_login.Text.Trim();

            if (string.IsNullOrEmpty(usernameInput) || string.IsNullOrEmpty(passwordInput))
            {
                FormThongBao.Show("Vui lòng nhập đầy đủ thông tin", FormThongBao.Type.Warning);
                return;
            }
            if (passwordInput.Length < 8)
            {
                FormThongBao.Show("Mật khẩu phải từ 8 ký tự trở lên!", FormThongBao.Type.Warning);
                return;
            }

            // --- GIAI ĐOẠN 1: CHUẨN BỊ GIAO DIỆN ---
            this.Hide(); // Ẩn form đăng nhập hiện tại

            // Hiện form Loading có ảnh GIF
            frmLoading loadingForm = new frmLoading();
            loadingForm.Show();

            try
            {
                // Biến để hứng kết quả từ luồng phụ
                User userFound = null;

                // --- GIAI ĐOẠN 2: XỬ LÝ NẶNG (CHẠY NGẦM) ---
                // await Task.Run sẽ treo code ở đây đợi luồng phụ xử lý xong, nhưng giao diện (GIF) vẫn chạy mượt
                await Task.Run(() =>
                {
                    // GIẢ LẬP ĐỘ TRỄ 3 GIÂY ĐỂ BẠN KỊP NGẮM FORM LOADING (Sau này test xong thì xóa dòng này đi)
                    System.Threading.Thread.Sleep(2000);

                    using (var db = new MyDbContext())
                    {
                        // Hash pass và Query Database thực hiện ở luồng nền
                        string hashedPassword = SecurityHelper.HashPassword(passwordInput);

                        // Tìm user trong DB
                        userFound = db.Users.FirstOrDefault(u => u.Username == usernameInput && u.Password == hashedPassword);
                    }
                });

                // --- GIAI ĐOẠN 3: XỬ LÝ KẾT QUẢ (QUAY VỀ LUỒNG UI) ---
                // Sau khi await xong, code chạy tiếp ở đây là Luồng chính (UI Thread) nên mở Form thoải mái

                loadingForm.Close(); // Tắt form loading đi

                if (userFound != null)
                {
                    // Kiểm tra khóa
                    if (userFound.IsLocked)
                    {
                        this.Show(); // Hiện lại form đăng nhập để thông báo
                        FormThongBao.Show("Tài khoản của bạn đã bị khóa. Vui lòng liên hệ Admin!", FormThongBao.Type.Warning);
                        return;
                    }

                    // Đăng nhập thành công
                    CurrentUser = userFound;

                    if (userFound.Role == "Admin")
                    {
                        FormAdmin adminForm = new FormAdmin();
                        adminForm.Show();
                    }
                    else
                    {
                        Main main = new Main();
                        main.Show();
                    }

                    // Form đăng nhập (this) đã Hide ở trên rồi, nên không cần gọi lại lệnh Hide() nữa
                    // Nếu muốn đóng hẳn Login để giải phóng RAM thì dùng logic khác, nhưng Hide là OK.
                }
                else
                {
                    // Đăng nhập thất bại
                    this.Show(); // Hiện lại form đăng nhập
                    FormThongBao.Show("Tên đăng nhập hoặc Mật khẩu không đúng", FormThongBao.Type.Warning);
                }
            }
            catch (Exception ex)
            {
                // Có lỗi hệ thống
                loadingForm.Close(); // Nhớ tắt loading nếu có lỗi
                this.Show(); // Hiện lại form đăng nhập
                MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- Các code bên dưới giữ nguyên ---
        private void check_ShowLogin_CheckedChanged(object sender, EventArgs e)
        {
            txbPassword_login.PasswordChar = (check_ShowLogin.Checked) ? '\0' : '*';
        }

        private void btn_Signup_Click(object sender, EventArgs e)
        {
            Sign sign = new Sign();
            sign.Show();
            this.Hide();
        }

        private void close_Click(object sender, EventArgs e)
        {
            if (FormThongBao.Show("Bạn chắc chắn muốn thoát?", FormThongBao.Type.Question) == DialogResult.Yes)
                Application.Exit();
        }

        // Các event click rỗng khác...
        private void label4_Click(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click_1(object sender, EventArgs e) { }
        private void label4_Click_1(object sender, EventArgs e) { }
        private void txbPassword_sign_TextChanged(object sender, EventArgs e) { }
        private void txbUsername_sign_TextChanged(object sender, EventArgs e) { }

        private void lblQuenMatKhau_Click(object sender, EventArgs e)
        {
            FormQuenMatKhau formQMK = new FormQuenMatKhau();
            formQMK.ShowDialog();
        }
    }
}