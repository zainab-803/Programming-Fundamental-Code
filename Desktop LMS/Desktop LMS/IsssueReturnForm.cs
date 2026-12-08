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
    public partial class IsssueReturnForm : Form
    {
        public IsssueReturnForm()
        {
            InitializeComponent();
        }

        private void btnViewIssueBooks_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = Database.GetConnection();

                string query = "SELECT I.RollNumber, S.StudentName, I.BookID, B.BookName, I.IssueDate, I.ReturnDate FROM IssuedBooks I INNER JOIN Students S ON I.RollNumber = S.RollNumber INNER JOIN Books B ON I.BookID = B.BookID";

                SqlDataAdapter adapter = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                adapter.Fill(dt);

                dgvIssuedBooks.DataSource = dt;
            }
            catch (Exception ex)
            {
                ExceptionLogger.Log(ex);
            }
        }

        private void btnIssueBook_Click(object sender, EventArgs e)
        {
            int bookID;

            if (int.TryParse(txtBookID.Text, out bookID) == false)
            {
                MessageBox.Show("Please enter a valid Book ID!");
                return;
            }

            if (txtRollNumber.Text == "")
            {
                MessageBox.Show("Please enter Roll Number!");
                return;
            }

            SqlConnection con = Database.GetConnection();

            try
            {
                con.Open();

                SqlTransaction transaction = con.BeginTransaction();

                string checkStudent = "SELECT COUNT(*) FROM Students WHERE RollNumber=@roll";

                SqlCommand studentCmd = new SqlCommand(checkStudent, con, transaction);
                studentCmd.Parameters.AddWithValue("@roll", txtRollNumber.Text);

                int studentCount = (int)studentCmd.ExecuteScalar();

                if (studentCount == 0)
                {
                    transaction.Rollback();
                    MessageBox.Show("Student Not Found!");
                    return;
                }

                string checkBook = "SELECT Quantity FROM Books WHERE BookID=@id";

                SqlCommand bookCmd = new SqlCommand(checkBook, con, transaction);
                bookCmd.Parameters.AddWithValue("@id", bookID);

                object quantityResult = bookCmd.ExecuteScalar();

                if (quantityResult == null)
                {
                    transaction.Rollback();
                    MessageBox.Show("Book Not Found!");
                    return;
                }

                int quantity = Convert.ToInt32(quantityResult);

                if (quantity <= 0)
                {
                    transaction.Rollback();
                    MessageBox.Show("Book is not available!");
                    return;
                }

                string duplicateQuery = "SELECT COUNT(*) FROM IssuedBooks WHERE RollNumber=@roll AND BookID=@id AND ReturnDate IS NULL";

                SqlCommand duplicateCmd = new SqlCommand(duplicateQuery, con, transaction);

                duplicateCmd.Parameters.AddWithValue("@roll", txtRollNumber.Text);
                duplicateCmd.Parameters.AddWithValue("@id", bookID);

                int duplicateCount = (int)duplicateCmd.ExecuteScalar();

                if (duplicateCount > 0)
                {
                    transaction.Rollback();
                    MessageBox.Show("This book is already issued to this student!");
                    return;
                }

                string issueQuery = "INSERT INTO IssuedBooks (RollNumber, BookID, IssueDate, ReturnDate) VALUES (@roll, @id, @date, NULL)";

                SqlCommand issueCmd = new SqlCommand(issueQuery, con, transaction);

                issueCmd.Parameters.AddWithValue("@roll", txtRollNumber.Text);
                issueCmd.Parameters.AddWithValue("@id", bookID);
                issueCmd.Parameters.AddWithValue("@date", DateTime.Now.Date);

                issueCmd.ExecuteNonQuery();

                string updateQuery = "UPDATE Books SET Quantity = Quantity - 1 WHERE BookID=@id";

                SqlCommand updateCmd = new SqlCommand(updateQuery, con, transaction);
                updateCmd.Parameters.AddWithValue("@id", bookID);

                updateCmd.ExecuteNonQuery();

                transaction.Commit();

                MessageBox.Show("Book Issued Successfully!");
            }
            catch (Exception ex)
            {
                ExceptionLogger.Log(ex);
            }
            finally
            {
                con.Close();
            }
        }

        private void btnReturnBook_Click(object sender, EventArgs e)
        {
            int bookID;

            if (int.TryParse(txtBookID.Text, out bookID) == false)
            {
                MessageBox.Show("Please enter a valid Book ID!");
                return;
            }

            if (txtRollNumber.Text.Trim() == "")
            {
                MessageBox.Show("Please enter Roll Number!");
                return;
            }

            try
            {
                SqlConnection con = Database.GetConnection();
                con.Open();

                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    string query = "UPDATE IssuedBooks SET ReturnDate=@date WHERE RollNumber=@roll AND BookID=@id AND ReturnDate IS NULL";

                    SqlCommand cmd = new SqlCommand(query, con, transaction);

                    cmd.Parameters.AddWithValue("@date", DateTime.Now.Date);
                    cmd.Parameters.AddWithValue("@roll", txtRollNumber.Text);
                    cmd.Parameters.AddWithValue("@id", bookID);

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        string updateQuery = "UPDATE Books SET Quantity = Quantity + 1 WHERE BookID=@id";

                        SqlCommand updateCmd = new SqlCommand(updateQuery, con, transaction);

                        updateCmd.Parameters.AddWithValue("@id", bookID);

                        updateCmd.ExecuteNonQuery();

                        transaction.Commit();

                        MessageBox.Show("Book Returned Successfully!");
                    }
                    else
                    {
                        transaction.Rollback();

                        MessageBox.Show("No active issue record found!");
                    }
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }

                con.Close();
            }
            catch (Exception ex)
            {
                ExceptionLogger.Log(ex);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtRollNumber.Clear();
            txtBookID.Clear();

            txtRollNumber.Focus();
        }
    }
}
