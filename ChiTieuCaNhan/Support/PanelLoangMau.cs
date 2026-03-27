using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.ComponentModel; // Để hiển thị đẹp trong Properties

namespace ChiTieuCaNhan
{
    public class PanelLoangMau : Panel
    {
        // Tạo biến chứa màu mặc định
        private Color mauBatDau = Color.MediumPurple;
        private Color mauKetThuc = Color.DeepPink;
        private int gocLoang = 0; // 0 là ngang, 90 là dọc

        // Khai báo Property để nó hiện ra ngoài bảng Properties
        [Category("Tùy Chỉnh Màu")] // Gom nhóm trong bảng Properties
        [Description("Màu bắt đầu của gradient")]
        public Color MauBatDau
        {
            get { return mauBatDau; }
            set { mauBatDau = value; Invalidate(); } // Invalidate để vẽ lại ngay khi chọn màu
        }

        [Category("Tùy Chỉnh Màu")]
        public Color MauKetThuc
        {
            get { return mauKetThuc; }
            set { mauKetThuc = value; Invalidate(); }
        }

        [Category("Tùy Chỉnh Màu")]
        public int GocLoang
        {
            get { return gocLoang; }
            set { gocLoang = value; Invalidate(); }
        }

        public PanelLoangMau()
        {
            // Bật tính năng chống giật hình
            this.DoubleBuffered = true;
            this.ResizeRedraw = true; // Co giãn là tự vẽ lại màu
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // Code vẽ màu (như cũ nhưng dùng biến)
            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                this.MauBatDau,
                this.MauKetThuc,
                this.GocLoang))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }
    }
}
