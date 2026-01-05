namespace slide10_TabConTrol
{
    partial class Form1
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
            this.ConLop = new System.Windows.Forms.TabControl();
            this.tabTRangChu = new System.Windows.Forms.TabPage();
            this.label2 = new System.Windows.Forms.Label();
            this.tabLop = new System.Windows.Forms.TabPage();
            this.tabSinhVien = new System.Windows.Forms.TabPage();
            this.label1 = new System.Windows.Forms.Label();
            this.btnThoat = new System.Windows.Forms.Button();
            this.btnTiep = new System.Windows.Forms.Button();
            this.btnTrangChu = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.ConLop.SuspendLayout();
            this.tabTRangChu.SuspendLayout();
            this.SuspendLayout();
            // 
            // ConLop
            // 
            this.ConLop.Controls.Add(this.tabTRangChu);
            this.ConLop.Controls.Add(this.tabLop);
            this.ConLop.Controls.Add(this.tabSinhVien);
            this.ConLop.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ConLop.Location = new System.Drawing.Point(12, 90);
            this.ConLop.Name = "ConLop";
            this.ConLop.SelectedIndex = 0;
            this.ConLop.Size = new System.Drawing.Size(761, 351);
            this.ConLop.TabIndex = 0;
            // 
            // tabTRangChu
            // 
            this.tabTRangChu.BackgroundImage = global::slide10_TabConTrol.Properties.Resources.anh2;
            this.tabTRangChu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tabTRangChu.Controls.Add(this.label2);
            this.tabTRangChu.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabTRangChu.Location = new System.Drawing.Point(4, 31);
            this.tabTRangChu.Name = "tabTRangChu";
            this.tabTRangChu.Padding = new System.Windows.Forms.Padding(3);
            this.tabTRangChu.Size = new System.Drawing.Size(753, 316);
            this.tabTRangChu.TabIndex = 0;
            this.tabTRangChu.Text = "TRANG CHỦ";
            this.tabTRangChu.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Lucida Handwriting", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(170, 96);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(422, 59);
            this.label2.TabIndex = 0;
            this.label2.Text = "CHÀO MỪNG ĐÃ ĐẾN";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabLop
            // 
            this.tabLop.Location = new System.Drawing.Point(4, 31);
            this.tabLop.Name = "tabLop";
            this.tabLop.Padding = new System.Windows.Forms.Padding(3);
            this.tabLop.Size = new System.Drawing.Size(753, 316);
            this.tabLop.TabIndex = 1;
            this.tabLop.Text = "LỚP";
            this.tabLop.UseVisualStyleBackColor = true;
            // 
            // tabSinhVien
            // 
            this.tabSinhVien.Location = new System.Drawing.Point(4, 31);
            this.tabSinhVien.Name = "tabSinhVien";
            this.tabSinhVien.Padding = new System.Windows.Forms.Padding(3);
            this.tabSinhVien.Size = new System.Drawing.Size(753, 316);
            this.tabSinhVien.TabIndex = 2;
            this.tabSinhVien.Text = "SINH VIÊN";
            this.tabSinhVien.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Lucida Handwriting", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(20, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(753, 61);
            this.label1.TabIndex = 1;
            this.label1.Text = "QUẢN LÝ LỚP VÀ SINH VIÊN";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnThoat
            // 
            this.btnThoat.BackColor = System.Drawing.Color.Red;
            this.btnThoat.Font = new System.Drawing.Font("Lucida Handwriting", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThoat.ForeColor = System.Drawing.Color.White;
            this.btnThoat.Location = new System.Drawing.Point(573, 464);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(146, 50);
            this.btnThoat.TabIndex = 2;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // btnTiep
            // 
            this.btnTiep.BackColor = System.Drawing.Color.Red;
            this.btnTiep.Font = new System.Drawing.Font("Lucida Handwriting", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTiep.ForeColor = System.Drawing.Color.White;
            this.btnTiep.Location = new System.Drawing.Point(47, 464);
            this.btnTiep.Name = "btnTiep";
            this.btnTiep.Size = new System.Drawing.Size(146, 50);
            this.btnTiep.TabIndex = 3;
            this.btnTiep.Text = "Tiếp";
            this.btnTiep.UseVisualStyleBackColor = false;
            this.btnTiep.Click += new System.EventHandler(this.btnTiep_Click);
            // 
            // btnTrangChu
            // 
            this.btnTrangChu.BackColor = System.Drawing.Color.Red;
            this.btnTrangChu.Font = new System.Drawing.Font("Lucida Handwriting", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTrangChu.ForeColor = System.Drawing.Color.White;
            this.btnTrangChu.Location = new System.Drawing.Point(299, 464);
            this.btnTrangChu.Name = "btnTrangChu";
            this.btnTrangChu.Size = new System.Drawing.Size(186, 50);
            this.btnTrangChu.TabIndex = 4;
            this.btnTrangChu.Text = "Về Trang Chủ";
            this.btnTrangChu.UseVisualStyleBackColor = false;
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(781, 526);
            this.Controls.Add(this.btnTrangChu);
            this.Controls.Add(this.btnTiep);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ConLop);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "QUẢN LÝ DANH SÁCH";
            this.ConLop.ResumeLayout(false);
            this.tabTRangChu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl ConLop;
        private System.Windows.Forms.TabPage tabTRangChu;
        private System.Windows.Forms.TabPage tabLop;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabSinhVien;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Button btnTiep;
        private System.Windows.Forms.Button btnTrangChu;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Label label2;
    }
}

