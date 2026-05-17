using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOP
{
    public partial class Edit : Form
    {
        public Edit()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }

        OleDbConnection conn = new OleDbConnection("Provider=Microsoft.ACE.Oledb.12.0;Data Source=F:/todolist.accdb;");
        OleDbDataAdapter adap = new OleDbDataAdapter("Select * from Table1",
            "Provider=Microsoft.ACE.Oledb.12.0;Data Source=F:/todolist.accdb;");
        DataSet d = new DataSet("Table1");

        private void Edit_Load(object sender, EventArgs e)
        {
       
            
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private bool UpdateTask(int taskId, string newTitle, string newDetails, DateTime dueDate,string TaskStatus)
        {
            bool success = false;
            try
            {
                conn.Open();
                string query = "UPDATE Table1 SET TaskTitle=?, TaskDetails=?, DueDate=?, [Task Status]=? WHERE [Task ID]=?";
                OleDbCommand cmd = new OleDbCommand(query, conn);
                cmd.Parameters.AddWithValue("@TaskTitle", newTitle);
                cmd.Parameters.AddWithValue("@TaskDetails", newDetails);
                cmd.Parameters.AddWithValue("@DueDate", dueDate);
                cmd.Parameters.AddWithValue("@TaskStatus", TaskStatus);
                cmd.Parameters.AddWithValue("@TaskID", taskId);

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    success = true;
                }
                else
                {
                    MessageBox.Show("Task with the provided ID does not exist.");
                }
            }
            catch (Exception ex)
            {
          
                MessageBox.Show("An error occurred: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return success;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text) || 
                string.IsNullOrEmpty(textBox3.Text)|| string.IsNullOrEmpty(textBox4.Text))
            {
                MessageBox.Show("Please enter all fields.");
                return;
            }

            int taskId;
            if (!int.TryParse(textBox1.Text, out taskId))
            {
                MessageBox.Show("Task ID must be a valid number.");
                return;
            }

            if (!(textBox4.Text == "completed" || textBox4.Text == "pending"))
            {
                MessageBox.Show("Task status can either be pending or completed.", "Incorrect Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string newTitle = textBox2.Text;
            string newDetails = textBox3.Text;
            string TaskStatus = textBox4.Text;
            DateTime dueDate = dateTimePicker1.Value.Date;
            

            try
            {
                if (UpdateTask(taskId, newTitle, newDetails, dueDate,TaskStatus))
                {
                    MessageBox.Show("Task updated successfully.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }
        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            dateTimePicker1.Value = DateTime.Now;
            textBox4.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit the application?",
                "Exit Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
