using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using ChiTieuCaNhan.Data;
using ChiTieuCaNhan.Models;

namespace ChiTieuCaNhan
{
    public partial class ThemDanhMuc : UserControl
    {
        private int getID = 0;

        public ThemDanhMuc()
        {
            InitializeComponent();
            displayDanhMucList();
            
        }
       

        public void refreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refreshData);
                return;
            }
            displayDanhMucList();
        }

        public void displayDanhMucList()
        {
            if (FormMain.CurrentUser == null) return;

            using (var db = new MyDbContext())
            {
                
                var listData = db.DanhMucs
                    .Where(x => x.UserId == FormMain.CurrentUser.Id)
                    .Select(x => new
                    {
                        ID = x.Id,
                        DanhMuc = x.TenDanhMuc,
                        Loai = x.Loai,
                        TrangThai = x.TrangThai, 
                        Date = x.DateInsert
                    })
                    .ToList();

                dataGridView1.DataSource = listData;
                dataGridView1.Columns["Date"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }


            dataGridView1.AllowUserToResizeColumns = false;
          
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (dataGridView1.Columns["ID"] != null) dataGridView1.Columns["ID"].FillWeight = 40;
        
            dataGridView1.Columns["DanhMuc"].HeaderText = "Danh Mục";
            dataGridView1.Columns["Loai"].HeaderText = "Loại";
            dataGridView1.Columns["TrangThai"].HeaderText = "Trạng Thái";
            dataGridView1.Columns["Date"].HeaderText = "Ngày";
        
            // ...
        }

        // --- NÚT THÊM ---
        private void btnThem_Click(object sender, EventArgs e)
        {
            //if (tbDanhmuc.Text == "" || cbLoai.SelectedIndex == -1 || cbTrangthai.SelectedIndex == -1)
            if (KiemTraNhapLieu() == false)
            {
                //MessageBox.Show("Vui lòng nhập đầy đủ thông tin", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                FormThongBao.Show("Vui lòng nhập đầy đủ thông tin", FormThongBao.Type.Info);
                return;
            }

            try
            {
                using (var db = new MyDbContext())
                {
                    var newItem = new DanhMuc()
                    {
                        TenDanhMuc = tbDanhmuc.Text.Trim(),
                        Loai = cbLoai.SelectedItem.ToString(),
                        TrangThai = cbTrangthai.SelectedItem.ToString(), // Lưu thẳng chữ "Hoạt động"
                        DateInsert = DateTime.Now,
                        UserId = FormMain.CurrentUser.Id
                    };

                    db.DanhMucs.Add(newItem);
                    db.SaveChanges();

                    //MessageBox.Show("Đã thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    FormThongBao.Show("Đã thêm thành công", FormThongBao.Type.Success);
                    clearFields();
                    displayDanhMucList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- NÚT CẬP NHẬT ---
        private void btnCapnhat_Click(object sender, EventArgs e)
        {
            if (getID == 0)
            {
                //MessageBox.Show("Vui lòng chọn mục cần cập nhật", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                FormThongBao.Show("Vui lòng chọn mục cần cập nhật", FormThongBao.Type.Info);
                return;
            }



            if (FormThongBao.Show("Cập nhật ID: " + getID + "?", FormThongBao.Type.Question) == DialogResult.Yes)

            //if (MessageBox.Show("Cập nhật ID: " + getID + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using (var db = new MyDbContext())
                {
                    var item = db.DanhMucs.Find(getID);
                    if (item != null)
                    {
                        item.TenDanhMuc = tbDanhmuc.Text.Trim();
                        item.Loai = cbLoai.SelectedItem.ToString();
                        item.TrangThai = cbTrangthai.SelectedItem.ToString(); // Update thẳng string

                        db.SaveChanges();
                        //MessageBox.Show("Cập nhật xong!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        FormThongBao.Show("Cập nhật thành công", FormThongBao.Type.Success);
                        clearFields();
                        displayDanhMucList();
                    }
                }
            }
        }

        // --- NÚT XÓA
        private void btnXoa_Click(object sender, EventArgs e)
        {
           
            if (getID == 0)
            {
                FormThongBao.Show("Vui lòng chọn mục cần xóa", FormThongBao.Type.Info);
                return;
            }

            using (var db = new MyDbContext())
            {
                var danhMucCanXoa = db.DanhMucs.Find(getID);
                if (danhMucCanXoa == null) return;

                // 1. KIỂM TRA RÀNG BUỘC DỮ LIỆU
                // (Kiểm tra xem ID này có đang nằm trong bảng ChiPhi hoặc ThuNhap không)
                bool coDuLieuChi = db.ChiPhis.Any(x => x.DanhMucId == getID);
                bool coDuLieuThu = db.ThuNhaps.Any(x => x.DanhMucId == getID);

                if (coDuLieuChi || coDuLieuThu)
                {
                    // === CÓ DỮ LIỆU -> CHẶN LUÔN ===
                  
                    FormThongBao.Show("Đang có dữ liệu! Vui lòng chuyển sang 'Ngừng hoạt động'", FormThongBao.Type.Warning);

                    return; // Dừng lại, không thực hiện lệnh xóa
                }

                // === NẾU KHÔNG CÓ DỮ LIỆU (Sạch sẽ) -> CHO PHÉP XÓA ===
                if (FormThongBao.Show("Bạn chắc chắn muốn xóa vĩnh viễn?", FormThongBao.Type.Question) == DialogResult.Yes)
                {
                    db.DanhMucs.Remove(danhMucCanXoa);
                    db.SaveChanges();
                    FormThongBao.Show("Đã xóa thành công", FormThongBao.Type.Success);

                    clearFields();
                    displayDanhMucList();
                }
            }
        }

        public void clearFields()
        {
            tbDanhmuc.Text = "";
            cbLoai.SelectedIndex = -1;
            cbTrangthai.SelectedIndex = -1;
            getID = 0;
        }

        private void btnClean_Click(object sender, EventArgs e)
        {
            clearFields();
        }

        private void dataGridView1_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                getID = Convert.ToInt32(row.Cells["ID"].Value);
                tbDanhmuc.Text = row.Cells["DanhMuc"].Value.ToString();
                cbLoai.SelectedItem = row.Cells["Loai"].Value.ToString();
                cbTrangthai.SelectedItem = row.Cells["TrangThai"].Value.ToString(); // Load thẳng chữ lên combobox
            }
        }

        private bool KiemTraNhapLieu()
        {
            bool hopLe = true;

            // --- 1. Kiểm tra DANH MỤC ---
            if (string.IsNullOrWhiteSpace(tbDanhmuc.Text))
            {
                lblErrDanhMuc.Text = "⚠ Vui lòng nhập tên danh mục";
                hopLe = false;
            }
            else
            {
                lblErrDanhMuc.Text = ""; // Xóa lỗi nếu đã nhập đúng
            }

            // --- 2. Kiểm tra LOẠI ---
            if (cbLoai.SelectedIndex == -1)
            {
                lblErrLoai.Text = "⚠ Vui lòng chọn loại";
                hopLe = false;
            }
            else
            {
                lblErrLoai.Text = "";
            }

            // --- 3. Kiểm tra TRẠNG THÁI ---
            if (string.IsNullOrWhiteSpace(cbTrangthai.Text))
            {
                lblErrTrangThai.Text = "⚠ Trạng thái không được trống";
                hopLe = false;
            }
            else
            {
                lblErrTrangThai.Text = "";
            }

            return hopLe;
        }



        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}