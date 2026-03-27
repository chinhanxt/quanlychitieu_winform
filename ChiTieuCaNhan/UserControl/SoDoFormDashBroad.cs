using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Media; // Để lấy màu
using ChiTieuCaNhan.Data;
using LiveCharts;
using LiveCharts.Wpf;

namespace ChiTieuCaNhan
{
    public partial class SoDoFormDashBroad : UserControl
    {
        public SoDoFormDashBroad()
        {
            InitializeComponent();

            //if (this.DesignMode) return;
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || this.DesignMode)
            {
                return;
            }

            // Cấu hình hiệu ứng cho cả 2 biểu đồ Cột
            cartesianChart1.AnimationsSpeed = TimeSpan.FromMilliseconds(500);
            cartesianChart1.Hoverable = true;

            if (cartesianChart2 != null)
            {
                cartesianChart2.AnimationsSpeed = TimeSpan.FromMilliseconds(500);
                cartesianChart2.Hoverable = true;
            }

            // Cấu hình Biểu đồ Tròn
            pieChart2.InnerRadius = 40; // Donut
            pieChart2.LegendLocation = LegendLocation.Bottom;
            pieChart2.AnimationsSpeed = TimeSpan.FromMilliseconds(500);

            pieChart1.InnerRadius = 40;
            pieChart1.LegendLocation = LegendLocation.Bottom;
            pieChart1.AnimationsSpeed = TimeSpan.FromMilliseconds(500);

            // [THÊM]: Cấu hình mặc định cho ComboBox
            cboThoiGian.SelectedIndex = 1; // Mặc định chọn "Tháng này" hoặc cái nào bạn thích
            cboThoiGian.SelectedIndexChanged += CboThoiGian_SelectedIndexChanged; // Gán sự kiện

            LoadAllCharts();
        }
        // [THÊM]: Sự kiện khi chọn thay đổi thời gian
        private void CboThoiGian_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAllCharts(); // Load lại dữ liệu khi đổi mốc thời gian
        }

        public void refreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refreshData);
                return;
            }
            LoadAllCharts();
        }

        private void LoadAllCharts()
        {
            if (FormMain.CurrentUser == null) return;
            // [THÊM]: Tính toán ngày bắt đầu (fromDate) và kết thúc (toDate)
            DateTime fromDate = DateTime.MinValue;
            DateTime toDate = DateTime.MaxValue;
            DateTime now = DateTime.Now; 


            switch (cboThoiGian.SelectedIndex)
            {
                case 0: // Tuần này (Giả sử thứ 2 là đầu tuần)
                    var dayOfWeek = now.DayOfWeek;
                    // Nếu hôm nay là CN (0) thì lùi về 6 ngày để ra thứ 2 tuần trước, ngược lại lùi dayOfWeek - 1
                    int diff = (dayOfWeek == DayOfWeek.Sunday) ? 6 : (int)dayOfWeek - 1;
                    fromDate = now.AddDays(-diff).Date; // 00:00:00 sáng thứ 2
                    toDate = fromDate.AddDays(7).AddSeconds(-1); // 23:59:59 chủ nhật
                    break;

                case 1: // Tháng này
                    fromDate = new DateTime(now.Year, now.Month, 1);
                    toDate = fromDate.AddMonths(1).AddSeconds(-1);
                    break;

                case 2: // Năm này
                    fromDate = new DateTime(now.Year, 1, 1);
                    toDate = fromDate.AddYears(1).AddSeconds(-1);
                    break;

                case 3: // Tất cả
                    fromDate = DateTime.MinValue;
                    toDate = DateTime.MaxValue;
                    break;
            }

            // [SỬA]: Truyền ngày tháng vào các hàm con
            UpdateChartChiPhi(fromDate, toDate);  // Cột Chi phí
            UpdateChartThuNhap(fromDate, toDate);// Cột Thu nhập
            UpdatePieChart_ChiPhi(fromDate, toDate);  // Tròn Chi phí
            UpdatePieChart_ThuNhap(fromDate, toDate);// Tròn Thu nhập


            UpdateMountainChart_ChiPhi(); // Biểu đồ miền Chi phí (Theo thời gian)
            UpdateMountainChart();        // Biểu đồ miền Thu nhập (Theo thời gian)
        }

        // --- BIỂU ĐỒ 1: CỘT CHI PHÍ (Theo Danh Mục) ---
        private void UpdateChartChiPhi(DateTime fromDate, DateTime toDate)
        {
            using (var db = new MyDbContext())
            {
                var rawData = db.ChiPhis
                    .Where(x => x.UserId == FormMain.CurrentUser.Id
                             && x.DateChiPhi >= fromDate && x.DateChiPhi <= toDate) // [THÊM]: Lọc ngày
                    .Select(x => new
                    {
                        TenMuc = (x.DanhMuc != null) ? x.DanhMuc.TenDanhMuc : "Khác",
                        SoTien = x.SoTien
                    })
                    .ToList();

                var chartData = rawData
                    .GroupBy(x => x.TenMuc)
                    .Select(g => new { Muc = g.Key, TongTien = g.Sum(x => x.SoTien) })
                    .ToList();

                // Vẽ lên cartesianChart1
                cartesianChart1.Series.Clear();
                cartesianChart1.AxisX.Clear();
                cartesianChart1.AxisY.Clear();

                var listTenMuc = new List<string>();
                var listGiaTri = new ChartValues<double>();

                foreach (var item in chartData)
                {
                    listTenMuc.Add(item.Muc);
                    listGiaTri.Add((double)item.TongTien);
                }

                cartesianChart1.Series.Add(new ColumnSeries
                {
                    Title = "Chi Phí",
                    Values = listGiaTri,
                    DataLabels = false,
                    LabelPoint = p => p.Y.ToString("N0"),
                    Fill = System.Windows.Media.Brushes.IndianRed // Màu Đỏ
                });

                cartesianChart1.AxisX.Add(new Axis 
                { Labels = listTenMuc,

                    ShowLabels = false,
                    Separator = new Separator { Step = 1 } });
                cartesianChart1.AxisY.Add(new Axis
                {
                    LabelFormatter = v => v.ToString("N0"),
                    MinValue = 0,
                    Separator = new Separator { StrokeThickness = 0.5, Stroke = System.Windows.Media.Brushes.LightGray }
                });
            }
        }

        // --- BIỂU ĐỒ 2: CỘT THU NHẬP (Theo Danh Mục) ---
        private void UpdateChartThuNhap(DateTime fromDate, DateTime toDate)
        {
            if (cartesianChart2 == null) return;

            using (var db = new MyDbContext())
            {
                var rawData = db.ThuNhaps
                    .Where(x => x.UserId == FormMain.CurrentUser.Id
                             && x.DateThuNhap >= fromDate && x.DateThuNhap <= toDate) // [THÊM]: Lọc ngày
                    .Select(x => new
                    {
                        TenMuc = (x.DanhMuc != null) ? x.DanhMuc.TenDanhMuc : "Khác",
                        SoTien = x.SoTien
                    })
                    .ToList();


                var chartData = rawData
                    .GroupBy(x => x.TenMuc)
                    .Select(g => new { Muc = g.Key, TongTien = g.Sum(x => x.SoTien) })
                    .ToList();

                // Vẽ lên cartesianChart2
                cartesianChart2.Series.Clear();
                cartesianChart2.AxisX.Clear();
                cartesianChart2.AxisY.Clear();

                var listTenMuc = new List<string>();
                var listGiaTri = new ChartValues<double>();

                foreach (var item in chartData)
                {
                    listTenMuc.Add(item.Muc);
                    listGiaTri.Add((double)item.TongTien);
                }

                cartesianChart2.Series.Add(new ColumnSeries
                {
                    Title = "Thu Nhập",
                    Values = listGiaTri,
                    DataLabels = false,
                    LabelPoint = p => p.Y.ToString("N0"),
                    Fill = System.Windows.Media.Brushes.LightSkyBlue
                });

                cartesianChart2.AxisX.Add(new Axis
                { Labels = listTenMuc,
                    ShowLabels = false,
                    Separator = new Separator { Step = 1 } });
                cartesianChart2.AxisY.Add(new Axis
                {
                    LabelFormatter = v => v.ToString("N0"),
                    MinValue = 0,
                    Separator = new Separator { StrokeThickness = 0.5, Stroke = System.Windows.Media.Brushes.LightGray }
                });
            }
        }

        // --- BIỂU ĐỒ 3: TRÒN CHI PHÍ (Theo Danh Mục) ---
        private void UpdatePieChart_ChiPhi(DateTime fromDate, DateTime toDate)
        {
            if (pieChart2 == null) return;

            using (var db = new MyDbContext())
            {
                var myColors = new List<System.Windows.Media.Color>
                {
                   System.Windows.Media.Colors.DarkRed,
                    System.Windows.Media.Colors.Firebrick,
                    System.Windows.Media.Colors.Red,
                    System.Windows.Media.Colors.IndianRed,
                    System.Windows.Media.Colors.LightCoral,
                    System.Windows.Media.Colors.Salmon,
                    System.Windows.Media.Colors.LightSalmon,
                    System.Windows.Media.Colors.MistyRose,
                    System.Windows.Media.Colors.RosyBrown

                };

                var chartData = db.ChiPhis
             .Where(x => x.UserId == FormMain.CurrentUser.Id
                      && x.DateChiPhi >= fromDate && x.DateChiPhi <= toDate) // [THÊM]: Lọc ngày
             .Select(x => new
             {
                 TenMuc = (x.DanhMuc != null) ? x.DanhMuc.TenDanhMuc : "Khác",
                 SoTien = x.SoTien
             })
             .ToList()
             .GroupBy(x => x.TenMuc)
             .Select(g => new { Muc = g.Key, TongTien = g.Sum(x => x.SoTien) })
             .ToList();

                decimal grandTotal = chartData.Sum(x => x.TongTien);

                pieChart2.Series.Clear();
                SeriesCollection series = new SeriesCollection();

                int i = 0;
                foreach (var item in chartData)
                {
                    var colorToUse = myColors[i % myColors.Count];

                    series.Add(new PieSeries
                    {
                        Title = item.Muc,
                        Values = new ChartValues<double> { (double)item.TongTien },
                        DataLabels = false,
                        LabelPoint = chartPoint => string.Format("{0:N0}", chartPoint.Y),
                        Fill = new System.Windows.Media.SolidColorBrush(colorToUse)
                    });
                    i++;
                }

                pieChart2.Series = series;
                lblTongTienChi.Text = "Tổng: " + grandTotal.ToString("N0") + " ₫";
            }
        }

        // --- BIỂU ĐỒ 4: TRÒN THU NHẬP (Theo Danh Mục) ---
        private void UpdatePieChart_ThuNhap(DateTime fromDate, DateTime toDate)
        {
            if (pieChart1 == null) return;

            using (var db = new MyDbContext())
            {
                var myColors = new List<System.Windows.Media.Color>
                {
                    System.Windows.Media.Colors.LightSkyBlue,
                    System.Windows.Media.Colors.Navy,
                    System.Windows.Media.Colors.LightBlue,
                    System.Windows.Media.Colors.DodgerBlue,
                    System.Windows.Media.Colors.CornflowerBlue,
                    System.Windows.Media.Colors.SkyBlue,
                    System.Windows.Media.Colors.AliceBlue,
                    System.Windows.Media.Colors.PowderBlue,
                    System.Windows.Media.Colors.DeepSkyBlue,
                    System.Windows.Media.Colors.RoyalBlue
                };

                var chartData = db.ThuNhaps
            .Where(x => x.UserId == FormMain.CurrentUser.Id
                     && x.DateThuNhap >= fromDate && x.DateThuNhap <= toDate) // [THÊM]: Lọc ngày
            .Select(x => new
            {
                TenMuc = (x.DanhMuc != null) ? x.DanhMuc.TenDanhMuc : "Khác",
                SoTien = x.SoTien
            })
            .ToList()
            .GroupBy(x => x.TenMuc)
            .Select(g => new { Muc = g.Key, TongTien = g.Sum(x => x.SoTien) })
            .ToList();

                decimal grandTotal = chartData.Sum(x => x.TongTien);

                pieChart1.Series.Clear();
                SeriesCollection series = new SeriesCollection();

                int i = 0;
                foreach (var item in chartData)
                {
                    var colorToUse = myColors[i % myColors.Count];

                    series.Add(new PieSeries
                    {
                        Title = item.Muc,
                        Values = new ChartValues<double> { (double)item.TongTien },
                        DataLabels = false,
                        LabelPoint = chartPoint => string.Format("{0:N0}", chartPoint.Y),
                        Fill = new System.Windows.Media.SolidColorBrush(colorToUse)
                    });
                    i++;
                }

                pieChart1.Series = series;
                lblTongThuNhap.Text = "Tổng: " + grandTotal.ToString("N0") + " ₫";
            }
        }

        // --- BIỂU ĐỒ MIỀN THU NHẬP 12 THÁNG (Không thay đổi vì nhóm theo Thời gian) ---
        private void UpdateMountainChart()
        {
            if (chartThuNhap12T == null) return;

            var gradientBrush = new System.Windows.Media.LinearGradientBrush
            {
                StartPoint = new System.Windows.Point(0, 0),
                EndPoint = new System.Windows.Point(0, 1)
            };
            gradientBrush.GradientStops.Add(new System.Windows.Media.GradientStop(System.Windows.Media.Color.FromRgb(33, 150, 243), 0));
            gradientBrush.GradientStops.Add(new System.Windows.Media.GradientStop(System.Windows.Media.Colors.Transparent, 1));

            using (var db = new MyDbContext())
            {
                DateTime oneYearAgo = DateTime.Today.AddMonths(-11);
                var currentUserId = FormMain.CurrentUser.Id;

                var rawData = db.ThuNhaps
                    .Where(x => x.UserId == currentUserId && x.DateThuNhap >= oneYearAgo)
                    .ToList()
                    .GroupBy(x => new { x.DateThuNhap.Year, x.DateThuNhap.Month })
                    .Select(g => new
                    {
                        ThoiGian = "T" + g.Key.Month,
                        SortDate = new DateTime(g.Key.Year, g.Key.Month, 1),
                        TongTien = g.Sum(x => x.SoTien)
                    })
                    .OrderBy(x => x.SortDate)
                    .ToList();

                var listThoiGian = new List<string>();
                var listGiaTri = new ChartValues<double>();

                foreach (var item in rawData)
                {
                    listThoiGian.Add(item.ThoiGian);
                    listGiaTri.Add((double)item.TongTien);
                }

                chartThuNhap12T.Series.Clear();
                chartThuNhap12T.Series.Add(new LineSeries
                {
                    Title = "Thu Nhập",
                    Values = listGiaTri,
                    LineSmoothness = 1,
                    PointGeometry = null,
                    AreaLimit = 0,
                    StrokeThickness = 2,
                    Stroke = System.Windows.Media.Brushes.DodgerBlue,
                    Fill = gradientBrush
                });

                chartThuNhap12T.AxisX.Clear();
                chartThuNhap12T.AxisX.Add(new Axis
                {
                    Labels = listThoiGian,
                    ShowLabels = true,
                    Separator = new Separator { Step = 1, StrokeThickness = 0 }
                });

                chartThuNhap12T.AxisY.Clear();
                chartThuNhap12T.AxisY.Add(new Axis
                {
                    LabelFormatter = v => v.ToString("N0"),
                    ShowLabels = true,
                    MinValue = 0,
                    Separator = new Separator { Stroke = System.Windows.Media.Brushes.LightGray, StrokeThickness = 0.5 }
                });

                chartThuNhap12T.LegendLocation = LegendLocation.None;
            }
        }

        // --- BIỂU ĐỒ MIỀN CHI PHÍ 12 THÁNG (Không thay đổi vì nhóm theo Thời gian) ---
        private void UpdateMountainChart_ChiPhi()
        {
            if (chartChiPhi12T == null) return;

            var gradientRed = new System.Windows.Media.LinearGradientBrush
            {
                StartPoint = new System.Windows.Point(0, 0),
                EndPoint = new System.Windows.Point(0, 1)
            };
            gradientRed.GradientStops.Add(new System.Windows.Media.GradientStop(System.Windows.Media.Color.FromRgb(255, 82, 82), 0));
            gradientRed.GradientStops.Add(new System.Windows.Media.GradientStop(System.Windows.Media.Colors.Transparent, 1));

            using (var db = new MyDbContext())
            {
                DateTime oneYearAgo = DateTime.Today.AddMonths(-11);
                var currentUserId = FormMain.CurrentUser.Id;

                var rawData = db.ChiPhis
                    .Where(x => x.UserId == currentUserId && x.DateChiPhi >= oneYearAgo)
                    .ToList()
                    .GroupBy(x => new { x.DateChiPhi.Year, x.DateChiPhi.Month })
                    .Select(g => new
                    {
                        ThoiGian = "T" + g.Key.Month,
                        SortDate = new DateTime(g.Key.Year, g.Key.Month, 1),
                        TongTien = g.Sum(x => x.SoTien)
                    })
                    .OrderBy(x => x.SortDate)
                    .ToList();

                var listThoiGian = new List<string>();
                var listGiaTri = new ChartValues<double>();

                foreach (var item in rawData)
                {
                    listThoiGian.Add(item.ThoiGian);
                    listGiaTri.Add((double)item.TongTien);
                }

                chartChiPhi12T.Series.Clear();
                chartChiPhi12T.Series.Add(new LineSeries
                {
                    Title = "Chi Phí",
                    Values = listGiaTri,
                    LineSmoothness = 1,
                    PointGeometry = null,
                    AreaLimit = 0,
                    StrokeThickness = 2,
                    Stroke = System.Windows.Media.Brushes.IndianRed,
                    Fill = gradientRed
                });

                chartChiPhi12T.AxisX.Clear();
                chartChiPhi12T.AxisX.Add(new Axis
                {
                    Labels = listThoiGian,
                    ShowLabels = true,
                    Separator = new Separator { Step = 1, StrokeThickness = 0 }
                });

                chartChiPhi12T.AxisY.Clear();
                chartChiPhi12T.AxisY.Add(new Axis
                {
                    LabelFormatter = v => v.ToString("N0"),
                    ShowLabels = true,
                    MinValue = 0,
                    Separator = new Separator { Stroke = System.Windows.Media.Brushes.LightGray, StrokeThickness = 0.5 }
                });

                chartChiPhi12T.LegendLocation = LegendLocation.None;
            }
        }

        // Các hàm sự kiện rỗng
        private void cartesianChart1_ChildChanged(object sender, System.Windows.Forms.Integration.ChildChangedEventArgs e) { }
        private void chiphipie_ChildChanged(object sender, System.Windows.Forms.Integration.ChildChangedEventArgs e) { }
        private void cartesianChart4_ChildChanged(object sender, System.Windows.Forms.Integration.ChildChangedEventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }

        private void cartesianChart2_ChildChanged(object sender, System.Windows.Forms.Integration.ChildChangedEventArgs e)
        {

        }
    }
}