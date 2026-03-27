using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ChiTieuCaNhan.Data;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ChiTieuCaNhan
{
    public partial class ucTroLyTaiChinh : UserControl
    {
        // --- 1. CẤU HÌNH API 
        private readonly string[] _systemKeys = new string[]
        {
            "AIzaSyBHckkEhngKcDpufuCW6UUdiUo8S9czZxI",
            "AIzaSyDJB-BHB2KNkh3gc0uCWy2FvxlTO3E_mXM"
        //"AIzaSyBAYgyPvzej_McIoAtlr6PdmhWL092lXHg",
        //"AIzaSyA0Fn6Iqru2xKYu02JLNFn2Iz0VSXGGO64",
        //"AIzaSyBXpDn55-DLP-7t1wax7DTjgvoiw0Hxxk0"
        };

        private int _keyIndex = 0;
        private const string MODEL_URL = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={0}";
        private static readonly HttpClient client = new HttpClient();

        private List<string> LayDanhSachKeyHoatDong()
        {
            string userKey = Properties.Settings.Default.UserApiKey;
            // Nếu User có key -> Dùng key User. Ngược lại dùng list hệ thống.
            if (!string.IsNullOrEmpty(userKey)) return new List<string> { userKey };
            return _systemKeys.ToList();
        }


        public ucTroLyTaiChinh()
        {
            InitializeComponent();
            lblTrangThai.Visible = false;
        }
        private string LayDuLieuTaiChinh()
        {
            if (FormMain.CurrentUser == null) return "Chưa đăng nhập";

            using (var db = new MyDbContext())
            {
                int userId = FormMain.CurrentUser.Id;
                DateTime dauThangNay = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                DateTime dauThangTruoc = dauThangNay.AddMonths(-1);

                // Tính toán số liệu
                var thuThangNay = db.ThuNhaps.Where(x => x.UserId == userId && x.DateThuNhap >= dauThangNay).Sum(x => (decimal?)x.SoTien) ?? 0;
                var chiThangNay = db.ChiPhis.Where(x => x.UserId == userId && x.DateChiPhi >= dauThangNay).Sum(x => (decimal?)x.SoTien) ?? 0;
                var chiThangTruoc = db.ChiPhis.Where(x => x.UserId == userId && x.DateChiPhi >= dauThangTruoc && x.DateChiPhi < dauThangNay).Sum(x => (decimal?)x.SoTien) ?? 0;

                // Lấy Top 5 mục tốn tiền nhất tháng này
                var topChi = db.ChiPhis
                    .Where(x => x.UserId == userId && x.DateChiPhi >= dauThangNay)
                    .GroupBy(x => x.DanhMucAI)
                    .Select(g => new { Ten = g.Key, Tien = g.Sum(x => x.SoTien) })
                    .OrderByDescending(x => x.Tien)
                    .Take(5)
                    .ToList();

                // Đóng gói thành JSON gọn nhẹ
                var data = new
                {
                    Ngay = DateTime.Now.ToString("dd/MM/yyyy"),
                    TaiChinh = new { Thu = thuThangNay, ChiNay = chiThangNay, ChiTruoc = chiThangTruoc },
                    TopTieuSan = topChi.Select(x => $"{x.Ten}: {x.Tien:N0}").ToList()
                };
                return JsonConvert.SerializeObject(data);
            }
        }
        private async Task GuiCauHoiChoAI(string cauHoiUser, bool laLenhNgam = false, int retryCount = 0)
        {
            // 1. Lấy Key
            var activeKeys = LayDanhSachKeyHoatDong();

            // 2. Check điều kiện dừng (Hết lượt thử)
            if (retryCount >= activeKeys.Count)
            {
                string msg = (activeKeys.Count == 1)
                    ? "Key cá nhân của bạn bị lỗi/hết hạn mức. Vui lòng kiểm tra lại trong Cài đặt!"
                    : "Hệ thống đang quá tải. Vui lòng thử lại sau!";
                AppendText("SYSTEM: " + msg, System.Drawing.Color.Red);
                lblTrangThai.Visible = false;
                return;
            }

            // 3. Hiển thị UI (Chỉ lần đầu)
            frmLoading loadingForm = null;

            if (retryCount == 0)
            {
                if (!laLenhNgam) AppendText("BẠN: " + cauHoiUser, System.Drawing.Color.Blue, true);
                lblTrangThai.Visible = true;

                // --- THÊM DÒNG NÀY ---
                loadingForm = new frmLoading();
                loadingForm.Show();
                // ---------------------
            }

            try
            { 
                
                string context = LayDuLieuTaiChinh();

                // --- PROMPT (Đã cập nhật bản mới nhất của bạn) ---
                string prompt = $@"
            VAI TRÒ: CFO cá nhân sắc sảo
            DỮ LIỆU JSON: {context}
            INPUT CỦA USER: ""{cauHoiUser}""
                Bạn là Nhà kế toán cá nhân có tâm.
                Phân tích dựa trên số liệu. Ngắn gọn. Rõ ràng. Không suy đoán.

                QUY TẮC SỐNG CÒN (BẮT BUỘC):
                1. FORMAT:
                   - Có so sánh số liệu → BẮT BUỘC dùng bảng Markdown.
                   - Số liệu quan trọng hoặc cảnh báo → bọc [RED]...[/RED].
                   - KHÔNG dùng dấu **. KHÔNG dùng dấu "".
                  

                2. STYLE:
                   - Chỉ dùng gạch đầu dòng (-).
                   - Không văn xuôi.chào hỏi. Vào thẳng kết quả.

                XỬ LÝ THEO ĐÚNG TRƯỜNG HỢP:

                TRƯỜNG HỢP 1 – BÁO CÁO / TÓM TẮT / TÌNH HÌNH (REPORT):
                - Lập bảng:
                - Kiểm tra thâm hụt:
                  - Nếu Chi > Thu → đánh dấu [RED].
                - Phân tích nguyên nhân:
                  - Chỉ rõ 1 mục trong TopTieuSan gây ảnh hưởng lớn nhất.
                  - Ghi rõ tỷ trọng % trên tổng chi.

                TRƯỜNG HỢP 2 – GỢI Ý / TIẾT KIỆM / KHUYÊN (SUGGESTION):
                - Xác định mục chi lớn nhất (Top 1).
                - Tính toán cụ thể:
                  - Giảm [RED]X%[/RED] → Dư thêm [RED]Y tiền[/RED].
                - Đưa ra đúng 1 hành động thực tế, làm được ngay.

                TRƯỜNG HỢP 3 – HỎI CỤ THỂ (QUERY):
                - Trả lời đúng câu hỏi.
                - Nếu có dữ liệu tháng trước → kèm 1 so sánh ngắn.
                - Không mở rộng sang nội dung khác.

                OUTPUT MẪU CHUẨN:

                | Mục | Kỳ này | Kỳ trước | Biến động |
                |-----|--------|----------|-----------|
                | Tổng Chi | [RED]15tr[/RED] | 12tr | [RED]+25%[/RED] |

                PHÂN TÍCH:
                - Nêu đúng vấn đề từ số liệu.
                - Ưu tiên cảnh báo vượt ngưỡng.

                HÀNH ĐỘNG:
                - 1 hành động duy nhất.
                - Gắn trực tiếp với số tiền tiết kiệm được.

                BẮT ĐẦU TRẢ LỜI:
                ";

                // 4. TẠO GÓI TIN MỚI (Mỗi lần gọi hàm là tạo mới -> Không bị lỗi Disposed Object)
                var payload = new { contents = new[] { new { parts = new[] { new { text = prompt } } } } };
                var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");

                // 5. Chọn Key và Gửi
                if (_keyIndex >= activeKeys.Count) _keyIndex = 0;
                string currentKey = activeKeys[_keyIndex];

                var response = await client.PostAsync(string.Format(MODEL_URL, currentKey), content);

                // 6. XỬ LÝ LỖI -> THỬ KEY TIẾP THEO
                if (!response.IsSuccessStatusCode)
                {
                    _keyIndex = (_keyIndex + 1) % activeKeys.Count; // Đổi key
                    await GuiCauHoiChoAI(cauHoiUser, laLenhNgam, retryCount + 1); // Đệ quy
                    return;
                }

                // 7. THÀNH CÔNG
                string json = await response.Content.ReadAsStringAsync();
                string aiTraLoi = JObject.Parse(json)["candidates"]?[0]?["content"]?["parts"]?[0]?["text"]?.ToString();

                if (!string.IsNullOrEmpty(aiTraLoi))
                {
                    AppendText("TRỢ LÝ:", System.Drawing.Color.Black, true);
                    HienThiKetQuaVoiMau(aiTraLoi);
                    AppendText("\n------------------", System.Drawing.Color.Gray);
                }
            }
            catch (Exception ex)
            {
                AppendText("Lỗi: " + ex.Message, System.Drawing.Color.Red);
            }
            finally
            {
                // Kiểm tra nếu là lượt chạy gốc (retryCount == 0) hoặc đã hết lượt thử
                if (retryCount == 0 || retryCount >= activeKeys.Count)
                {
                    lblTrangThai.Visible = false;

                    // --- THÊM ĐOẠN NÀY ĐỂ ĐÓNG FORM ---
                    // Tìm và đóng tất cả form frmLoading đang mở (để chắc chắn không bị sót)
                    var openLoading = Application.OpenForms.OfType<frmLoading>().FirstOrDefault();
                    if (openLoading != null)
                    {
                        openLoading.Close();
                    }
                    // ----------------------------------

                    if (!laLenhNgam) txtInputChat.Focus();
                }
            }
        }
  

        // 1. CHỨC NĂNG BÁO CÁO (Tự động soạn lệnh)
        private async void btnBaoCao_Click(object sender, EventArgs e)
        {
            // Gửi lệnh ngầm, user không cần gõ
            await GuiCauHoiChoAI("Hãy tóm tắt tình hình tài chính tháng này của tôi. So sánh với tháng trước xem có báo động không?", true);
        }

        // 2. CHỨC NĂNG GỢI Ý (Tự động soạn lệnh)
        private async void btnGoiY_Click(object sender, EventArgs e)
        {
            await GuiCauHoiChoAI("Dựa trên top các khoản chi tiêu lớn nhất, hãy cho tôi 3 lời khuyên tiết kiệm cụ thể và số tiền ước tính tiết kiệm được.", true);
        }

        // 3. CHỨC NĂNG CHAT (User tự hỏi)
        private async void btnGuiChat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtInputChat.Text)) return;
            await GuiCauHoiChoAI(txtInputChat.Text, false);
            UsedAI.MarkUserAsAIUser(FormMain.CurrentUser.Id);
        }

        // (Tùy chọn) Cho phép bấm Enter để gửi chat
        private void txtInputChat_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
     
                e.SuppressKeyPress = true;
                e.Handled = true;

     
                btnGuiChat_Click(sender, EventArgs.Empty);
            }
        }
    private void HienThiKetQuaVoiMau(string noiDungAI)
        {
            rtbChat.Clear();

            // [QUAN TRỌNG] Phải dùng Font đơn cách (Monospaced) thì bảng mới thẳng hàng được
            rtbChat.Font = new System.Drawing.Font("Consolas", 10, System.Drawing.FontStyle.Regular);

            string tagMo = "[RED]";
            string tagDong = "[/RED]";
            int currentIndex = 0;

            // Vòng lặp quét chuỗi để tìm thẻ [RED]
            while (currentIndex < noiDungAI.Length)
            {
                // 1. Tìm vị trí thẻ mở
                int indexMo = noiDungAI.IndexOf(tagMo, currentIndex);

                if (indexMo == -1) // Không còn thẻ nào -> In nốt phần còn lại màu ĐEN
                {
                    AppendText(noiDungAI.Substring(currentIndex), System.Drawing.Color.Black);
                    break;
                }

                // 2. In phần text ĐEN (từ vị trí hiện tại đến trước thẻ mở)
                if (indexMo > currentIndex)
                {
                    AppendText(noiDungAI.Substring(currentIndex, indexMo - currentIndex), System.Drawing.Color.Black);
                }

                // 3. Tìm vị trí thẻ đóng
                int indexDong = noiDungAI.IndexOf(tagDong, indexMo);

                if (indexDong == -1) // Lỗi: Có mở mà không có đóng -> In hết phần còn lại
                {
                    AppendText(noiDungAI.Substring(currentIndex), System.Drawing.Color.Black);
                    break;
                }

                // 4. Lấy nội dung giữa 2 thẻ -> In màu ĐỎ
                int startRed = indexMo + tagMo.Length;
                int lengthRed = indexDong - startRed;
                string redText = noiDungAI.Substring(startRed, lengthRed);

                AppendText(redText, System.Drawing.Color.Red, true); // True là in đậm

                // 5. Nhảy index qua thẻ đóng để quét tiếp
                currentIndex = indexDong + tagDong.Length;
            }

            // Cuộn xuống dưới cùng
            rtbChat.ScrollToCaret();
        }

        // Hàm 2: Hàm phụ để append text vào RichTextBox
        private void AppendText(string text, System.Drawing.Color color, bool isBold = false)
        {
            rtbChat.SelectionStart = rtbChat.TextLength;
            rtbChat.SelectionLength = 0;
            rtbChat.SelectionColor = color;

            if (isBold)
                rtbChat.SelectionFont = new System.Drawing.Font(rtbChat.Font, System.Drawing.FontStyle.Bold);
            else
                rtbChat.SelectionFont = new System.Drawing.Font(rtbChat.Font, System.Drawing.FontStyle.Regular);

            rtbChat.AppendText(text);
            rtbChat.SelectionColor = rtbChat.ForeColor; // Reset màu
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblTrangThai_Click(object sender, EventArgs e)
        {

        }
    }
}
