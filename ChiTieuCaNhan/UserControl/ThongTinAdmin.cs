using System;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using ChiTieuCaNhan.Data; // Namespace chứa MyDbContext

namespace ChiTieuCaNhan
{
    public partial class ThongTinAdmin : UserControl
    {
        private string serverOTP = "";
        public ThongTinAdmin()
        {
            InitializeComponent();
            LoadThongTin();
        }

        // Hàm này để Main gọi khi cần reload lại thông tin
        public void refreshData()
        {
            LoadThongTin();
            ClearInput();
        }

        // 1. Tải thông tin User hiện tại lên giao diện
        private void LoadThongTin()
        {
            if (FormMain.CurrentUser == null) return;

            lblUsername.Text = "Tài khoản: " + FormMain.CurrentUser.Username;
            lblNgayTao.Text = "Ngày tham gia: " + FormMain.CurrentUser.DateCreate.ToString("dd/MM/yyyy");

            // Kiểm tra trạng thái liên kết Email
            if (!string.IsNullOrEmpty(FormMain.CurrentUser.Email))
            {
                // 1. Hiển thị thông tin email
                txbEmail.Text = FormMain.CurrentUser.Email;
                btnLienKetEmail.Text = "Đã liên kết";

                // 2. Ẩn hoàn toàn ô nhập OTP và nút gửi mã
                txbOTP.Visible = false;
                btnGuiMaOTP.Visible = false;

                // 3. Có thể ẩn luôn label tiêu đề của OTP (nếu bạn có dùng lblOTP)
                // lblOTP.Visible = false; 

                // Khóa luôn ô nhập email nếu không muốn cho sửa
                txbEmail.ReadOnly = true;
            }
            else
            {
                // Nếu chưa liên kết thì phải hiện lại (phòng trường hợp form được load lại)
                txbEmail.Text = "";
                btnLienKetEmail.Text = "Liên kết ngay";
                txbOTP.Visible = true;
                btnGuiMaOTP.Visible = true;
                txbEmail.ReadOnly = false;
            }
        }
        private void btnLienKetEmail_Click(object sender, EventArgs e)
        {
         
            string email = txbEmail.Text.Trim();
            string userOTP = txbOTP.Text.Trim();

            // 1. Kiểm tra OTP
            if (string.IsNullOrEmpty(serverOTP) || userOTP != serverOTP)
            {
                FormThongBao.Show("Mã OTP không chính xác!", FormThongBao.Type.Warning);
                return;
            }

            try
            {
                using (var db = new MyDbContext())
                {
                    var user = db.Users.Find(FormMain.CurrentUser.Id);
                    if (user != null)
                    {
                        user.Email = email;
                        db.SaveChanges();

                        // Cập nhật biến toàn cục để các form khác nhận được email mới
                        FormMain.CurrentUser.Email = email;

                        FormThongBao.Show("Liên kết Email thành công!", FormThongBao.Type.Success);
                        LoadThongTin();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu: " + ex.Message);
            }
        }


        private void btnLuuThayDoi_Click(object sender, EventArgs e)
        {
            // Kiểm tra đầu vào
            if (string.IsNullOrEmpty(txbMatKhauCu.Text) ||
                string.IsNullOrEmpty(txbMatKhauMoi.Text) ||
                string.IsNullOrEmpty(txbNhapLai.Text))
            {
                //MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                FormThongBao.Show("Vui lòng nhập đầy đủ thông tin", FormThongBao.Type.Info);
                return;
            }

            if (txbMatKhauMoi.Text != txbNhapLai.Text)
            {
                //MessageBox.Show("Mật khẩu mới không khớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                FormThongBao.Show("Mật khẩu không khớp", FormThongBao.Type.Warning);
                return;
            }

            if (txbMatKhauMoi.Text.Length < 8)
            {
                //MessageBox.Show("Mật khẩu mới phải từ 8 ký tự trở lên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                FormThongBao.Show("Mật khẩu phải từ 8 kí tự trở lên", FormThongBao.Type.Warning);
                return;
            }

            try
            {
                using (var db = new MyDbContext())
                {
                    // Lấy user mới nhất từ DB để đảm bảo chính xác
                    var userInDb = db.Users.Find(FormMain.CurrentUser.Id);

                    if (userInDb == null) return;

                    string oldPassHash = SecurityHelper.HashPassword(txbMatKhauCu.Text);

                    // Kiểm tra mật khẩu cũ
                    // Lưu ý: Nếu bạn có mã hóa mật khẩu thì đoạn này phải mã hóa txbMatKhauCu rồi mới so sánh
                    if (userInDb.Password != oldPassHash)
                    {
                        //MessageBox.Show("Mật khẩu cũ không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        FormThongBao.Show("Mật khẩu cũ không đúng", FormThongBao.Type.Warning);
                        return;
                    }

                    string newPassHash = SecurityHelper.HashPassword(txbMatKhauMoi.Text);

                    // Cập nhật vào DB
                    userInDb.Password = newPassHash;
                    db.SaveChanges(); // Lưu xuống SQL

                    // Cập nhật lại biến toàn cục (Lưu hash mới vào session hiện tại)
                    FormMain.CurrentUser.Password = newPassHash;

                    FormThongBao.Show("Đổi mật khẩu thành công", FormThongBao.Type.Success);

                    ClearInput();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            char passwordChar = chkHienMatKhau.Checked ? '\0' : '*';

            txbMatKhauCu.PasswordChar = passwordChar;
            txbMatKhauMoi.PasswordChar = passwordChar;
            txbNhapLai.PasswordChar = passwordChar;
        }
        private void ClearInput()
        {
            txbMatKhauCu.Text = "";
            txbMatKhauMoi.Text = "";
            txbNhapLai.Text = "";
        }

        private async void btnGuiMaOTP_Click(object sender, EventArgs e)
        {
            string email = txbEmail.Text.Trim();

            // 1. Kiểm tra định dạng Email
            if (!System.Text.RegularExpressions.Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                FormThongBao.Show("Email không hợp lệ!", FormThongBao.Type.Warning);
                return;
            }

            // 2. Hiện Loading
            frmLoading loadingForm = new frmLoading();
            loadingForm.Show();
            this.Enabled = false;

            try
            {
                bool guiThanhCong = false;
                bool emailDaTonTai = false;

                await Task.Run(() =>
                {
                    using (var db = new MyDbContext())
                    {
                        // Kiểm tra xem email này đã có ai khác dùng chưa
                        emailDaTonTai = db.Users.Any(u => u.Email == email && u.Id != FormMain.CurrentUser.Id);

                        if (!emailDaTonTai)
                        {
                            // Tạo mã OTP
                            Random rand = new Random();
                            serverOTP = rand.Next(100000, 999999).ToString();

                            // Gửi Email qua Helper bạn đã có
                            guiThanhCong = EmailHelper.SendOTP(email, serverOTP);
                        }
                    }
                });

                loadingForm.Close();
                this.Enabled = true;

                if (emailDaTonTai)
                {
                    FormThongBao.Show("Email này đã được sử dụng bởi tài khoản khác!", FormThongBao.Type.Warning);
                    return;
                }

                if (guiThanhCong)
                {
                    FormThongBao.Show("Mã xác thực đã được gửi đến Email!", FormThongBao.Type.Success);

                    // Hiện/Mở khóa ô nhập OTP và nút xác nhận liên kết
                    txbOTP.Enabled = true;
                    btnLienKetEmail.Enabled = true;
                    txbOTP.Focus();
                }
                else
                {
                    FormThongBao.Show("Gửi mail thất bại. Vui lòng thử lại!", FormThongBao.Type.Warning);
                }
            }
            catch (Exception ex)
            {
                if (loadingForm != null) loadingForm.Close();
                this.Enabled = true;
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
    
}
