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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace slide5
{
    public partial class CafeSinhVien : Form
    {
        public CafeSinhVien()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn thoát không?",
                "Thông báo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2,
                MessageBoxOptions.ServiceNotification
                );

            if(result == DialogResult.Yes)
            {
                Close();
            }
        }

        private void splitContainer2_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {


            string name = txtTenKhachHang.Text;
            if (name == "")
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenKhachHang.Focus();
                return;
            }

            string message = string.Format("Cảm ơn quý  {0} đã ủng hộ em. " +
                "Quý khách đã gọi món: ", name);

            
                if (radCafe.Checked)
                {
                    message += "Cafe";
                }
                else if (radTraDuong.Checked)
                {
                    message += "Trà đường";
                }
                else if (radBacXiu.Checked)
                {
                    message += "Bạc xỉu";
                }
                else if (radDaMe.Checked)
                {
                    message += "Đá me";
                }
                else if (radCaoSu.Checked)
                {
                    message += "Ca cao sữa";
                }
                else if (radDau.Checked)
                {
                    message += "Sinh tố dâu";
                }
                else if (radDau.Checked)
                {
                    message += "Sinh tố dâu";
                }
                else if (radBo.Checked)
                {
                    message += "Sinh tố bơ";
                }
                else if (radDuaHauu.Checked)
                {
                    message += "Sinh tố Dưa";
                }
                else if (radCaRot.Checked)
                {
                    message += "Sinh tố cà rốt";
                }
                else if (radCam.Checked)
                {
                    message += "Nước cam ép";
                }
                else if (radDuaHau.Checked)
                {
                    message += "Nước dưa hấu ép";
                }
                else if (radCaRot.Checked)
                {
                    message += "Nước cà rót ép";
                }
                else if (radOi.Checked)
                {
                    message += "Nước ổi ép";
                }
                else if (radBuoi.Checked)
                {
                    message += "Nước bưởi ép";
                }
            

           

            MessageBox.Show(message, "Thông tin chọn món", MessageBoxButtons.OK);
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void grbNuoc_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void splitContainer2_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged_1(object sender, EventArgs e)
        {

        }

        private void radioButton4_CheckedChanged_1(object sender, EventArgs e)
        {

        }

        private void grbSinhTo_Enter(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click_1(object sender, EventArgs e)
        {

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }
        private void ResetForm()
        {
            // Reset TextBox
            txtTenKhachHang.Text = "";

            // Reset RadioButton
            foreach (Control control in grbNuoc.Controls)
            {
                if (control is RadioButton radioButton)
                {
                    radioButton.Checked = false; // Bỏ chọn tất cả
                }
            }

            foreach (Control control in grbSinhTo.Controls)
            {
                if (control is RadioButton radioButton)
                {
                    radioButton.Checked = false; // Bỏ chọn tất cả
                }
            }
            foreach (Control control in grbNuocEp.Controls)
            {
                if (control is RadioButton radioButton)
                {
                    radioButton.Checked = false; // Bỏ chọn tất cả
                }
            }
            // Reset any other specific controls if necessary
            // Example: Reset ComboBox
            // comboBox1.SelectedIndex = -1; // Deselect all

            // Example: Reset Label or other UI elements


            MessageBox.Show("Form đã được reset!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

    }
}
