using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace slide6
{
    public partial class DangNhap : Form
    {
        public DangNhap()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
        void addButton()
        {
            int i = this.Controls.OfType<Button>().Count();
            if (i < 100)
            {
                Random rd = new Random();
                Button bnt = new Button()
                {
                    Text = i.ToString("ANH NHỚ EM"),
                    Location = new Point(rd.Next(0, 1500), rd.Next(0, 800)),
                    Size = new Size(100, 100),

                };
                this.Controls.Add(bnt);
                i+=2;
            }

        }
        private void bntClick_Click(object sender, EventArgs e)
        {
            addButton();
        }
    }
}
