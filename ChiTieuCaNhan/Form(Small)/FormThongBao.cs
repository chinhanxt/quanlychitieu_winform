using System;
using System.Drawing;
using System.Windows.Forms;
using ChiTieuCaNhan.Properties; // Để dùng được Resources ảnh

namespace ChiTieuCaNhan
{
    public partial class FormThongBao : Form
    {
        // 1. Định nghĩa 4 loại thông báo bạn cần
        public enum Type { Success, Warning, Error, Question, Info }

        public FormThongBao(string message, Type type)
        {
            InitializeComponent();
            

            SetupButtonEffect(btn1);
            SetupButtonEffect(btn2);

            // Setup giao diện cơ bản
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            lblMessage.Text = message; // vướn cái panel k biết fix nên đặt tên kiểu này:))

            //label2 = lblMessage chữ ở giữa, Trên là lblTitle= tiêu đèe

            // Xử lý Icon và Màu sắc theo Loại
            switch (type)
            {
                case Type.Success: // THÀNH CÔNG (Xanh lá) - Dùng ảnh checked
                    //SetupGiaoDien(Resources.checked_icon, Color.SeaGreen, "Thành Công");
                    SetupGiaoDien(Resources.checked_icon, "Thành Công");
                    SetupNutBam(false); // 1 nút OK
                    break;

                case Type.Warning: // CẢNH BÁO (Vàng cam) - Dùng ảnh warning
                    //SetupGiaoDien(Resources.warning, Color.DarkOrange, "Cảnh Báo");
                    SetupGiaoDien(Resources.warning,  "Cảnh Báo");
                    SetupNutBam(false);
                    break;

                case Type.Question: // CÂU HỎI (Xanh dương) - Dùng ảnh question-mark
                    // Lưu ý: Tên resource thường tự đổi "-" thành "_" nên là question_mark
                    //SetupGiaoDien(Resources.question, Color.SteelBlue, "Xác Nhận");
                    SetupGiaoDien(Resources.request,  "Xác Nhận");
                    SetupNutBam(true); // TRUE = Hiện 2 nút (Yes/No)
                    break;

                case Type.Info: // THÔNG BÁO CHUNG (Xanh ngọc/Mặc định) - Dùng ảnh notification
                default:
                    //SetupGiaoDien(Resources.notification, Color.Teal, "Thông Báo");
                    SetupGiaoDien(Resources.notification,  "Thông Báo");
                    SetupNutBam(false);
                    break;
            }
        }

        // --- HÀM 1: Đổi Icon, Màu Header, Tiêu đề ---
        private void SetupGiaoDien(Image icon,  string title) /*Color color,*/
        {
            // Icon
            pictureBox1.Image = icon;
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom; // Co giãn ảnh cho đẹp

            //// Màu sắc
            //panelHeader.BackColor = color; // Header đổi màu
            //btn1.BackColor = color;        // Nút bấm đồng bộ màu với Header

            // Chữ
            lblTitle.Text = title;
        }

        // --- HÀM 2: Ẩn/Hiện nút bấm (1 nút hay 2 nút) ---
        private void SetupNutBam(bool isQuestion)
        {
            if (isQuestion) // Chế độ CÂU HỎI (2 Nút)
            {
                btn1.Text = "Có";
                btn1.DialogResult = DialogResult.Yes;

                btn2.Visible = true; // Hiện nút số 2
                btn2.Text = "Không";
                btn2.DialogResult = DialogResult.No;
                //btn2.BackColor = Color.Gray; // Nút từ chối màu xám cho dễ phân biệt
            }
            else // Chế độ THÔNG BÁO (1 Nút)
            {
                btn1.Text = "Đồng ý";
                btn1.DialogResult = DialogResult.OK;

                btn2.Visible = false; // Ẩn nút số 2

                // Căn nút 1 ra giữa form (tùy chỉnh lại toạ độ X nếu cần)
                btn1.Location = new Point((this.Width - btn1.Width) / 2, btn1.Location.Y);
            }
        }

        // --- HÀM SHOW (Gọi nhanh) ---
        public static DialogResult Show(string message, Type type)
        {
            using (var f = new FormThongBao(message, type))
            {
                return f.ShowDialog();
            }
        }

        private void SetupButtonEffect(Button btn)
        {
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(64, 64, 64);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.Black;
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}