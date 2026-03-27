using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ChiTieuCaNhan.Data;

namespace ChiTieuCaNhan
{
    public partial class FormQuenMatKhau : Form
    {
        private string serverOTP = ""; // Lưu mã OTP hệ thống tạo ra
        private string currentUsername = "";
        bool isWaitingForEmail = false;
        public FormQuenMatKhau()
        {
            InitializeComponent();
            // Ban đầu ẩn phần nhập OTP và Pass mới đi
            txbOTP.Enabled = false;
            txbPassMoi.Enabled = false;
            btnXacNhan.Enabled = false;
        }

        // 1. Nút Lấy Mã OTP
        private async void btnLayMa_Click(object sender, EventArgs e)
        {
            string username = txbUsername.Text.Trim();
            if (string.IsNullOrEmpty(username))
            {
                FormThongBao.Show("Vui lòng nhập tên đăng nhập", FormThongBao.Type.Warning);
                return;
            }

            // --- BƯỚC 1: HIỆN LOADING ---
            frmLoading loadingForm = new frmLoading();
            loadingForm.Show();
            this.Enabled = false; // Khóa Form Quên mật khẩu lại để tránh user bấm lung tung

            try
            {
                bool guiThanhCong = false;
                string userEmail = "";

                // --- BƯỚC 2: XỬ LÝ NẶNG (DATABASE + EMAIL) TRONG TASK.RUN ---
                await Task.Run(() =>
                {
                    using (var db = new MyDbContext())
                    {
                        var user = db.Users.FirstOrDefault(u => u.Username == username);

                        if (user != null && !string.IsNullOrEmpty(user.Email))
                        {
                            userEmail = user.Email;
                            // Tạo mã OTP
                            Random rand = new Random();
                            serverOTP = rand.Next(100000, 999999).ToString();
                            currentUsername = username;

                            // GỬI EMAIL (Việc này tốn thời gian nhất)
                            guiThanhCong = EmailHelper.SendOTP(userEmail, serverOTP);
                        }
                    }
                });

                // --- BƯỚC 3: ĐÓNG LOADING VÀ XỬ LÝ KẾT QUẢ ---
                loadingForm.Close();
                this.Activate();

                this.Enabled = true; // Mở khóa lại Form

                if (string.IsNullOrEmpty(userEmail))
                {
                    FormThongBao.Show("Tài khoản không tồn tại hoặc chưa liên kết Email!", FormThongBao.Type.Warning);
                    return;
                }

                if (guiThanhCong)
                {
                    string maskedEmail = userEmail.Substring(0, 3) + "***" + userEmail.Substring(userEmail.IndexOf("@"));
                    FormThongBao.Show($"Mã OTP đã gửi đến {maskedEmail}", FormThongBao.Type.Success);

                    txbOTP.Enabled = true;
                    txbPassMoi.Enabled = true;
                    btnXacNhan.Enabled = true;
                    btnLayMa.Enabled = false;
                }
                else
                {
                    FormThongBao.Show("Gửi mail thất bại. Vui lòng kiểm tra lại kết nối mạng!", FormThongBao.Type.Warning);
                }
            }
            catch (Exception ex)
            {
                if (loadingForm != null) loadingForm.Close();
                this.Enabled = true;
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
        // 2. Nút Xác Nhận Đổi Mật Khẩu
        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (txbOTP.Text != serverOTP)
            {
                FormThongBao.Show("Mã OTP không chính xác!", FormThongBao.Type.Warning);
                return;
            }

            if (txbPassMoi.Text.Length < 8)
            {
                FormThongBao.Show("Mật khẩu phải từ 8 ký tự!", FormThongBao.Type.Warning);
                return;
            }

            using (var db = new MyDbContext())
            {
                var user = db.Users.FirstOrDefault(u => u.Username == currentUsername);
                if (user != null)
                {
                    //// Mã hóa và lưu mật khẩu mới
                    //user.Password = SecurityHelper.HashPassword(txbPassMoi.Text);
                    //db.SaveChanges();

                    //FormThongBao.Show("Đổi mật khẩu thành công! Hãy đăng nhập lại.", FormThongBao.Type.Success);
                    //this.Close(); // Đóng form quên mật khẩu

                    // 1. Mã hóa mật khẩu mới để so sánh
                    string newPassHash = SecurityHelper.HashPassword(txbPassMoi.Text);

                    // 2. Kiểm tra nếu trùng với mật khẩu cũ (đã băm) trong DB
                    if (user.Password == newPassHash)
                    {
                        FormThongBao.Show("Mật khẩu mới không được trùng với mật khẩu cũ!", FormThongBao.Type.Warning);
                        return;
                    }

                    // 3. Nếu mọi thứ ổn, tiến hành cập nhật
                    user.Password = newPassHash;
                    db.SaveChanges();

                    FormThongBao.Show("Đổi mật khẩu thành công! Hãy đăng nhập lại.", FormThongBao.Type.Success);
                    this.Close(); // Đóng form quên mật khẩu
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void check_ShowSign_CheckedChanged(object sender, EventArgs e)
        {
            txbPassMoi.PasswordChar = check_ShowSign.Checked ? '\0' : '*';
        }

        private void lienheadmin_Click(object sender, EventArgs e)
        {
            string username = txbUsername.Text;
            string adminEmail = "nguyenchinhan.15102005@gmail.com";
            string subject = Uri.EscapeDataString("Yêu cầu khôi phục tài khoản - " + username);
            string body = Uri.EscapeDataString($"Chào Admin, tôi là {username}...");

            string url = $"https://mail.google.com/mail/?view=cm&fs=1&to={adminEmail}&su={subject}&body={body}";

            try
            {
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                isWaitingForEmail = true; // Đánh dấu bắt đầu đợi
            }
            catch { /*...*/ }
        }
         private void FormUser_Activated(object sender, EventArgs e)
        {
            // 1. Kiểm tra nếu đang trong trạng thái chờ xác nhận Email
            if (isWaitingForEmail)
            {
                // Tắt cờ ngay lập tức để không bị lặp lại thông báo
                isWaitingForEmail = false;

                // 2. Sử dụng FormThongBao của bạn để hỏi
                if (FormThongBao.Show("Bạn đã nhấn GỬI trên trang Gmail chưa?", FormThongBao.Type.Question) == DialogResult.Yes)
                {
                    // 3. Hiện thông báo thành công
                    FormThongBao.Show("Đã báo cho Admin xử lý!", FormThongBao.Type.Success);

                    // 4. LOGIC QUAY LẠI FORMMAIN
                    FormMain main = new FormMain();
                    main.Show();
                    this.Hide(); // Hoặc this.Close(); tùy vào cách bạn mở Form này
                }

            }




            //{


            //    string adminEmail = "nguyenchinhan.15102005@gmail.com"; //email thật 


            //    string subject = Uri.EscapeDataString("Yêu cầu khôi phục tài khoản");


            //    // Bạn có thể lấy luôn tên đăng nhập từ TextBox để điền vào template
            //    string username = txbUsername.Text;


            //    string body = Uri.EscapeDataString($"Chào Admin,\n\nTôi cần hỗ trợ khôi phục mật khẩu.\nTên đăng nhập: {username}\n\nMinh chứng xác thực tài khoản:\n\nCảm ơn!");

            //    // Link mở thẳng trang soạn thư của Gmail
            //    string url = $"https://mail.google.com/mail/?view=cm&fs=1&to={adminEmail}&su={subject}&body={body}";

            //    try
            //    {
            //        Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            //    }
            //    catch (Exception ex)
            //    {

            //        FormThongBao.Show("Không thể mở Email. Vui lòng gửi trực tiếp tới: " + adminEmail, FormThongBao.Type.Info);

            //    }
        }
        
    }
}