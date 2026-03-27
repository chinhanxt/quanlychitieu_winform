using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChiTieuCaNhan
{
    public partial class Main : Form
    {
        List<UserControl> _danhSachTab;
        // 1. Khai báo biến này ở đầu class Form để lưu danh sách nút
        Button[] listMenuButtons;

        public Main()
        {
            InitializeComponent();
            displayUsername();

            CaiDatMauHover(btnHome, btnDanhmuc, btnThunhap, btnChiphi,btnSoDo,btnFind, btnCongCu );

            _danhSachTab = new List<UserControl>()
                {
                    trangChuForm1,
                    themDanhMuc1,
                    thuNhapForm1,
                    chiPhiForm1,
                    soDoFormDashBroad1,
                    loc1,
                    congCuForm1,
                    thongTinAdmin1,
                    ucNhapLieuAI1,
                    ucTroLyTaiChinh1    ,
                    ucCaiDat1
                };
            ucTroLyTaiChinh1.Visible = false;
            ucCaiDat1.Visible= false;
        }
        private void ChuyenTab(UserControl tabCanHien)
        {
            //// A. ẨN/HIỆN TAB
            //foreach (var tab in _danhSachTab)
            //{
            //    // Tab nào trùng với tab cần hiện thì True (Hiện), còn lại False (Ẩn)
            //    // Code này thay thế cho 10 dòng .Visible = false thủ công của bạn
            //    tab.Visible = (tab == tabCanHien);
            //}

            //// B. XỬ LÝ NÚT AI (Theo yêu cầu của bạn)
            //// Nếu tab đang chọn LÀ tab AI -> Ẩn nút AI
            //// Nếu tab đang chọn KHÔNG PHẢI tab AI -> Hiện nút AI
            //btnAI.Visible = (tabCanHien != ucNhapLieuAI1);

            //// C. LOAD DỮ LIỆU (Nếu là tab AI)
            //if (tabCanHien == ucNhapLieuAI1)
            //{
            //    var aiForm = ucNhapLieuAI1 as ucNhapLieuAI;
            //    if (aiForm != null) aiForm.refreshData();
            //}


            // --- A. ẨN/HIỆN TAB ---
            foreach (var tab in _danhSachTab)
            {
                // Tab nào trùng với tab cần hiện thì True (Hiện), còn lại False (Ẩn)
                tab.Visible = (tab == tabCanHien);

                // Mẹo: Đưa tab hiện tại lên trước để đảm bảo nó đè lên các thành phần cũ
                if (tab.Visible) tab.BringToFront();
            }

            // --- B. XỬ LÝ NÚT AI ---
            // Nếu đang ở tab AI thì ẩn nút AI đi, còn ở các tab khác thì hiện lên
            //bool hienNutAI = (tabCanHien != ucNhapLieuAI1 && tabCanHien != thongTinAdmin1);
            //btnAI.Visible = hienNutAI;
            // 1. Tạo danh sách các tab cần ẨN nút AI
            var cacTabCanAnNut = new List<UserControl> { ucNhapLieuAI1, thongTinAdmin1 };

            // 2. Nếu tab hiện tại KHÔNG nằm trong danh sách trên -> Thì hiện nút
            bool hienNutAI = !cacTabCanAnNut.Contains(tabCanHien);

            btnAI.Visible = hienNutAI;
            texAI.Visible = hienNutAI;

            // --- C. CHỐT HẠ: ĐƯA NÚT AI NỔI LÊN TRÊN CÙNG ---
            // Đây là đoạn code "Cách 2" ở câu trước. 
            // Sau khi tab hiện lên rồi, bắt buộc lôi nút AI lên lại mặt tiền nếu nó đang visible
            if (btnAI.Visible)
            {
                btnAI.BringToFront();
            }
            if (texAI.Visible)
            {
                texAI.BringToFront();
            }

            // --- D. LOAD DỮ LIỆU (Riêng cho tab AI) ---
            if (tabCanHien == ucNhapLieuAI1)
            {
                // Ép kiểu sang class ucNhapLieuAI để gọi hàm refreshData
                if (ucNhapLieuAI1 is ucNhapLieuAI aiForm)
                {
                    aiForm.refreshData();
                }
            }
        }
        

        public void displayUsername()
        {
            // --- THAY ĐỔI Ở ĐÂY ---
            // Kiểm tra xem có người đăng nhập chưa để tránh lỗi null
            if (FormMain.CurrentUser != null)
            {
                // Lấy Username từ đối tượng User đang đăng nhập
                string getUsername = FormMain.CurrentUser.Username;

                // Xử lý viết hoa chữ cái đầu (Giữ nguyên logic của bạn)
                if (!string.IsNullOrEmpty(getUsername))
                {
                    Username.Text = "Xin chào, " + getUsername.Substring(0, 1).ToUpper() + getUsername.Substring(1);
                }
            }
            else
            {
                Username.Text = "Xin chào, Khách";
            }
        }

        // --- NÚT ĐĂNG XUẤT ---
        private void btnOut_Click(object sender, EventArgs e)
        {
            if (FormThongBao.Show("Bạn chắc chắn muốn thoát?", FormThongBao.Type.Question) == DialogResult.Yes)
            {
                // Xóa phiên đăng nhập hiện tại
                FormMain.CurrentUser = null;

                FormMain Login = new FormMain();
                Login.Show();
                this.Hide();
            }
        }

        // --- CÁC NÚT ĐIỀU HƯỚNG (Giữ nguyên logic của bạn) ---
        // Logic này không ảnh hưởng bởi DB, nó chỉ ẩn hiện UserControl nên dùng lại được 100%

        private void close_Click(object sender, EventArgs e)
        {
            if (FormThongBao.Show("Bạn chắc chắn muốn thoát?", FormThongBao.Type.Question) == DialogResult.Yes)
                Application.Exit();
            
        }


        private void CaiDatMauHover(params Button[] listButtons)
        {
            listMenuButtons = listButtons; // Lưu lại để nút AI dùng

            foreach (Button btn in listButtons)
            {
                btn.FlatStyle = FlatStyle.Flat; // Bắt buộc phải để Flat mới ăn màu
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 50, 50);
                btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 30, 30);
                btn.FlatAppearance.BorderSize = 0; // (Tuỳ chọn) Bỏ viền cho đẹp

                btn.Click += (s, e) =>
                {
                    // Reset tất cả về trong suốt
                    foreach (var b in listButtons) b.BackColor = Color.Transparent;
                    // Tô màu nút vừa bấm
                    btn.BackColor = Color.FromArgb(70, 70, 70);
                };
            }

        }
      

        // Biến để lưu nút đang được chọn (lúc đầu chưa chọn gì thì nó null)
        private Button btnDangChon = null;

        // Hàm đổi màu siêu ngắn
        private void HienThiMau(Button btn)
        {
            // 1. Nếu trước đó có nút nào đang sáng, thì trả nó về màu đen/trong suốt
            if (btnDangChon != null) btnDangChon.BackColor = Color.Transparent;

            // 2. Gán nút hiện tại là nút đang chọn và đổi màu nó
            btnDangChon = btn;
            btnDangChon.BackColor = Color.FromArgb(50, 50, 50);// Chọn màu bạn thích

        }

        // Trang Chủ
        private void button1_Click(object sender, EventArgs e)
        {
            //btnHome.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 50, 50);
            HienThiMau(sender as Button);
            //trangChuForm1.Visible = true;
            //themDanhMuc1.Visible = false;
            //thuNhapForm1.Visible = false;
            //chiPhiForm1.Visible = false;
            //soDoFormDashBroad1.Visible = false;
            //loc1.Visible = false;
            //congCuForm1.Visible = false;
            //thongTinAdmin1.Visible = false;

            //ucNhapLieuAI1.Visible = false;


            //btnAI.Visible = !ucNhapLieuAI1.Visible;
            ChuyenTab(trangChuForm1);

            TrangChuForm hForm = trangChuForm1 as TrangChuForm;
            if (hForm != null) hForm.refreshData();
            
        }

        // Danh Mục
        private void btnDanhmuc_Click(object sender, EventArgs e)
        {
            HienThiMau(sender as Button);
            //trangChuForm1.Visible = false;
            //themDanhMuc1.Visible = true;
            //thuNhapForm1.Visible = false;
            //chiPhiForm1.Visible = false;
            //soDoFormDashBroad1.Visible = false;
            //loc1.Visible = false;
            //congCuForm1.Visible = false;
            //thongTinAdmin1.Visible = false;

            //ucNhapLieuAI1.Visible = false;

            //btnAI.Visible = !ucNhapLieuAI1.Visible;
            ChuyenTab(themDanhMuc1);

            ThemDanhMuc cForm = themDanhMuc1 as ThemDanhMuc;
            if (cForm != null) cForm.refreshData();
        }

        // Thu Nhập
        private void btnThunhap_Click(object sender, EventArgs e)
        {
            HienThiMau(sender as Button);
            //trangChuForm1.Visible = false;
            //themDanhMuc1.Visible = false;
            //thuNhapForm1.Visible = true;
            //chiPhiForm1.Visible = false;
            //soDoFormDashBroad1.Visible = false;
            //loc1.Visible = false;
            //congCuForm1.Visible = false;
            //thongTinAdmin1.Visible = false;

            //btnAI.Visible = !ucNhapLieuAI1.Visible;
            //ucNhapLieuAI1.Visible = false;
            ChuyenTab(thuNhapForm1);

            ThuNhapForm iForm = thuNhapForm1 as ThuNhapForm;
            if (iForm != null) iForm.refreshData();
           
        }

        // Chi Phí
        private void btnChiphi_Click(object sender, EventArgs e)
        {
            HienThiMau(sender as Button);
            //trangChuForm1.Visible = false;
            //themDanhMuc1.Visible = false;
            //thuNhapForm1.Visible = false;
            //chiPhiForm1.Visible = true;
            //soDoFormDashBroad1.Visible = false;
            //loc1.Visible = false;
            //congCuForm1.Visible = false;
            //thongTinAdmin1.Visible = false;

            //btnAI.Visible = !ucNhapLieuAI1.Visible;
            //ucNhapLieuAI1.Visible = false;
            ChuyenTab(chiPhiForm1);

            ChiPhiForm eForm = chiPhiForm1 as ChiPhiForm;
            if (eForm != null) eForm.refreshData();
         
        }

        // Sơ Đồ
        private void btnSoDo_Click(object sender, EventArgs e)
        {
            HienThiMau(sender as Button);
            //trangChuForm1.Visible = false;
            //themDanhMuc1.Visible = false;
            //thuNhapForm1.Visible = false;
            //chiPhiForm1.Visible = false;
            //soDoFormDashBroad1.Visible = true;
            //loc1.Visible = false;
            //congCuForm1.Visible = false;
            //thongTinAdmin1.Visible = false;
            //btnAI.Visible = !ucNhapLieuAI1.Visible;
            //ucNhapLieuAI1.Visible = false;

            ChuyenTab(soDoFormDashBroad1);

            SoDoFormDashBroad sForm = soDoFormDashBroad1 as SoDoFormDashBroad;
            if (sForm != null) sForm.refreshData();
        }

        // Tìm Kiếm (Lọc)
        private void btnFind_Click(object sender, EventArgs e)
        {
            HienThiMau(sender as Button);
            //trangChuForm1.Visible = false;
            //themDanhMuc1.Visible = false;
            //thuNhapForm1.Visible = false;
            //chiPhiForm1.Visible = false;
            //soDoFormDashBroad1.Visible = false;
            //loc1.Visible = true;
            //congCuForm1.Visible = false;
            //thongTinAdmin1.Visible = false;
            //ucNhapLieuAI1.Visible = false;
            //btnAI.Visible = !ucNhapLieuAI1.Visible;
            ChuyenTab(loc1);

            Loc lForm = loc1 as Loc;
            if (lForm != null) lForm.refreshData();
        }

        // Các event rỗng
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void trangChuForm1_Load(object sender, EventArgs e) { }

        private void btnCongCu_Click(object sender, EventArgs e)
        {
            HienThiMau(sender as Button);
            ChuyenTab(congCuForm1);

            //trangChuForm1.Visible = false;
            //themDanhMuc1.Visible = false;
            //thuNhapForm1.Visible = false;
            //chiPhiForm1.Visible = false;
            //soDoFormDashBroad1.Visible = false;
            //loc1.Visible = false;
            //congCuForm1.Visible = true;
            //thongTinAdmin1.Visible = false;
            //ucNhapLieuAI1.Visible = false;
            //btnAI.Visible = !ucNhapLieuAI1.Visible;
            //CongCuForm cForm = congCuForm1 as CongCuForm;
            //if (cForm != null) cForm.refreshData();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            // 1. Ẩn tất cả các form khác
            //trangChuForm1.Visible = false;
            //themDanhMuc1.Visible = false;
            //thuNhapForm1.Visible = false;
            //chiPhiForm1.Visible = false;
            //soDoFormDashBroad1.Visible = false;
            //loc1.Visible = false;
            //congCuForm1.Visible = false;
            //thongTinAdmin1.Visible = true;
            //ucNhapLieuAI1.Visible = false;

            //btnAI.Visible = !ucNhapLieuAI1.Visible;

            ChuyenTab(thongTinAdmin1);

            // 3. Load lại dữ liệu (để đảm bảo tên hiển thị đúng)
            ThongTinAdmin adminForm = thongTinAdmin1 as ThongTinAdmin;
            if (adminForm != null) adminForm.refreshData();
        }

        private void btnAI_Click(object sender, EventArgs e)
        {

            if (listMenuButtons != null)
                foreach (var b in listMenuButtons) b.BackColor = Color.Transparent;
            //trangChuForm1.Visible = false;
            //themDanhMuc1.Visible = false;
            //thuNhapForm1.Visible = false;
            //chiPhiForm1.Visible = false;
            //soDoFormDashBroad1.Visible = false;
            //loc1.Visible = false;
            //congCuForm1.Visible = false;
            //thongTinAdmin1.Visible = false;
            //ucNhapLieuAI1.Visible = true;

            //// Khi ucNhapLieuAI1 đang hiển thị (true) → ẨN nút
            //btnAI.Visible = !ucNhapLieuAI1.Visible;
            ChuyenTab(ucNhapLieuAI1);


            ucNhapLieuAI AIform = ucNhapLieuAI1 as ucNhapLieuAI;
            if (AIform != null) AIform.refreshData();
        }
        public void MoManHinhTroLy()
        {
            ChuyenTab(ucTroLyTaiChinh1);
            
        }
        public void ManHinhKey()
        {
            ChuyenTab(ucCaiDat1);

        }

        private void btnCaiDat_Click(object sender, EventArgs e)
        {
            
        }

    }
}