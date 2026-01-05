using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace silde1
{
    public partial class lblKetQua : Form
    {
        public lblKetQua()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lbl1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int tong;
            Console.WriteLine(txtsonguyenA.Text);
            Console.WriteLine(txtsonguyenB.Text);
            tong = int.Parse(txtsonguyenA.Text) + int.Parse(txtsonguyenB.Text);
            // ép kiểu về chuỗi sô nguyên 
            label1.Text = tong + "";
        }

        private void lbl3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            int tru;
            Console.WriteLine(txtsonguyenA.Text);
            Console.WriteLine(txtsonguyenB.Text);
            tru = int.Parse(txtsonguyenA.Text) - int.Parse(txtsonguyenB.Text);
            // ép kiểu về chuỗi sô nguyên
            label1.Text = tru + "";
        }

        private void txtsonguyenB_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            int nhan;
            Console.WriteLine(txtsonguyenA.Text);
            Console.WriteLine(txtsonguyenB.Text);
            nhan = int.Parse(txtsonguyenA.Text) * int.Parse(txtsonguyenB.Text);
            // ép kiểu về chuỗi sô nguyên
            label1.Text = nhan + "";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            float chia;
            Console.WriteLine(txtsonguyenA.Text);
            Console.WriteLine(txtsonguyenB.Text);
            chia = float.Parse(txtsonguyenA.Text) / float.Parse(txtsonguyenB.Text);
            // ép kiểu về chuỗi sô nguyên
            label1.Text = chia + "";
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            DialogResult thoat = MessageBox.Show("Bạn có muốn thoát không?",
                "Thông báo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (thoat == DialogResult.Yes)
            {
                Close();
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
             DialogResult result = MessageBox.Show("Bạn có muốn reset không!", 
                "Thông báo", 
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Question);
            if ( result == DialogResult.Yes)
            {
                txtsonguyenA.Text = "";
                txtsonguyenB.Text = "";
                label1.Text = "";
            }
        }
    }
}
