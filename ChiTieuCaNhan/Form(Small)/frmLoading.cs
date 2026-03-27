using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChiTieuCaNhan
{
    public partial class frmLoading : Form
    {
        public frmLoading()
        {
            InitializeComponent();
        }
        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            int borderRadius = 40; // Độ bo tròn
            int borderWidth = 12;  // Độ dày viền

            // Các lựa chọn khác: Color.Cyan (Xanh lơ sáng), Color.SkyBlue (Xanh trời nhạt)
            Color borderColor = Color.Black;
            // ----------------

            // Bật khử răng cưa
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, pictureBox1.Width, pictureBox1.Height);
            GraphicsPath path = new GraphicsPath();

            // Tính toán vùng vẽ để viền dày không bị cắt mất
            Rectangle pathRect = new Rectangle(rect.X + borderWidth / 2, rect.Y + borderWidth / 2,
                                             rect.Width - borderWidth, rect.Height - borderWidth);

            // Vẽ 4 góc bo tròn
            path.AddArc(pathRect.X, pathRect.Y, borderRadius, borderRadius, 180, 90);
            path.AddArc(pathRect.Right - borderRadius, pathRect.Y, borderRadius, borderRadius, 270, 90);
            path.AddArc(pathRect.Right - borderRadius, pathRect.Bottom - borderRadius, borderRadius, borderRadius, 0, 90);
            path.AddArc(pathRect.X, pathRect.Bottom - borderRadius, borderRadius, borderRadius, 90, 90);
            path.CloseFigure();

            // 1. Cắt ảnh theo hình bo tròn
            pictureBox1.Region = new Region(path);

            // 2. Vẽ viền màu XANH DA TRỜI
            using (Pen pen = new Pen(borderColor, borderWidth))
            {
                e.Graphics.DrawPath(pen, path);
            }
        }
    }
}
