using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ChiTieuCaNhan.Data;   // Namespace chứa MyDbContext
using ChiTieuCaNhan.Models; // Namespace chứa Models
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ChiTieuCaNhan
{
    public partial class ucNhapLieuAI : UserControl
    {

        // Biến để nhớ ID đang chọn sửa
        private int _idDangChon = -1;
        // Biến để nhớ loại lúc chưa sửa (để biết nếu user đổi từ Thu -> Chi)
        private string _loaiGoc = "";

        // --- 1. CẤU HÌNH HỆ THỐNG ---
        //private const string API_KEY = "AIzaSyBWGXx8h9Hjic_WxbvWec8rLcm_RSb0ikU";

        private readonly string[] _systemKeys = new string[]
            {
                //"AIzaSyAnpsBk4DVp7Io5woXkM4x_TdsD3hPm80I",       // Key 1 (Ưu tiên dùng)
                //"AIzaSyC4VKVfMQ0Br7KnJNjeQygT5h-LDmQPb40",       // Key 2 (Dự phòng)
                //"AIzaSyAhLjiYR-7Vyme9UYmAas8vgERL9Gv3Mq8"        // Key 3 (Dự phòng tiếp theo...)

                "AIzaSyCeq1InAFs4LFZNdm7Mmyjj1mQ5kcepLnM",
                "AIzaSyCbNnwhZqwsQcTwCL7j5hN0ZvfIfPdryP8",
                "AIzaSyBzxUxFTEOaAA5p68yGGXir3zoOrGzmSdM"

            };
        private List<string> LayDanhSachKeyHoatDong()
        {
            string userKey = Properties.Settings.Default.UserApiKey;
            // Nếu User có key -> Dùng key User. Ngược lại dùng list hệ thống.
            if (!string.IsNullOrEmpty(userKey)) return new List<string> { userKey };
            return _systemKeys.ToList();
        }

        private int _keyIndex = 0; // Biến nhớ xem đang dùng Key nào
        private const string MODEL_URL = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={0}";
        private static readonly HttpClient client = new HttpClient();


        public ucNhapLieuAI()
        {
            InitializeComponent();

            SetupComboBoxes();
            btnXoaAnh.Visible = false;

            // Load dữ liệu ngay khi mở form
            LoadHienThi();



        }
        public void refreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refreshData);
                return;
            }
            LoadHienThi();
            ResetGiaoDienMacDinh();

        }
        private void ucNhapLieuAI_Load(object sender, EventArgs e)
        {

        }

        // --- [MỚI] HÀM CÀI ĐẶT COMBOBOX VÀ SỰ KIỆN ---
        private void SetupComboBoxes()
        {
            // 1. Setup ComboBox Lọc (cbLoc)
            if (cbLoc != null)
            {
                cbLoc.Items.Clear();
                cbLoc.Items.Add("Tất cả");
                cbLoc.Items.Add("Thu Nhập");
                cbLoc.Items.Add("Chi Phí");
                cbLoc.SelectedIndex = 0; // Mặc định chọn "Tất cả"
                // Gán sự kiện: Khi chọn xong thì tự chạy lại hàm Load
                cbLoc.SelectedIndexChanged += (s, e) => LoadHienThi();
            }

            // 2. Setup ComboBox Sắp Xếp (cbSapXep)
            if (cbSapXep != null)
            {
                cbSapXep.Items.Clear();
                cbSapXep.Items.Add("Mới nhất");
                cbSapXep.Items.Add("Tháng này");
                cbSapXep.SelectedIndex = 0; // Mặc định chọn "Mới nhất"
                // Gán sự kiện: Khi chọn xong thì tự chạy lại hàm Load
                cbSapXep.SelectedIndexChanged += (s, e) => LoadHienThi();
            }
        }

        // --- 2. LOGIC GỌI AI (CORE) ---
        private async Task<List<KetQuaAI>> PhanTichGiaoDich(string input, int retryCount = 0)
        {
            var activeKeys = LayDanhSachKeyHoatDong();

            // 1. Check dừng
            if (retryCount >= activeKeys.Count)
            {
                string msg = (activeKeys.Count == 1) ? "Key cá nhân lỗi!" : "Hệ thống bận!";
                FormThongBao.Show(msg, FormThongBao.Type.Error);
                return null;
            }

            // 2. Lấy dữ liệu danh mục
            string strListDM = "";
            using (var db = new MyDbContext())
            {
                var list = db.DanhMucs.Where(x => x.UserId == FormMain.CurrentUser.Id).Select(x => x.TenDanhMuc).ToList();
                strListDM = (list.Count > 0) ? string.Join(", ", list) : "Chưa có";
            }
            var prompt = $@"
                Vai trò: Kế toán thông minh. Ngày: {DateTime.Now:dd/MM/yyyy}.
                DANH SÁCH DANH MỤC HIỆN CÓ: [{strListDM}]
                Input: ""{input}""
                
                Nhiệm vụ:
                1. Tách Input thành từng giao dịch riêng biệt.
                   - QUAN TRỌNG: Tách Input thành các giao dịch riêng biệt. Nếu câu có từ nối như 'nhưng', 'mà', 'sau đó'... thì tách làm 2 giao dịch (Ví dụ: 'Thu 1tr mà tiêu hết' => Tách thành 1 Thu, 1 Chi).
                   - Nếu là 2 hành động ngược nhau (VD: 'Thu 1tr rồi tiêu hết') => Tách làm 2.
                   - NHƯNG nếu là GIẢM GIÁ/KHUYẾN MÃI trên cùng 1 hóa đơn (VD: 'Bill 100k giảm 30%') => KHÔNG TÁCH. Hãy tính toán số tiền thực trả cuối cùng (100k - 30% = 70k) và ghi nhận là 1 khoản Chi Phí duy nhất.
                2. Với mỗi giao dịch:
                   - Xác định là 'Thu Nhập' hay 'Chi Phí' (Bắt buộc dùng chính xác 2 từ này).
                   - Danh Mục: Ưu tiên chọn trong danh sách trên. NẾU KHÔNG CÓ, HÃY TỰ ĐẶT TÊN MỚI PHÙ HỢP.
                   - Số Tiền: Chuyển 'k', 'tr', 'lít', 'củ' thành số nguyên.
                   - Số Tiền: Tự động tính toán cộng/trừ/% nếu có.
                   - Danh Mục: Ưu tiên chọn trong danh sách trên. NẾU KHÔNG CÓ, HÃY TỰ ĐẶT TÊN MỚI PHÙ HỢP.
                   - Ngày: 
                     + Nếu input nói 'tháng trước' => Giữ nguyên NGÀY hiện tại, chỉ lùi 1 THÁNG (Ví dụ hôm nay 13/12 thì tháng trước là 13/11). ĐỪNG lấy ngày mùng 1.
                     + Nếu input nói 'hôm qua', 'hôm kia' => Tự tính lùi ngày so với hôm nay.
                     + Mặc định nếu không nói gì về thời gian => Lấy ngày hôm nay ({DateTime.Now:dd/MM/yyyy}).
                3. QUY TẮC XỬ LÝ TIẾNG LÓNG & THÔNG MINH (BẮT BUỘC):
                   - Đơn vị tiền tệ: 
                     + 'k', 'ka', 'nghìn' = 000.
                     + 'củ', 'chai', 'm', 'tr' = 000,000.
                     + 'lít', 'l', 'xị'  = 100,000 vnđ; 'xịch' = 10,000 vnđ.
                   - Phân loại Thu/Chi qua động từ lóng:
                     + Thu Nhập: 'ting ting', 'lúa về', 'húp', 'lụm', 'được cho', 'trúng', 'lương'.
                     + Chi Phí: 'bay màu', 'thiệt hại', 'cúng', 'nộp', 'đóng', 'khao', 'bao', 'tiêu' , 'xài, 'dùng, 'trả nợ'.
                   - Giải mã viết tắt & Gợi ý danh mục:
                     + 'cf', 'cafe' -> Gán vào 'Ăn uống' (hoặc Cafe).
                     + 'đổ xăng', 'xăng' -> Gán vào 'Đi lại'.
                     + 'net', 'game' -> Gán vào 'Giải trí'.
                     + 'sn' -> Sinh nhật (Quà tặng/Hiếu hỉ).
                   - Xưng hô: Bỏ qua các từ xưng hô ngôi thứ nhất (tui, tao, mình, em, anh,ny,bồ,ghệ = người yêu...) khi trích xuất Mô tả.
                   - Thời gian:
                     + 'tháng trước' => Ngày hiện tại lùi 1 tháng (VD: nay 14/12 -> 14/11).
                     + 'hôm qua', 'hôm kia' => Tự tính lùi ngày.
                     + Mặc định => {DateTime.Now:dd/MM/yyyy}.
                            OUTPUT: Chỉ trả về JSON Array (Mảng).
                Yêu cầu: Nếu có ẢNH
                    1. Nếu có ẢNH HÓA ĐƠN/BILL: Hãy đọc kỹ Số tiền, Nội dung, Ngày tháng trên ảnh.
                    2. Nếu có TEXT bổ sung (""""{{input}}""""): Kết hợp với thông tin trên ảnh.
                    Quy tắc:
                    - Nhìn ảnh bill chuyển khoản -> Là 'Chi Phí' (trừ khi bill nhận tiền).
                    - Đơn vị tiền: Tự quy đổi (100k -> 100000).
                Mẫu
                    OUTPUT JSON Array: 
                    [ {{{{ """"Loai"""": """"Chi Phí"""", """"SoTien"""": 0, """"DanhMuc"""": """"..."""", """"MoTa"""": """"..."""", """"Ngay"""": """"dd/MM/yyyy"""" }}}} ]"";
                Mẫu: [ 
                    {{ ""Loai"": ""Chi Phí"", ""SoTien"": 50000, ""DanhMuc"": ""Ăn uống"", ""MoTa"": ""Phở bò"", ""Ngay"": ""13/12/2025"" }},
                    {{ ""Loai"": ""Thu Nhập"", ""SoTien"": 5000000, ""DanhMuc"": ""Lương"", ""MoTa"": ""Tháng 12"", ""Ngay"": ""13/12/2025"" }}
                ]";

            try
            {
                // --- XÂY DỰNG GÓI TIN (PAYLOAD) ---

                object payload;
                // KIỂM TRA: NẾU CÓ ẢNH -> GỬI THEO CẤU TRÚC MULTIMODAL
                if (!string.IsNullOrEmpty(_duongDanAnh) && System.IO.File.Exists(_duongDanAnh))
                {
                    string base64Image = ConvertImageToBase64(_duongDanAnh);

                    payload = new
                    {
                        contents = new[]
                        {
                    new
                    {
                        parts = new object[] // Mảng chứa cả Text và Ảnh
                        {
                            new { text = prompt }, // Lệnh text
                            new
                            {
                                inline_data = new
                                {
                                    mime_type = "image/jpeg", // Định dạng ảnh
                                    data = base64Image        // Dữ liệu ảnh
                                }
                            }
                        }
                    }
                }
                    };
                }
                else // KHÔNG CÓ ẢNH -> GỬI TEXT BÌNH THƯỜNG (Cấu trúc cũ)
                {
                    payload = new
                    {
                        contents = new[]
                        {
                    new { parts = new[] { new { text = prompt } } }
                }
                    };
                }
                
                var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
                // Chọn Key
                if (_keyIndex >= activeKeys.Count) _keyIndex = 0;
                string currentKey = activeKeys[_keyIndex];

               var response = await client.PostAsync(string.Format(MODEL_URL, currentKey), content);

                // --- B. LOGIC AUTO SWITCH (TỰ ĐỘNG ĐỔI KEY KHI LỖI) ---
                if (!response.IsSuccessStatusCode)
                {

                    _keyIndex = (_keyIndex + 1) % activeKeys.Count;
                    return await PhanTichGiaoDich(input, retryCount + 1);
                }

                // --- Nếu thành công thì xử lý bình thường ---

                string json = await response.Content.ReadAsStringAsync();
                string aiText = JObject.Parse(json)["candidates"]?[0]?["content"]?["parts"]?[0]?["text"]?.ToString();

       
                if (string.IsNullOrEmpty(aiText)) return null;

                // Xử lý chuỗi JSON sạch
                aiText = aiText.Replace("```json", "").Replace("```", "").Trim();
                if (aiText.StartsWith("{")) aiText = "[" + aiText + "]";
                int start = aiText.IndexOf("[");
                int end = aiText.LastIndexOf("]");
                if (start >= 0 && end > start) aiText = aiText.Substring(start, end - start + 1);

                return JsonConvert.DeserializeObject<List<KetQuaAI>>(aiText);
            }
            catch (Exception ex)
            {
                // Nếu lỗi code (k phải lỗi mạng) thì báo luôn, không cần thử lại
                FormThongBao.Show("Lỗi phân tích: " + ex.Message, FormThongBao.Type.Warning);
                return null;
            }
        }

        // --- 3. XỬ LÝ SỰ KIỆN NÚT GỬI ---
        private async void btnGui_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra đầu vào (Làm trước khi hiện Loading)
            if (string.IsNullOrWhiteSpace(txtInput.Text) && string.IsNullOrEmpty(_duongDanAnh))
            {
                FormThongBao.Show("Vui lòng nhập nội dung hoặc chọn ảnh!", FormThongBao.Type.Warning);
                return;
            }
            if (FormMain.CurrentUser == null) return;

            // --- BẮT ĐẦU HIỆN LOADING ---
            frmLoading loadingForm = new frmLoading();
            loadingForm.Show(); // Hiện form loading

            // Khóa các control phía dưới
            btnGui.Enabled = false;
            txtInput.Enabled = false;
            btnChonAnh.Enabled = false;

            try
            {
                // 2. GỌI AI (Đợi API trả về - Task này chạy bất đồng bộ nên GIF vẫn xoay)
                var listKetQua = await PhanTichGiaoDich(txtInput.Text);

                // 3. XỬ LÝ KẾT QUẢ VÀ DATABASE
                if (listKetQua != null && listKetQua.Count > 0)
                {
                    // Đẩy phần lưu DB vào Task.Run để xử lý mượt hơn nếu số lượng giao dịch nhiều
                    await Task.Run(() =>
                    {
                        using (var db = new MyDbContext())
                        {
                            int count = 0;
                            foreach (var item in listKetQua)
                            {
                                // Logic tìm/tạo danh mục 
                                var dmDB = db.DanhMucs.FirstOrDefault(d => d.UserId == FormMain.CurrentUser.Id &&
                                            d.TenDanhMuc.Equals(item.DanhMuc, StringComparison.OrdinalIgnoreCase));

                                int finalId;
                                string finalName;

                                if (dmDB != null)
                                {
                                    finalId = dmDB.Id;
                                    finalName = dmDB.TenDanhMuc;
                                }
                                else
                                {
                                    var dmMoi = new DanhMuc()
                                    {
                                        TenDanhMuc = item.DanhMuc,
                                        Loai = (item.Loai == "Thu Nhập") ? "Thu Nhập" : "Chi Phí",
                                        TrangThai = "Hoạt động",
                                        DateInsert = DateTime.Now,
                                        UserId = FormMain.CurrentUser.Id
                                    };
                                    db.DanhMucs.Add(dmMoi);
                                    db.SaveChanges();
                                    finalId = dmMoi.Id;
                                    finalName = dmMoi.TenDanhMuc;
                                }

                                if (!DateTime.TryParseExact(item.Ngay, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime ngayGD))
                                    ngayGD = DateTime.Now;

                                if (item.Loai == "Thu Nhập")
                                {
                                    db.ThuNhaps.Add(new ThuNhap()
                                    {
                                        UserId = FormMain.CurrentUser.Id,
                                        DanhMucId = finalId,
                                        DanhMucAI = finalName,
                                        SoTien = item.SoTien,
                                        MoTa = item.MoTa,
                                        DateThuNhap = ngayGD,
                                        DateInsert = DateTime.Now
                                    });
                                }
                                else
                                {
                                    db.ChiPhis.Add(new ChiPhi()
                                    {
                                        UserId = FormMain.CurrentUser.Id,
                                        DanhMucId = finalId,
                                        DanhMucAI = finalName,
                                        SoTien = item.SoTien,
                                        MoTa = item.MoTa,
                                        DateChiPhi = ngayGD,
                                        DateInsert = DateTime.Now
                                    });
                                }
                                count++;
                            }
                            db.SaveChanges();
                        }
                    });

                    // --- TẮT LOADING SAU KHI XỬ LÝ XONG ---
                    loadingForm.Close();

                    FormThongBao.Show($"Đã thêm thành công {listKetQua.Count} giao dịch!", FormThongBao.Type.Success);
                    UsedAI.MarkUserAsAIUser(FormMain.CurrentUser.Id);

                    // Reset UI
                    txtInput.Clear();
                    _duongDanAnh = "";
                    pbAnhBill.Image = null;
                    btnXoaAnh.Visible = false;
                    LoadHienThi();
                }
                else
                {
                    loadingForm.Close(); // Nhớ đóng loading nếu AI không ra kết quả
                    FormThongBao.Show("Không nhận diện được giao dịch nào!", FormThongBao.Type.Info);
                }
            }
            catch (Exception ex)
            {
                if (loadingForm != null) loadingForm.Close(); // Đóng loading nếu crash
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message);
            }
            finally
            {
                // Mở lại giao diện
                btnGui.Enabled = true;
                txtInput.Enabled = true;
                btnChonAnh.Enabled = true;
                txtInput.Focus();
            }
        }

        private void LoadHienThi()
        {
            if (FormMain.CurrentUser == null) return;

            try
            {
                using (var db = new MyDbContext())
                {
                    // --- A. LẤY DỮ LIỆU THÔ (CÓ LỌC TRẠNG THÁI DANH MỤC) ---

                    // 1. Lấy Thu Nhập: Chỉ lấy dòng nào mà Danh Mục đang "Hoạt động"
                    var listThu = db.ThuNhaps
                        .Where(x => x.UserId == FormMain.CurrentUser.Id && x.DanhMuc.TrangThai == "Hoạt động")
                        .ToList()
                        .Select(t => new HienThiGop
                        {
                            Id = t.Id,
                            Loai = "Thu Nhập",
                            DanhMuc = t.DanhMucAI,
                            SoTien = t.SoTien,
                            MoTa = t.MoTa,
                            Ngay = t.DateThuNhap
                        });

                    // 2. Lấy Chi Phí: Chỉ lấy dòng nào mà Danh Mục đang "Hoạt động"
                    var listChi = db.ChiPhis
                        .Where(x => x.UserId == FormMain.CurrentUser.Id && x.DanhMuc.TrangThai == "Hoạt động")
                        .ToList()
                        .Select(c => new HienThiGop
                        {
                            Id = c.Id,
                            Loai = "Chi Phí",
                            DanhMuc = c.DanhMucAI,
                            SoTien = c.SoTien,
                            MoTa = c.MoTa,
                            Ngay = c.DateChiPhi
                        });

                    var listTong = listThu.Concat(listChi);

                    // --- B. XỬ LÝ LỌC LOẠI (Thu/Chi)
                    if (cbLoc != null && cbLoc.SelectedItem != null)
                    {
                        string giaTriLoc = cbLoc.SelectedItem.ToString();
                        if (giaTriLoc == "Thu Nhập") listTong = listTong.Where(x => x.Loai == "Thu Nhập");
                        else if (giaTriLoc == "Chi Phí") listTong = listTong.Where(x => x.Loai == "Chi Phí");
                    }

                    // --- C. XỬ LÝ THỜI GIAN & SẮP XẾP 
                    List<HienThiGop> finalData;

                    if (cbSapXep != null && cbSapXep.SelectedIndex == 1)
                    {
                        // Tháng này
                        var dauThang = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).Date;
                        var listTrongThang = listTong.Where(x => x.Ngay.Date >= dauThang);
                        finalData = listTrongThang.OrderBy(x => x.Ngay).ToList();
                    }
                    else
                    {
                        // Mới nhất
                        finalData = listTong.OrderByDescending(x => x.Ngay).ToList();
                    }
                    // --- HIỂN THỊ ---
                    var dgv = this.Controls.Find("dgvGiaoDich", true).FirstOrDefault() as DataGridView;
                    if (dgv != null)
                    {
                        dgv.DataSource = finalData;
                        // --- CẤU HÌNH CỘT CHECKBOX ---
                        // Nếu chưa có cột checkbox thì thêm vào
                        if (!dgvGiaoDich.Columns.Contains("colChon"))
                        {
                            DataGridViewCheckBoxColumn chkCol = new DataGridViewCheckBoxColumn();
                            chkCol.Name = "colChon";
                            chkCol.HeaderText = "Chọn";
                            chkCol.Width = 30;
                            chkCol.Visible = false; // Mặc định ẩn
                                                    
                            chkCol.ReadOnly = false; // Quan trọng: Cho phép sửa cột này
                            dgvGiaoDich.Columns.Insert(0, chkCol);
                        }
                        else
                        {
                            // Nếu cột đã có rồi thì đảm bảo nó không bị khóa
                            dgvGiaoDich.Columns["colChon"].ReadOnly = false;
                        }

                        // 3. KHÓA CÁC CỘT DỮ LIỆU KHÁC (Để không bị sửa nhầm)
                        // Duyệt qua tất cả các cột, nếu không phải cột chọn thì khóa lại
                        foreach (DataGridViewColumn col in dgvGiaoDich.Columns)
                        {
                            if (col.Name != "colChon")
                            {
                                col.ReadOnly = true;
                            }
                        }
                        

                        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                        if (dgv.Columns["Id"] != null) dgv.Columns["Id"].Visible = false; // Ẩn cột ID đi

                        if (dgv.Columns["Loai"] != null) dgv.Columns["Loai"].HeaderText = "Loại";
                        if (dgv.Columns["Loai"] != null) dgv.Columns["Loai"].FillWeight = 65;
                        if (dgv.Columns["DanhMuc"] != null) dgv.Columns["DanhMuc"].HeaderText = "Danh Mục";
                        if (dgv.Columns["DanhMuc"] != null) dgv.Columns["DanhMuc"].FillWeight = 150;
                        if (dgv.Columns["SoTien"] != null)
                        {
                            dgv.Columns["SoTien"].HeaderText = "Số Tiền";
                            dgv.Columns["SoTien"].DefaultCellStyle.Format = "N0";
                        }
                        if (dgv.Columns["MoTa"] != null) dgv.Columns["MoTa"].HeaderText = "Mô Tả";
                        if (dgv.Columns["MoTa"] != null) dgv.Columns["MoTa"].FillWeight = 190;
                        if (dgv.Columns["Ngay"] != null)
                        {
                            dgv.Columns["Ngay"].HeaderText = "Ngày";
                            dgv.Columns["Ngay"].DefaultCellStyle.Format = "dd/MM/yyyy";
                        }
                    }
                }
            }
            catch (Exception) { }
        }
        // --- CODE NÚT "CHỌN NHIỀU" ---------------------------------------------------
        private void btnChonNhieu_Click(object sender, EventArgs e)
        {
            if (!dgvGiaoDich.Columns.Contains("colChon")) return;

            bool dangHien = dgvGiaoDich.Columns["colChon"].Visible;

            // Đảo ngược trạng thái
            dgvGiaoDich.Columns["colChon"].Visible = !dangHien;

            // Ẩn/Hiện cả 3 nút cùng lúc
            if (btnXoa != null) btnXoa.Visible = !dangHien;
            if (btnChonTatCa != null) btnChonTatCa.Visible = !dangHien;
            if (btnBoChon != null) btnBoChon.Visible = !dangHien;

            btnChonNhieu.Text = dangHien ? "Chọn nhiều" : "Hủy chọn";
        }

        // --- CODE NÚT "XÓA ĐÃ CHỌN" ---
        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Dùng trực tiếp dgvGiaoDich, không cần Find
            if (dgvGiaoDich.Rows.Count == 0) return;

            List<DataGridViewRow> rowsToDelete = new List<DataGridViewRow>();

            // 1. Tìm các dòng được tích
            foreach (DataGridViewRow row in dgvGiaoDich.Rows)
            {
                // Kiểm tra xem cột colChon có tồn tại và có giá trị không
                if (row.Cells["colChon"].Value != null &&
                    Convert.ToBoolean(row.Cells["colChon"].Value) == true)
                {
                    rowsToDelete.Add(row);
                }
            }

            // Nếu chưa chọn dòng nào
            if (rowsToDelete.Count == 0)
            {
                FormThongBao.Show("Chưa có mục nào để xóa, vui lòng chọn mục cần xóa", FormThongBao.Type.Warning);
                return;
            }

            // Hỏi xác nhận
          

            if (FormThongBao.Show($"Bạn chắc chắn muốn xóa {rowsToDelete.Count} mục này không? ", FormThongBao.Type.Question) == DialogResult.Yes)
            {
                try
                {
                    using (var db = new MyDbContext())
                    {
                        foreach (var row in rowsToDelete)
                        {
                            // Lấy ID và Loại
                            int id = Convert.ToInt32(row.Cells["Id"].Value);
                            string loai = row.Cells["Loai"].Value.ToString();

                            if (loai == "Thu Nhập")
                            {
                                var item = db.ThuNhaps.Find(id);
                                if (item != null) db.ThuNhaps.Remove(item);
                            }
                            else // Chi Phí
                            {
                                var item = db.ChiPhis.Find(id);
                                if (item != null) db.ChiPhis.Remove(item);
                            }
                        }

                        db.SaveChanges();
                        FormThongBao.Show("Đã xóa thành công!", FormThongBao.Type.Success);

                        // Load lại dữ liệu
                        LoadHienThi();

                        // (Tuỳ chọn) Nếu muốn xóa xong tự ẩn nút xóa và checkbox đi thì bỏ comment dòng dưới
                        // btnChonNhieu.PerformClick(); 
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                }

            }
        }
        // Hàm này nhận vào True hoặc False để tích hoặc bỏ tích toàn bộ
        private void CaiDatChonTatCa(bool trangThai)
        {
            // 1. Chốt dữ liệu để tránh lỗi
            dgvGiaoDich.EndEdit();

            // 2. Kiểm tra xem người dùng có đang "Quét" (bôi đen) nhiều dòng không?
            // Điều kiện > 1 để phân biệt với việc click chuột thông thường vào 1 dòng
            bool dangQuetKhoi = dgvGiaoDich.SelectedRows.Count > 1;

            if (dangQuetKhoi)
            {
                // --- TRƯỜNG HỢP A: CHỈ TÁC ĐỘNG VÀO CÁC DÒNG ĐANG QUÉT ---
                foreach (DataGridViewRow row in dgvGiaoDich.SelectedRows)
                {
                    if (!row.IsNewRow && dgvGiaoDich.Columns.Contains("colChon"))
                    {
                        row.Cells["colChon"].Value = trangThai;
                    }
                }
            }
            else
            {
                // --- TRƯỜNG HỢP B: TÁC ĐỘNG TOÀN BỘ (NHƯ CŨ) ---
                // (Chạy khi không bôi đen hoặc chỉ chọn 1 dòng)
                foreach (DataGridViewRow row in dgvGiaoDich.Rows)
                {
                    if (!row.IsNewRow && dgvGiaoDich.Columns.Contains("colChon"))
                    {
                        row.Cells["colChon"].Value = trangThai;
                    }
                }
            }
        }

        private void ResetGiaoDienMacDinh()
        {
            // 1. Ẩn hết bộ 3 nút quyền lực
            if (btnXoa != null) btnXoa.Visible = false;
            if (btnChonTatCa != null) btnChonTatCa.Visible = false;
            if (btnBoChon != null) btnBoChon.Visible = false;

            // 2. Trả lại tên nút chính
            if (btnChonNhieu != null) btnChonNhieu.Text = "Chọn nhiều";

            // 3. Ẩn cột và reset tích
            if (dgvGiaoDich != null && dgvGiaoDich.Columns.Contains("colChon"))
            {
                dgvGiaoDich.Columns["colChon"].Visible = false;
                foreach (DataGridViewRow row in dgvGiaoDich.Rows)
                {
                    if (row.Cells["colChon"].Value != null)
                        row.Cells["colChon"].Value = false;
                }
            }
        }
        private void btnChonTatCa_Click(object sender, EventArgs e)
        {
            CaiDatChonTatCa(true);
        }

        private void btnBoChon_Click(object sender, EventArgs e)
        {
            CaiDatChonTatCa(false);
        }

        //---------------------------------------------------------------- SỬA BẢNG
        private void dgvGiaoDich_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra nếu click vào tiêu đề hoặc vùng trống thì bỏ qua
            if (e.RowIndex < 0) return;

            try
            {
                DataGridViewRow row = dgvGiaoDich.Rows[e.RowIndex];

                // 1. Lưu lại ID và Loại gốc (Để dùng cho nút Cập Nhật sau này)
                // Chú ý: Đảm bảo cột ID có tồn tại (dù ẩn)
                if (row.Cells["Id"].Value != null)
                    _idDangChon = Convert.ToInt32(row.Cells["Id"].Value);

                if (row.Cells["Loai"].Value != null)
                    _loaiGoc = row.Cells["Loai"].Value.ToString();

                // 2. Đẩy dữ liệu lên các ô để chỉnh sửa

                // --- LOẠI (ComboBox) ---
                if (row.Cells["Loai"].Value != null)
                    cbLoai.SelectedItem = row.Cells["Loai"].Value.ToString();

                // --- DANH MỤC (TextBox) ---
                if (row.Cells["DanhMuc"].Value != null)
                    tbDanhmuc.Text = row.Cells["DanhMuc"].Value.ToString();

                // --- SỐ TIỀN (TextBox) ---
                if (row.Cells["SoTien"].Value != null)
                {
                    // Lấy giá trị số thực tế, format lại cho dễ nhìn (vd: 50,000)
                    decimal tien = Convert.ToDecimal(row.Cells["SoTien"].Value);
                    txtSoTien.Text = tien.ToString("N0");
                }

                // --- MÔ TẢ (TextBox) ---
                if (row.Cells["MoTa"].Value != null)
                    txtMoTa.Text = row.Cells["MoTa"].Value.ToString();

                // --- NGÀY (DateTimePicker) ---
                if (row.Cells["Ngay"].Value != null)
                {
                    DateTime ngay = Convert.ToDateTime(row.Cells["Ngay"].Value);
                    dtpNgay.Value = ngay; // Đẩy ngày vào ô chọn ngày
                }

                // 3. Quản lý trạng thái nút bấm
                btnGui.Enabled = false;      // Tắt nút Gửi AI (để tránh user bấm nhầm tạo mới)
                btnCapNhat.Enabled = true;   // Bật nút Cập nhật (Lưu Sửa)
                btnHuy.Enabled = true;       // Bật nút Hủy
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi chọn dòng: " + ex.Message);
            }

            // Nếu bấm vào dòng hợp lệ và không phải bấm vào cột header
            if (e.RowIndex >= 0)
            {
                // Đảo ngược trạng thái checkbox của dòng đó
                bool currentVal = Convert.ToBoolean(dgvGiaoDich.Rows[e.RowIndex].Cells["colChon"].Value);
                dgvGiaoDich.Rows[e.RowIndex].Cells["colChon"].Value = !currentVal;
            }
        }
        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (txtSoTien.Text == "" || txtSoTien.Text == "0" || tbDanhmuc.Text == "" || cbLoai.SelectedIndex == -1)
            {
                FormThongBao.Show("Vui lòng chọn giao dịch!", FormThongBao.Type.Warning);
                return;
            }
            if (_idDangChon == -1)
            {
                FormThongBao.Show("Vui lòng chọn giao dịch!", FormThongBao.Type.Info);
                return;
            }
            if (FormMain.CurrentUser == null) return;

            try
            {
                using (var db = new MyDbContext())
                {
                    // 1. Lấy dữ liệu từ giao diện
                    string tienSach = txtSoTien.Text.Replace(",", "").Replace(".", "").Trim();
                    if (!decimal.TryParse(tienSach, out decimal tienMoi)) return;

                    string moTaMoi = txtMoTa.Text;
                    string danhMucTenMoi = tbDanhmuc.Text.Trim(); // Tên danh mục người dùng vừa sửa
                    DateTime ngayMoi = dtpNgay.Value;
                    string loaiMoi = cbLoai.SelectedItem.ToString();

                    // [QUAN TRỌNG] Tự động Tìm hoặc Tạo danh mục mới vào DB
                    int idDanhMucMoi = LayHoacTaoDanhMuc(db, danhMucTenMoi, loaiMoi);


                    // 2. Xử lý Cập nhật (Logic cũ nhưng thêm update DanhMucId)

                    // --- TRƯỜNG HỢP 1: KHÔNG ĐỔI LOẠI ---
                    if (loaiMoi == _loaiGoc)
                    {
                        if (_loaiGoc == "Thu Nhập")
                        {
                            var item = db.ThuNhaps.Find(_idDangChon);
                            if (item != null)
                            {
                                item.SoTien = tienMoi;
                                item.MoTa = moTaMoi;
                                item.DateThuNhap = ngayMoi;

                                // Cập nhật cả Tên lẫn ID danh mục
                                item.DanhMucAI = danhMucTenMoi;
                                item.DanhMucId = idDanhMucMoi; // <--- CẬP NHẬT ID MỚI
                            }
                        }
                        else // Chi Phí
                        {
                            var item = db.ChiPhis.Find(_idDangChon);
                            if (item != null)
                            {
                                item.SoTien = tienMoi;
                                item.MoTa = moTaMoi;
                                item.DateChiPhi = ngayMoi;

                                // Cập nhật cả Tên lẫn ID danh mục
                                item.DanhMucAI = danhMucTenMoi;
                                item.DanhMucId = idDanhMucMoi; // <--- CẬP NHẬT ID MỚI
                            }
                        }
                    }
                    // --- TRƯỜNG HỢP 2: ĐỔI LOẠI (Chuyển nhà) ---
                    else
                    {
                        if (_loaiGoc == "Thu Nhập") // Thu -> Chi
                        {
                            var oldItem = db.ThuNhaps.Find(_idDangChon);
                            if (oldItem != null)
                            {
                                var newItem = new ChiPhi()
                                {
                                    UserId = oldItem.UserId,
                                    SoTien = tienMoi,
                                    MoTa = moTaMoi,
                                    DateChiPhi = ngayMoi,
                                    DateInsert = DateTime.Now,

                                    // Dùng thông tin danh mục mới đã xử lý
                                    DanhMucAI = danhMucTenMoi,
                                    DanhMucId = idDanhMucMoi
                                };
                                db.ChiPhis.Add(newItem);
                                db.ThuNhaps.Remove(oldItem);
                            }
                        }
                        else // Chi -> Thu
                        {
                            var oldItem = db.ChiPhis.Find(_idDangChon);
                            if (oldItem != null)
                            {
                                var newItem = new ThuNhap()
                                {
                                    UserId = oldItem.UserId,
                                    SoTien = tienMoi,
                                    MoTa = moTaMoi,
                                    DateThuNhap = ngayMoi,
                                    DateInsert = DateTime.Now,

                                    // Dùng thông tin danh mục mới đã xử lý
                                    DanhMucAI = danhMucTenMoi,
                                    DanhMucId = idDanhMucMoi
                                };
                                db.ThuNhaps.Add(newItem);
                                db.ChiPhis.Remove(oldItem);
                            }
                        }
                    }

                    db.SaveChanges();
                    FormThongBao.Show("Cập nhật và lưu danh mục thành công!", FormThongBao.Type.Success);
                    //HuyCheDoSua();
                    clearFields();
                    LoadHienThi();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        public void clearFields()
        {

            cbLoai.SelectedIndex = -1;
            tbDanhmuc.Text = "";
            txtSoTien.Text = "";
            txtMoTa.Text = "";
        }

        private void HuyCheDoSua()
        {
            // 1. Reset biến lưu trạng thái
            _idDangChon = -1;
            _loaiGoc = "";

            // 2. Xóa trắng các ô nhập liệu
            txtSoTien.Clear();
            txtMoTa.Clear();
            tbDanhmuc.Clear(); // Hoặc để trống
                               // cbLoai.SelectedIndex = 0; // Tùy chọn
            dtpNgay.Value = DateTime.Now;

            // 3. Đảo trạng thái các nút
            btnGui.Enabled = true;       // Cho phép thêm mới lại
            btnCapNhat.Enabled = false;  // Khóa nút sửa
            btnHuy.Enabled = false;      // Khóa nút hủy
        }
        private void btnHuy_Click(object sender, EventArgs e)
        {
            clearFields();
            //HuyCheDoSua();
        }
        // Hàm tìm ID danh mục, nếu không có thì TỰ TẠO MỚI luôn
        private int LayHoacTaoDanhMuc(MyDbContext db, string tenDM, string loai)
        {
            int userId = FormMain.CurrentUser.Id;

            // 1. Tìm xem danh mục này đã có trong DB chưa (cùng tên, cùng loại, cùng user)
            var dmCoSan = db.DanhMucs.FirstOrDefault(d => d.UserId == userId
                                                         && d.Loai == loai
                                                         && d.TenDanhMuc.Equals(tenDM));

            if (dmCoSan != null)
            {
                return dmCoSan.Id; // Có rồi thì trả về ID cũ
            }
            else
            {
                // 2. Chưa có -> TẠO MỚI VÀO BẢNG DANH MỤC
                var dmMoi = new DanhMuc()
                {
                    TenDanhMuc = tenDM,
                    Loai = loai,
                    TrangThai = "Hoạt động",
                    DateInsert = DateTime.Now,
                    UserId = userId
                };

                db.DanhMucs.Add(dmMoi);
                db.SaveChanges(); // Lưu ngay để sinh ra ID mới

                return dmMoi.Id; // Trả về ID vừa tạo
            }
        }
        private void txtInput_KeyDown(object sender, KeyEventArgs e)
        {
            // Kiểm tra nếu phím bấm là Enter
            if (e.KeyCode == Keys.Enter)
            {
                // 1. Chặn tiếng "ting" hoặc xuống dòng không mong muốn
                e.SuppressKeyPress = true;
                e.Handled = true;

                // 2. Gọi hành động click của nút Gửi
                // Thay 'btnGui' bằng tên thật của nút mũi tên trong code của bạn
                btnGui_Click(sender, EventArgs.Empty);
            }
        }


        private string ConvertImageToBase64(string imagePath)
        {
            try
            {
                byte[] imageArray = System.IO.File.ReadAllBytes(imagePath);
                return Convert.ToBase64String(imageArray);
            }
            catch
            {
                return null;
            }
        }

        // Biến toàn cục lưu đường dẫn ảnh đang chọn
        private string _duongDanAnh = "";

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (open.ShowDialog() == DialogResult.OK)
            {
                _duongDanAnh = open.FileName;
                pbAnhBill.ImageLocation = _duongDanAnh; // Hiển thị lên PictureBox
                btnXoaAnh.Visible = true; // Hiện nút xóa
            }
        }
        private void btnXoaAnh_Click(object sender, EventArgs e)
        {
            _duongDanAnh = "";
            pbAnhBill.Image = null;
            btnXoaAnh.Visible = false;
        }





















        // --- 5. CÁC CLASS HỖ TRỢ ---
        public class KetQuaAI
        {
            public string Loai { get; set; }
            public decimal SoTien { get; set; }
            public string DanhMuc { get; set; }
            public string MoTa { get; set; }
            public string Ngay { get; set; }
        }

        public class HienThiGop
        {
            public int Id { get; set; }
            public string Loai { get; set; }
            public string DanhMuc { get; set; }
            public decimal SoTien { get; set; }
            public string MoTa { get; set; }
            public DateTime Ngay { get; set; }
        }

        private void btnMoTroLy_Click(object sender, EventArgs e)
        {
            Main main = this.ParentForm as Main;
            if (main != null)
            {
                main.MoManHinhTroLy(); // Hàm public vừa viết ở Bước 2
            }
        }

        private void btnCaiDat_Click(object sender, EventArgs e)
        {
            Main main = this.ParentForm as Main;
            if (main != null)
            {
                main.ManHinhKey(); 
            }
        }
    }
}