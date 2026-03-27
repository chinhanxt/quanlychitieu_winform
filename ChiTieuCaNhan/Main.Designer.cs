namespace ChiTieuCaNhan
{
    partial class Main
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            this.close = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnCongCu = new System.Windows.Forms.Button();
            this.btnFind = new System.Windows.Forms.Button();
            this.btnSoDo = new System.Windows.Forms.Button();
            this.btnOut = new System.Windows.Forms.Button();
            this.btnChiphi = new System.Windows.Forms.Button();
            this.btnThunhap = new System.Windows.Forms.Button();
            this.btnDanhmuc = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.btnthongtin = new System.Windows.Forms.PictureBox();
            this.Username = new System.Windows.Forms.Label();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.btnAI = new System.Windows.Forms.PictureBox();
            this.texAI = new System.Windows.Forms.Label();
            this.trangChuForm1 = new ChiTieuCaNhan.TrangChuForm();
            this.themDanhMuc1 = new ChiTieuCaNhan.ThemDanhMuc();
            this.thuNhapForm1 = new ChiTieuCaNhan.ThuNhapForm();
            this.chiPhiForm1 = new ChiTieuCaNhan.ChiPhiForm();
            this.soDoFormDashBroad1 = new ChiTieuCaNhan.SoDoFormDashBroad();
            this.loc1 = new ChiTieuCaNhan.Loc();
            this.congCuForm1 = new ChiTieuCaNhan.CongCuForm();
            this.thongTinAdmin1 = new ChiTieuCaNhan.ThongTinAdmin();
            this.ucNhapLieuAI1 = new ChiTieuCaNhan.ucNhapLieuAI();
            this.ucCaiDat1 = new ChiTieuCaNhan.ucCaiDat();
            this.ucTroLyTaiChinh1 = new ChiTieuCaNhan.ucTroLyTaiChinh();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnthongtin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnAI)).BeginInit();
            this.SuspendLayout();
            // 
            // close
            // 
            this.close.AutoSize = true;
            this.close.Cursor = System.Windows.Forms.Cursors.Hand;
            this.close.Font = new System.Drawing.Font("Snap ITC", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.close.ForeColor = System.Drawing.Color.White;
            this.close.Location = new System.Drawing.Point(1471, 9);
            this.close.Name = "close";
            this.close.Size = new System.Drawing.Size(34, 30);
            this.close.TabIndex = 6;
            this.close.Text = "X";
            this.close.Click += new System.EventHandler(this.close_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Black;
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.close);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1515, 62);
            this.panel1.TabIndex = 7;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(12, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(58, 61);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(76, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(211, 28);
            this.label1.TabIndex = 7;
            this.label1.Text = "Chi Tiêu Cá Nhân";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Black;
            this.panel2.Controls.Add(this.btnCongCu);
            this.panel2.Controls.Add(this.btnFind);
            this.panel2.Controls.Add(this.btnSoDo);
            this.panel2.Controls.Add(this.btnOut);
            this.panel2.Controls.Add(this.btnChiphi);
            this.panel2.Controls.Add(this.btnThunhap);
            this.panel2.Controls.Add(this.btnDanhmuc);
            this.panel2.Controls.Add(this.btnHome);
            this.panel2.Controls.Add(this.btnthongtin);
            this.panel2.Controls.Add(this.Username);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 62);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(284, 843);
            this.panel2.TabIndex = 8;
            // 
            // btnCongCu
            // 
            this.btnCongCu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCongCu.FlatAppearance.BorderSize = 0;
            this.btnCongCu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCongCu.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCongCu.ForeColor = System.Drawing.Color.White;
            this.btnCongCu.Image = ((System.Drawing.Image)(resources.GetObject("btnCongCu.Image")));
            this.btnCongCu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCongCu.Location = new System.Drawing.Point(12, 625);
            this.btnCongCu.Name = "btnCongCu";
            this.btnCongCu.Size = new System.Drawing.Size(309, 59);
            this.btnCongCu.TabIndex = 15;
            this.btnCongCu.Text = "Phân Tích";
            this.btnCongCu.UseVisualStyleBackColor = true;
            this.btnCongCu.Click += new System.EventHandler(this.btnCongCu_Click);
            // 
            // btnFind
            // 
            this.btnFind.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFind.FlatAppearance.BorderSize = 0;
            this.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFind.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFind.ForeColor = System.Drawing.Color.White;
            this.btnFind.Image = ((System.Drawing.Image)(resources.GetObject("btnFind.Image")));
            this.btnFind.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFind.Location = new System.Drawing.Point(12, 560);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(309, 59);
            this.btnFind.TabIndex = 14;
            this.btnFind.Text = "Thống kê";
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // btnSoDo
            // 
            this.btnSoDo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSoDo.FlatAppearance.BorderSize = 0;
            this.btnSoDo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSoDo.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSoDo.ForeColor = System.Drawing.Color.White;
            this.btnSoDo.Image = ((System.Drawing.Image)(resources.GetObject("btnSoDo.Image")));
            this.btnSoDo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSoDo.Location = new System.Drawing.Point(12, 495);
            this.btnSoDo.Name = "btnSoDo";
            this.btnSoDo.Size = new System.Drawing.Size(278, 59);
            this.btnSoDo.TabIndex = 13;
            this.btnSoDo.Text = "Sơ Đồ";
            this.btnSoDo.UseVisualStyleBackColor = true;
            this.btnSoDo.Click += new System.EventHandler(this.btnSoDo_Click);
            // 
            // btnOut
            // 
            this.btnOut.BackColor = System.Drawing.Color.Black;
            this.btnOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOut.FlatAppearance.BorderSize = 0;
            this.btnOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOut.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOut.ForeColor = System.Drawing.Color.White;
            this.btnOut.Image = ((System.Drawing.Image)(resources.GetObject("btnOut.Image")));
            this.btnOut.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOut.Location = new System.Drawing.Point(17, 768);
            this.btnOut.Name = "btnOut";
            this.btnOut.Size = new System.Drawing.Size(247, 59);
            this.btnOut.TabIndex = 9;
            this.btnOut.Text = "Thoát";
            this.btnOut.UseVisualStyleBackColor = false;
            this.btnOut.Click += new System.EventHandler(this.btnOut_Click);
            // 
            // btnChiphi
            // 
            this.btnChiphi.BackColor = System.Drawing.Color.Black;
            this.btnChiphi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChiphi.FlatAppearance.BorderSize = 0;
            this.btnChiphi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChiphi.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChiphi.ForeColor = System.Drawing.Color.White;
            this.btnChiphi.Image = ((System.Drawing.Image)(resources.GetObject("btnChiphi.Image")));
            this.btnChiphi.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnChiphi.Location = new System.Drawing.Point(12, 430);
            this.btnChiphi.Name = "btnChiphi";
            this.btnChiphi.Size = new System.Drawing.Size(292, 59);
            this.btnChiphi.TabIndex = 9;
            this.btnChiphi.Text = "Chi Phí";
            this.btnChiphi.UseVisualStyleBackColor = false;
            this.btnChiphi.Click += new System.EventHandler(this.btnChiphi_Click);
            // 
            // btnThunhap
            // 
            this.btnThunhap.BackColor = System.Drawing.Color.Black;
            this.btnThunhap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThunhap.FlatAppearance.BorderSize = 0;
            this.btnThunhap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThunhap.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThunhap.ForeColor = System.Drawing.Color.White;
            this.btnThunhap.Image = ((System.Drawing.Image)(resources.GetObject("btnThunhap.Image")));
            this.btnThunhap.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnThunhap.Location = new System.Drawing.Point(12, 365);
            this.btnThunhap.Name = "btnThunhap";
            this.btnThunhap.Size = new System.Drawing.Size(318, 59);
            this.btnThunhap.TabIndex = 9;
            this.btnThunhap.Text = "Thu Nhập ";
            this.btnThunhap.UseVisualStyleBackColor = false;
            this.btnThunhap.Click += new System.EventHandler(this.btnThunhap_Click);
            // 
            // btnDanhmuc
            // 
            this.btnDanhmuc.BackColor = System.Drawing.Color.Black;
            this.btnDanhmuc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDanhmuc.FlatAppearance.BorderSize = 0;
            this.btnDanhmuc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDanhmuc.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDanhmuc.ForeColor = System.Drawing.Color.White;
            this.btnDanhmuc.Image = ((System.Drawing.Image)(resources.GetObject("btnDanhmuc.Image")));
            this.btnDanhmuc.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDanhmuc.Location = new System.Drawing.Point(12, 300);
            this.btnDanhmuc.Name = "btnDanhmuc";
            this.btnDanhmuc.Size = new System.Drawing.Size(318, 59);
            this.btnDanhmuc.TabIndex = 9;
            this.btnDanhmuc.Text = "Danh Mục";
            this.btnDanhmuc.UseVisualStyleBackColor = false;
            this.btnDanhmuc.Click += new System.EventHandler(this.btnDanhmuc_Click);
            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.Black;
            this.btnHome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHome.FlatAppearance.BorderSize = 0;
            this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHome.ForeColor = System.Drawing.Color.White;
            this.btnHome.Image = ((System.Drawing.Image)(resources.GetObject("btnHome.Image")));
            this.btnHome.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHome.Location = new System.Drawing.Point(12, 235);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(318, 59);
            this.btnHome.TabIndex = 9;
            this.btnHome.Text = "Trang Chủ";
            this.btnHome.UseVisualStyleBackColor = false;
            this.btnHome.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnthongtin
            // 
            this.btnthongtin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnthongtin.Image = ((System.Drawing.Image)(resources.GetObject("btnthongtin.Image")));
            this.btnthongtin.Location = new System.Drawing.Point(46, 6);
            this.btnthongtin.Name = "btnthongtin";
            this.btnthongtin.Size = new System.Drawing.Size(186, 177);
            this.btnthongtin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnthongtin.TabIndex = 8;
            this.btnthongtin.TabStop = false;
            this.btnthongtin.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // Username
            // 
            this.Username.AutoSize = true;
            this.Username.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Username.ForeColor = System.Drawing.Color.White;
            this.Username.Location = new System.Drawing.Point(12, 186);
            this.Username.Name = "Username";
            this.Username.Size = new System.Drawing.Size(139, 28);
            this.Username.TabIndex = 7;
            this.Username.Text = "Xin Chào!!!";
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "key.png");
            // 
            // btnAI
            // 
            this.btnAI.BackColor = System.Drawing.Color.White;
            this.btnAI.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnAI.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAI.Image = ((System.Drawing.Image)(resources.GetObject("btnAI.Image")));
            this.btnAI.Location = new System.Drawing.Point(1384, 68);
            this.btnAI.Name = "btnAI";
            this.btnAI.Size = new System.Drawing.Size(119, 74);
            this.btnAI.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnAI.TabIndex = 9;
            this.btnAI.TabStop = false;
            this.btnAI.Click += new System.EventHandler(this.btnAI_Click);
            // 
            // texAI
            // 
            this.texAI.AutoSize = true;
            this.texAI.BackColor = System.Drawing.Color.White;
            this.texAI.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.texAI.ForeColor = System.Drawing.Color.Red;
            this.texAI.Image = ((System.Drawing.Image)(resources.GetObject("texAI.Image")));
            this.texAI.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.texAI.Location = new System.Drawing.Point(1233, 94);
            this.texAI.Name = "texAI";
            this.texAI.Size = new System.Drawing.Size(169, 24);
            this.texAI.TabIndex = 21;
            this.texAI.Text = "Sử Dụng AI       ";
            // 
            // trangChuForm1
            // 
            this.trangChuForm1.BackColor = System.Drawing.Color.White;
            this.trangChuForm1.Location = new System.Drawing.Point(290, 62);
            this.trangChuForm1.Name = "trangChuForm1";
            this.trangChuForm1.Size = new System.Drawing.Size(1227, 838);
            this.trangChuForm1.TabIndex = 16;
            // 
            // themDanhMuc1
            // 
            this.themDanhMuc1.BackColor = System.Drawing.Color.White;
            this.themDanhMuc1.Location = new System.Drawing.Point(285, 62);
            this.themDanhMuc1.Name = "themDanhMuc1";
            this.themDanhMuc1.Size = new System.Drawing.Size(1227, 838);
            this.themDanhMuc1.TabIndex = 14;
            // 
            // thuNhapForm1
            // 
            this.thuNhapForm1.BackColor = System.Drawing.Color.White;
            this.thuNhapForm1.Location = new System.Drawing.Point(285, 62);
            this.thuNhapForm1.Name = "thuNhapForm1";
            this.thuNhapForm1.Size = new System.Drawing.Size(1227, 838);
            this.thuNhapForm1.TabIndex = 13;
            // 
            // chiPhiForm1
            // 
            this.chiPhiForm1.BackColor = System.Drawing.Color.White;
            this.chiPhiForm1.Location = new System.Drawing.Point(285, 62);
            this.chiPhiForm1.Name = "chiPhiForm1";
            this.chiPhiForm1.Size = new System.Drawing.Size(1227, 838);
            this.chiPhiForm1.TabIndex = 12;
            // 
            // soDoFormDashBroad1
            // 
            this.soDoFormDashBroad1.BackColor = System.Drawing.Color.White;
            this.soDoFormDashBroad1.Location = new System.Drawing.Point(285, 62);
            this.soDoFormDashBroad1.Name = "soDoFormDashBroad1";
            this.soDoFormDashBroad1.Size = new System.Drawing.Size(1227, 838);
            this.soDoFormDashBroad1.TabIndex = 11;
            // 
            // loc1
            // 
            this.loc1.BackColor = System.Drawing.Color.White;
            this.loc1.Location = new System.Drawing.Point(285, 62);
            this.loc1.Name = "loc1";
            this.loc1.Size = new System.Drawing.Size(1227, 838);
            this.loc1.TabIndex = 10;
            // 
            // congCuForm1
            // 
            this.congCuForm1.BackColor = System.Drawing.Color.White;
            this.congCuForm1.Location = new System.Drawing.Point(285, 62);
            this.congCuForm1.Name = "congCuForm1";
            this.congCuForm1.Size = new System.Drawing.Size(1227, 838);
            this.congCuForm1.TabIndex = 18;
            // 
            // thongTinAdmin1
            // 
            this.thongTinAdmin1.BackColor = System.Drawing.Color.Black;
            this.thongTinAdmin1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.thongTinAdmin1.Location = new System.Drawing.Point(287, 62);
            this.thongTinAdmin1.Name = "thongTinAdmin1";
            this.thongTinAdmin1.Size = new System.Drawing.Size(1227, 838);
            this.thongTinAdmin1.TabIndex = 15;
            // 
            // ucNhapLieuAI1
            // 
            this.ucNhapLieuAI1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ucNhapLieuAI1.Location = new System.Drawing.Point(285, 62);
            this.ucNhapLieuAI1.Name = "ucNhapLieuAI1";
            this.ucNhapLieuAI1.Size = new System.Drawing.Size(1227, 838);
            this.ucNhapLieuAI1.TabIndex = 17;
            // 
            // ucCaiDat1
            // 
            this.ucCaiDat1.BackColor = System.Drawing.Color.White;
            this.ucCaiDat1.Location = new System.Drawing.Point(285, 62);
            this.ucCaiDat1.Name = "ucCaiDat1";
            this.ucCaiDat1.Size = new System.Drawing.Size(1227, 838);
            this.ucCaiDat1.TabIndex = 20;
            // 
            // ucTroLyTaiChinh1
            // 
            this.ucTroLyTaiChinh1.BackColor = System.Drawing.Color.White;
            this.ucTroLyTaiChinh1.Location = new System.Drawing.Point(285, 62);
            this.ucTroLyTaiChinh1.Name = "ucTroLyTaiChinh1";
            this.ucTroLyTaiChinh1.Size = new System.Drawing.Size(1227, 838);
            this.ucTroLyTaiChinh1.TabIndex = 19;
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1515, 905);
            this.Controls.Add(this.texAI);
            this.Controls.Add(this.btnAI);
            this.Controls.Add(this.trangChuForm1);
            this.Controls.Add(this.themDanhMuc1);
            this.Controls.Add(this.thuNhapForm1);
            this.Controls.Add(this.chiPhiForm1);
            this.Controls.Add(this.soDoFormDashBroad1);
            this.Controls.Add(this.loc1);
            this.Controls.Add(this.congCuForm1);
            this.Controls.Add(this.thongTinAdmin1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.ucNhapLieuAI1);
            this.Controls.Add(this.ucCaiDat1);
            this.Controls.Add(this.ucTroLyTaiChinh1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Main";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnthongtin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnAI)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label close;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox btnthongtin;
        private System.Windows.Forms.Label Username;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnChiphi;
        private System.Windows.Forms.Button btnThunhap;
        private System.Windows.Forms.Button btnDanhmuc;
        private System.Windows.Forms.Button btnOut;
        private System.Windows.Forms.Button btnSoDo;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.Button btnCongCu;
        private Loc loc1;
        private SoDoFormDashBroad soDoFormDashBroad1;
        private ChiPhiForm chiPhiForm1;
        private ThuNhapForm thuNhapForm1;
        private ThemDanhMuc themDanhMuc1;
        private ThongTinAdmin thongTinAdmin1;
        private TrangChuForm trangChuForm1;
        private ucNhapLieuAI ucNhapLieuAI1;
        private System.Windows.Forms.PictureBox btnAI;
        private CongCuForm congCuForm1;
        private ucTroLyTaiChinh ucTroLyTaiChinh1;
        private ucCaiDat ucCaiDat1;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Label texAI;
    }
}