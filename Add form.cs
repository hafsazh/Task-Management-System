using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace OOP
{
    public partial class Add_form : Form
    {
        public Add_form()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }

        OleDbConnection conn = new OleDbConnection("Provider=Microsoft.ACE.Oledb.12.0;Data" +
            " Source=F:/todolist.accdb;");
        OleDbDataAdapter adap = new OleDbDataAdapter("SELECT * from Table1",
            "Provider=Microsoft.ACE.Oledb.12.0;Data Source=F:/todolist.accdb;");
        DataSet d = new DataSet("Table1");

       
        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
        private void button1_Click(object sender, EventArgs e)
        {
           
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text) || string.IsNullOrEmpty(textBox3.Text))
            {
                MessageBox.Show("Please enter all fields.");
                return;
            }
            if(!int.TryParse(textBox1.Text,out int taskID)|| taskID<1000 || taskID > 2000)
            {
                MessageBox.Show("Task ID must be a number between 999 and 2000 exclusive.");
                return;
            }
            if(!(textBox4.Text=="completed"||textBox4.Text=="pending"))
            {
                MessageBox.Show("Task status can either be pending or completed.");
                return;
            }
            DateTime dueDate = dateTimePicker1.Value.Date;

            try
            {
                conn.Open();

                string checkQuery = "SELECT COUNT(*) FROM Table1 WHERE [Task ID] = @TaskID";
                OleDbCommand checkCommand = new OleDbCommand(checkQuery, conn);
                checkCommand.Parameters.AddWithValue("@TaskID", textBox1.Text);
                int count = Convert.ToInt32(checkCommand.ExecuteScalar());

                if (count > 0)
                {
                    MessageBox.Show("A task with this Task ID already exists.");
                }
                else
                {
                    string query = "INSERT into Table1 ([Task ID], TaskTitle, TaskDetails, DueDate, [Task Status])" +
                        " values (@TaskID, @TaskTitle, @TaskDetails, @DueDate, @TaskStatus)";
                    OleDbCommand comm = new OleDbCommand(query, conn);
                    comm.Parameters.AddWithValue("@TaskID", textBox1.Text);
                    comm.Parameters.AddWithValue("@TaskTitle", textBox2.Text);
                    comm.Parameters.AddWithValue("@TaskDetails", textBox3.Text);
                    comm.Parameters.AddWithValue("@DueDate", dueDate);
                    comm.Parameters.AddWithValue("@TaskStatus", textBox4 .Text);

                    int rowsAffected = comm.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Task added successfully!");
                    }
                    else
                    {
                        MessageBox.Show("Failed to add task.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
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

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void Add_form_Load(object sender, EventArgs e)
        {            
        }
    }
}