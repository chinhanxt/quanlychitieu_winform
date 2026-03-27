using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq; // Quan trọng để dùng LINQ
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ChiTieuCaNhan.Data;
using ChiTieuCaNhan.Models;
// Bỏ System.Data.SqlClient

namespace ChiTieuCaNhan
{
    public partial class ChiPhiForm : UserControl
    {
        private int getID = 0;

        public ChiPhiForm()
        {
            InitializeComponent();
            displayDanhMuc();
            displayDataChiPhi();
        }

        public void refreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refreshData);
                return;
            }
            displayDanhMuc();
            displayDataChiPhi();
        }

        // --- 1. HIỂN THỊ DANH MỤC (LỌC LOẠI "CHI") ---
        public void displayDanhMuc()
        {
            if (FormMain.CurrentUser == null) return;

            using (var db = new MyDbContext())
            {
                // Lấy danh mục loại "Chi" (hoặc "Chi Phí" tùy DB bạn lưu, check kỹ nhé)
                // Ở form ThemDanhMuc ta lưu là "Chi" nên ở đây lọc là "Chi"
                var listCat = db.DanhMucs
                    .Where(x => x.UserId == FormMain.CurrentUser.Id
                             && (x.Loai == "Chi Phí") 
                             && x.TrangThai == "Hoạt động")
                    .Select(x => x.TenDanhMuc)
                    .ToList();

                cbDanhMucChiPhi.Items.Clear();
                foreach (var item in listCat)
                {
                    cbDanhMucChiPhi.Items.Add(item);
                }

                if (cbDanhMucChiPhi.Items.Count > 0)
                    cbDanhMucChiPhi.SelectedIndex = 0;
            }
        }

        // --- 2. HIỂN THỊ DỮ LIỆU LÊN GRID (Thay thế DataChiPhi.cs) ---
        public void displayDataChiPhi()
        {
            if (FormMain.CurrentUser == null) return;

            using (var db = new MyDbContext())
            {
                var listData = db.ChiPhis
                    .Where(x => x.UserId == FormMain.CurrentUser.Id)
                    .ToList() // Lấy về RAM để xử lý format
                    .Select(x => new
                    {
                        ID = x.Id,
                        DanhMuc = x.DanhMuc != null ? x.DanhMuc.TenDanhMuc : "Không xác định", // Tránh lỗi null

                       

                        // Format tiền tệ
                        ChiPhi = x.SoTien.ToString("N0"),

                        MoTa = x.MoTa, // Cột Mô Tả grid để trống hoặc ẩn đi
                        Date = x.DateChiPhi
                    })
                    .ToList();

                dataGridView1.DataSource = listData;

                // Format cột Ngày tháng
                dataGridView1.Columns["Date"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }

           
            if (dataGridView1.Columns["ID"] != null) dataGridView1.Columns["ID"].FillWeight = 20;
            if (dataGridView1.Columns["DanhMuc"] != null) dataGridView1.Columns["DanhMuc"].FillWeight = 80;
           
            if (dataGridView1.Columns["ChiPhi"] != null) dataGridView1.Columns["ChiPhi"].FillWeight = 90;
            if (dataGridView1.Columns["MoTa"] != null) dataGridView1.Columns["MoTa"].FillWeight = 120; // Ẩn đi cho gọn
            if (dataGridView1.Columns["Date"] != null) dataGridView1.Columns["Date"].FillWeight = 60;
            dataGridView1.Columns["DanhMuc"].HeaderText = "Danh Mục";
          
            dataGridView1.Columns["ChiPhi"].HeaderText = "Chi Phí";
            dataGridView1.Columns["MoTa"].HeaderText = "Mô Tả";
            dataGridView1.Columns["Date"].HeaderText = "Ngày";
        }

        // --- 3. THÊM CHI PHÍ ---
        private void btnThemChiPhi_Click(object sender, EventArgs e)
        {
            //if (cbDanhMucChiPhi.SelectedIndex == -1 || txbChiPhi.Text == "")
            if (KiemTraNhapLieu() == false)
            {
                //MessageBox.Show("Vui lòng nhập đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                FormThongBao.Show("Vui lòng nhập đầy đủ thông tin", FormThongBao.Type.Info);
                return;
            }

            try
            {
                using (var db = new MyDbContext())
                {
                    // Tìm ID danh mục
                    string selectedCatName = cbDanhMucChiPhi.SelectedItem.ToString();
                    var category = db.DanhMucs.FirstOrDefault(x => x.TenDanhMuc == selectedCatName && x.UserId == FormMain.CurrentUser.Id);

                    if (category == null)
                    {
                        //MessageBox.Show("Danh mục không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        FormThongBao.Show("Danh mục không tồn tại", FormThongBao.Type.Warning);
                        return;
                    }

                    var newItem = new ChiPhi()
                    {
                        UserId = FormMain.CurrentUser.Id,
                        DanhMucId = category.Id,

                        // Xử lý tiền (Xóa dấu phẩy nếu có)
                        SoTien = decimal.Parse(txbChiPhi.Text.Replace(",", "").Replace(".", "")),

                        MoTa = txbMoTaChiPhi.Text.Trim(),

                        DateChiPhi = dateChiPhi.Value,
                        DateInsert = DateTime.Now
                    };

                    db.ChiPhis.Add(newItem);
                    db.SaveChanges();

                    //MessageBox.Show("Đã thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    FormThongBao.Show("Đã thêm thành công", FormThongBao.Type.Success);
                    clearFields();
                    displayDataChiPhi();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- 4. CẬP NHẬT ---
        private void btnCapnhatChiPhi_Click(object sender, EventArgs e)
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
                    var item = db.ChiPhis.Find(getID);
                    if (item != null)
                    {
                        string selectedCatName = cbDanhMucChiPhi.SelectedItem.ToString();
                        var category = db.DanhMucs.FirstOrDefault(x => x.TenDanhMuc == selectedCatName && x.UserId == FormMain.CurrentUser.Id);

                        if (category != null) item.DanhMucId = category.Id;

                        item.SoTien = decimal.Parse(txbChiPhi.Text.Replace(",", "").Replace(".", ""));
                        item.MoTa = txbMoTaChiPhi.Text.Trim();
                        item.DateChiPhi = dateChiPhi.Value;

                        db.SaveChanges();
                        //MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        FormThongBao.Show("Cập nhật thành công", FormThongBao.Type.Success);
                        clearFields();
                        displayDataChiPhi();
                    }
                }
            }
        }

        // --- 5. XÓA ---
        private void btnXoaChiPhi_Click(object sender, EventArgs e)
        {
            if (getID == 0)
            {
                //MessageBox.Show("Vui lòng chọn mục cần xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                FormThongBao.Show("Vui lòng chọn mục cần xóa", FormThongBao.Type.Info);
                return;
            }


            if (FormThongBao.Show("Bạn có chắc muốn xóa ID: " + getID + "?", FormThongBao.Type.Question) == DialogResult.Yes)
            //if (MessageBox.Show("Xóa ID: " + getID + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using (var db = new MyDbContext())
                {
                    var item = db.ChiPhis.Find(getID);
                    if (item != null)
                    {
                        db.ChiPhis.Remove(item);
                        db.SaveChanges();
                        //MessageBox.Show("Đã xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        FormThongBao.Show("Đã xóa thành công", FormThongBao.Type.Success);
                        clearFields();
                        displayDataChiPhi();
                    }
                }
            }
        }

        public void clearFields()
        {
            
            cbDanhMucChiPhi.SelectedIndex = -1;
            txbChiPhi.Text = "";
            txbMoTaChiPhi.Text = "";
            getID = 0;
        }

        private void btnCleanChiPhi_Click(object sender, EventArgs e)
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
                    cbDanhMucChiPhi.SelectedItem = row.Cells["DanhMuc"].Value.ToString();

                    if (row.Cells["MoTa"].Value != null)
                    {
                        txbMoTaChiPhi.Text = row.Cells["MoTa"].Value.ToString();
                    }
                    else
                    {
                        txbMoTaChiPhi.Text = "";
                    }

                    string tienDisplay = row.Cells["ChiPhi"].Value.ToString();
                    txbChiPhi.Text = tienDisplay.Replace(",", "").Replace(".", "");

                    dateChiPhi.Value = Convert.ToDateTime(row.Cells["Date"].Value);
                }
                catch { }
            }
        }
        private bool KiemTraNhapLieu()
        {
            bool hopLe = true;

            // --- 1. Kiểm tra DANH MỤC ---
            if (string.IsNullOrWhiteSpace(cbDanhMucChiPhi.Text))
            {
                lblErrDanhMuc.Text = "⚠ Vui lòng chọn tên danh mục";
                hopLe = false;
            }
            else
            {
                lblErrDanhMuc.Text = ""; // Xóa lỗi nếu đã nhập đúng
            }

            // --- 2. Kiểm tra LOẠI ---
            if (txbChiPhi.Text == "")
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
        private void txbChiPhi_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        // Hàm rỗng
        private void txbChiPhi_TextChanged(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            dateChiPhi.Value = DateTime.Now;
        }
    }
}