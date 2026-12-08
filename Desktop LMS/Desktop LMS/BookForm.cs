using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Desktop_LMS
{
    public partial class BookForm : Form
    {
        public BookForm()
        {
            InitializeComponent();
        }

        private void textCategory_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            int bookID;
            int quantity;

            if (int.TryParse(txtBookID.Text, out bookID) == false)
            {
                MessageBox.Show("Please enter a valid Book ID!");
                return;
            }

            if (txtBookName.Text.Trim() == "")
            {
                MessageBox.Show("Please enter Book Name!");
                return;
            }

            if (int.TryParse(txtQuantity.Text, out quantity) == false)
            {
                MessageBox.Show("Please enter a valid Quantity!");
                return;
            }

            if (quantity < 0)
            {
                MessageBox.Show("Quantity cannot be negative!");
                return;
            }
            try
            {
                SqlConnection con = Database.GetConnection();
                con.Open();

                string query = "UPDATE Books SET BookName=@name, Quantity=@qty WHERE BookID=@id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", bookID);
                cmd.Parameters.AddWithValue("@name", txtBookName.Text);
                cmd.Parameters.AddWithValue("@qty", quantity);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    MessageBox.Show("Book Updated Successfully!");
                }
                else
                {
                    MessageBox.Show("Book Not Found!");
                }

                con.Close();
            }
            catch (Exception ex)
            {
                ExceptionLogger.Log(ex);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            txtBookID.Clear();
            txtBookName.Clear();
            txtQuantity.Clear();

            txtBookID.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show("Are you sure you want to delete this Book?", "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
               );

            if (confirm == DialogResult.No)
            {
                return;
            }
            int bookID;

            if (int.TryParse(txtBookID.Text, out bookID) == false)
            {
                MessageBox.Show("Please enter a valid Book ID!");
                return;
            }
            try
            {
                SqlConnection con = Database.GetConnection();
                con.Open();

                string query = "DELETE FROM Books WHERE BookID=@id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", bookID);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    MessageBox.Show("Book Deleted Successfully!");
                }
                else
                {
                    MessageBox.Show("Book Not Found!");
                }

                con.Close();
            }
            catch (Exception ex)
            {
                ExceptionLogger.Log(ex);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int quantity;

            if (int.TryParse(txtQuantity.Text, out quantity) == false)
            {
                MessageBox.Show("Please enter a valid Quantity!");
                return;
            }

            if (txtBookName.Text.Trim() == "")
            {
                MessageBox.Show("Please enter Book Name!");
                return;
            }

            if (quantity <= 0)
            {
                MessageBox.Show("Quantity must be greater than zero!");
                return;
            }

            try
            {
                SqlConnection con = Database.GetConnection();
                con.Open();

                string query = "INSERT INTO Books (BookName, Quantity) VALUES (@name, @qty)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@name", txtBookName.Text);
                cmd.Parameters.AddWithValue("@qty", quantity);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Book Added Successfully!");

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

                string query = "SELECT * FROM Books";

                SqlDataAdapter adapter = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                adapter.Fill(dt);

                dgvBooks.DataSource = dt;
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

                string query = "SELECT * FROM Books WHERE BookName LIKE @search OR CAST(BookID AS VARCHAR(20)) LIKE @search";

                SqlDataAdapter adapter = new SqlDataAdapter(query, con);

                adapter.SelectCommand.Parameters.AddWithValue(
                    "@search", "%" + txtBookName.Text + "%");

                DataTable dt = new DataTable();

                adapter.Fill(dt);

                dgvBooks.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Book Not Found!");
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.Log(ex);
            }
        }
    }
}
