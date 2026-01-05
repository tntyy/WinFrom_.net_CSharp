namespace silde3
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
            this.grbSoThich = new System.Windows.Forms.GroupBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.chkXinhDep = new System.Windows.Forms.CheckBox();
            this.chkXemPhim = new System.Windows.Forms.CheckBox();
            this.chk = new System.Windows.Forms.CheckBox();
            this.chkkhac = new System.Windows.Forms.CheckBox();
            this.blbKhac = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btnHoanThanh = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.grbSoThich.SuspendLayout();
            this.SuspendLayout();
            // 
            // grbSoThich
            // 
            this.grbSoThich.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.grbSoThich.Controls.Add(this.btnReset);
            this.grbSoThich.Controls.Add(this.btnHoanThanh);
            this.grbSoThich.Controls.Add(this.textBox1);
            this.grbSoThich.Controls.Add(this.blbKhac);
            this.grbSoThich.Controls.Add(this.chkkhac);
            this.grbSoThich.Controls.Add(this.chk);
            this.grbSoThich.Controls.Add(this.chkXemPhim);
            this.grbSoThich.Controls.Add(this.chkXinhDep);
            this.grbSoThich.Cursor = System.Windows.Forms.Cursors.Hand;
            this.grbSoThich.ForeColor = System.Drawing.Color.White;
            this.grbSoThich.Location = new System.Drawing.Point(232, 83);
            this.grbSoThich.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.grbSoThich.Name = "grbSoThich";
            this.grbSoThich.Padding = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.grbSoThich.Size = new System.Drawing.Size(486, 389);
            this.grbSoThich.TabIndex = 0;
            this.grbSoThich.TabStop = false;
            this.grbSoThich.Text = "Thích gì ở bồ em?";
            // 
            // chkXinhDep
            // 
            this.chkXinhDep.AutoSize = true;
            this.chkXinhDep.Location = new System.Drawing.Point(76, 45);
            this.chkXinhDep.Name = "chkXinhDep";
            this.chkXinhDep.Size = new System.Drawing.Size(120, 29);
            this.chkXinhDep.TabIndex = 0;
            this.chkXinhDep.Text = "Xinh đẹp";
            this.chkXinhDep.UseVisualStyleBackColor = true;
            // 
            // chkXemPhim
            // 
            this.chkXemPhim.AutoSize = true;
            this.chkXemPhim.Location = new System.Drawing.Point(76, 107);
            this.chkXemPhim.Name = "chkXemPhim";
            this.chkXemPhim.Size = new System.Drawing.Size(133, 29);
            this.chkXemPhim.TabIndex = 1;
            this.chkXemPhim.Text = "Dễ thương";
            this.chkXemPhim.UseVisualStyleBackColor = true;
            // 
            // chk
            // 
            this.chk.AutoSize = true;
            this.chk.Location = new System.Drawing.Point(76, 175);
            this.chk.Name = "chk";
            this.chk.Size = new System.Drawing.Size(125, 29);
            this.chk.TabIndex = 2;
            this.chk.Text = "Hiền lành";
            this.chk.UseVisualStyleBackColor = true;
            // 
            // chkkhac
            // 
            this.chkkhac.AutoSize = true;
            this.chkkhac.Location = new System.Drawing.Point(76, 271);
            this.chkkhac.Name = "chkkhac";
            this.chkkhac.Size = new System.Drawing.Size(18, 17);
            this.chkkhac.TabIndex = 3;
            this.chkkhac.UseVisualStyleBackColor = true;
            this.chkkhac.CheckedChanged += new System.EventHandler(this.chkkhac_CheckedChanged);
            // 
            // blbKhac
            // 
            this.blbKhac.AutoSize = true;
            this.blbKhac.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.blbKhac.ForeColor = System.Drawing.Color.Red;
            this.blbKhac.Location = new System.Drawing.Point(71, 217);
            this.blbKhac.Name = "blbKhac";
            this.blbKhac.Size = new System.Drawing.Size(146, 25);
            this.blbKhac.TabIndex = 5;
            this.blbKhac.Text = "Lựa chọn khác:";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(109, 263);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(246, 25);
            this.textBox1.TabIndex = 6;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // btnHoanThanh
            // 
            this.btnHoanThanh.BackColor = System.Drawing.Color.Red;
            this.btnHoanThanh.ForeColor = System.Drawing.Color.White;
            this.btnHoanThanh.Location = new System.Drawing.Point(76, 315);
            this.btnHoanThanh.Name = "btnHoanThanh";
            this.btnHoanThanh.Size = new System.Drawing.Size(319, 37);
            this.btnHoanThanh.TabIndex = 7;
            this.btnHoanThanh.Text = "Hoàn Thành";
            this.btnHoanThanh.UseVisualStyleBackColor = false;
            this.btnHoanThanh.Click += new System.EventHandler(this.btnHoanThanh_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.Red;
            this.btnReset.Location = new System.Drawing.Point(355, 49);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(75, 53);
            this.btnReset.TabIndex = 8;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(949, 703);
            this.Controls.Add(this.grbSoThich);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Red;
            this.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GroupBox";
            this.grbSoThich.ResumeLayout(false);
            this.grbSoThich.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grbSoThich;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.CheckBox chkXinhDep;
        private System.Windows.Forms.CheckBox chkkhac;
        private System.Windows.Forms.CheckBox chk;
        private System.Windows.Forms.CheckBox chkXemPhim;
        private System.Windows.Forms.Label blbKhac;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btnHoanThanh;
        private System.Windows.Forms.Button btnReset;
    }
}

