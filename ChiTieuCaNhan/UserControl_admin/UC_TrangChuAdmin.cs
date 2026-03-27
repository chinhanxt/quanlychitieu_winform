using System;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Media; // Cần thiết cho màu sắc Gradient và Brush
using System.Collections.Generic;
using ChiTieuCaNhan.Data;   // Namespace chứa DbContext
using LiveCharts;
using LiveCharts.Wpf;       // Cần thiết cho Series, Axis
using System.Windows.Media; // Cần Reference: PresentationCore, WindowsBase
using LiveCharts.Defaults;


namespace ChiTieuCaNhan
{
    public partial class UC_TrangChuAdmin : UserControl
    {
        private double _time = 0; // Biến thời gian để tạo sóng
        private Random _random = new Random();
        public UC_TrangChuAdmin()
        {
            InitializeComponent();
        }

        // Sự kiện khi UserControl được load lên
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // --- ĐOẠN CODE CHẶN CHẠY NGẦM (Mạnh hơn DesignMode cũ) ---
            if (this.DesignMode) return;
            // 1. Load 4 ô thẻ bài trên cùng (Số liệu tổng + Biểu đồ sóng đẹp)
            LoadDashboardStats();

            // 2. Load biểu đồ cột lớn ở giữa (Phân tích chi tiêu theo danh mục)
            LoadChartUser();

            // 3. Load các thanh phần trăm ở dưới (Tỉ lệ user thực, bị khóa...)
            LoadProgressBars();


            
            InitChart();
	timerUpdateChart.Enabled = true;

        }
        // PHẦN 1: LOAD SỐ LIỆU TỔNG VÀ 4 BIỂU ĐỒ MINI (QUAN TRỌNG NHẤT)
        private void LoadDashboardStats()
        {
            using (var db = new MyDbContext())
            {
                // --- A. HIỂN THỊ CON SỐ TỔNG (LABEL) ---

                // 1. Tổng thành viên
                lblTotalUser.Text = db.Users.Count().ToString("N0") + " Users";

                // 2. Tổng số lượng giao dịch (Thu + Chi)
                lblTotalTrans.Text = (db.ThuNhaps.Count() + db.ChiPhis.Count()).ToString("N0") + " Giao dịch";

                // 3. Tổng dòng tiền quản lý (Cộng dồn tiền Thu và Chi)
                // Dùng (double?) và ?? 0 để tránh lỗi nếu bảng chưa có dữ liệu (null)
                double totalMoney = (db.ThuNhaps.Sum(t => (double?)t.SoTien) ?? 0) +
                                    (db.ChiPhis.Sum(c => (double?)c.SoTien) ?? 0);
                lblTotalMoney.Text = FormatMoneyShort(totalMoney); // Rút gọn số (VD: 1.2M)

                // 4. Số người dùng đã sử dụng AI
                int totalUsers = db.Users.Count();
                int aiUsers = db.Users.Count(u => u.IsUsedAI == true);
                lblTotalAI.Text = aiUsers.ToString("N0") + " Sử dụng";


                // --- B. VẼ 4 BIỂU ĐỒ SÓNG (LOGIC TOP 5 NGÀY CAO ĐIỂM) ---
                // Mục tiêu: Lấy 5-6 ngày có chỉ số cao nhất để vẽ, giúp biểu đồ luôn nhấp nhô đẹp mắt

                // Chart 1: Xu hướng User đăng ký mới
                var rawUsers = db.Users.Select(u => u.DateCreate).ToList();
                var valUser = GetTop10Peaks(rawUsers.GroupBy(x => x.Date).Select(g => new { Date = g.Key, Val = (double)g.Count() }));
                SetupAreaChart(chartMini1, valUser); // Vẽ lên chart

                // Chart 2: Xu hướng Giao dịch (Gộp ngày Thu và ngày Chi)
                var rawTransDates = db.ThuNhaps.Select(t => t.DateThuNhap)
                                    .Union(db.ChiPhis.Select(c => c.DateChiPhi)).ToList();
                var valTrans = GetTop10Peaks(rawTransDates.GroupBy(x => x.Date).Select(g => new { Date = g.Key, Val = (double)g.Count() }));
                SetupAreaChart(chartMini2, valTrans);

                // Chart 3: Xu hướng Dòng tiền (Tiền nhiều nhất vào ngày nào)
                var rawThu = db.ThuNhaps.Select(t => new { Date = t.DateThuNhap, Money = t.SoTien }).ToList();
                var rawChi = db.ChiPhis.Select(c => new { Date = c.DateChiPhi, Money = c.SoTien }).ToList();
                var moneyByDay = rawThu.Concat(rawChi)
                                       .GroupBy(x => x.Date.Date)
                                       .Select(g => new { Date = g.Key, Val = g.Sum(x => (double)x.Money) });
                var valMoney = GetTop10Peaks(moneyByDay);
                SetupAreaChart(chartMini3, valMoney);

              
            }
        }

        // --- HÀM HỖ TRỢ: LẤY TOP 10 NGÀY CAO NHẤT ---
        private ChartValues<double> GetTop10Peaks(IEnumerable<dynamic> dataGroupedByDay)
        {
            var result = new ChartValues<double>();

            // Lấy 10 ngày cao nhất và sắp xếp theo thời gian
            var topPeaks = dataGroupedByDay.OrderByDescending(x => x.Val).Take(10).OrderBy(x => x.Date).ToList();

            if (topPeaks.Count > 0)
            {
                foreach (var item in topPeaks) result.Add(item.Val);
            }
            else
            {
                // Vẽ sóng giả 10 điểm nếu chưa có data
                result.AddRange(new double[] { 10, 40, 20, 80, 50, 90, 30, 70, 40, 100 });
            }
            return result;
        }

        // - GRADIENT MỜ ẢO) ---
        private void SetupAreaChart(LiveCharts.WinForms.CartesianChart chart, ChartValues<double> values)
        {
            // Reset Chart
            chart.Series.Clear();
            chart.AxisX.Clear();
            chart.AxisY.Clear();
            chart.DisableAnimations = true;
            chart.Background = System.Windows.Media.Brushes.Transparent;
            chart.LegendLocation = LegendLocation.None;
            chart.Hoverable = false;
            chart.DataTooltip = null;

            // Xử lý max value để căn lề
            double maxVal = (values.Count > 0) ? values.Max() : 1;
            if (maxVal == 0) maxVal = 1;

            // Tạo màu Gradient (Trắng mờ -> Trong suốt)
            var gradientBrush = new LinearGradientBrush
            {
                StartPoint = new System.Windows.Point(0, 0),
                EndPoint = new System.Windows.Point(0, 1)
            };
            gradientBrush.GradientStops.Add(new GradientStop(Color.FromArgb(150, 255, 255, 255), 0)); // Đỉnh: Trắng rõ hơn chút
            gradientBrush.GradientStops.Add(new GradientStop(Color.FromArgb(0, 255, 255, 255), 1));   // Đáy: Trong suốt

            // ==============================================================
            // THAY ĐỔI Ở ĐÂY: CẤU HÌNH LẠI ĐƯỜNG VẼ
            // ==============================================================
            chart.Series.Add(new LineSeries
            {
                Values = values,

                // 1. BỎ ĐƯỜNG VIỀN ĐẬM Ở TRÊN
                StrokeThickness = 1, // Đặt độ dày = 0 để ẩn nét viền đi
                Stroke = System.Windows.Media.Brushes.White,

                Fill = gradientBrush, // Vẫn giữ nền Gradient mờ ảo

                // 2. THÊM CÁC CHẤM TRÒN (PointGeometry)
                /*PointGeometry = DefaultGeometries.Circle,   */          // Hình dạng: Hình tròn

                PointGeometry = Geometry.Parse("M0,0 L20,0 L20,20 L0,20 Z"),


                PointGeometrySize = 0,                                // Kích thước chấm (7-8 là vừa đẹp)
                PointForeground = System.Windows.Media.Brushes.White, // Màu chấm: Trắng

                LineSmoothness = 0 // Đường cong mềm (hoặc chỉnh về 0 nếu muốn đường gấp khúc nối các điểm)
            });
            // ==============================================================

            // Ẩn trục X, Y hoàn toàn
            chart.AxisX.Add(new Axis { ShowLabels = false, Separator = new Separator { Step = 0, StrokeThickness = 0 } });
            // Tăng đệm đỉnh lên 1.3 lần để các chấm tròn ở đỉnh không bị cắt mất
            chart.AxisY.Add(new Axis { ShowLabels = false, Separator = new Separator { Step = 0, StrokeThickness = 0 }, MinValue = 0, MaxValue = maxVal * 1.3 });
        }


        private string FormatMoneyShort(double money)
        {
            if (money >= 1000000000) return (money / 1000000000).ToString("0.#") + " Tỷ"; // Tỷ
            if (money >= 1000000) return (money / 1000000).ToString("0.#") + " Triệu";       // Triệu
            if (money >= 1000) return (money / 1000).ToString("0.#") + " Nghìn";             // Nghìn
            return money.ToString("N0");
        }



        // PHẦN 2: LOAD BIỂU ĐỒ CỘT LỚN (CHI TIÊU THEO DANH MỤC)

        private void LoadChartUser()
        {
            // 1. Reset Chart
            chartUserGrowth.Series.Clear();
            chartUserGrowth.AxisX.Clear();
            chartUserGrowth.AxisY.Clear();
            chartUserGrowth.Background = System.Windows.Media.Brushes.White;

            chartUserGrowth.DataTooltip = null;


            // 2. Cấu hình trục
            chartUserGrowth.AxisX.Add(new Axis { ShowLabels = false, Separator = new Separator { Step = 1, StrokeThickness = 0 } });
            chartUserGrowth.AxisY.Add(new Axis { LabelFormatter = val => val.ToString("N0"), MinValue = 0 });

            // 3. Chuẩn bị bảng màu
            // Màu ĐỎ cho CHI TIÊU
            var redColors = new List<System.Windows.Media.Brush>
    {
        System.Windows.Media.Brushes.Red,
        System.Windows.Media.Brushes.Crimson,
        System.Windows.Media.Brushes.Firebrick,
        System.Windows.Media.Brushes.IndianRed,
        System.Windows.Media.Brushes.Tomato
    };

            // Màu XANH NHẠT cho THU NHẬP
            var greenColors = new List<System.Windows.Media.Brush>
    {
        System.Windows.Media.Brushes.LightGreen,
        System.Windows.Media.Brushes.LimeGreen,
        System.Windows.Media.Brushes.SpringGreen,
        System.Windows.Media.Brushes.PaleGreen,
        System.Windows.Media.Brushes.Chartreuse
    };

            using (var db = new MyDbContext())
            {
                // --- PHẦN 1: LẤY TOP 5 CHI PHÍ (MÀU ĐỎ) ---
                var dataChi = db.ChiPhis
                    .GroupBy(x => x.DanhMuc != null ? x.DanhMuc.TenDanhMuc : "Chi Khác")
                    .Select(g => new { TenDanhMuc = g.Key, TongTien = g.Sum(x => (double)x.SoTien) })
                    .OrderByDescending(x => x.TongTien)
                    .Take(5)
                    .ToList();

                int indexChi = 0;
                foreach (var item in dataChi)
                {
                    chartUserGrowth.Series.Add(new ColumnSeries
                    {
                        Title = "(Chi Phí) " + item.TenDanhMuc, // Thêm chữ Chi để dễ phân biệt
                        Values = new ChartValues<double> { item.TongTien },
                        DataLabels = false,
                        Fill = redColors[indexChi % redColors.Count], // Lấy màu đỏ xoay vòng
                        MaxColumnWidth = 35
                    });
                    indexChi++;
                }

                // --- PHẦN 2: LẤY TOP 5 THU NHẬP (MÀU XANH) ---
                // Lưu ý: Hãy thay 'db.ThuNhaps' bằng tên bảng Thu nhập thực tế của bạn
                var dataThu = db.ThuNhaps
                    .GroupBy(x => x.DanhMuc != null ? x.DanhMuc.TenDanhMuc : "Thu Khác")
                    .Select(g => new { TenDanhMuc = g.Key, TongTien = g.Sum(x => (double)x.SoTien) })
                    .OrderByDescending(x => x.TongTien)
                    .Take(5)
                    .ToList();

                int indexThu = 0;
                foreach (var item in dataThu)
                {
                    chartUserGrowth.Series.Add(new ColumnSeries
                    {
                        Title = "(Thu Nhập) " + item.TenDanhMuc, // Thêm chữ Thu để dễ phân biệt
                        Values = new ChartValues<double> { item.TongTien },
                        DataLabels = false,
                        Fill = greenColors[indexThu % greenColors.Count], // Lấy màu xanh xoay vòng
                        MaxColumnWidth = 35
                    });
                    indexThu++;
                }
            }

            chartUserGrowth.LegendLocation = LegendLocation.Right;
        }


        // PHẦN 3: LOAD CÁC THANH PHẦN TRĂM (PROGRESS BARS)

        private void LoadProgressBars()
        {
            using (var db = new MyDbContext())
            {
                int totalUsers = db.Users.Count();
                if (totalUsers == 0) return;

                // 1. Tỷ lệ Người dùng thực (Có giao dịch)
                int activeUsers = db.Users.ToList().Count(u => db.ThuNhaps.Any(t => t.UserId == u.Id) || db.ChiPhis.Any(c => c.UserId == u.Id));
                UpdateProgressBar(pnlBack1, pnlFore1, lblPhanTram1, (float)activeUsers / totalUsers * 100, System.Drawing.Color.DodgerBlue);

                // 2. Tỷ lệ User đã liên kết Email
                int verifiedUsers = db.Users.Count(u => !string.IsNullOrEmpty(u.Email));
                UpdateProgressBar(pnlBack2, pnlFore2, lblPhanTram2, (float)verifiedUsers / totalUsers * 100, System.Drawing.Color.SeaGreen);

                // 3. Tỷ lệ Tài khoản bị khóa
                int bannedUsers = db.Users.Count(u => u.IsLocked == true);
                UpdateProgressBar(pnlBack3, pnlFore3, lblPhanTram3, (float)bannedUsers / totalUsers * 100, System.Drawing.Color.Crimson);

                // 4. Tỷ lệ Tăng trưởng User tháng này
                var dauThang = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                int newUsers = db.Users.Count(u => u.DateCreate >= dauThang);
                UpdateProgressBar(pnlBack4, pnlFore4, lblPhanTram4, (float)newUsers / totalUsers * 100, System.Drawing.Color.Orange);

                // --- MỚI: Tỷ lệ sử dụng AI (Hiển thị trong ô màu đỏ) ---
                int aiUsers = db.Users.Count(u => u.IsUsedAI == true);
                float aiPercent = (float)aiUsers / totalUsers * 100;
                UpdateAIBar(pnlBackAI, pnlForeAI, lblPhanTramAI, aiPercent);
            }
        }

        // Hàm vẽ thanh phần trăm đơn giản (làm phẳng giao diện)
        private void UpdateProgressBar(Panel backPanel, Panel forePanel, Label lblHienThi, float percent, System.Drawing.Color color)
        {
            forePanel.BackColor = color;
            lblHienThi.ForeColor = color;
            lblHienThi.Text = Math.Round(percent, 1) + "%";

            // Tính độ dài thanh màu
            int width = (int)((backPanel.Width * percent) / 100);
            if (width > backPanel.Width) width = backPanel.Width; // Không cho tràn ra ngoài
            forePanel.Width = width;
        }
        private void UpdateAIBar(Panel back, Panel fore, Label lbl, float percent)
        {
            lbl.ForeColor = System.Drawing.Color.White; // Chữ trắng
            lbl.BackColor = System.Drawing.Color.Transparent; // Chữ trong suốt
            lbl.Text = Math.Round(percent, 1) + "%";

            fore.Width = (int)((back.Width * percent) / 100);
        }
        private void InitChart()
        {
		        chartServerLoad.Series.Clear(); 
                chartServerLoad.AxisX.Clear();
                chartServerLoad.AxisY.Clear();
                    // 1. Cấu hình Series
            var lineSeries = new LineSeries
            {
                Title = "CPU Load",
                Values = new ChartValues<ObservableValue>(),
                PointGeometry = null, // Bỏ dấu chấm tròn
                LineSmoothness = 1, // Độ cong tối đa
                StrokeThickness = 2,

                LabelPoint = point => "CPU: " + point.Y.ToString("N0") + "%",

                Stroke = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(33, 150, 243)),
                Fill = new LinearGradientBrush
                {
                    StartPoint = new System.Windows.Point(0, 0),
                    EndPoint = new System.Windows.Point(0, 1),
                    GradientStops = new GradientStopCollection
                {
                    new GradientStop(System.Windows.Media.Color.FromRgb(33, 150, 243), 0),
                    new GradientStop(System.Windows.Media.Color.FromRgb(255, 255, 255), 1)
                }
                }
            };

            chartServerLoad.Series.Add(lineSeries);

            // 2. Tinh chỉnh trục (Quan trọng để nó chạy mượt)
            chartServerLoad.AxisX.Add(new Axis
            {
                IsMerged = true,
                Separator = new Separator { Step = 1, IsEnabled = false },
                ShowLabels = false,
                LabelFormatter = value => ""
            });

            chartServerLoad.AxisY.Add(new Axis
            {
                MinValue = 0,
                MaxValue = 100,
                IsMerged = true,
                ShowLabels = false, // Ẩn số bên trái luôn cho đẹp
                Separator = new Separator { Step = 20, StrokeThickness = 0 } // Ẩn lưới ngang
            });

            // 3. Tắt Animation mặc định của thư viện để tránh bị giật khi update nhanh
            chartServerLoad.DisableAnimations = true;
            // Hoặc nếu muốn mượt kiểu slide thì để false, nhưng chỉnh AnimationsSpeed thấp xuống
            // chartServerLoad.AnimationsSpeed = TimeSpan.FromMilliseconds(50); 

            // 4. Bơm sẵn 50 điểm dữ liệu giả ban đầu để biểu đồ đầy luôn
            for (int i = 0; i < 50; i++)
            {
                chartServerLoad.Series[0].Values.Add(new ObservableValue(40));
            }

            // Bắt đầu chạy
            timerUpdateChart.Start();
        }

        private void timerUpdateChart_Tick(object sender, EventArgs e)
        {
            // Tăng thời gian (giữ nguyên hoặc chỉnh nhẹ)
            _time += 0.1;

            // Sóng chính: Chậm, biên độ lớn (tạo xu hướng tăng giảm chính)
            double wave1 = Math.Sin(_time) * 15;

            // Sóng phụ: Nhanh hơn, biên độ nhỏ (tạo độ gợn)
            // Nhân 2.3 để tốc độ lẻ, tránh trùng lặp với sóng chính
            double wave2 = Math.Sin(_time * 2.3) * 5;

            // Sóng nhiễu: Rất chậm (tạo độ trôi của biểu đồ)
            double wave3 = Math.Cos(_time * 0.5) * 5;

            // Random: Tăng khoảng random lên một chút để tạo gai nhọn
            int noise = _random.Next(-5, 6);

            // Tổng hợp lại
            double val = 50 + wave1 + wave2 + wave3 + noise;

            // Kẹp giá trị (Clamp) để không bị vọt quá giới hạn biểu đồ (vd: 0-100)
            if (val < 0) val = 0;
            if (val > 100) val = 100;

            chartServerLoad.Series[0].Values.Add(new ObservableValue(val));

            // Xóa bớt cái cũ để biểu đồ trôi đi
            if (chartServerLoad.Series[0].Values.Count > 100) // Giữ 100 điểm cho mượt
            {
                chartServerLoad.Series[0].Values.RemoveAt(0);
            }
        }
    }
}
