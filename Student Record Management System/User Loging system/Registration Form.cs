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
    public partial class Registration_Form : Form
    {
        DataTable table = new DataTable("table");
        public Registration_Form()

            
            
        {
            InitializeComponent();
            
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {

            // Clear all textboxes
            txtFirstName.Clear();
            txtLastName.Clear();
            txtAddress.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtUsername.Clear();
            txtPassword.Clear();

           



            MessageBox.Show("Registration Successful", "Success!!", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form1 login = new Form1();
            login.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void Registration_Form_Load(object sender, EventArgs e)
        {
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("NIC", typeof(string));
            table.Columns.Add("Email", typeof(string));
            table.Columns.Add("Req Number", typeof(string));
            table.Columns.Add("DOB", typeof(string));
            table.Columns.Add("Gender", typeof(string));
            table.Columns.Add("Department", typeof(string));

            

            
        }
    }
}
