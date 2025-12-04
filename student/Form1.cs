using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Net;
using System.Windows.Forms;

namespace student
{
    public partial class Form1 : Form
    {
        string connectionString = @"Data Source=DESKTOP-SNUI8HD;Initial Catalog=StudentDB;Integrated Security=True";
        SqlConnection con;
        SqlCommand cmd;

        string query;
        public Form1()
        {
            InitializeComponent();
            con = new SqlConnection(connectionString);
            con.Open();
            LoadData();
           
        }

        public object OldStudentName { get; private set; }

        private void button1_Click(object sender, EventArgs e)
        {
            query = "INSERT INTO Student (StudentName, Age, City) VALUES (@StudentName, @Age, @City)";

                using (cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@StudentName", txtStudentName.Text);
                    cmd.Parameters.AddWithValue("@Age", Convert.ToInt32(txtAge.Text));
                    cmd.Parameters.AddWithValue("@City", txtCity.Text);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Student record inserted successfully!");
                        LoadData();
                    }
                    else
                        MessageBox.Show("Insert failed");
                }
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            query = @"
                UPDATE Student
                SET 
                    StudentName = @NewStudentName,
                    Age = @Age,
                    City = @City
                WHERE 
                    StudentName = @OldStudentName";

            using (cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@NewStudentName", txtStudentName.Text);
                cmd.Parameters.AddWithValue("@Age", Convert.ToInt32(txtAge.Text));
                cmd.Parameters.AddWithValue("@City", txtCity.Text);
                cmd.Parameters.AddWithValue("@OldStudentName", txtStudentName.Tag.ToString());


                int rows = cmd.ExecuteNonQuery();


                if (rows > 0)
                {
                    MessageBox.Show("Record updated sucessfully!");
                    LoadData();
                }
                else
                    MessageBox.Show("Update failed!Check StudentNmae.");

            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtStudentName.Text = row.Cells["StudentName"].Value?.ToString();
                txtAge.Text = row.Cells["Age"].Value?.ToString();
                txtCity.Text = row.Cells["City"].Value?.ToString();

                // Store old name in Tag for update
                txtStudentName.Tag = row.Cells["StudentName"].Value?.ToString();
            }
        }

        private void LoadData()
        {
            query = "SELECT StudentName, Age, City FROM Student";

           
            using (SqlDataAdapter da = new SqlDataAdapter(query, con)) 
            {
                
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.Columns.Clear();
                dataGridView1.DataSource = dt;
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudentName.Text))
            {
                MessageBox.Show("Please enter a student name to search.");
                return;
            }

            query = "SELECT StudentName, Age, City FROM Student WHERE StudentName = @name";

            using (con = new SqlConnection(connectionString))
            using (cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@name", txtStudentName.Text.Trim());

             
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    txtStudentName.Text = dr["StudentName"].ToString();
                    txtAge.Text = dr["Age"].ToString();
                    txtCity.Text = dr["City"].ToString();

                    // store for update
                    txtStudentName.Tag = dr["StudentName"].ToString();

                    MessageBox.Show("Record found!");
                }
                else
                {
                    MessageBox.Show("No student found");
                }

            }
        }

        private void btnview_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txtStudentName.Text = "";
            txtAge.Text = "";
            txtCity.Text = "";

            txtStudentName.Tag = null;

            txtStudentName.Focus();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtStudentName.Tag == null)
            {
                MessageBox.Show("Please select a record from the table to delete!");
                return;
            }
            string query = "DELETE FROM Student WHERE StudentName = @StudentName";

            using (cmd = new SqlCommand(query , con))
            {
                cmd.Parameters.AddWithValue("@StudentName", txtStudentName.Tag.ToString());

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("Record deleted successfully!");
                    LoadData();
                    btnNew_Click(sender, e);

                }
                else 
                {
                    MessageBox.Show("Delete failed ! Record not found.");
                }

            }
        }
    }
}
