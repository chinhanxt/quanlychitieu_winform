using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ChiTieuCaNhan.Data; 

namespace ChiTieuCaNhan
{
    public partial class CongCuForm : UserControl
    {
        public CongCuForm()
        {
            InitializeComponent();

            // Cấu hình giao diện
            SetupGridView(dgvChiTietThu);
            SetupGridView(dgvChiTietChi);
        }
        // Hàm trang trí bảng
        private void SetupGridView(DataGridView dgv)
        {
            dgv.AllowUserToResizeColumns = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AllowUserToAddRows = false;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.ReadOnly = true;
            dgv.BackgroundColor = Color.White;
            //dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10);
        }

        private void btnTinhToan_Click(object sender, EventArgs e)
        {
        }

        // Hàm logic đưa ra lời khuyên màu sắc
        private void DuaRaLoiKhuyen(decimal thu, decimal chi)
        {
            // Trường hợp chưa có dữ liệu thu
            if (thu == 0)
            {
                if (chi > 0)
                {
                    SetLoiKhuyen("CẢNH BÁO ĐỎ: Bạn đang tiêu tiền dự trữ (Không có thu nhập kỳ này)!", Color.Red);
                }
                else
                {
                    SetLoiKhuyen("Chưa có dữ liệu để phân tích.", Color.Black);
                }
                return;
            }

            // Tính tỷ lệ chi tiêu
            decimal tyLe = (chi / thu) * 100;

            if (chi > thu)
            {
                // Mức 1: Chi vượt Thu -> ĐỎ
                decimal vuot = chi - thu;
                SetLoiKhuyen($"BÁO ĐỘNG ĐỎ: Chi vượt Thu {vuot:N0}đ ({tyLe:N0}%).\nBạn đang thâm hụt ngân sách! Cần cắt giảm ngay các khoản mua sắm, ăn uống không thiết yếu.", Color.Red);
            }
            else if (chi == thu)
            {
                // Mức 2: Chi bằng Thu -> CAM ĐẬM
                SetLoiKhuyen("CẢNH BÁO: Không có dư (Kiếm bao nhiêu tiêu bấy nhiêu)!\nBạn không có khoản tích lũy nào. Hãy cố gắng tiết kiệm ít nhất 10% thu nhập.", Color.OrangeRed);
            }
            else if (tyLe >= 80)
            {
                // Mức 3: Chi >= 80% Thu -> VÀNG/CAM
                SetLoiKhuyen($"CẢNH BÁO RỦI RO: Mức chi tiêu cao ({tyLe:N0}% thu nhập).\nDư nợ an toàn thấp. Hãy xem lại bảng chi tiết bên cạnh để tối ưu lại.", Color.Orange);
            }
            else
            {
                // Mức 4: Chi < 80% Thu -> XANH
                decimal du = thu - chi;
                SetLoiKhuyen($"TÀI CHÍNH KHỎE MẠNH: Bạn chi tiêu hợp lý ({tyLe:N0}%).\nSố dư tích lũy: {du:N0}đ. Hãy duy trì hoặc đầu tư khoản này.", Color.ForestGreen);
            }
        }

        // Hàm phụ để set text và màu cho label lời khuyên
        private void SetLoiKhuyen(string text, Color color)
        {
            lblLoiKhuyen.Text = text;
            lblLoiKhuyen.ForeColor = color;
        }


        private void btnTinhToan_Click_1(object sender, EventArgs e)
        {
            if (FormMain.CurrentUser == null) return;

            // Lấy khoảng thời gian (Từ 0h ngày đầu đến 23h59 ngày cuối)
            DateTime fromDate = dateBatDau.Value.Date;
            DateTime toDate = dateKetThuc.Value.Date.AddDays(1).AddTicks(-1);

            using (var db = new MyDbContext())
            {
                // ================== 1. XỬ LÝ THU NHẬP ==================
                var rawThu = db.ThuNhaps
                    .Where(x => x.UserId == FormMain.CurrentUser.Id
                             && x.DateThuNhap >= fromDate && x.DateThuNhap <= toDate)
                    .ToList(); // Lấy dữ liệu thô

                // Tính Tổng Thu
                decimal tongThu = rawThu.Sum(x => x.SoTien);

                // Gom nhóm (Vd: Lương T1, Lương T2 -> Gom thành Lương)
                var detailThu = rawThu
                    .Select(x => new
                    {
                        //TenMuc = GetTenMuc(x.MoTa), // Hàm tách tên bỏ ngoặc ()
                        TenMuc = x.DanhMuc.TenDanhMuc,
                        SoTien = x.SoTien
                    })
                    .GroupBy(x => x.TenMuc)
                    .Select(g => new
                    {
                        NguonThu = g.Key,
                        TongTien = g.Sum(x => x.SoTien)
                    })
                    .OrderByDescending(x => x.TongTien)
                    .ToList();

                // ================== 2. XỬ LÝ CHI PHÍ ==================
                var rawChi = db.ChiPhis
                    .Where(x => x.UserId == FormMain.CurrentUser.Id
                             && x.DateChiPhi >= fromDate && x.DateChiPhi <= toDate)
                    .ToList();

                // Tính Tổng Chi
                decimal tongChi = rawChi.Sum(x => x.SoTien);

                // Gom nhóm chi phí
                var detailChi = rawChi
                    .Select(x => new
                    {
                        //TenMuc = GetTenMuc(x.MoTa),
                        TenMuc = x.DanhMuc.TenDanhMuc,
                        SoTien = x.SoTien
                    })
                    .GroupBy(x => x.TenMuc)
                    .Select(g => new
                    {
                        KhoanChi = g.Key,
                        TongTien = g.Sum(x => x.SoTien)
                    })
                    .OrderByDescending(x => x.TongTien)
                    .ToList();

                // ================== 3. HIỂN THỊ KẾT QUẢ ==================

                // Hiển thị số tổng
                lblTongThu.Text = tongThu.ToString("N0") + " đ";
                lblTongChi.Text = tongChi.ToString("N0") + " đ";

                decimal soDu = tongThu - tongChi;
                lblSoDu.Text = soDu.ToString("N0") + " đ";
                lblSoDu.ForeColor = soDu >= 0 ? Color.ForestGreen : Color.Red;

                // Hiển thị bảng chi tiết
                dgvChiTietThu.DataSource = detailThu;
                dgvChiTietThu.Columns["NguonThu"].HeaderText = "Danh Mục";
                dgvChiTietThu.Columns["TongTien"].HeaderText = "Số Tiền";
                dgvChiTietThu.Columns["TongTien"].DefaultCellStyle.Format = "N0";

                dgvChiTietChi.DataSource = detailChi;
                dgvChiTietChi.Columns["KhoanChi"].HeaderText = "Danh Mục";
                dgvChiTietChi.Columns["TongTien"].HeaderText = "Số Tiền";
                dgvChiTietChi.Columns["TongTien"].DefaultCellStyle.Format = "N0";

                // ================== 4. HỆ THỐNG TƯ VẤN (Logic chốt) ==================
                DuaRaLoiKhuyen(tongThu, tongChi);
            }
        
    }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void lblSoDu_Click(object sender, EventArgs e)
        {

        }

        private void lblTongChi_Click(object sender, EventArgs e)
        {

        }

        private void lblTongThu_Click(object sender, EventArgs e)
        {

        }

        private void dgvChiTietThu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvChiTietChi_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            dateBatDau.Value = DateTime.Now;
            dateKetThuc.Value = DateTime.Now;
        }
    }
}