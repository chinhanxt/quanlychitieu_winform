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
    public partial class SoDoForm : UserControl
    {
        public SoDoForm()
        {
            InitializeComponent();


            if (this.DesignMode) return;

            // Cấu hình hiệu ứng cho cả 2 biểu đồ
            cartesianChart1.AnimationsSpeed = TimeSpan.FromMilliseconds(500);
            cartesianChart1.Hoverable = true;
           
            pieChart2.InnerRadius = 40; // Tạo lỗ tròn ở giữa (Donut)
            pieChart2.LegendLocation = LegendLocation.Bottom; // Chú thích nằm dưới
            pieChart2.AnimationsSpeed = TimeSpan.FromMilliseconds(500);
            pieChart2.Hoverable = true;


            // 2. Cấu hình Biểu đồ Tròn THU NHẬP

            pieChart1.InnerRadius = 40;
            pieChart1.LegendLocation = LegendLocation.Bottom;
            pieChart1.AnimationsSpeed = TimeSpan.FromMilliseconds(500);
            pieChart1.Hoverable = true;

            

            LoadAllCharts();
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

           
            UpdateChartChiPhi();//cot
            UpdateChartThuNhap();// cot
            UpdatePieChart_ChiPhi();  //tron
            UpdatePieChart_ThuNhap(); // tron
            //UpdateChart_ThuNhap12Thang();
            UpdateMountainChart_ChiPhi(); //Chiphi thang

            UpdateMountainChart(); //Thunhap thang
        }

        // --- BIỂU ĐỒ 1: CHI PHÍ (Dữ liệu từ bảng ChiPhis) ---
        private void UpdateChartChiPhi()
        {
            using (var db = new MyDbContext())
            {
                var rawData = db.ChiPhis
                    .Where(x => x.UserId == FormMain.CurrentUser.Id)
                    .ToList();

                var chartData = rawData
                    .Select(x => new
                    {
                        TenMuc = GetMucNameFromMoTa(x.MoTa),
                        SoTien = x.SoTien
                    })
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
                    DataLabels = true,
                    LabelPoint = p => p.Y.ToString("N0"),
                    Fill = System.Windows.Media.Brushes.IndianRed // Màu Đỏ cho Chi phí
                });

                cartesianChart1.AxisX.Add(new Axis { Labels = listTenMuc, Separator = new Separator { Step = 1 } });
                cartesianChart1.AxisY.Add(new Axis
                {
                    LabelFormatter = v => v.ToString("N0"),
                    MinValue = 0,
                    Separator = new Separator { StrokeThickness = 0.5, Stroke = System.Windows.Media.Brushes.LightGray }
                });
            }
        }

        // --- BIỂU ĐỒ 2: THU NHẬP (Dữ liệu từ bảng ThuNhaps) ---
        private void UpdateChartThuNhap()
        {
            // Nếu chưa có chart 2 thì bỏ qua
            if (cartesianChart2 == null) return;

            using (var db = new MyDbContext())
            {
                // 1. Lấy dữ liệu bảng THU NHẬP
                var rawData = db.ThuNhaps
                    .Where(x => x.UserId == FormMain.CurrentUser.Id)
                    .ToList();

                // 2. Xử lý tách chuỗi và Gom nhóm (Y hệt logic chi phí)
                var chartData = rawData
                    .Select(x => new
                    {
                        TenMuc = GetMucNameFromMoTa(x.MoTa),
                        SoTien = x.SoTien
                    })
                    .GroupBy(x => x.TenMuc)
                    .Select(g => new { Muc = g.Key, TongTien = g.Sum(x => x.SoTien) })
                    .ToList();

                // 3. Vẽ lên cartesianChart2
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
                    DataLabels = true,
                    LabelPoint = p => p.Y.ToString("N0"),
                    Fill = System.Windows.Media.Brushes.LightSkyBlue
                    // Màu Xanh lá cho Thu nhập
                });

                cartesianChart2.AxisX.Add(new Axis { Labels = listTenMuc, Separator = new Separator { Step = 1 } });
                cartesianChart2.AxisY.Add(new Axis
                {
                    LabelFormatter = v => v.ToString("N0"),
                    MinValue = 0,
                    Separator = new Separator { StrokeThickness = 0.5, Stroke = System.Windows.Media.Brushes.LightGray }
                });
            }
        }
        private void UpdatePieChart_ChiPhi() // tron
        {
            if (pieChart2 == null) return;

            using (var db = new MyDbContext())
            {
                pieChart2.SeriesColors = new ColorsCollection
                {
                    System.Windows.Media.Colors.Crimson,         // đỏ đậm
                    System.Windows.Media.Colors.LightCoral,     // đỏ nhạt rõ
                    System.Windows.Media.Colors.MistyRose,      // đỏ rất nhạt
                    System.Windows.Media.Colors.Salmon,         // đỏ cam tiêu chuẩn
                    System.Windows.Media.Colors.Pink,           // hồng chuẩn
                    System.Windows.Media.Colors.LavenderBlush,  // đỏ hồng cực nhạt
                    System.Windows.Media.Colors.LightPink,      // hồng nhạt
                    System.Windows.Media.Colors.PeachPuff,      // cam hồng nhạt
                    System.Windows.Media.Colors.LightSalmon,    // đỏ cam nhạt
                    System.Windows.Media.Colors.IndianRed    // đỏ trung bình




                };
                // Lấy dữ liệu và gom nhóm theo Mục
                var chartData = db.ChiPhis
                    .Where(x => x.UserId == FormMain.CurrentUser.Id)
                    .ToList() // Lấy về RAM để xử lý chuỗi
                    .Select(x => new { TenMuc = GetMucNameFromMoTa(x.MoTa), SoTien = x.SoTien })
                    .GroupBy(x => x.TenMuc)
                    .Select(g => new { Muc = g.Key, TongTien = g.Sum(x => x.SoTien) })
                    .ToList();

                // Tính tổng tiền để hiển thị ở giữa lỗ tròn
                decimal grandTotal = chartData.Sum(x => x.TongTien);


                // Tạo Series dữ liệu
                pieChart2.Series.Clear();
                SeriesCollection series = new SeriesCollection();


                foreach (var item in chartData)
                {
                    series.Add(new PieSeries
                    {
                        Title = item.Muc,
                        Values = new ChartValues<double> { (double)item.TongTien },
                        DataLabels = false,
                        LabelPoint = chartPoint => string.Format("{0:N0}", chartPoint.Y)
                        

                    });
                }

                pieChart2.Series = series;
                lblTongTienChi.Text = "Tổng: " + grandTotal.ToString("N0")+(" ₫");
            }
        }

        // --- HÀM 2: VẼ BIỂU ĐỒ TRÒN THU NHẬP ---
        private void UpdatePieChart_ThuNhap() // tron
        {
            if (pieChart1 == null) return;

            using (var db = new MyDbContext())
            {
                pieChart1.SeriesColors = new ColorsCollection
                    {
                    System.Windows.Media.Colors.LightSkyBlue,  // xanh trời nhạt
                    System.Windows.Media.Colors.Navy,           // xanh dương rất đậm
                    System.Windows.Media.Colors.LightBlue,      // xanh nhạt chuẩn
                    System.Windows.Media.Colors.DodgerBlue,    // xanh dương đậm sáng
                    System.Windows.Media.Colors.CornflowerBlue,// xanh dịu trung bình
                    System.Windows.Media.Colors.SkyBlue,        // xanh trời
                    System.Windows.Media.Colors.AliceBlue,      // xanh dương rất nhạt
                    System.Windows.Media.Colors.PowderBlue,     // xanh phấn
                    System.Windows.Media.Colors.DeepSkyBlue,   // xanh dương tươi
        
                    System.Windows.Media.Colors.RoyalBlue     // xanh đậm


                    };
                // Lấy dữ liệu và gom nhóm theo Mục
                var chartData = db.ThuNhaps
                    .Where(x => x.UserId == FormMain.CurrentUser.Id)
                    .ToList()
                    .Select(x => new { TenMuc = GetMucNameFromMoTa(x.MoTa), SoTien = x.SoTien })
                    .GroupBy(x => x.TenMuc)
                    .Select(g => new { Muc = g.Key, TongTien = g.Sum(x => x.SoTien) })
                    .ToList();

                decimal grandTotal = chartData.Sum(x => x.TongTien);

                pieChart1.Series.Clear();
                SeriesCollection series = new SeriesCollection();

                foreach (var item in chartData)
                {
                    series.Add(new PieSeries
                    {
                        Title = item.Muc,
                        Values = new ChartValues<double> { (double)item.TongTien },
                        DataLabels = false,
                        LabelPoint = chartPoint => string.Format("{0:N0}", chartPoint.Y)
                    });
                }

                pieChart1.Series = series;
                lblTongThuNhap.Text = "Tổng: " + grandTotal.ToString("N0") + (" ₫");
            }
        }
        
        private void UpdateMountainChart()
        {
            if (chartThuNhap12T == null) return;

            // 1. Tạo màu Gradient (Xanh nhạt dần xuống trong suốt)
            var gradientBrush = new System.Windows.Media.LinearGradientBrush
            {
                StartPoint = new System.Windows.Point(0, 0),
                EndPoint = new System.Windows.Point(0, 1)
            };

            // Dùng System.Windows.Media.Color để tránh nhầm với Color của WinForms
            gradientBrush.GradientStops.Add(new System.Windows.Media.GradientStop(System.Windows.Media.Color.FromRgb(33, 150, 243), 0));
            gradientBrush.GradientStops.Add(new System.Windows.Media.GradientStop(System.Windows.Media.Colors.Transparent, 1));

            using (var db = new MyDbContext())
            {
                // Lấy dữ liệu Thu Nhập 12 tháng (Ví dụ)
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

                // 2. Cấu hình Series dạng Núi
                chartThuNhap12T.Series.Clear();
                chartThuNhap12T.Series.Add(new LineSeries
                {
                    Title = "Thu Nhập",
                    Values = listGiaTri,

                    // --- CẤU HÌNH QUAN TRỌNG ĐỂ RA HÌNH NÚI ---
                    LineSmoothness = 1, // 1 = Đường cong mềm (0 = Gấp khúc)
                    PointGeometry = null, // null = Ẩn các dấu chấm tròn (Point) đi
                    AreaLimit = 0, // Tô màu phủ xuống trục hoành
                    StrokeThickness = 2, // Độ dày đường kẻ
                    Stroke = System.Windows.Media.Brushes.DodgerBlue, // Màu đường viền
                    Fill = gradientBrush // Màu nền Gradient đã tạo ở trên
                });

                // 3. Cấu hình trục
                chartThuNhap12T.AxisX.Clear();
                chartThuNhap12T.AxisX.Add(new Axis
                {
                    Labels = listThoiGian,
                    ShowLabels = true,
                    Separator = new Separator { Step = 1, StrokeThickness = 0 } // Ẩn lưới dọc
                });

                chartThuNhap12T.AxisY.Clear();
                chartThuNhap12T.AxisY.Add(new Axis
                {
                    LabelFormatter = v => v.ToString("N0"),
                    ShowLabels = true,
                    MinValue = 0,
                    // Lưới ngang mờ nhạt
                    Separator = new Separator { Stroke = System.Windows.Media.Brushes.LightGray, StrokeThickness = 0.5 }
                });

                // Tắt chú thích mặc định nếu muốn giống hình mẫu 100%
                chartThuNhap12T.LegendLocation = LegendLocation.None;
            }
        }
        private void UpdateMountainChart_ChiPhi()
        {
            // Kiểm tra xem đã kéo biểu đồ vào chưa
            if (chartChiPhi12T == null) return;

            // 1. Tạo màu Gradient ĐỎ NHẠT (IndianRed -> Transparent)
            var gradientRed = new System.Windows.Media.LinearGradientBrush
            {
                StartPoint = new System.Windows.Point(0, 0),
                EndPoint = new System.Windows.Point(0, 1)
            };
            // Màu ở đỉnh (Đỏ nhạt/Hồng đậm)
            gradientRed.GradientStops.Add(new System.Windows.Media.GradientStop(System.Windows.Media.Color.FromRgb(255, 82, 82), 0));
            // Màu ở đáy (Trong suốt)
            gradientRed.GradientStops.Add(new System.Windows.Media.GradientStop(System.Windows.Media.Colors.Transparent, 1));

            using (var db = new MyDbContext())
            {
                // Lấy dữ liệu Chi Phí 12 tháng gần nhất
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

                // 2. Cấu hình Series dạng Núi
                chartChiPhi12T.Series.Clear();
                chartChiPhi12T.Series.Add(new LineSeries
                {
                    Title = "Chi Phí",
                    Values = listGiaTri,

                    // Cấu hình đường cong và đổ màu
                    LineSmoothness = 1,
                    PointGeometry = null,
                    AreaLimit = 0,
                    StrokeThickness = 2,
                    Stroke = System.Windows.Media.Brushes.IndianRed, // Đường viền màu đỏ
                    Fill = gradientRed // Nền đỏ nhạt dần
                });

                // 3. Cấu hình trục (Giống hệt biểu đồ Thu nhập)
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
        // Hàm bổ trợ giữ nguyên
        private string GetMucNameFromMoTa(string fullMoTa)
        {
            if (string.IsNullOrEmpty(fullMoTa)) return "Khác";
            int index = fullMoTa.LastIndexOf('(');
            if (index > 0) return fullMoTa.Substring(0, index).Trim();
            return fullMoTa;
        }

        private void cartesianChart1_ChildChanged(object sender, System.Windows.Forms.Integration.ChildChangedEventArgs e) { }

        private void chiphipie_ChildChanged(object sender, System.Windows.Forms.Integration.ChildChangedEventArgs e)
        {

        }

        private void cartesianChart4_ChildChanged(object sender, System.Windows.Forms.Integration.ChildChangedEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}