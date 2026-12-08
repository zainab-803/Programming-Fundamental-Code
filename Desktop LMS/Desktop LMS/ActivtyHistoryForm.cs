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
    public partial class ActivtyHistoryForm : Form
    {
        public ActivtyHistoryForm()
        {
            InitializeComponent();
        }

        private void btnViewHistory_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = Database.GetConnection();

                string query = "SELECT I.IssueID, I.RollNumber, S.StudentName, I.BookID, B.BookName, I.IssueDate, I.ReturnDate FROM IssuedBooks I INNER JOIN Students S ON I.RollNumber = S.RollNumber INNER JOIN Books B ON I.BookID = B.BookID ORDER BY I.IssueID DESC";

                SqlDataAdapter adapter = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                adapter.Fill(dt);

                dgvHistory.DataSource = dt;
            }
            catch (Exception ex)
            {
                ExceptionLogger.Log(ex);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dgvHistory.DataSource = null;
        }

        private void ActivtyHistoryForm_Load(object sender, EventArgs e)
        {

        }

        private void dgvHistory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
