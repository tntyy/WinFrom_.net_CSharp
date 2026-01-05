using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace slide8
{
    public partial class Form1 : Form
    {
        private string extention = ".jpeg";
        public Form1()
        {
            InitializeComponent();
            LoadImageName();

        }

        void LoadImageName()
        {
            List<string> listImageName = new List<string>()
            {
                "MyBo",
                "MyCayBachTuoc",
                "MyCayXutSich",
                "MyHaiSan",
                "MyTrung"
            };
            comboBox1.DataSource = listImageName;
        }

        private void comboBox1_SelectedValueChanged(object sender, EventArgs e)
        {
            ComboBox cb = sender as ComboBox;
             
            if(cb.SelectedValue != null)
            {
                Bitmap BM = new Bitmap(Application.StartupPath + "\\Resources\\" + cb.SelectedValue.ToString() + extention);
                pictureBox1.Image = BM;
            }
        }
    }
}
