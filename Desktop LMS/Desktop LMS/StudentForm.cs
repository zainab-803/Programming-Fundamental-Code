using System;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Desktop_LMS
{
    public partial class StudentForm : Form
    {
        public StudentForm()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtRollNumber.Text.Trim() == "")
            {
                MessageBox.Show("Please enter Roll Number!");
                return;
            }

            if (txtStudentName.Text.Trim() == "")
            {
                MessageBox.Show("Please enter Student Name!");
                return;
            }

            try
            {
                SqlConnection con = Database.GetConnection();
                con.Open();

                string query = "INSERT INTO Students (RollNumber, StudentName) VALUES (@roll, @name)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@roll", txtRollNumber.Text);
                cmd.Parameters.AddWithValue("@name", txtStudentName.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Student Added Successfully!");

                con.Close();
            }
            catch (Exception ex)
            {
                ExceptionLogger.Log(ex);
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = Database.GetConnection();

                string query = "SELECT * FROM Students";

                SqlDataAdapter adapter = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                adapter.Fill(dt);

                dgvStudents.DataSource = dt;
            }
            catch (Exception ex)
            {
                ExceptionLogger.Log(ex);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtRollNumber.Text.Trim() == "")
            {
                MessageBox.Show("Please enter Roll Number!");
                return;
            }

            if (txtStudentName.Text.Trim() == "")
            {
                MessageBox.Show("Please enter Student Name!");
                return;
            }
            try
            {
                SqlConnection con = Database.GetConnection();
                con.Open();

                string query = "UPDATE Students SET StudentName=@name WHERE RollNumber=@roll";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@roll", txtRollNumber.Text);
                cmd.Parameters.AddWithValue("@name", txtStudentName.Text);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    MessageBox.Show("Student Updated Successfully!");
                }
                else
                {
                    MessageBox.Show("Student Not Found!");
                }

                con.Close();
            }
            catch (Exception ex)
            {
                ExceptionLogger.Log(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtRollNumber.Text.Trim() == "")
            {
                MessageBox.Show("Please enter Roll Number!");
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to delete this student?", "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
               );

            if (confirm == DialogResult.No)
            {
                return;
            }

            try
            {
                SqlConnection con = Database.GetConnection();
                con.Open();

                string query = "DELETE FROM Students WHERE RollNumber=@roll";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@roll", txtRollNumber.Text);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    MessageBox.Show("Student Deleted Successfully!");
                }
                else
                {
                    MessageBox.Show("Student Not Found!");
                }

                con.Close();
            }
            catch (Exception ex)
            {
                ExceptionLogger.Log(ex);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = Database.GetConnection();

                string query = "SELECT * FROM Students WHERE RollNumber LIKE @search OR StudentName LIKE @search";

                SqlDataAdapter adapter = new SqlDataAdapter(query, con);

                adapter.SelectCommand.Parameters.AddWithValue(
                    "@search", "%" + txtRollNumber.Text + "%");

                DataTable dt = new DataTable();

                adapter.Fill(dt);

                dgvStudents.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Student Not Found!");
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.Log(ex);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtRollNumber.Clear();
            txtStudentName.Clear();

            txtRollNumber.Focus();
        }
    }
}
