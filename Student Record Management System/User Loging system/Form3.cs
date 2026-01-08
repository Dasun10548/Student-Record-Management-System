using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace User_Loging_system
{
    public partial class Admin_Dashboard : Form
    {
        DataTable table = new DataTable("table");
        public Admin_Dashboard()
        {
            InitializeComponent();
        }

        private void Admin_Dashborad_Load(object sender, EventArgs e)
        {
            txtsemester.Focus();

            table.Columns.Add("Semester", typeof(string));
            table.Columns.Add("Student Reg.No.", typeof(string));
            table.Columns.Add("Student Name",typeof(string));
            table.Columns.Add("Department", typeof(string));
            table.Columns.Add("Subject", typeof(string));
            table.Columns.Add("Exam Marks", typeof(int));
            table.Columns.Add("Project & Assignment Marks", typeof(int));
           

            dataGridView1.DataSource = table;
        }

        private void regnum_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

           

            string semester = txtsemester.Text;
            string studentregno = txtregno.Text;
            string department = txtdepart.Text;
            string subject = txtsub.Text;



            table.Rows.Add(semester,studentregno,txtstuname.Text ,department,subject,txtmarks.Text,txtpamarks.Text);

            
          
            txtsemester.SelectedIndex = -1;
            txtregno.SelectedIndex = -1;
            txtstuname.Clear();
            txtdepart.SelectedIndex = -1;
            txtsub.SelectedIndex = -1;
            txtmarks.Clear();
            txtpamarks.Clear();


            txtsemester.Focus();




            MessageBox.Show("successfully Update!", "Success",
                       MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int rowIndex = dataGridView1.CurrentCell.RowIndex;
            dataGridView1.Rows.RemoveAt(rowIndex);

            MessageBox.Show("Successfully Delete!", "Success",
                       MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Home_Page home = new Home_Page();
            home.Show();
            this.Close();
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            
        }

        private void txtstuname_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
