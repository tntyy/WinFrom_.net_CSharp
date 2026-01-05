using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace slide9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult re = MessageBox.Show("Bạn muốn thoát không?","Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (re == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lsbDanhSach.Items.Add("Mỳ cay Bò");
            lsbDanhSach.Items.Add("Mỳ cay Thập Cẩm");
            lsbDanhSach.Items.Add("Mỳ cay Xúc Xích");
            lsbDanhSach.Items.Add("Mỳ cay Hải Sản");
            lsbDanhSach.Items.Add("Mỳ cay Trứng");
            cmbPhuongThuc.Items.Add("Khi nhận nhận"); 
            cmbPhuongThuc.Items.Add("Chuyển khoản");

        }

        private void btnDatHang_Click(object sender, EventArgs e)
        {
            
            if (txtKhachHang.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập tên khách hàng..!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (txtDienThoai.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập số điện thoại..!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (txtDienThoai.Text.Length != 10)
            {
                MessageBox.Show("Số điện thoại phải có 10 số..!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (lsbDanhSach.SelectedIndex == -1)
            {
                MessageBox.Show("Bạn chưa chọn món ăn..!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (cmbPhuongThuc.SelectedIndex == -1)
            {
                MessageBox.Show("Bạn chưa chọn phương thức thanh toán..!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (numSoLuong.Value == 0)
            {
                MessageBox.Show("Bạn chưa chọn số lượng..!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                string name = "Khách hàng: " + txtKhachHang.Text;
                string sdt = "Số điện thoại: " + txtDienThoai.Text;
                string monan = lsbDanhSach.SelectedItem.ToString();
                string soluong = "Số lượng: " + numSoLuong.Value.ToString();
                string phuongthuc = cmbPhuongThuc.SelectedItem.ToString();
                lsbThongTin.Items.Add(name);
                lsbThongTin.Items.Add(sdt);
                lsbThongTin.Items.Add(monan);
                lsbThongTin.Items.Add(soluong);
                lsbThongTin.Items.Add(phuongthuc);
                lsbThongTin.Items.Add("====================================");
                
                txtDienThoai.Text = "";
                txtKhachHang.Text = "";



            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            while(lsbThongTin.SelectedIndices.Count > 0)
            {
                //Lấy vị trí của item đầu tiên được chọn
                int vitri = lsbThongTin.SelectedIndices[0];
                //Xóa item đó
                lsbThongTin.Items.RemoveAt(vitri);
            }
        }

        private void numSoLuong_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
