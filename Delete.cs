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
    public partial class Delete : Form
    {
        public Delete()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }

        OleDbConnection conn = new OleDbConnection("Provider=Microsoft.ACE.Oledb.12.0;Data Source=F:/todolist.accdb;");
        OleDbDataAdapter adap = new OleDbDataAdapter("Select * from Table1", "Provider=Microsoft.ACE.Oledb.12.0;" +
            "Data Source=F:/todolist.accdb;");
        DataSet d = new DataSet("Table1");

        private void Delete_Load(object sender, EventArgs e)
        {
           
        }
     
        private void button1_Click(object sender, EventArgs e)
        {
            string taskID = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(taskID))
            {
                MessageBox.Show("Please enter a Task ID.");
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete the task?",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    conn.Open();

                    string checkQuery = "SELECT COUNT(*) FROM Table1 WHERE [Task ID] = @TaskID";
                    OleDbCommand checkCommand = new OleDbCommand(checkQuery, conn);
                    checkCommand.Parameters.AddWithValue("@TaskID", taskID);

                    int count = Convert.ToInt32(checkCommand.ExecuteScalar() ?? 0);
                    if (count > 0)
                    {
                        string deleteQuery = "DELETE FROM Table1 WHERE [Task ID] = @TaskID";
                        OleDbCommand deleteCommand = new OleDbCommand(deleteQuery, conn);
                        deleteCommand.Parameters.AddWithValue("@TaskID", taskID);
                        deleteCommand.ExecuteNonQuery();

                        MessageBox.Show("Task Deleted successfully!");
                    }
                    else
                    {
                        MessageBox.Show("No task found with the provided Task ID.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
                finally
                {
                    if (conn.State == ConnectionState.Open)
                    {
                        conn.Close();
                    }
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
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
    }
}
