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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void btnManageBooks_Click(object sender, EventArgs e)
        {
            BookForm bf = new BookForm();
            bf.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            IsssueReturnForm form = new IsssueReturnForm();
            form.ShowDialog();
        }

        private void lblHeading_Click(object sender, EventArgs e)
        {

        }

        private void btnManageStudents_Click(object sender, EventArgs e)
        {
            StudentForm sf = new StudentForm();
            sf.ShowDialog();
        }

        private void btnIssueBooks_Click(object sender, EventArgs e)
        {
            IsssueReturnForm form = new IsssueReturnForm();
            form.ShowDialog();
        }

        private void btnViewIssueBooks_Click(object sender, EventArgs e)
        {
            IsssueReturnForm form = new IsssueReturnForm();
            form.ShowDialog();
        }

        private void btnActivityHistory_Click(object sender, EventArgs e)
        {
            ActivtyHistoryForm form = new ActivtyHistoryForm();
            form.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
