using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq; // Cần thiết cho LINQ
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ChiTieuCaNhan.Data;
// Bỏ System.Data.SqlClient

namespace ChiTieuCaNhan
{
    public partial class TrangChuForm : UserControl
    {
        public TrangChuForm()
        {
            InitializeComponent();
            // Gọi load dữ liệu ngay khi khởi tạo
            refreshData();
        }

        public void refreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refreshData);
                return;
            }

            // Kiểm tra đăng nhập
            if (FormMain.CurrentUser == null) return;

            // Gọi các hàm tính toán
            ThuNhapHomNay();
            ThuNhapTuan();
            ThuNhapThang();
            ThuNhapNam();
            TongTienThuNhap();

            ChiPhiHomNay();
            ChiPhiTuan();
            ChiPhiThang();
            ChiPhiNam();
            TongTienChiPhi();
        }

        // ================= KHỐI THU NHẬP =================

        public void ThuNhapHomNay()
        {
            using (var db = new MyDbContext())
            {
                // 1. Xác định mốc thời gian
                DateTime today = DateTime.Today; // 00:00:00 hôm nay
                DateTime tomorrow = today.AddDays(1); // 00:00:00 ngày mai

                // 2. Truy vấn chuẩn (Lấy >= hôm nay VÀ < ngày mai)
                decimal total = db.ThuNhaps
                    .Where(x => x.UserId == FormMain.CurrentUser.Id
                             && x.DateThuNhap >= today
                             && x.DateThuNhap < tomorrow) // Dùng dấu < an toàn hơn <=
                    .Sum(x => (decimal?)x.SoTien) ?? 0;

                Thu_Nhap_today.Text = FormatMoney(total);
            }
        }

        public void ThuNhapTuan()
        {
            using (var db = new MyDbContext())
            {
                DateTime today = DateTime.Today;

                // --- Logic tìm ngày Thứ 2 đầu tuần ---
                // DayOfWeek: CN=0, T2=1, ..., T7=6
                // Nếu hôm nay là T4 (3) -> Trừ 2 ngày để về T2
                // Nếu hôm nay là CN (0) -> Trừ 6 ngày để về T2 tuần này (chứ không phải tuần sau)
                int diff = today.DayOfWeek - DayOfWeek.Monday;
                if (diff < 0)
                {
                    diff += 7;
                }

                DateTime startOfWeek = today.AddDays(-diff).Date; // 00:00:00 Thứ 2
                DateTime endOfWeek = startOfWeek.AddDays(7).AddTicks(-1); // 23:59:59 Chủ Nhật

                decimal total = db.ThuNhaps
                    .Where(x => x.UserId == FormMain.CurrentUser.Id
                             && x.DateThuNhap >= startOfWeek
                             && x.DateThuNhap <= endOfWeek)
                    .Sum(x => (decimal?)x.SoTien) ?? 0;

                // Gán vào label
                Thu_Nhap_Week.Text = FormatMoney(total);
            }
        }

        public void ThuNhapThang()
        {
            using (var db = new MyDbContext())
            {
                DateTime today = DateTime.Today;
                DateTime startMonth = new DateTime(today.Year, today.Month, 1);
                DateTime endMonth = startMonth.AddMonths(1).AddDays(-1);

                decimal total = db.ThuNhaps
                    .Where(x => x.UserId == FormMain.CurrentUser.Id
                             && x.DateThuNhap >= startMonth
                             && x.DateThuNhap <= endMonth)
                    .Sum(x => (decimal?)x.SoTien) ?? 0;

                Thu_Nhap_Month.Text = FormatMoney(total);
            }
        }

        public void ThuNhapNam()
        {
            using (var db = new MyDbContext())
            {
                DateTime today = DateTime.Today;
                DateTime startYear = new DateTime(today.Year, 1, 1);
                DateTime endYear = startYear.AddYears(1).AddDays(-1);

                decimal total = db.ThuNhaps
                    .Where(x => x.UserId == FormMain.CurrentUser.Id
                             && x.DateThuNhap >= startYear
                             && x.DateThuNhap <= endYear)
                    .Sum(x => (decimal?)x.SoTien) ?? 0;

                Thu_Nhap_Year.Text = FormatMoney(total);
            }
        }

        public void TongTienThuNhap()
        {
            using (var db = new MyDbContext())
            {
                decimal total = db.ThuNhaps
                    .Where(x => x.UserId == FormMain.CurrentUser.Id)
                    .Sum(x => (decimal?)x.SoTien) ?? 0;

                tongtienThuNhap.Text = FormatMoney(total);
            }
        }

        // ================= KHỐI CHI PHÍ =================

        public void ChiPhiHomNay()
        {
            using (var db = new MyDbContext())
            {
                DateTime today = DateTime.Today;
                DateTime tomorrow = today.AddDays(1);

                decimal total = db.ChiPhis
                    .Where(x => x.UserId == FormMain.CurrentUser.Id
                             && x.DateChiPhi >= today
                             && x.DateChiPhi < tomorrow)
                    .Sum(x => (decimal?)x.SoTien) ?? 0;

                Chi_Phi_today.Text = FormatMoney(total);
            }
        }
        public void ChiPhiTuan()
        {
            using (var db = new MyDbContext())
            {
                DateTime today = DateTime.Today;

                // Logic tìm ngày Thứ 2 đầu tuần
                int diff = today.DayOfWeek - DayOfWeek.Monday;
                if (diff < 0) diff += 7;

                DateTime startOfWeek = today.AddDays(-diff).Date;
                DateTime endOfWeek = startOfWeek.AddDays(7).AddTicks(-1);

                decimal total = db.ChiPhis
                    .Where(x => x.UserId == FormMain.CurrentUser.Id
                             && x.DateChiPhi >= startOfWeek
                             && x.DateChiPhi <= endOfWeek)
                    .Sum(x => (decimal?)x.SoTien) ?? 0;

                // Gán vào label 
                Chi_Phi_Week.Text = FormatMoney(total);
            }
        }

        public void ChiPhiThang()
        {
            using (var db = new MyDbContext())
            {
                DateTime today = DateTime.Today;
                DateTime startMonth = new DateTime(today.Year, today.Month, 1);
                DateTime endMonth = startMonth.AddMonths(1).AddDays(-1);

                decimal total = db.ChiPhis
                    .Where(x => x.UserId == FormMain.CurrentUser.Id
                             && x.DateChiPhi >= startMonth
                             && x.DateChiPhi <= endMonth)
                    .Sum(x => (decimal?)x.SoTien) ?? 0;

                Chi_Phi_Month.Text = FormatMoney(total);
            }
        }

        public void ChiPhiNam()
        {
            using (var db = new MyDbContext())
            {
                DateTime today = DateTime.Today;
                DateTime startYear = new DateTime(today.Year, 1, 1);
                DateTime endYear = startYear.AddYears(1).AddDays(-1);

                decimal total = db.ChiPhis
                    .Where(x => x.UserId == FormMain.CurrentUser.Id
                             && x.DateChiPhi >= startYear
                             && x.DateChiPhi <= endYear)
                    .Sum(x => (decimal?)x.SoTien) ?? 0;

                Chi_Phi_Year.Text = FormatMoney(total);
            }
        }

        public void TongTienChiPhi()
        {
            using (var db = new MyDbContext())
            {
                decimal total = db.ChiPhis
                    .Where(x => x.UserId == FormMain.CurrentUser.Id)
                    .Sum(x => (decimal?)x.SoTien) ?? 0;

                tongtienChiPhi.Text = FormatMoney(total);
            }
        }

        // --- HÀM BỔ TRỢ: Format tiền Việt Nam ---
        private string FormatMoney(decimal amount)
        {
            // Trả về định dạng: 100.000 ₫
            return amount.ToString("C0", new CultureInfo("vi-VN"));
        }
            
        // --- CÁC HÀM RỖNG GIỮ NGUYÊN ---

    }
}