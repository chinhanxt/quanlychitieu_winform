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

namespace ChiTieuCaNhan
{
    public partial class ucCaiDat : UserControl
    {
        public ucCaiDat()
        {
            InitializeComponent();
        }
        private void ucCaiDat_Load(object sender, EventArgs e)
        {

            txtApiKey.Text = Properties.Settings.Default.UserApiKey;
        }

        // 2. Nút LƯU: Lưu key vào Settings
        private void btnLuu_Click(object sender, EventArgs e)
        {
            string keyInput = txtApiKey.Text.Trim();
            if (string.IsNullOrEmpty(keyInput))
            {
                FormThongBao.Show("Vui lòng nhập Key!", FormThongBao.Type.Warning);
                return;
            }

            Properties.Settings.Default.UserApiKey = keyInput;
            Properties.Settings.Default.Save(); // Bắt buộc phải có lệnh này

            FormThongBao.Show("Đã lưu thành công! Từ giờ App sẽ ưu tiên dùng Key của bạn.", FormThongBao.Type.Success);
        }

        // 3. Nút XÓA: Quay về dùng key hệ thống
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Properties.Settings.Default.UserApiKey))
            {
                FormThongBao.Show("Hiện tại chưa có Key cá nhân nào để xóa!", FormThongBao.Type.Warning);
                return;
            }
            if (FormThongBao.Show("Bạn muốn xóa Key cá nhân và quay lại dùng Key mặc định?",FormThongBao.Type.Question) == DialogResult.Yes)
            {
                txtApiKey.Clear();
                Properties.Settings.Default.UserApiKey = "";
                Properties.Settings.Default.Save();
                FormThongBao.Show("Đã chuyển về chế độ mặc định.", FormThongBao.Type.Info);
            }
        }

        // 4. Link lấy key
        private void lnkLayKey_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try { Process.Start(new ProcessStartInfo { FileName = "https://aistudio.google.com/app/apikey", UseShellExecute = true }); } catch { }
        }
    }
}
