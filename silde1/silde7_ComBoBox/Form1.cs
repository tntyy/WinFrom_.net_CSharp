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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;

namespace silde7_ComBoBox
{
    public partial class Form1 : Form
    {
        public Form1()
        {

            InitializeComponent();
            btnTatCa.FlatStyle = FlatStyle.Flat; // Làm phẳng button
            btnTatCa.FlatAppearance.BorderSize = 0; // Xóa viền button

            btnLau.FlatStyle = FlatStyle.Flat; // Làm phẳng button
            btnLau.FlatAppearance.BorderSize = 0; // Xóa viền button

            btnMyCay.FlatStyle = FlatStyle.Flat; // Làm phẳng button
            btnMyCay.FlatAppearance.BorderSize = 0; // Xóa viền button

            btnThoat.FlatStyle = FlatStyle.Flat; // Làm phẳng button
            btnThoat.FlatAppearance.BorderSize = 0; // Xóa viền button

            button4.FlatStyle = FlatStyle.Flat; // Làm phẳng button
            button4.FlatAppearance.BorderSize = 0; // Xóa viền button

            btnLenDon.FlatStyle = FlatStyle.Flat; // Làm phẳng button
            btnLenDon.FlatAppearance.BorderSize = 0; // Xóa viền button

            textBox1.BackColor = Color.White; 
            textBox1.BorderStyle = BorderStyle.None; // Xóa viền

            lblMonAn.Font = new Font("Arial", 12, FontStyle.Bold); // Font chữ đậm đẹp hơn

            label2.Font = new Font("Arial", 12, FontStyle.Bold);

            cmb1.BackColor = Color.White;

        }

        private void cmb1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //ComboBox sn = sender as ComboBox;
            //MessageBox.Show(sn.SelectedIndex.ToString());
            
        }

       

        List<Food> listItem;

        private void button1_Click(object sender, EventArgs e)
        {
            listItem = new List<Food>()
            {
                new Food() { Name = "Mì cay Hải Sản" , Price = "50.000 VND" },
                new Food() { Name = "Mì cay Xúc Xích" , Price = "30.000 VND" },
                new Food() { Name = "Mì cay Bò Viên" , Price = "30.000 VND" },
                new Food() { Name = "Mì cay Thập Cẩm" , Price = "40.000 VND" },
                new Food() { Name = "Mì cay Cá Viên" , Price = "30.000 VND" },
                new Food() { Name = "Lẩu Bò (2 người)" , Price = "89.000 VND" },
                new Food() { Name = "Lẩu Bò (4 người)" , Price = "169.000 VND" },
                new Food() { Name = "Lẩu Hải Sản (2 người)" , Price = "89.000 VND"},
                new Food() { Name = "Lẩu Hải Sản (4 người)" , Price = "169.000 VND"}
            };
            cmb1.DataSource = null; // xóa dữ liệu cũ
            cmb1.DataSource = listItem; // gán dữ liệu cho combobox
            cmb1.DisplayMember = "Name"; // hiển thị tên món ăn
           
            AddBinding();

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            List<Food> list = new List<Food>()
            {
                new Food() { Name = "Mì cay Hải Sản" , Price = "50.000 VND" },
                new Food() { Name = "Mì cay Xúc Xích" , Price = "30.000 VND" },
                new Food() { Name = "Mì cay Bò Viên" , Price = "30.000 VND" },
                new Food() { Name = "Mì cay Thập Cẩm" , Price = "40.000 VND" },
                new Food() { Name = "Mì cay Cá Viên" , Price = "30.000 VND" }
            };
            cmb1.DataSource = null;
            cmb1.DataSource = list;
            cmb1.DisplayMember = "Name";

            AddBinding();

        }

        private void btnMyCay_Click(object sender, EventArgs e)
        {
            listItem = new List<Food>()
            {
                new Food() { Name = "Lẩu Bò (2 người)" , Price = "89.000 VND" },
                new Food() { Name = "Lẩu Bò (4 người)" , Price = "169.000 VND" },
                new Food() { Name = "Lẩu Hải Sản (2 người)" , Price = "89.000 VND"},
                new Food() { Name = "Lẩu Hải Sản (4 người)" , Price = "169.000 VND"}
            };
            cmb1.DataSource = null; 
            cmb1.DataSource = listItem;
            cmb1.DisplayMember = "Name";

            AddBinding();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            cmb1.SelectedIndex = -1;
            cmb1.Refresh();

            textBox1.Text = "";
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
             DialogResult di =  MessageBox.Show("Bạn có muốn thoát không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if(di == DialogResult.Yes)
            {
                Close();
            }
        }

        private void cmb1_SelectedValueChanged(object sender, EventArgs e)
        {
            

        }

        void AddBinding()
        {
            textBox1.DataBindings.Clear();
            textBox1.DataBindings.Add(new Binding("Text", cmb1.DataSource, "Price"));
        }

        private void btnLenDon_Click(object sender, EventArgs e)
        {
            DialogResult di = MessageBox.Show("Bạn có muốn lên đơn hàng không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if(di == DialogResult.Yes)
            {
                MessageBox.Show("Đã lên đơn hàng thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
    public class Food
    {
        public string Name { get; set; }
        public string Price { get; set; }
    }
}
