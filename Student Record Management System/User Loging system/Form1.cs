using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace User_Loging_system
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (tb_username.Text=="admin" && tb_password.Text=="123")

            {
                Home_Page home = new Home_Page();
                home.Show();
                this.Hide();

            }
            else
            {
                MessageBox.Show("Incorrect username or password", "Message Box!!", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            
            
           

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Registration_Form Reg = new Registration_Form();
            Reg.Show();
            this.Hide();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
