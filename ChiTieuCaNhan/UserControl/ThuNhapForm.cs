using System;
using System.Collections.Generic;
using System.Data;
using System.Linq; // Bắt buộc
using System.Windows.Forms;
using ChiTieuCaNhan.Data;
using ChiTieuCaNhan.Models;

namespace ChiTieuCaNhan
{
    public partial class ThuNhapForm : UserControl
    {
        private int getID = 0;

        public ThuNhapForm()
        {
            InitializeComponent();
            displayDanhMuc();
            displayDataThuNhap();
        }

        public void refreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refreshData);
                return;
            }
            displayDanhMuc();
            displayDataThuNhap();
        }

        // --- 1. HIỂN THỊ DANH MỤC LÊN COMBOBOX ---
        public void displayDanhMuc()
        {
            if (FormMain.CurrentUser == null) return;

            using (var db = new MyDbContext())
            {
                // Lấy danh mục loại "Thu Nhập" và đang Hoạt động
                var listCat = db.DanhMucs
                    .Where(x => x.UserId == FormMain.CurrentUser.Id
                             && x.Loai == "Thu Nhập" 
                             && x.TrangThai == "Hoạt động")
                    .Select(x => x.TenDanhMuc)
                    .ToList();

                cbDanhmucThuNhap.Items.Clear();
                foreach (var item in listCat)
                {
                    cbDanhmucThuNhap.Items.Add(item);
                }

                if (cbDanhmucThuNhap.Items.Count > 0)
                    cbDanhmucThuNhap.SelectedIndex = 0;
            }
        }

        // --- 2. HIỂN THỊ DỮ LIỆU LÊN GRID 
        public void displayDataThuNhap()
        {
            if (FormMain.CurrentUser == null) return;

            using (var db = new MyDbContext())
            {
                // Kỹ thuật LINQ Projection: Format dữ liệu ngay khi lấy ra
                var listData = db.ThuNhaps
                    .Where(x => x.UserId == FormMain.CurrentUser.Id)
                    .ToList() // Lấy về RAM trước để xử lý format chuỗi bên dưới
                    .Select(x => new
                    {
                        ID = x.Id,
                        DanhMuc = x.DanhMuc.TenDanhMuc, // Lấy tên thông qua quan hệ bảng 

                      

                        // Format tiền tệ có dấu phẩy (VD: 100,000)
                        ThuNhap = x.SoTien.ToString("N0"),

                        MoTa = x.MoTa, 
                        Date = x.DateThuNhap
                    })
                    .ToList();

                dataGridView1.DataSource = listData;

                // Format cột Ngày tháng
                dataGridView1.Columns["Date"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }

            // Cấu hình giao diện Grid
            if (dataGridView1.Columns["ID"] != null) dataGridView1.Columns["ID"].FillWeight = 20;
            if (dataGridView1.Columns["DanhMuc"] != null) dataGridView1.Columns["DanhMuc"].FillWeight = 80;
            if (dataGridView1.Columns["ThuNhap"] != null) dataGridView1.Columns["ThuNhap"].FillWeight = 90;
            if (dataGridView1.Columns["MoTa"] != null) dataGridView1.Columns["MoTa"].FillWeight = 120;
            if (dataGridView1.Columns["Date"] != null) dataGridView1.Columns["Date"].FillWeight = 60;
            dataGridView1.Columns["DanhMuc"].HeaderText = "Danh Mục";
           
            dataGridView1.Columns["ThuNhap"].HeaderText = "Thu Nhập";
            dataGridView1.Columns["MoTa"].HeaderText = "Mô Tả";
            dataGridView1.Columns["Date"].HeaderText = "Ngày";
        }

        // --- 3. THÊM MỚI ---
        private void btnThemThuNhap_Click(object sender, EventArgs e)
        {
            //if (cbDanhmucThuNhap.SelectedIndex == -1 || txbThuNhap.Text == "")
            if (KiemTraNhapLieu() == false)
            {
                //MessageBox.Show("Vui lòng nhập đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                FormThongBao.Show("Vui lòng nhập đủ thông tin", FormThongBao.Type.Info);
                return;
            }

            try
            {
                using (var db = new MyDbContext())
                {
                    // Tìm ID của danh mục dựa trên tên đang chọn trong ComboBox
                    string selectedCatName = cbDanhmucThuNhap.SelectedItem.ToString();
                    var category = db.DanhMucs.FirstOrDefault(x => x.TenDanhMuc == selectedCatName && x.UserId == FormMain.CurrentUser.Id);

                    if (category == null)
                    {
                        //MessageBox.Show("Danh mục không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        FormThongBao.Show("Danh mục không tồn tại", FormThongBao.Type.Warning);
                        return;
                    }

                    var newItem = new ThuNhap()
                    {
                        UserId = FormMain.CurrentUser.Id,
                        DanhMucId = category.Id, // Quan trọng: Lưu ID danh mục

                        // Xử lý tiền tệ (Xóa dấu phẩy nếu user copy paste số có định dạng)
                        SoTien = decimal.Parse(txbThuNhap.Text.Replace(",", "")),
                        MoTa = txbMoTaThuNhap.Text.Trim(),

                        DateThuNhap = dateThuNhap.Value,
                        DateInsert = DateTime.Now
                    };

                    db.ThuNhaps.Add(newItem);
                    db.SaveChanges();

                    //MessageBox.Show("Đã thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    FormThongBao.Show("Đã thêm thành công", FormThongBao.Type.Success);
                    clearFields();
                    displayDataThuNhap();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- 4. CẬP NHẬT ---
        private void btnCapnhatThuNhap_Click(object sender, EventArgs e)
        {
            if (getID == 0)
            {
                //MessageBox.Show("Vui lòng chọn mục cần cập nhật!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                FormThongBao.Show("Vui lòng chọn mục cần cập nhật", FormThongBao.Type.Info);
                return;
            }

            if (FormThongBao.Show("Bạn có muốn cập nhật ID: " + getID + "?", FormThongBao.Type.Question) == DialogResult.Yes)
            //if (MessageBox.Show("Cập nhật ID: " + getID + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using (var db = new MyDbContext())
                {
                    var item = db.ThuNhaps.Find(getID);
                    if (item != null)
                    {
                        // Tìm lại ID danh mục mới (nếu user đổi danh mục)
                        string selectedCatName = cbDanhmucThuNhap.SelectedItem.ToString();
                        var category = db.DanhMucs.FirstOrDefault(x => x.TenDanhMuc == selectedCatName && x.UserId == FormMain.CurrentUser.Id);

                        if (category != null) item.DanhMucId = category.Id;

                        item.SoTien = decimal.Parse(txbThuNhap.Text.Replace(",", ""));
                        item.MoTa = txbMoTaThuNhap.Text.Trim();
                        item.DateThuNhap = dateThuNhap.Value;

                        db.SaveChanges();
                        //MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        FormThongBao.Show("Cập nhật thành công", FormThongBao.Type.Success);
                        clearFields();
                        displayDataThuNhap();
                    }
                }
            }
        }

        // --- 5. XÓA ---
        private void btnXoaThuNhap_Click(object sender, EventArgs e)
        {
            if (getID == 0)
            {
                //MessageBox.Show("Vui lòng chọn mục cần xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                FormThongBao.Show("Vui lòng chọn mục cần xóa", FormThongBao.Type.Info);

                return;
            }
            if (FormThongBao.Show("Bạn có chắc muốn xóa ID: " + getID + "?", FormThongBao.Type.Question) == DialogResult.Yes)
            //if (MessageBox.Show("Bạn có chắc muốn xóa ID: " + getID + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using (var db = new MyDbContext())
                {
                    var item = db.ThuNhaps.Find(getID);
                    if (item != null)
                    {
                        db.ThuNhaps.Remove(item);
                        db.SaveChanges();
                        //MessageBox.Show("Đã xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        FormThongBao.Show("Đã xóa thành công", FormThongBao.Type.Success);

                        clearFields();
                        displayDataThuNhap();
                    }
                }
            }
        }

        // --- CÁC HÀM BỔ TRỢ ---
        public void clearFields()
        {
            
            cbDanhmucThuNhap.SelectedIndex = -1;
            txbThuNhap.Text = "";
            txbMoTaThuNhap.Text = "";
            getID = 0;
        }

        private void btnCleanThuNhap_Click(object sender, EventArgs e)
        {
            clearFields();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                try
                {
                    getID = Convert.ToInt32(row.Cells["ID"].Value);
                    cbDanhmucThuNhap.SelectedItem = row.Cells["DanhMuc"].Value.ToString();



                    if (row.Cells["MoTa"].Value != null)
                    {
                        txbMoTaThuNhap.Text = row.Cells["MoTa"].Value.ToString();
                    }
                    else
                    {
                        txbMoTaThuNhap.Text = "";
                    }

                    // Xử lý hiển thị tiền (bỏ dấu phẩy để user sửa được)
                    string tienDisplay = row.Cells["ThuNhap"].Value.ToString();
                    txbThuNhap.Text = tienDisplay.Replace(",", "").Replace(".", ""); // Xóa format

                    dateThuNhap.Value = Convert.ToDateTime(row.Cells["Date"].Value);
                }
                catch
                {
                    // Bỏ qua lỗi nếu click vào vùng trống
                }
            }
        }
        private bool KiemTraNhapLieu()
        {
            bool hopLe = true;

            // --- 1. Kiểm tra DANH MỤC ---
            if (string.IsNullOrWhiteSpace(cbDanhmucThuNhap.Text))
            {
                lblErrDanhMuc.Text = "⚠ Vui lòng chọn tên danh mục";
                hopLe = false;
            }
            else
            {
                lblErrDanhMuc.Text = ""; // Xóa lỗi nếu đã nhập đúng
            }

            // --- 2. Kiểm tra LOẠI ---
            if (txbThuNhap.Text  == "")
            {
                lblErrLoai.Text = "⚠ Vui lòng nhập số tiền thu nhập";
                hopLe = false;
            }
            else
            {
                lblErrLoai.Text = "";
            }

            return hopLe;
        }
        private void txbThuNhap_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Chỉ cho nhập số và nút xóa
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        // Hàm rỗng
        private void dataGridView1_KeyPress(object sender, KeyPressEventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            dateThuNhap.Value = DateTime.Now;
        }
    }
}