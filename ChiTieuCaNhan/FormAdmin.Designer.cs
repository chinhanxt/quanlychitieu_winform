namespace ChiTieuCaNhan
{
    partial class FormAdmin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAdmin));
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblBadge = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnChuong = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.close = new System.Windows.Forms.Label();
            this.lblXinChao = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnMenuQuanLyUser = new System.Windows.Forms.Button();
            this.btnTrangChu = new System.Windows.Forms.Button();
            this.btnOut = new System.Windows.Forms.Button();
            this.btnthongtin = new System.Windows.Forms.PictureBox();
            this.panelMain = new System.Windows.Forms.Panel();
            this.uC_TrangChuAdmin1 = new ChiTieuCaNhan.UC_TrangChuAdmin();
            this.pnlNotiList = new System.Windows.Forms.Panel();
            this.lstNoti = new System.Windows.Forms.ListBox();
            this.timerCheckEmail = new System.Windows.Forms.Timer(this.components);
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnChuong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnthongtin)).BeginInit();
            this.panelMain.SuspendLayout();
            this.pnlNotiList.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Black;
            this.panel1.Controls.Add(this.lblBadge);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.btnChuong);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.close);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(284, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1213, 62);
            this.panel1.TabIndex = 9;
            // 
            // lblBadge
            // 
            this.lblBadge.AutoSize = true;
            this.lblBadge.BackColor = System.Drawing.Color.Transparent;
            this.lblBadge.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblBadge.ForeColor = System.Drawing.Color.Red;
            this.lblBadge.Location = new System.Drawing.Point(351, 12);
            this.lblBadge.Name = "lblBadge";
            this.lblBadge.Size = new System.Drawing.Size(28, 32);
            this.lblBadge.TabIndex = 14;
            this.lblBadge.Text = "0";
            this.lblBadge.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label2.Font = new System.Drawing.Font("Snap ITC", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(1167, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(34, 30);
            this.label2.TabIndex = 7;
            this.label2.Text = "X";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // btnChuong
            // 
            this.btnChuong.BackColor = System.Drawing.Color.Transparent;
            this.btnChuong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChuong.Image = ((System.Drawing.Image)(resources.GetObject("btnChuong.Image")));
            this.btnChuong.Location = new System.Drawing.Point(293, 9);
            this.btnChuong.Name = "btnChuong";
            this.btnChuong.Size = new System.Drawing.Size(100, 50);
            this.btnChuong.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnChuong.TabIndex = 15;
            this.btnChuong.TabStop = false;
            this.btnChuong.Click += new System.EventHandler(this.btnChuong_Click);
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
            // 
            // lblXinChao
            // 
            this.lblXinChao.AutoSize = true;
            this.lblXinChao.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblXinChao.ForeColor = System.Drawing.Color.White;
            this.lblXinChao.Location = new System.Drawing.Point(12, 186);
            this.lblXinChao.Name = "lblXinChao";
            this.lblXinChao.Size = new System.Drawing.Size(139, 28);
            this.lblXinChao.TabIndex = 7;
            this.lblXinChao.Text = "Xin Chào!!!";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Black;
            this.panel2.Controls.Add(this.btnMenuQuanLyUser);
            this.panel2.Controls.Add(this.btnTrangChu);
            this.panel2.Controls.Add(this.btnOut);
            this.panel2.Controls.Add(this.btnthongtin);
            this.panel2.Controls.Add(this.lblXinChao);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(284, 858);
            this.panel2.TabIndex = 10;
            // 
            // btnMenuQuanLyUser
            // 
            this.btnMenuQuanLyUser.FlatAppearance.BorderSize = 2;
            this.btnMenuQuanLyUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuQuanLyUser.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnMenuQuanLyUser.ForeColor = System.Drawing.Color.White;
            this.btnMenuQuanLyUser.Location = new System.Drawing.Point(12, 327);
            this.btnMenuQuanLyUser.Name = "btnMenuQuanLyUser";
            this.btnMenuQuanLyUser.Size = new System.Drawing.Size(266, 67);
            this.btnMenuQuanLyUser.TabIndex = 10;
            this.btnMenuQuanLyUser.Text = "Quản Lý User";
            this.btnMenuQuanLyUser.UseVisualStyleBackColor = true;
            this.btnMenuQuanLyUser.Click += new System.EventHandler(this.btnMenuQuanLyUser_Click);
            // 
            // btnTrangChu
            // 
            this.btnTrangChu.FlatAppearance.BorderSize = 2;
            this.btnTrangChu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrangChu.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnTrangChu.ForeColor = System.Drawing.Color.White;
            this.btnTrangChu.Location = new System.Drawing.Point(12, 240);
            this.btnTrangChu.Name = "btnTrangChu";
            this.btnTrangChu.Size = new System.Drawing.Size(266, 67);
            this.btnTrangChu.TabIndex = 10;
            this.btnTrangChu.Text = "Trang Chủ";
            this.btnTrangChu.UseVisualStyleBackColor = true;
            this.btnTrangChu.Click += new System.EventHandler(this.btnTrangChu_Click);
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
            this.btnOut.Size = new System.Drawing.Size(273, 59);
            this.btnOut.TabIndex = 9;
            this.btnOut.Text = "Thoát";
            this.btnOut.UseVisualStyleBackColor = false;
            this.btnOut.Click += new System.EventHandler(this.btnDangXuat_Click);
            // 
            // btnthongtin
            // 
            this.btnthongtin.BackColor = System.Drawing.Color.Transparent;
            this.btnthongtin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnthongtin.Image = ((System.Drawing.Image)(resources.GetObject("btnthongtin.Image")));
            this.btnthongtin.Location = new System.Drawing.Point(46, 6);
            this.btnthongtin.Name = "btnthongtin";
            this.btnthongtin.Size = new System.Drawing.Size(186, 177);
            this.btnthongtin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnthongtin.TabIndex = 8;
            this.btnthongtin.TabStop = false;
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.Gray;
            this.panelMain.Controls.Add(this.uC_TrangChuAdmin1);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(284, 62);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1213, 796);
            this.panelMain.TabIndex = 11;
            // 
            // uC_TrangChuAdmin1
            // 
            this.uC_TrangChuAdmin1.BackColor = System.Drawing.Color.White;
            this.uC_TrangChuAdmin1.Location = new System.Drawing.Point(0, 0);
            this.uC_TrangChuAdmin1.Name = "uC_TrangChuAdmin1";
            this.uC_TrangChuAdmin1.Size = new System.Drawing.Size(1227, 838);
            this.uC_TrangChuAdmin1.TabIndex = 0;
            // 
            // pnlNotiList
            // 
            this.pnlNotiList.Controls.Add(this.lstNoti);
            this.pnlNotiList.Location = new System.Drawing.Point(284, 62);
            this.pnlNotiList.Name = "pnlNotiList";
            this.pnlNotiList.Size = new System.Drawing.Size(712, 183);
            this.pnlNotiList.TabIndex = 14;
            this.pnlNotiList.Visible = false;
            // 
            // lstNoti
            // 
            this.lstNoti.BackColor = System.Drawing.Color.White;
            this.lstNoti.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstNoti.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstNoti.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstNoti.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lstNoti.FormattingEnabled = true;
            this.lstNoti.ItemHeight = 35;
            this.lstNoti.Location = new System.Drawing.Point(0, 0);
            this.lstNoti.Name = "lstNoti";
            this.lstNoti.Size = new System.Drawing.Size(712, 183);
            this.lstNoti.TabIndex = 0;
            this.lstNoti.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lstNoti_DrawItem);
            this.lstNoti.DoubleClick += new System.EventHandler(this.lstNoti_DoubleClick_1);
            // 
            // FormAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1497, 858);
            this.Controls.Add(this.pnlNotiList);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormAdmin";
            this.Text = " ";
            this.Load += new System.EventHandler(this.uC_QuanLyUser1_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnChuong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnthongtin)).EndInit();
            this.panelMain.ResumeLayout(false);
            this.pnlNotiList.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label close;
        private System.Windows.Forms.PictureBox btnthongtin;
        private System.Windows.Forms.Label lblXinChao;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnOut;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnTrangChu;
        private System.Windows.Forms.Button btnMenuQuanLyUser;
        private UC_TrangChuAdmin uC_TrangChuAdmin1;
        private System.Windows.Forms.Label lblBadge;
        private System.Windows.Forms.PictureBox btnChuong;
        private System.Windows.Forms.Panel pnlNotiList;
        private System.Windows.Forms.ListBox lstNoti;
        private System.Windows.Forms.Timer timerCheckEmail;
    }
}