using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using ChiTieuCaNhan.Data;
using Excel = Microsoft.Office.Interop.Excel;


namespace ChiTieuCaNhan
{
    public partial class Loc : UserControl
    {
        public Loc()
        {
            InitializeComponent();

            // Cấu hình mặc định
            if (cbLoai.Items.Count == 0)
                cbLoai.Items.AddRange(new object[] { "Thu Nhập", "Chi Phí", "Tất cả" });

            cbLoai.SelectedIndex = 2; // Chọn "Tất cả"
            cbThoiGian.SelectedIndex = 0;

            displayDanhMucSearch();
        }

        public void refreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refreshData);
                return;
            }
            displayDanhMucSearch();
            FormatSearchGridView();
        }

        private void FormatSearchGridView()
        {
            if (dataGridView1.Columns.Count > 0)
            {
                dataGridView1.AllowUserToResizeColumns = false;
                dataGridView1.ReadOnly = true;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // Ẩn cột ID
                if (dataGridView1.Columns["ID"] != null) dataGridView1.Columns["ID"].Visible = false;

                // Đặt tên cột hiển thị
                if (dataGridView1.Columns["DanhMuc"] != null) dataGridView1.Columns["DanhMuc"].HeaderText = "Danh Mục";

                
                if (dataGridView1.Columns["MoTa"] != null) dataGridView1.Columns["MoTa"].HeaderText = "Mô Tả";

                if (dataGridView1.Columns["SoTien"] != null) dataGridView1.Columns["SoTien"].HeaderText = "Số Tiền";
                if (dataGridView1.Columns["Loai"] != null) dataGridView1.Columns["Loai"].HeaderText = "Loại";

                if (dataGridView1.Columns["Ngay"] != null)
                {
                    dataGridView1.Columns["Ngay"].HeaderText = "Ngày";
                    dataGridView1.Columns["Ngay"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }
            }
        }

        // --- 1. TẢI DANH MỤC TỪ DB (EF) ---
        public void displayDanhMucSearch()
        {
            if (FormMain.CurrentUser == null) return;

            using (var db = new MyDbContext())
            {
                var listCat = db.DanhMucs
                    .Where(x => x.UserId == FormMain.CurrentUser.Id && x.TrangThai == "Hoạt động")
                    .Select(x => x.TenDanhMuc)
                    .Distinct()
                    .ToList();

                cbDanhmuc.Items.Clear();
                cbDanhmuc.Items.Add("Tất cả");
                cbDanhmuc.Items.AddRange(listCat.ToArray());

                cbDanhmuc.SelectedIndex = 0;
            }
        }

        // --- 2. NÚT TÌM KIẾM ---
        private void btnThem_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra đầu vào
            if (cbDanhmuc.SelectedIndex == -1)
            {
                FormThongBao.Show("Vui lòng chọn Danh Mục cần tìm", FormThongBao.Type.Info);
                return;
            }

            if (FormMain.CurrentUser == null) return;

            // 2. Lấy tham số
            string loaiCanTim = cbLoai.Text;
            string danhMucCanTim = cbDanhmuc.SelectedItem.ToString();
            DateTime startDate = dateBatDau.Value.Date;
            DateTime endDate = dateKetThuc.Value.Date.AddDays(1).AddTicks(-1);

            // 3. Truy vấn dữ liệu bằng EF
            using (var db = new MyDbContext())
            {
                var ketQuaChung = new List<DataTimKiem>();

                // --- TÌM CHI PHÍ ---
                if (loaiCanTim == "Chi Phí" || loaiCanTim == "Tất cả")
                {
                    var query = db.ChiPhis.Where(x => x.UserId == FormMain.CurrentUser.Id
                                                      && x.DateChiPhi >= startDate
                                                      && x.DateChiPhi <= endDate);

                    if (danhMucCanTim != "Tất cả")
                        query = query.Where(x => x.DanhMuc.TenDanhMuc == danhMucCanTim);

                    // Map sang class DataTimKiem
                    ketQuaChung.AddRange(query.ToList().Select(x => new DataTimKiem
                    {
                        ID = x.Id,
                        DanhMuc = x.DanhMuc != null ? x.DanhMuc.TenDanhMuc : "",

                       
                        MoTa = x.MoTa,

                        SoTien = x.SoTien.ToString("N0"),
                        Loai = "Chi Phí",
                        Ngay = x.DateChiPhi
                    }));
                }

                // --- TÌM THU NHẬP ---
                if (loaiCanTim == "Thu Nhập" || loaiCanTim == "Tất cả")
                {
                    var query = db.ThuNhaps.Where(x => x.UserId == FormMain.CurrentUser.Id
                                                       && x.DateThuNhap >= startDate
                                                       && x.DateThuNhap <= endDate);

                    if (danhMucCanTim != "Tất cả")
                        query = query.Where(x => x.DanhMuc.TenDanhMuc == danhMucCanTim);

                    ketQuaChung.AddRange(query.ToList().Select(x => new DataTimKiem
                    {
                        ID = x.Id,
                        DanhMuc = x.DanhMuc != null ? x.DanhMuc.TenDanhMuc : "",

                       
                        MoTa = x.MoTa,

                        SoTien = x.SoTien.ToString("N0"),
                        Loai = "Thu Nhập",
                        Ngay = x.DateThuNhap
                    }));
                }

                // 4. Hiển thị
                var danhSachKetQua = ketQuaChung.OrderByDescending(x => x.Ngay).ToList();
                dataGridView1.DataSource = danhSachKetQua;
                FormatSearchGridView();

                if (danhSachKetQua.Count > 0)
                {
                    FormThongBao.Show($"Tìm thấy {danhSachKetQua.Count} kết quả!", FormThongBao.Type.Success);
                }
                else
                {
                    FormThongBao.Show("Không tìm thấy dữ liệu nào!", FormThongBao.Type.Warning);
                }
            }
        }

        

        // --- 3. XUẤT EXCEL ---
        private void btnXoa_Click(object sender, EventArgs e)
        {
        
            // Lấy dữ liệu hiện tại từ DataGridView
            var listData = dataGridView1.DataSource as List<DataTimKiem>;

            if (listData == null || listData.Count == 0)
            {
                FormThongBao.Show("Không có dữ liệu để xuất!", FormThongBao.Type.Warning);
                return;
            }

            // Mở Form Preview Báo Cáo
            FrmXuatBaoCao frm = new FrmXuatBaoCao(listData);
            frm.ShowDialog(); // ShowDialog để chặn thao tác form dưới cho đến khi đóng báo cáo
        
        }

        private void label2_Click(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            dateBatDau.Value = DateTime.Now;
            dateKetThuc.Value = DateTime.Now;
        }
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
                DateTime thangTruoc = now.AddMonths(-1);
                dateBatDau.Value = new DateTime(thangTruoc.Year, thangTruoc.Month, 1);
                dateKetThuc.Value = new DateTime(thangTruoc.Year, thangTruoc.Month, DateTime.DaysInMonth(thangTruoc.Year, thangTruoc.Month));
            }
            else if (luaChon == "Năm nay")
            {
                dateBatDau.Value = new DateTime(now.Year, 1, 1); // 01/01
                dateKetThuc.Value = new DateTime(now.Year, 12, 31); // 31/12
            }
            // Nếu chọn "Tùy chọn" thì không làm gì cả, để user tự chỉnh
        }

    }
}