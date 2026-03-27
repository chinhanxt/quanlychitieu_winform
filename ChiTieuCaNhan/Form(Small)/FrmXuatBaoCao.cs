using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.IO; // Nhớ thêm thư viện này để xử lý file ảnh
using Excel = Microsoft.Office.Interop.Excel;
using Word = Microsoft.Office.Interop.Word;

namespace ChiTieuCaNhan
{
    public partial class FrmXuatBaoCao : Form
    {
        private List<DataTimKiem> _data;
        private string _tongTien;

        public FrmXuatBaoCao(List<DataTimKiem> data)
        {
            InitializeComponent();
            _data = data;
            this.Load += FrmXuatBaoCao_Load;
        }

        private void FrmXuatBaoCao_Load(object sender, EventArgs e)
        {
            dgvBaoCao.DataSource = _data;
            FormatGrid();

            decimal total = 0;
            foreach (var item in _data)
            {
                if (decimal.TryParse(item.SoTien.Replace(".", "").Replace(",", ""), out decimal val))
                    total += val;
            }
            // Lưu tổng tiền vào biến toàn cục để dùng lại khi xuất
            _tongTien = total.ToString("N0") + " VNĐ";
            lblTongTien.Text = "Tổng cộng: " + _tongTien;
            lblNgayXuat.Text = "Ngày xuất: " + DateTime.Now.ToString("dd/MM/yyyy");
        }

        //private void FormatGrid()
        //{
        //    dgvBaoCao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        //    if (dgvBaoCao.Columns["ID"] != null) dgvBaoCao.Columns["ID"].Visible = false;
        //}
        private void FormatGrid()
        {
            // 1. Cấu hình giao diện chung
            dgvBaoCao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // --- CHẶN KHÔNG CHO SỬA (READ ONLY) ---
            dgvBaoCao.ReadOnly = true;                 // Chặn sửa dữ liệu ô
            dgvBaoCao.AllowUserToAddRows = false;      // Chặn dòng trống ở cuối
            dgvBaoCao.AllowUserToDeleteRows = false;   // Chặn xóa dòng
            dgvBaoCao.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Chọn cả dòng cho đẹp

            // 2. Ẩn cột ID
            if (dgvBaoCao.Columns["ID"] != null) dgvBaoCao.Columns["ID"].Visible = false;

            // 3. Đổi tên cột sang Tiếng Việt (HeaderText)
            if (dgvBaoCao.Columns["DanhMuc"] != null)
                dgvBaoCao.Columns["DanhMuc"].HeaderText = "Danh Mục";

            if (dgvBaoCao.Columns["MoTa"] != null)
                dgvBaoCao.Columns["MoTa"].HeaderText = "Mô Tả";

            if (dgvBaoCao.Columns["SoTien"] != null)
            {
                dgvBaoCao.Columns["SoTien"].HeaderText = "Số Tiền";
                // Căn phải cho số tiền nhìn chuyên nghiệp hơn
                dgvBaoCao.Columns["SoTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (dgvBaoCao.Columns["Loai"] != null)
                dgvBaoCao.Columns["Loai"].HeaderText = "Loại";

            if (dgvBaoCao.Columns["Ngay"] != null)
            {
                dgvBaoCao.Columns["Ngay"].HeaderText = "Ngày";
                // Format ngày tháng và căn giữa
                dgvBaoCao.Columns["Ngay"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvBaoCao.Columns["Ngay"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }
        // --- HÀM 1: LẤY ẢNH LOGO TỪ FORM RA FILE TẠM ---
        // (Giả sử bạn có PictureBox tên là pbLogo trên form)
        private string GetTempLogoPath()
        {
            // Nếu không có PictureBox hoặc không có ảnh thì trả về rỗng
            // Bạn nhớ kéo PictureBox vào form và đặt tên là pbLogo nhé
            if (this.Controls.Find("pbLogo", true).Length == 0) return "";
            PictureBox pb = this.Controls.Find("pbLogo", true)[0] as PictureBox;

            if (pb == null || pb.Image == null) return "";

            try
            {
                string path = Path.GetTempFileName(); // Tạo tên file ngẫu nhiên
                pb.Image.Save(path); // Lưu ảnh ra ổ cứng
                return path;
            }
            catch { return ""; }
        }

        // --- HÀM 2: XUẤT EXCEL (CÓ LOGO) ---
        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvBaoCao.Rows.Count == 0) return;

            SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx", FileName = "BaoCao_" + DateTime.Now.ToString("ddMMyyyy") };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                Excel.Application excelApp = new Excel.Application();
                Excel.Workbook excelWb = null;
                Excel.Worksheet excelWs = null;

                try
                {
                    excelWb = excelApp.Workbooks.Add();
                    excelWs = (Excel.Worksheet)excelWb.ActiveSheet;

                    int colCount = 0;
                    foreach (DataGridViewColumn col in dgvBaoCao.Columns) if (col.Visible) colCount++;

                    // --- [MỚI] CHÈN LOGO VÀO EXCEL ---
                    string logoPath = GetTempLogoPath();
                    if (!string.IsNullOrEmpty(logoPath))
                    {
                        // BÍ THUẬT: Dùng 'dynamic' để tránh lỗi MsoTriState
                        dynamic shapes = excelWs.Shapes;

                        // AddPicture(Filename, LinkToFile (0=False), SaveWithDocument (-1=True), Left, Top, Width, Height)
                        shapes.AddPicture(logoPath, 0, -1, 10, 5, 60, 60);

                        // Xóa file tạm sau khi chèn
                        try { File.Delete(logoPath); } catch { }
                    }

                    // --- ĐẨY DÒNG CHỮ XUỐNG DƯỚI ĐỂ TRÁNH ĐÈ LOGO ---
                    // Logo cao 60, nên ta bắt đầu viết chữ từ dòng 4 hoặc 5

                    // 1. Tiêu đề (Viết ở dòng 4)
                    Excel.Range titleRange = excelWs.Range[excelWs.Cells[4, 1], excelWs.Cells[4, colCount]];
                    titleRange.Merge();
                    titleRange.Value = "BÁO CÁO CHI TIÊU CÁ NHÂN";
                    titleRange.Font.Size = 20;
                    titleRange.Font.Bold = true;
                    titleRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                    // 2. Ngày tháng (Viết ở dòng 5)
                    Excel.Range infoRange = excelWs.Range[excelWs.Cells[5, 1], excelWs.Cells[5, colCount]];
                    infoRange.Merge();
                    infoRange.Value = $"{lblNgayXuat.Text} - {_tongTien}";
                    infoRange.Font.Size = 12;
                    infoRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignRight;

                    // 3. Bảng dữ liệu (Bắt đầu từ dòng 7)
                    int startRow = 7;

                    // (Code vẽ bảng giữ nguyên như cũ, chỉ thay đổi startRow)
                    int colIndex = 1;
                    foreach (DataGridViewColumn col in dgvBaoCao.Columns)
                    {
                        if (col.Visible)
                        {
                            excelWs.Cells[startRow, colIndex] = col.HeaderText;
                            Excel.Range headerCell = excelWs.Cells[startRow, colIndex];
                            headerCell.Font.Bold = true;
                            headerCell.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightGray);
                            headerCell.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                            colIndex++;
                        }
                    }

                    for (int i = 0; i < dgvBaoCao.Rows.Count; i++)
                    {
                        colIndex = 1;
                        for (int j = 0; j < dgvBaoCao.Columns.Count; j++)
                        {
                            if (dgvBaoCao.Columns[j].Visible)
                            {
                                var val = dgvBaoCao.Rows[i].Cells[j].Value;
                                int currentRow = startRow + 1 + i;

                                if (val is DateTime d)
                                    excelWs.Cells[currentRow, colIndex] = "'" + d.ToString("dd/MM/yyyy");
                                else
                                    excelWs.Cells[currentRow, colIndex] = val?.ToString();

                                ((Excel.Range)excelWs.Cells[currentRow, colIndex]).Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                                colIndex++;
                            }
                        }
                    }

                    excelWs.Columns.AutoFit();
                    excelWb.SaveAs(sfd.FileName);
                    FormThongBao.Show("Xuất Excel Thành Công", FormThongBao.Type.Success);
                }
                catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
                finally
                {
                    if (excelWs != null) System.Runtime.InteropServices.Marshal.ReleaseComObject(excelWs);
                    if (excelWb != null) { excelWb.Close(false); System.Runtime.InteropServices.Marshal.ReleaseComObject(excelWb); }
                    if (excelApp != null) { excelApp.Quit(); System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp); }
                }
            }
        }

        // --- HÀM 3: XUẤT WORD/PDF (CÓ LOGO) ---
        private void ExportToWordOrPdf(bool isPdf)
        {
            if (dgvBaoCao.Rows.Count == 0) return;

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.FileName = "BaoCao_" + DateTime.Now.ToString("ddMMyyyy");
            sfd.Filter = isPdf ? "PDF File|*.pdf" : "Word Document|*.docx";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                Word.Application wordApp = new Word.Application();
                Word.Document wordDoc = null;
                object missing = System.Reflection.Missing.Value;

                try
                {
                    wordDoc = wordApp.Documents.Add(ref missing, ref missing, ref missing, ref missing);

                    // --- [MỚI] CHÈN LOGO VÀO WORD ---
                    string logoPath = GetTempLogoPath();
                    if (!string.IsNullOrEmpty(logoPath))
                    {
                        Word.Paragraph pLogo = wordDoc.Paragraphs.Add(ref missing);
                        pLogo.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;

                        // Word Interop AddPicture dùng object true/false, không cần MsoTriState
                        object linkToFile = false;
                        object saveWithDoc = true;
                        Word.InlineShape pic = pLogo.Range.InlineShapes.AddPicture(logoPath, ref linkToFile, ref saveWithDoc, ref missing);

                        pic.Width = 60; // Chỉnh cỡ ảnh
                        pic.Height = 60;

                        pLogo.Range.InsertParagraphAfter();
                        try { File.Delete(logoPath); } catch { }
                    }

                    // (Code cũ giữ nguyên)
                    // 1. Viết tiêu đề
                    Word.Paragraph titlePara = wordDoc.Paragraphs.Add(ref missing);
                    titlePara.Range.Text = "BÁO CÁO CHI TIÊU CÁ NHÂN";
                    titlePara.Range.Font.Size = 20;
                    titlePara.Range.Font.Bold = 1;
                    titlePara.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
                    titlePara.Range.InsertParagraphAfter();

                    // 2. Viết ngày tháng
                    Word.Paragraph infoPara = wordDoc.Paragraphs.Add(ref missing);
                    infoPara.Range.Text = $"{lblNgayXuat.Text}\n{_tongTien}\n";
                    infoPara.Range.Font.Size = 12;
                    infoPara.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphRight;
                    infoPara.Range.InsertParagraphAfter();

                    // 3. Tạo bảng
                    int rows = dgvBaoCao.Rows.Count + 1;
                    int cols = 0;
                    foreach (DataGridViewColumn col in dgvBaoCao.Columns) if (col.Visible) cols++;

                    Word.Table table = wordDoc.Tables.Add(infoPara.Range, rows, cols, ref missing, ref missing);
                    table.Borders.Enable = 1;

                    // Header
                    int colIndex = 1;
                    foreach (DataGridViewColumn col in dgvBaoCao.Columns)
                    {
                        if (col.Visible)
                        {
                            table.Cell(1, colIndex).Range.Text = col.HeaderText;
                            table.Cell(1, colIndex).Range.Font.Bold = 1;
                            table.Cell(1, colIndex).Range.Shading.BackgroundPatternColor = Word.WdColor.wdColorGray25;
                            colIndex++;
                        }
                    }

                    // Data
                    for (int i = 0; i < dgvBaoCao.Rows.Count; i++)
                    {
                        colIndex = 1;
                        for (int j = 0; j < dgvBaoCao.Columns.Count; j++)
                        {
                            if (dgvBaoCao.Columns[j].Visible)
                            {
                                var val = dgvBaoCao.Rows[i].Cells[j].Value;
                                if (val is DateTime d) table.Cell(i + 2, colIndex).Range.Text = d.ToString("dd/MM/yyyy");
                                else table.Cell(i + 2, colIndex).Range.Text = val?.ToString();
                                colIndex++;
                            }
                        }
                    }

                    if (isPdf) wordDoc.SaveAs2(sfd.FileName, Word.WdSaveFormat.wdFormatPDF);
                    else wordDoc.SaveAs2(sfd.FileName);

                    FormThongBao.Show("Xuất File Thành Công", FormThongBao.Type.Success);
                }
                catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
                finally
                {
                    if (wordDoc != null) { wordDoc.Close(false); System.Runtime.InteropServices.Marshal.ReleaseComObject(wordDoc); }
                    if (wordApp != null) { wordApp.Quit(); System.Runtime.InteropServices.Marshal.ReleaseComObject(wordApp); }
                }
            }
        }

        // Nút click Excel/Word/PDF giữ nguyên chỉ gọi hàm
        private void btnWord_Click(object sender, EventArgs e) => ExportToWordOrPdf(false);
        private void btnPDF_Click(object sender, EventArgs e) => ExportToWordOrPdf(true);
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}