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
    public partial class Student_Form : Form
    {
        DataTable table = new DataTable("table");
        public Student_Form()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void tbdateofbirth_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {
            tbdateofbirth.Text = monthCalendar1.SelectionStart.ToString("M/d/yyyy h:mm tt");
            monthCalendar1.Visible = false;
        }

        private void Student_Form_Load(object sender, EventArgs e)
        {
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("NIC", typeof(string));
            table.Columns.Add("Email", typeof(string));
            table.Columns.Add("Req Number", typeof(string));
            table.Columns.Add("DOB", typeof(string));
            table.Columns.Add("Gender", typeof(string));
            table.Columns.Add("Department", typeof(string));

            dataGridView1.DataSource=table;

            stuname.Focus();
            monthCalendar1.Visible = false;

           

        }

        private void button1_Click(object sender, EventArgs e)
        {
            monthCalendar1.Visible = !monthCalendar1.Visible;
            monthCalendar1.BringToFront();

            monthCalendar1.Location = new Point(tbdateofbirth.Left, tbdateofbirth.Bottom + 2);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Home_Page home = new Home_Page();
            home.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
       
            int rowIndex = dataGridView1.CurrentCell.RowIndex;
            dataGridView1.Rows.RemoveAt(rowIndex);

            MessageBox.Show("Successfully Delete!", "Success",
                       MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string gender = "";

            if (male.Checked)
            {
                gender = "Male";
            }
            else if (female.Checked)
            {
                gender = "Female";
            }

            string department = depart.Text;

            table.Rows.Add(stuname.Text,nicnum.Text,email.Text,regnum.Text,tbdateofbirth.Text,gender,department);


            stuname.Clear();
            nicnum.Clear();
            email.Clear();
            regnum.Clear();
            tbdateofbirth.Clear();
            male.Checked = false;
            female.Checked = false;
            depart.SelectedIndex = -1;






            stuname.Focus();

        


                MessageBox.Show("Student added successfully!", "Success",
                           MessageBoxButtons.OK, MessageBoxIcon.Information);

            
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void depart_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void stuname_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            (dataGridView1.DataSource as DataTable).DefaultView.RowFilter=
                string.Format("Name like  '%" + txtsearch.Text + "%'");
        }
    }
}
