using System;
using System.Linq;
using System.Windows.Forms;
using ChiTieuCaNhan.Data;
using ChiTieuCaNhan.Models;


namespace ChiTieuCaNhan
{
    public partial class UC_QuanLyUser : UserControl
    {
        int id = 0;

        public UC_QuanLyUser()
        {
           
            InitializeComponent();
            cbbRole.SelectedIndex = 0;
        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Kiểm tra chặn Design Mode (Ở đây lệnh này hoạt động rất chuẩn)
            if (this.DesignMode) return;

            // Giờ mới gọi load dữ liệu
            LoadData();
        }
        private void UC_QuanLyUser_Load(object sender, EventArgs e)
        {
            //LoadData();

        }

        // Hàm reload dữ liệu (để public để FormAdmin có thể gọi nếu cần)
        public void LoadData()
        {
            using (var db = new MyDbContext())
            {
                dgvUsers.DataSource = db.Users.Select(u => new
                {
                    u.Id,
                    u.Username,
                    u.Role,
                    TrangThai = u.IsLocked ? "Đã Khóa" : "Hoạt động",
                    u.IsLocked, // Cột ẩn để lấy dữ liệu
                    u.DateCreate
                }).ToList();
                if (dgvUsers.Columns["ID"] != null) dgvUsers.Columns["ID"].Visible = false;
                dgvUsers.Columns["Username"].HeaderText = "Tên Đăng Nhập";
                dgvUsers.Columns["Role"].HeaderText = "Quyền Hạn";
                dgvUsers.Columns["TrangThai"].HeaderText = "Trạng Thái";
                dgvUsers.Columns["DateCreate"].HeaderText = "Ngày Tạo";

                // 3. Ẩn cột IsLocked đi (vì đã có cột TrangThai hiện chữ rồi)
                dgvUsers.Columns["IsLocked"].Visible = false;

                // 4. Tự động giãn cột cho đẹp
                dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvUsers.Columns["DateCreate"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvUsers.Rows[e.RowIndex];
            if (row.IsNewRow) return;

            try
            {
                id = Convert.ToInt32(row.Cells["Id"].Value);
                txbUsername.Text = row.Cells["Username"].Value?.ToString();

                // Xử lý Role
                var roleVal = row.Cells["Role"].Value;
                cbbRole.SelectedItem = roleVal != null ? roleVal.ToString() : "User";

                // Xử lý Checkbox Khóa
                chkKhoaTaiKhoan.Checked = Convert.ToBoolean(row.Cells["IsLocked"].Value);

                txbPassword.Text = "";
                txbUsername.Enabled = false;
            }
            catch { id = 0; }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txbUsername.Text) || string.IsNullOrWhiteSpace(txbPassword.Text))
            {
                FormThongBao.Show("Thiếu thông tin!", FormThongBao.Type.Info); return;
            }

            try
            {
                using (var db = new MyDbContext())
                {
                    if (db.Users.Any(u => u.Username == txbUsername.Text))
                    {
                        FormThongBao.Show("Tên đã tồn tại!", FormThongBao.Type.Warning); return;
                    }

                    db.Users.Add(new User
                    {
                        Username = txbUsername.Text,
                        Password = SecurityHelper.HashPassword(txbPassword.Text),
                        Role = cbbRole.Text,
                        IsLocked = chkKhoaTaiKhoan.Checked,
                        DateCreate = DateTime.Now
                    });
                    db.SaveChanges();

                    FormThongBao.Show("Thêm thành công", FormThongBao.Type.Success);
                    LoadData(); Reset();
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (id == 0) return;
            try
            {
                using (var db = new MyDbContext())
                {
                    var user = db.Users.Find(id);
                    if (user == null) return;

                    // Chặn tự khóa chính mình
                    if (user.Id == FormMain.CurrentUser.Id && chkKhoaTaiKhoan.Checked)
                    {
                        FormThongBao.Show("Không được tự khóa chính mình!", FormThongBao.Type.Warning);
                        return;
                    }

                    user.Role = cbbRole.Text;
                    user.IsLocked = chkKhoaTaiKhoan.Checked;


                    // chỉ được lên admin khi có email
                    // Kiểm tra cbbox nếu = "admin"
                    // kiểm tra DB Email if =Null
                    // thì k cho cập nhật báp FormThongBao
                    if (cbbRole.Text == "Admin")
                    {
                        if (user.Email == null)
                        {
                            FormThongBao.Show("Tài Khoản Chưa Liên Kết Gmail!!!", FormThongBao.Type.Warning);
                            return;
                        } 
                            
                    }    





                    if (!string.IsNullOrEmpty(txbPassword.Text))
                        user.Password = SecurityHelper.HashPassword(txbPassword.Text);

                    db.SaveChanges();
                    FormThongBao.Show("Sửa thành công", FormThongBao.Type.Success);
                    LoadData(); Reset();
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (id == 0 || id == FormMain.CurrentUser.Id)
            {
                FormThongBao.Show("Không thể xóa user này", FormThongBao.Type.Warning); return;
            }

            if (FormThongBao.Show("Xóa user này?", FormThongBao.Type.Question) == DialogResult.Yes)
            {
                using (var db = new MyDbContext())
                {
                    if (db.DanhMucs.Any(x => x.UserId == id)) // Ví dụ kiểm tra ràng buộc
                    {
                        FormThongBao.Show("User đang có dữ liệu, không thể xóa!", FormThongBao.Type.Warning); return;
                    }

                    db.Users.Remove(db.Users.Find(id));
                    db.SaveChanges();
                    FormThongBao.Show("Đã xóa", FormThongBao.Type.Success);
                    LoadData(); Reset();
                }
            }
        }
        private void btnXemChiTiet_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra đã chọn user chưa (Biến id lấy từ sự kiện CellClick)
            if (id == 0)
            {
                FormThongBao.Show("Vui lòng chọn tài khoản cần xem!", FormThongBao.Type.Info);
                return;
            }

            // 2. Logic kiểm tra Role
            string roleDuocChon = cbbRole.Text; // Hoặc lấy từ dòng trong DataGridView

            // Nếu dòng đang chọn là Admin -> Chặn luôn
            if (roleDuocChon == "Admin")
            {
                FormThongBao.Show("Đây là tài khoản Admin. Bạn không thể xem chi tiết!", FormThongBao.Type.Warning);
                return;
            }

            // 3. Chuyển sang màn hình chi tiết
            // Lấy tên user để hiển thị cho đẹp
            string tenUser = txbUsername.Text;

            // Tìm Form cha (FormAdmin) để gọi hàm chuyển trang
            FormAdmin parentForm = this.ParentForm as FormAdmin;
            if (parentForm != null)
            {
                // Truyền ID và Tên sang UC mới
                UC_ChiTietUser ucChiTiet = new UC_ChiTietUser(id, tenUser);
                parentForm.AddUserControl(ucChiTiet);
            }
        }
        private void btnLamMoi_Click(object sender, EventArgs e) => Reset();

        void Reset()
        {
            txbUsername.Text = ""; txbPassword.Text = ""; id = 0;
            txbUsername.Enabled = true;
            chkKhoaTaiKhoan.Checked = false;
        }

       
    }
}