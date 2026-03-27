using System;
using System.Data;
using System.Linq;
using System.Data.Entity;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Windows.Media;
using ChiTieuCaNhan.Data;
using LiveCharts;
using LiveCharts.Wpf;

namespace ChiTieuCaNhan
{
    public partial class UC_ChiTietUser : UserControl
    {
        private int _userId;
        private string _userName;

        public UC_ChiTietUser(int userId, string userName)
        {
            InitializeComponent();
            _userId = userId;
            _userName = userName;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (this.DesignMode) return;

            lblTieuDe.Text = $"CHI TIẾT GIAO DỊCH CỦA: {_userName.ToUpper()}";

            // 1. Khởi tạo các ComboBox
            InitFilterControls();

            // 2. Load danh mục của User này
            LoadDanhMucHienThi();

            // 3. Load dữ liệu mặc định
            ThucHienTimKiem();
            LoadChart();
        }

        private void InitFilterControls()
        {
            // Loại giao dịch
            cbLoai.Items.Clear();
            cbLoai.Items.AddRange(new object[] { "Tất cả", "Thu Nhập", "Chi Phí" });
            cbLoai.SelectedIndex = 0;

            // Thời gian nhanh
            cbThoiGian.Items.Clear();
            cbThoiGian.Items.AddRange(new object[] { "Tùy chọn", "Tháng này", "Tháng trước", "Năm nay" });
            cbThoiGian.SelectedIndex = 1; // Mặc định tháng này

            cbbThoiGianBieuDo.SelectedIndex = 0;
        }

        private void LoadDanhMucHienThi()
        {
            using (var db = new MyDbContext())
            {
                var listCat = db.DanhMucs
                    .Where(x => x.UserId == _userId) // Lọc theo User đang xem
                    .Select(x => x.TenDanhMuc)
                    .Distinct()
                    .ToList();

                cbDanhmuc.Items.Clear();
                cbDanhmuc.Items.Add("Tất cả");
                cbDanhmuc.Items.AddRange(listCat.ToArray());
                cbDanhmuc.SelectedIndex = 0;
            }
        }

        // --- CHỨC NĂNG TÌM KIẾM ---
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            ThucHienTimKiem();
            LoadChart(); // Cập nhật biểu đồ theo kết quả tìm kiếm nếu muốn
        }

        private void ThucHienTimKiem()
        {
            string loaiCanTim = cbLoai.Text;
            string danhMucCanTim = cbDanhmuc.SelectedItem?.ToString() ?? "Tất cả";
            DateTime startDate = dateBatDau.Value.Date;
            DateTime endDate = dateKetThuc.Value.Date.AddDays(1).AddTicks(-1);

            using (var db = new MyDbContext())
            {
                var ketQuaChung = new List<DataTimKiem>();

                // 1. Lấy Chi Phí
                if (loaiCanTim == "Chi Phí" || loaiCanTim == "Tất cả")
                {
                    var query = db.ChiPhis
                                  .Include(x => x.DanhMuc) // [QUAN TRỌNG] Nạp trước danh mục
                                  .Where(x => x.UserId == _userId && x.DateChiPhi >= startDate && x.DateChiPhi <= endDate);

                    if (danhMucCanTim != "Tất cả")
                        query = query.Where(x => x.DanhMuc.TenDanhMuc == danhMucCanTim);

                    var result = query.ToList().Select(x => new DataTimKiem
                    {
                        ID = x.Id,
                        DanhMuc = x.DanhMuc != null ? x.DanhMuc.TenDanhMuc : "Khác",
                        MoTa = x.MoTa,
                        SoTien = x.SoTien.ToString("N0"),
                        Loai = "Chi Phí",
                        Ngay = x.DateChiPhi
                    }).ToList();

                    // [LỖI LOGIC] Bạn bị thiếu dòng này ở code cũ:
                    ketQuaChung.AddRange(result);
                }

                // 2. Lấy Thu Nhập
                if (loaiCanTim == "Thu Nhập" || loaiCanTim == "Tất cả")
                {
                    var query = db.ThuNhaps
                                  .Include(x => x.DanhMuc) // [QUAN TRỌNG] Nạp trước danh mục
                                  .Where(x => x.UserId == _userId && x.DateThuNhap >= startDate && x.DateThuNhap <= endDate);

                    if (danhMucCanTim != "Tất cả")
                        query = query.Where(x => x.DanhMuc.TenDanhMuc == danhMucCanTim);

                    var result = query.ToList().Select(x => new DataTimKiem
                    {
                        ID = x.Id,
                        DanhMuc = x.DanhMuc != null ? x.DanhMuc.TenDanhMuc : "Khác",
                        MoTa = x.MoTa,
                        SoTien = x.SoTien.ToString("N0"),
                        Loai = "Thu Nhập",
                        Ngay = x.DateThuNhap
                    }).ToList();

                    // [LỖI LOGIC] Bạn bị thiếu dòng này ở code cũ:
                    ketQuaChung.AddRange(result);
                }

                // 3. Đẩy dữ liệu lên lưới
                var finalData = ketQuaChung.OrderByDescending(x => x.Ngay).ToList();

                // Cần xóa trắng nguồn cũ trước khi gán mới để Grid cập nhật lại cột
                dgvChiTiet.DataSource = null;
                dgvChiTiet.DataSource = finalData;

                FormatGrid();

                // 4. Cập nhật nhãn tổng tiền
                // Tính trực tiếp từ List đã lấy về RAM
                double tongThu = ketQuaChung.Where(x => x.Loai == "Thu Nhập")
                                            .Sum(x => double.Parse(x.SoTien.Replace(".", "")));
                double tongChi = ketQuaChung.Where(x => x.Loai == "Chi Phí")
                                            .Sum(x => double.Parse(x.SoTien.Replace(".", "")));

                lblTongThu.Text = $"Tổng Thu Nhập: {tongThu:N0} ₫";
                lblTongChi.Text = $"Tổng Chi Phí: {tongChi:N0} ₫";
            }
        }

        private void FormatGrid()
        {
            if (dgvChiTiet.Columns["ID"] != null) dgvChiTiet.Columns["ID"].Visible = false;
            dgvChiTiet.Columns["Loai"].HeaderText = "Loại";
            dgvChiTiet.Columns["DanhMuc"].HeaderText = "Danh Mục";
            dgvChiTiet.Columns["SoTien"].HeaderText = "Số Tiền";
            dgvChiTiet.Columns["Ngay"].HeaderText = "Thời Gian";
            dgvChiTiet.Columns["Ngay"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // --- CHỨC NĂNG XUẤT BÁO CÁO ---
        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            var listData = dgvChiTiet.DataSource as List<DataTimKiem>;
            if (listData == null || listData.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Sử dụng Form báo cáo bạn đã có
            FrmXuatBaoCao frm = new FrmXuatBaoCao(listData);
            frm.ShowDialog();
        }

        // --- XỬ LÝ SỰ KIỆN THỜI GIAN NHANH ---
        private void cbThoiGian_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            string luaChon = cbThoiGian.SelectedItem.ToString();

            if (luaChon == "Tháng này")
            {
                dateBatDau.Value = new DateTime(now.Year, now.Month, 1);
                dateKetThuc.Value = new DateTime(now.Year, now.Month, DateTime.DaysInMonth(now.Year, now.Month));
            }
            else if (luaChon == "Tháng trước")
            {
                DateTime lastMonth = now.AddMonths(-1);
                dateBatDau.Value = new DateTime(lastMonth.Year, lastMonth.Month, 1);
                dateKetThuc.Value = new DateTime(lastMonth.Year, lastMonth.Month, DateTime.DaysInMonth(lastMonth.Year, lastMonth.Month));
            }
            else if (luaChon == "Năm nay")
            {
                dateBatDau.Value = new DateTime(now.Year, 1, 1);
                dateKetThuc.Value = new DateTime(now.Year, 12, 31);
            }
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            FormAdmin parentForm = this.ParentForm as FormAdmin;
            if (parentForm != null) parentForm.AddUserControl(new UC_QuanLyUser());
        }
        private void LoadChart()
        {
            if (this.DesignMode) return;

            // Reset biểu đồ cũ
            chartThuChi.Series.Clear();
            chartThuChi.AxisX.Clear();
            chartThuChi.AxisY.Clear();

            // Làm nền trong suốt và bỏ lưới (tùy chọn)
            chartThuChi.Background = System.Windows.Media.Brushes.White;

            DateTime fromDate = DateTime.Now;
            DateTime toDate = DateTime.Now;
            List<string> labels = new List<string>();
            var valuesThu = new ChartValues<double>();
            var valuesChi = new ChartValues<double>();

            int mode = cbbThoiGianBieuDo.SelectedIndex;
            if (mode == -1) mode = 1;

            // === BƯỚC A: TÍNH TOÁN THỜI GIAN (Giữ nguyên) ===
            if (mode == 0) // TUẦN
            {
                var today = DateTime.Now;
                int diff = (today.DayOfWeek == DayOfWeek.Sunday) ? 6 : (int)today.DayOfWeek - 1;
                fromDate = today.AddDays(-diff).Date;
                toDate = fromDate.AddDays(6).Date.AddHours(23).AddMinutes(59);
                for (int i = 0; i < 7; i++) { var d = fromDate.AddDays(i); labels.Add(d.DayOfWeek == DayOfWeek.Sunday ? "CN" : "T" + ((int)d.DayOfWeek + 1)); }
            }
            else if (mode == 1) // THÁNG
            {
                fromDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                toDate = fromDate.AddMonths(1).AddSeconds(-1);
                int days = DateTime.DaysInMonth(fromDate.Year, fromDate.Month);
                for (int i = 1; i <= days; i++) labels.Add(i.ToString());
            }
            else // NĂM
            {
                fromDate = new DateTime(DateTime.Now.Year, 1, 1);
                toDate = fromDate.AddYears(1).AddSeconds(-1);
                for (int i = 1; i <= 12; i++) labels.Add("T" + i);
            }

            using (var db = new MyDbContext())
            {
                // === BƯỚC B: LẤY DỮ LIỆU ===
                var listThu = db.ThuNhaps
                    .Where(x => x.UserId == _userId && x.DateThuNhap >= fromDate && x.DateThuNhap <= toDate)
                    .ToList();

                var listChi = db.ChiPhis
                    .Where(x => x.UserId == _userId && x.DateChiPhi >= fromDate && x.DateChiPhi <= toDate)
                    .ToList();

                // ---------------------------------------------------------
                // [MỚI] TÍNH TỔNG VÀ GÁN VÀO LABEL
                // ---------------------------------------------------------
                double tongThu = listThu.Sum(x => (double)x.SoTien);
                double tongChi = listChi.Sum(x => (double)x.SoTien);

                lblTongThu.Text = $"Tổng Thu Nhập: {tongThu:N0} ₫";
                lblTongChi.Text = $"Tổng Chi Phí: {tongChi:N0} ₫";
                // ---------------------------------------------------------

                // === BƯỚC C: KHỚP DỮ LIỆU VÀO BIỂU ĐỒ (Giữ nguyên logic cũ) ===
                if (mode == 2)
                {
                    for (int i = 1; i <= 12; i++)
                    {
                        valuesThu.Add(listThu.Where(x => x.DateThuNhap.Month == i).Sum(x => (double)x.SoTien));
                        valuesChi.Add(listChi.Where(x => x.DateChiPhi.Month == i).Sum(x => (double)x.SoTien));
                    }
                }
                else
                {
                    int totalDays = (int)(toDate - fromDate).TotalDays + 1;
                    for (int i = 0; i < totalDays; i++)
                    {
                        DateTime d = fromDate.AddDays(i);
                        valuesThu.Add(listThu.Where(x => x.DateThuNhap.Date == d.Date).Sum(x => (double)x.SoTien));
                        valuesChi.Add(listChi.Where(x => x.DateChiPhi.Date == d.Date).Sum(x => (double)x.SoTien));
                    }
                }
            }

            // === BƯỚC D: VẼ BIỂU ĐỒ SÓNG (WAVE CHART) ===

            // 1. Tạo màu Gradient cho Thu Nhập (Xanh dương)
            var gradientThu = new System.Windows.Media.LinearGradientBrush
            {
                StartPoint = new System.Windows.Point(0, 0),
                EndPoint = new System.Windows.Point(0, 1)
            };
            gradientThu.GradientStops.Add(new System.Windows.Media.GradientStop(System.Windows.Media.Color.FromRgb(33, 150, 243), 0)); // Xanh đậm ở trên
            gradientThu.GradientStops.Add(new System.Windows.Media.GradientStop(System.Windows.Media.Colors.Transparent, 1)); // Trong suốt ở dưới

            // 2. Tạo màu Gradient cho Chi Phí (Đỏ)
            var gradientChi = new System.Windows.Media.LinearGradientBrush
            {
                StartPoint = new System.Windows.Point(0, 0),
                EndPoint = new System.Windows.Point(0, 1)
            };
            gradientChi.GradientStops.Add(new System.Windows.Media.GradientStop(System.Windows.Media.Color.FromRgb(255, 82, 82), 0)); // Đỏ đậm ở trên
            gradientChi.GradientStops.Add(new System.Windows.Media.GradientStop(System.Windows.Media.Colors.Transparent, 1)); // Trong suốt ở dưới

            // 3. Cấu hình Series
            chartThuChi.Series = new SeriesCollection
{
            new LineSeries
            {
                Title = "Thu Nhập",
                Values = valuesThu,
                // Đường viền xanh
                Fill = gradientThu, // Tô màu nền gradient
                PointGeometry = null, // Bỏ chấm tròn cho mượt
                LineSmoothness = 2,   // Độ cong: 1 = Rất mềm mại (Wave), 0 = Thẳng
                StrokeThickness = 1,   // Độ dày đường viền
                Stroke = System.Windows.Media.Brushes.DodgerBlue
            },
            new LineSeries
            {
                Title = "Chi Phí",
                Values = valuesChi,
                 // Đường viền đỏ
                Fill = gradientChi, // Tô màu nền gradient
                PointGeometry = null,
                LineSmoothness = 2,
                StrokeThickness = 1,
                Stroke = System.Windows.Media.Brushes.Crimson
            }
};

            // 4. Cấu hình trục (Giữ cho gọn)
            chartThuChi.AxisX.Add(new Axis
            {
                Labels = labels,
                Separator = new Separator { Step = 1, StrokeThickness = 0 },
                ShowLabels = true // Hiện nhãn ngày tháng
            });

            chartThuChi.AxisY.Add(new Axis
            {
                LabelFormatter = val => val.ToString("N0"),
                MinValue = 0,
                ShowLabels = true // Hiện số tiền
            });

            chartThuChi.LegendLocation = LegendLocation.Top;
        }

        private void cbbThoiGianBieuDo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadChart();
        }

        
    }
}