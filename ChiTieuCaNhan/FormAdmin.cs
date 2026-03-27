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
using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;

namespace ChiTieuCaNhan
{
    public partial class FormAdmin : Form
    {
        private List<SupportRequest> listRequests = new List<SupportRequest>();
        public FormAdmin()
        {
            InitializeComponent();

            displayUsername();

            timerCheckEmail.Interval = 60000; // 60 giây
            timerCheckEmail.Start();

            Task.Run(() => CheckGmailNotification());

            lblBadge.Parent = btnChuong;
            lblBadge.BackColor = Color.Transparent;
            lblBadge.Location = new Point(60, 0);
        }



        private async Task CheckGmailNotification()
        {
            try
            {
                using (var client = new ImapClient())
                {
                    // Kết nối & Đăng nhập (Thay bằng mail và mật khẩu app của bạn)
                    await client.ConnectAsync("imap.gmail.com", 993, true);
                    await client.AuthenticateAsync("nguyenchinhan.15102005@gmail.com", "nqsm wzuf kqrv jsla");

                    var inbox = client.Inbox;
                    await inbox.OpenAsync(FolderAccess.ReadOnly);

                    // Tìm thư chưa đọc có tiêu đề yêu cầu
                    var query = SearchQuery.NotSeen.And(SearchQuery.SubjectContains("Yêu cầu khôi phục tài khoản"));
                    var uids = await inbox.SearchAsync(query);

                    listRequests.Clear();
                    foreach (var uid in uids)
                    {
                        var message = await inbox.GetMessageAsync(uid);
                        listRequests.Add(new SupportRequest
                        {

                            Uid = uid, // Lưu ID vào đây
                            Sender = message.From.ToString(),
                            Subject = message.Subject,
                            Time = message.Date.LocalDateTime.ToString("HH:mm")
                        });
                    }

                    // Cập nhật giao diện an toàn từ luồng khác
                    this.Invoke(new Action(() => {
                        lblBadge.Text = listRequests.Count.ToString();
                        lblBadge.Visible = listRequests.Count > 0;
                        lstNoti.DataSource = null;
                        lstNoti.DataSource = listRequests;
                    }));

                    await client.DisconnectAsync(true);
                }
            }
            catch { /* Có thể ghi log lỗi kết nối tại đây */ }
        }

        private async void timerCheckEmail_Tick(object sender, EventArgs e)
        {

        }

        private void btnChuong_Click(object sender, EventArgs e)
        {
            pnlNotiList.Visible = !pnlNotiList.Visible;
            if (pnlNotiList.Visible) pnlNotiList.BringToFront();
        }
        public void displayUsername()
        {
            if (FormMain.CurrentUser != null)
            {
                string getUsername = FormMain.CurrentUser.Username;

                if (!string.IsNullOrEmpty(getUsername))
                {
                    // Viết hoa chữ cái đầu và gán vào Label
                    lblXinChao.Text = "Xin chào, " + getUsername.Substring(0, 1).ToUpper() + getUsername.Substring(1);
                }
            }
        }
        // Hàm dùng chung để chuyển đổi giữa các UserControl
        public void AddUserControl(UserControl uc)
        {
            uc.Dock = DockStyle.Fill; // Để UC tràn đầy panel
            panelMain.Controls.Clear(); // Xóa UC cũ đi
            panelMain.Controls.Add(uc); // Thêm UC mới vào
            uc.BringToFront();
        }

        // Sự kiện khi bấm nút "Quản lý Tài Khoản" trên Menu
        private void btnMenuQuanLyUser_Click(object sender, EventArgs e)
        {
            UC_QuanLyUser uc = new UC_QuanLyUser();
            AddUserControl(uc);
        }


        // Sự kiện khi bấm nút Đăng Xuất
        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            this.Close();
            FormMain login = new FormMain();
            login.Show();
        }

        // Load mặc định khi mở form thì hiện luôn trang Quản lý User
        private void FormAdmin_Load(object sender, EventArgs e)
        {

            btnTrangChu_Click(null, null);
        }

        private void label2_Click(object sender, EventArgs e)
        {
            if (FormThongBao.Show("Bạn chắc chắn muốn thoát?", FormThongBao.Type.Question) == DialogResult.Yes)
                Application.Exit();
        }

        private void uC_QuanLyUser1_Load(object sender, EventArgs e)
        {

        }

        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            AddUserControl(new UC_TrangChuAdmin());
        }
        private async void lstNoti_DoubleClick_1(object sender, EventArgs e)
        {
            if (lstNoti.SelectedItem is SupportRequest selected)
            {
                // 1. Mở trình duyệt để Admin xem nội dung (như cũ)
                string searchUrl = "https://mail.google.com/mail/u/0/#search/" + Uri.EscapeDataString(selected.Subject);
                Process.Start(new ProcessStartInfo(searchUrl) { UseShellExecute = true });

                // 2. Đánh dấu thư này là ĐÃ ĐỌC trên Gmail
                try
                {
                    using (var client = new ImapClient())
                    {
                        await client.ConnectAsync("imap.gmail.com", 993, true);
                        await client.AuthenticateAsync("nguyenchinhan.15102005@gmail.com", "nqsm wzuf kqrv jsla");

                        var inbox = client.Inbox;
                        // PHẢI MỞ VỚI QUYỀN ReadWrite ĐỂ SỬA ĐƯỢC TRẠNG THÁI
                        await inbox.OpenAsync(FolderAccess.ReadWrite);

                        // Thêm cờ "Seen" (Đã đọc) cho thư này
                        await inbox.AddFlagsAsync(selected.Uid, MessageFlags.Seen, true);

                        await client.DisconnectAsync(true);
                    }
                }
                catch { /* Xử lý lỗi nếu không có mạng */ }

                // 3. Xóa tạm thời khỏi ListBox ngay lập tức để Admin thấy hiệu quả luôn
                listRequests.Remove(selected);
                lstNoti.DataSource = null;
                lstNoti.DataSource = listRequests;
                lblBadge.Text = listRequests.Count.ToString();
                lblBadge.Visible = listRequests.Count > 0;

                pnlNotiList.Visible = false;
            }
        }

        private void lstNoti_DrawItem(object sender, DrawItemEventArgs e)
        {
            // Kiểm tra nếu danh sách rỗng thì thoát
            if (e.Index < 0) return;

            // Lấy đối tượng ListBox hiện tại
            ListBox lb = (ListBox)sender;

            // Lấy nội dung text của dòng hiện tại
            string text = lb.Items[e.Index].ToString();

            // --- 1. XỬ LÝ MÀU NỀN (BACKGROUND) ---
            // Nếu dòng này đang được chọn
            if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
            {
                // Vẽ nền màu xanh nhạt (hoặc màu theo theme của bạn)
                e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(50, 52, 71)), e.Bounds);
                // Lưu ý: Đổi màu trên cho hợp với nền đen của app bạn đang làm
            }
            else
            {
                // Vẽ nền mặc định (nền đen/trong suốt giống app của bạn)
                e.Graphics.FillRectangle(new SolidBrush(Color.Black), e.Bounds);
            }

            // --- 2. VẼ ICON/KÝ HIỆU (Trang trí) ---
            // Ví dụ vẽ một chấm tròn màu vàng hoặc xanh lá ở đầu dòng để giống "Thông báo mới"
            Brush iconBrush = Brushes.Gold; // Màu vàng
            e.Graphics.FillEllipse(iconBrush, e.Bounds.X + 10, e.Bounds.Y + 12, 10, 10);

            // --- 3. VẼ CHỮ (TEXT) ---
            // Chọn màu chữ và font
            Brush textBrush = Brushes.White; // Chữ trắng
            Font textFont = new Font("Segoe UI", 10, FontStyle.Regular);

            // Nếu đang chọn thì in đậm cho nổi
            if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
            {
                textFont = new Font("Segoe UI", 10, FontStyle.Bold);
            }

            // Vẽ chữ, cách lề trái 30px để né cái chấm tròn ra
            e.Graphics.DrawString(text, textFont, textBrush, e.Bounds.X + 30, e.Bounds.Y + 8);

            // Vẽ đường kẻ mờ ngăn cách các dòng (tuỳ chọn)
            e.Graphics.DrawLine(new Pen(Color.FromArgb(64, 64, 64)), e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);

            // Vẽ viền focus (nếu muốn bỏ viền nét đứt khi click thì xoá dòng này)
            // e.DrawFocusRectangle();
        }
    }
}
