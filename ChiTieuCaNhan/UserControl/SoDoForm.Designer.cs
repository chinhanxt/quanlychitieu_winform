namespace ChiTieuCaNhan
{
    partial class SoDoForm
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;


        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SoDoForm));
            this.cartesianChart1 = new LiveCharts.WinForms.CartesianChart();
            this.cartesianChart2 = new LiveCharts.WinForms.CartesianChart();
            this.lblTongThuNhap = new System.Windows.Forms.Label();
            this.lblTongTienChi = new System.Windows.Forms.Label();
            this.thunhappie = new System.Windows.Forms.Integration.ElementHost();
            this.pieChart2 = new LiveCharts.Wpf.PieChart();
            this.chiphipie = new System.Windows.Forms.Integration.ElementHost();
            this.pieChart1 = new LiveCharts.Wpf.PieChart();
            this.elementHost1 = new System.Windows.Forms.Integration.ElementHost();
            this.chartThuNhap12T = new LiveCharts.Wpf.CartesianChart();
            this.elementHost2 = new System.Windows.Forms.Integration.ElementHost();
            this.chartChiPhi12T = new LiveCharts.Wpf.CartesianChart();
            this.pictureBox13 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox13)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // cartesianChart1
            // 
            this.cartesianChart1.Location = new System.Drawing.Point(40, 437);
            this.cartesianChart1.Name = "cartesianChart1";
            this.cartesianChart1.Size = new System.Drawing.Size(352, 233);
            this.cartesianChart1.TabIndex = 0;
            this.cartesianChart1.Text = "cartesianChart1";
            // 
            // cartesianChart2
            // 
            this.cartesianChart2.Location = new System.Drawing.Point(40, 81);
            this.cartesianChart2.Name = "cartesianChart2";
            this.cartesianChart2.Size = new System.Drawing.Size(352, 233);
            this.cartesianChart2.TabIndex = 0;
            this.cartesianChart2.Text = "cartesianChart1";
            // 
            // lblTongThuNhap
            // 
            this.lblTongThuNhap.AutoSize = true;
            this.lblTongThuNhap.Font = new System.Drawing.Font("Cambria", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblTongThuNhap.Location = new System.Drawing.Point(103, 385);
            this.lblTongThuNhap.Name = "lblTongThuNhap";
            this.lblTongThuNhap.Size = new System.Drawing.Size(83, 36);
            this.lblTongThuNhap.TabIndex = 2;
            this.lblTongThuNhap.Text = "Tổng";
            // 
            // lblTongTienChi
            // 
            this.lblTongTienChi.AutoSize = true;
            this.lblTongTienChi.Font = new System.Drawing.Font("Cambria", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblTongTienChi.Location = new System.Drawing.Point(103, 722);
            this.lblTongTienChi.Name = "lblTongTienChi";
            this.lblTongTienChi.Size = new System.Drawing.Size(83, 36);
            this.lblTongTienChi.TabIndex = 2;
            this.lblTongTienChi.Text = "Tổng";
            // 
            // thunhappie
            // 
            this.thunhappie.Location = new System.Drawing.Point(909, 446);
            this.thunhappie.Name = "thunhappie";
            this.thunhappie.Size = new System.Drawing.Size(296, 224);
            this.thunhappie.TabIndex = 3;
            this.thunhappie.Text = "elementHost1";
            this.thunhappie.Child = this.pieChart2;
            // 
            // chiphipie
            // 
            this.chiphipie.Location = new System.Drawing.Point(909, 90);
            this.chiphipie.Name = "chiphipie";
            this.chiphipie.Size = new System.Drawing.Size(296, 224);
            this.chiphipie.TabIndex = 4;
            this.chiphipie.Text = "elementHost2";
            this.chiphipie.ChildChanged += new System.EventHandler<System.Windows.Forms.Integration.ChildChangedEventArgs>(this.chiphipie_ChildChanged);
            this.chiphipie.Child = this.pieChart1;
            // 
            // elementHost1
            // 
            this.elementHost1.Location = new System.Drawing.Point(428, 69);
            this.elementHost1.Name = "elementHost1";
            this.elementHost1.Size = new System.Drawing.Size(443, 245);
            this.elementHost1.TabIndex = 6;
            this.elementHost1.Text = "elementHost1";
            this.elementHost1.Child = this.chartThuNhap12T;
            // 
            // elementHost2
            // 
            this.elementHost2.Location = new System.Drawing.Point(428, 425);
            this.elementHost2.Name = "elementHost2";
            this.elementHost2.Size = new System.Drawing.Size(443, 245);
            this.elementHost2.TabIndex = 6;
            this.elementHost2.Text = "elementHost1";
            this.elementHost2.Child = this.chartChiPhi12T;
            // 
            // pictureBox13
            // 
            this.pictureBox13.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox13.Image")));
            this.pictureBox13.Location = new System.Drawing.Point(43, 673);
            this.pictureBox13.Name = "pictureBox13";
            this.pictureBox13.Size = new System.Drawing.Size(52, 36);
            this.pictureBox13.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox13.TabIndex = 3;
            this.pictureBox13.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Cambria", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(103, 673);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(106, 33);
            this.label2.TabIndex = 4;
            this.label2.Text = "Chi Phí";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(43, 335);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(52, 36);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Cambria", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(103, 338);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(141, 33);
            this.label1.TabIndex = 4;
            this.label1.Text = "Thu Nhập";
            // 
            // SoDoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pictureBox13);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblTongTienChi);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.elementHost2);
            this.Controls.Add(this.lblTongThuNhap);
            this.Controls.Add(this.elementHost1);
            this.Controls.Add(this.chiphipie);
            this.Controls.Add(this.thunhappie);
            this.Controls.Add(this.cartesianChart2);
            this.Controls.Add(this.cartesianChart1);
            this.Name = "SoDoForm";
            this.Size = new System.Drawing.Size(1227, 838);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox13)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private LiveCharts.WinForms.CartesianChart cartesianChart1;
        private LiveCharts.WinForms.CartesianChart cartesianChart2;
        private System.Windows.Forms.Label lblTongThuNhap;
        private System.Windows.Forms.Label lblTongTienChi;
        private System.Windows.Forms.Integration.ElementHost thunhappie;
        private LiveCharts.Wpf.PieChart pieChart2;
        private System.Windows.Forms.Integration.ElementHost chiphipie;
        private LiveCharts.Wpf.PieChart pieChart1;
        private System.Windows.Forms.Integration.ElementHost elementHost1;
        private LiveCharts.Wpf.CartesianChart chartThuNhap12T;
        private System.Windows.Forms.Integration.ElementHost elementHost2;
        private LiveCharts.Wpf.CartesianChart chartChiPhi12T;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox13;
        private System.Windows.Forms.Label label2;
    }
}
