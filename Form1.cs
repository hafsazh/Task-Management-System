using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;
using System.Reflection;

namespace OOP
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            dataGridView1.DefaultCellStyle.ForeColor = Color.Black;
        }

        OleDbConnection con = new OleDbConnection("Provider=Microsoft.ACE.Oledb.12.0; Data Source=F:/todolist.accdb;");
        OleDbDataAdapter adap = new OleDbDataAdapter("SELECT * FROM [Table1]",
            "Provider=Microsoft.ACE.Oledb.12.0;Data Source=F:/todolist.accdb;");
        DataSet d = new DataSet("Table1");
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadDueTasks();
        }

        private void LoadDueTasks()
        {
            dataGridView1.Rows.Clear();

            using (OleDbConnection connection = new OleDbConnection("Provider=Microsoft.ACE.Oledb.12.0;Data Source=F:/todolist.accdb;"))
            {
                connection.Open();

                DateTime startOfWeek = DateTime.Now.StartOfWeek(DayOfWeek.Monday);
                DateTime endOfWeek = startOfWeek.AddDays(7);

                string query = "SELECT [Task ID], TaskTitle, TaskDetails, DueDate," +
                    " [Task Status] FROM Table1 WHERE DueDate >= ? AND DueDate <= ? AND [Task Status] <> 'completed'";

                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StartOfWeek", startOfWeek);
                    command.Parameters.AddWithValue("@EndOfWeek", endOfWeek);

                    using (OleDbDataReader reader = command.ExecuteReader())
                    {
                        if (dataGridView1.Columns.Count == 0)
                        {
                            dataGridView1.Columns.Add("TaskID", "Task ID");
                            dataGridView1.Columns.Add("TaskTitle", "Task Title");
                            dataGridView1.Columns.Add("TaskDetails", "Task Details");
                            dataGridView1.Columns.Add("DueDate", "Due Date");
                            dataGridView1.Columns.Add("TaskStatus", "Task Status");
                        }
                        while (reader.Read())
                        {
                            int taskId = reader.GetInt32(0);
                            string title = reader.GetString(1);
                            string details = reader.GetString(2);
                            DateTime dueDate = reader.GetDateTime(3);

                            bool isDone = reader.GetString(4) == "completed";
                            if (!isDone)
                            {
                                dataGridView1.Rows.Add(taskId, title, details, dueDate.ToShortDateString(), "pending");
                            }
                        }
                    }
                }
            }
            MessageBox.Show("REMINDER: Tasks due for this week are displayed!", "Due Tasks", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();
        }
        
        private void button1_Click(object sender, EventArgs e)
        { 
            try
            {
                button1.Enabled = false;
                d.Clear();
                adap.Fill(d, "Table1");
                dataGridView1.DataSource = d.Tables["Table1"];
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Add_form Add_form1 = new Add_form();
            Add_form1.Show();
            this.Hide();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            Delete delete = new Delete();
            delete.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Edit edit = new Edit();
            edit.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
    public static class DateTimeExtensions
        {
            public static DateTime StartOfWeek(this DateTime dt, DayOfWeek startOfWeek)
            {
                int diff = (7 + (dt.DayOfWeek - startOfWeek)) % 7;
                return dt.AddDays(-1 * diff).Date;
            }
        }
    
}
        
  

