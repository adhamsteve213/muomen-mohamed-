using System;
using System.Data;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace muomen_mohamed_202301345
{
    public partial class Form1 : Form
    {
        // Adjust this connection string according to your local MySQL instance setup
        private string connectionString = @"Server=localhost;Database=StudentDB;Uid=root;Pwd=Mms183121!;";

        public Form1()
        {
            InitializeComponent();
            LoadData();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    string query = "SELECT StudentId, StudentName, Major, EnrollmentDate FROM Students";
                    MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvStudents.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message + "\n\nMake sure your MySQL server is running and you have created the StudentDB database with a Students table.");
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    string query = "INSERT INTO Students (StudentId, StudentName, Major, EnrollmentDate) VALUES (@Id, @Name, @Major, @Date)";
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        if (!string.IsNullOrEmpty(txtStudentId.Text))
                        {
                            cmd.Parameters.AddWithValue("@Id", int.Parse(txtStudentId.Text));
                        }
                        else
                        {
                            throw new Exception("Student ID is required.");
                        }
                        cmd.Parameters.AddWithValue("@Name", txtStudentName.Text);
                        cmd.Parameters.AddWithValue("@Major", txtMajor.Text);
                        cmd.Parameters.AddWithValue("@Date", dtpEnrollmentDate.Value.Date);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Record inserted successfully.");
                LoadData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inserting data: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtStudentId.Text))
            {
                MessageBox.Show("Please select a valid record to update.");
                return;
            }

            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    string query = "UPDATE Students SET StudentName = @Name, Major = @Major, EnrollmentDate = @Date WHERE StudentId = @Id";
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Id", int.Parse(txtStudentId.Text));
                        cmd.Parameters.AddWithValue("@Name", txtStudentName.Text);
                        cmd.Parameters.AddWithValue("@Major", txtMajor.Text);
                        cmd.Parameters.AddWithValue("@Date", dtpEnrollmentDate.Value.Date);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Record updated successfully.");
                LoadData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating data: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtStudentId.Text))
            {
                MessageBox.Show("Please select a valid record to delete.");
                return;
            }

            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    string query = "DELETE FROM Students WHERE StudentId = @Id";
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Id", int.Parse(txtStudentId.Text));

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Record deleted successfully.");
                LoadData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting data: " + ex.Message);
            }
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStudents.Rows[e.RowIndex];
                txtStudentId.Text = row.Cells["StudentId"].Value?.ToString();
                txtStudentName.Text = row.Cells["StudentName"].Value?.ToString();
                txtMajor.Text = row.Cells["Major"].Value?.ToString();
                
                if (row.Cells["EnrollmentDate"].Value != null && DateTime.TryParse(row.Cells["EnrollmentDate"].Value.ToString(), out DateTime parsedDate))
                {
                    dtpEnrollmentDate.Value = parsedDate;
                }
            }
        }

        private void ClearFields()
        {
            txtStudentId.Clear();
            txtStudentName.Clear();
            txtMajor.Clear();
            dtpEnrollmentDate.Value = DateTime.Now;
        }
    }
}
