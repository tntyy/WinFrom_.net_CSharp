namespace silde4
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
            this.lblinput = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.grbMau = new System.Windows.Forms.GroupBox();
            this.radGreen = new System.Windows.Forms.RadioButton();
            this.radBlue = new System.Windows.Forms.RadioButton();
            this.radDo = new System.Windows.Forms.RadioButton();
            this.grbPhongChu = new System.Windows.Forms.GroupBox();
            this.chbgachcahn = new System.Windows.Forms.CheckBox();
            this.chbinnghien = new System.Windows.Forms.CheckBox();
            this.chbindam = new System.Windows.Forms.CheckBox();
            this.lblHienThi = new System.Windows.Forms.Label();
            this.btnThoat = new System.Windows.Forms.Button();
            this.lblXuat = new System.Windows.Forms.Label();
            this.grbMau.SuspendLayout();
            this.grbPhongChu.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblinput
            // 
            this.lblinput.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblinput.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblinput.Location = new System.Drawing.Point(50, 24);
            this.lblinput.Name = "lblinput";
            this.lblinput.Size = new System.Drawing.Size(108, 48);
            this.lblinput.TabIndex = 0;
            this.lblinput.Text = "Nhập gì đi thím";
            this.lblinput.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(206, 24);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(471, 48);
            this.textBox1.TabIndex = 1;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // grbMau
            // 
            this.grbMau.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.grbMau.Controls.Add(this.radGreen);
            this.grbMau.Controls.Add(this.radBlue);
            this.grbMau.Controls.Add(this.radDo);
            this.grbMau.ForeColor = System.Drawing.Color.Red;
            this.grbMau.Location = new System.Drawing.Point(22, 113);
            this.grbMau.Name = "grbMau";
            this.grbMau.Size = new System.Drawing.Size(263, 171);
            this.grbMau.TabIndex = 2;
            this.grbMau.TabStop = false;
            this.grbMau.Text = "Color";
            // 
            // radGreen
            // 
            this.radGreen.AutoSize = true;
            this.radGreen.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radGreen.ForeColor = System.Drawing.Color.Green;
            this.radGreen.Location = new System.Drawing.Point(28, 127);
            this.radGreen.Name = "radGreen";
            this.radGreen.Size = new System.Drawing.Size(81, 24);
            this.radGreen.TabIndex = 2;
            this.radGreen.TabStop = true;
            this.radGreen.Text = "Green";
            this.radGreen.UseVisualStyleBackColor = true;
            this.radGreen.CheckedChanged += new System.EventHandler(this.radGreen_CheckedChanged);
            // 
            // radBlue
            // 
            this.radBlue.AutoSize = true;
            this.radBlue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radBlue.ForeColor = System.Drawing.Color.Blue;
            this.radBlue.Location = new System.Drawing.Point(28, 85);
            this.radBlue.Name = "radBlue";
            this.radBlue.Size = new System.Drawing.Size(68, 24);
            this.radBlue.TabIndex = 1;
            this.radBlue.TabStop = true;
            this.radBlue.Text = "Blue";
            this.radBlue.UseVisualStyleBackColor = true;
            this.radBlue.CheckedChanged += new System.EventHandler(this.radBlue_CheckedChanged);
            // 
            // radDo
            // 
            this.radDo.AutoSize = true;
            this.radDo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radDo.Location = new System.Drawing.Point(28, 41);
            this.radDo.Name = "radDo";
            this.radDo.Size = new System.Drawing.Size(63, 24);
            this.radDo.TabIndex = 0;
            this.radDo.TabStop = true;
            this.radDo.Text = "Red";
            this.radDo.UseVisualStyleBackColor = true;
            this.radDo.CheckedChanged += new System.EventHandler(this.radDo_CheckedChanged);
            // 
            // grbPhongChu
            // 
            this.grbPhongChu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.grbPhongChu.Controls.Add(this.chbgachcahn);
            this.grbPhongChu.Controls.Add(this.chbinnghien);
            this.grbPhongChu.Controls.Add(this.chbindam);
            this.grbPhongChu.ForeColor = System.Drawing.Color.Red;
            this.grbPhongChu.Location = new System.Drawing.Point(351, 113);
            this.grbPhongChu.Name = "grbPhongChu";
            this.grbPhongChu.Size = new System.Drawing.Size(286, 171);
            this.grbPhongChu.TabIndex = 3;
            this.grbPhongChu.TabStop = false;
            this.grbPhongChu.Text = "Font Chữ";
            // 
            // chbgachcahn
            // 
            this.chbgachcahn.AutoSize = true;
            this.chbgachcahn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chbgachcahn.ForeColor = System.Drawing.Color.Black;
            this.chbgachcahn.Location = new System.Drawing.Point(33, 125);
            this.chbgachcahn.Name = "chbgachcahn";
            this.chbgachcahn.Size = new System.Drawing.Size(200, 24);
            this.chbgachcahn.TabIndex = 2;
            this.chbgachcahn.Text = "Gach chân (undeeline)";
            this.chbgachcahn.UseVisualStyleBackColor = true;
            this.chbgachcahn.CheckedChanged += new System.EventHandler(this.checkBox3_CheckedChanged);
            // 
            // chbinnghien
            // 
            this.chbinnghien.AutoSize = true;
            this.chbinnghien.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chbinnghien.ForeColor = System.Drawing.Color.Black;
            this.chbinnghien.Location = new System.Drawing.Point(33, 85);
            this.chbinnghien.Name = "chbinnghien";
            this.chbinnghien.Size = new System.Drawing.Size(149, 24);
            this.chbinnghien.TabIndex = 1;
            this.chbinnghien.Text = "In nghiên (kalic)";
            this.chbinnghien.UseVisualStyleBackColor = true;
            this.chbinnghien.CheckedChanged += new System.EventHandler(this.chbinnghien_CheckedChanged);
            // 
            // chbindam
            // 
            this.chbindam.AutoSize = true;
            this.chbindam.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chbindam.ForeColor = System.Drawing.Color.Black;
            this.chbindam.Location = new System.Drawing.Point(33, 44);
            this.chbindam.Name = "chbindam";
            this.chbindam.Size = new System.Drawing.Size(128, 24);
            this.chbindam.TabIndex = 0;
            this.chbindam.Text = "In đậm (Bolt)";
            this.chbindam.UseVisualStyleBackColor = true;
            this.chbindam.CheckedChanged += new System.EventHandler(this.chbindam_CheckedChanged);
            // 
            // lblHienThi
            // 
            this.lblHienThi.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.lblHienThi.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHienThi.Location = new System.Drawing.Point(50, 332);
            this.lblHienThi.Name = "lblHienThi";
            this.lblHienThi.Size = new System.Drawing.Size(124, 48);
            this.lblHienThi.TabIndex = 4;
            this.lblHienThi.Text = "Hiện thị";
            this.lblHienThi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHienThi.Click += new System.EventHandler(this.lblHienThi_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnThoat.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThoat.Location = new System.Drawing.Point(593, 332);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(84, 48);
            this.btnThoat.TabIndex = 6;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // lblXuat
            // 
            this.lblXuat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lblXuat.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblXuat.ForeColor = System.Drawing.Color.Black;
            this.lblXuat.Location = new System.Drawing.Point(199, 332);
            this.lblXuat.Name = "lblXuat";
            this.lblXuat.Size = new System.Drawing.Size(362, 48);
            this.lblXuat.TabIndex = 7;
            this.lblXuat.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblXuat.Click += new System.EventHandler(this.lblXuat_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.CancelButton = this.btnThoat;
            this.ClientSize = new System.Drawing.Size(701, 413);
            this.Controls.Add(this.lblXuat);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.lblHienThi);
            this.Controls.Add(this.grbPhongChu);
            this.Controls.Add(this.grbMau);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.lblinput);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Định dạng";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grbMau.ResumeLayout(false);
            this.grbMau.PerformLayout();
            this.grbPhongChu.ResumeLayout(false);
            this.grbPhongChu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblinput;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.GroupBox grbMau;
        private System.Windows.Forms.GroupBox grbPhongChu;
        private System.Windows.Forms.CheckBox chbgachcahn;
        private System.Windows.Forms.CheckBox chbinnghien;
        private System.Windows.Forms.CheckBox chbindam;
        private System.Windows.Forms.Label lblHienThi;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Label lblXuat;
        private System.Windows.Forms.RadioButton radGreen;
        private System.Windows.Forms.RadioButton radBlue;
        private System.Windows.Forms.RadioButton radDo;
    }
}

