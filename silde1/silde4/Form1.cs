using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace silde4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            lblXuat.Font = new Font(
                lblXuat.Font.Name,
                lblXuat.Font.Size,
                lblXuat.Font.Style ^ FontStyle.Underline);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn thoát không?", 
                "Thông báo", 
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Close();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void lblXuat_Click(object sender, EventArgs e)
        {

        }

        private void lblHienThi_Click(object sender, EventArgs e)
        {

        }

        

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            lblXuat.Text = textBox1.Text;
        }

        private void radDo_CheckedChanged(object sender, EventArgs e)
        {
            if (radDo.Checked)
            {
                lblXuat.ForeColor = radDo.ForeColor;
            }
        }

        private void radBlue_CheckedChanged(object sender, EventArgs e)
        {
            if(radBlue.Checked)
            {
                lblXuat.ForeColor = radBlue.ForeColor;
            }
        }

        private void radGreen_CheckedChanged(object sender, EventArgs e)
        {
            if(radGreen.Checked)
            {
                lblXuat.ForeColor = radGreen.ForeColor;
            }
        }

        private void chbindam_CheckedChanged(object sender, EventArgs e)
        {
            lblXuat.Font = new Font(
                lblXuat.Font.Name,
                lblXuat.Font.Size,
                lblXuat.Font.Style ^ FontStyle.Bold);
        }

        private void chbinnghien_CheckedChanged(object sender, EventArgs e)
        {
            lblXuat.Font = new Font(
                lblXuat.Font.Name, // tên font
                lblXuat.Font.Size, // kích thước font
                lblXuat.Font.Style ^ FontStyle.Italic); 
        }
    }
}
