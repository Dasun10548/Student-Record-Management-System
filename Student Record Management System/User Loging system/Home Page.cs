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
    public partial class Home_Page : Form
    {
        public Home_Page()
        {
            InitializeComponent();
        }

        private void btnaddstu_Click(object sender, EventArgs e)
        {
            Student_Form studentForm = new Student_Form();
            studentForm.Show();
            this.Close();
        }

        private void btnadmin_Click(object sender, EventArgs e)
        {
            Admin_Dashboard admindash = new Admin_Dashboard();
            admindash.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Close();
        }
    }
}
