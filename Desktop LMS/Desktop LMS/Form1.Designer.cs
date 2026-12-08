
namespace Desktop_LMS
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }



        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblHeading = new System.Windows.Forms.Label();
            this.btnManageBooks = new System.Windows.Forms.Button();
            this.btnManageStudents = new System.Windows.Forms.Button();
            this.btnIssueBooks = new System.Windows.Forms.Button();
            this.btnReturnBooks = new System.Windows.Forms.Button();
            this.btnViewIssueBooks = new System.Windows.Forms.Button();
            this.btnActivityHistory = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.BackColor = System.Drawing.Color.LightGray;
            this.lblHeading.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblHeading.Font = new System.Drawing.Font("Arial", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.Location = new System.Drawing.Point(252, 30);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(460, 34);
            this.lblHeading.TabIndex = 1;
            this.lblHeading.Text = "LIBRARY MANAGEMENT SYSTEM";
            this.lblHeading.Click += new System.EventHandler(this.lblHeading_Click);
            // 
            // btnManageBooks
            // 
            this.btnManageBooks.BackColor = System.Drawing.Color.Navy;
            this.btnManageBooks.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageBooks.ForeColor = System.Drawing.Color.Transparent;
            this.btnManageBooks.Location = new System.Drawing.Point(119, 105);
            this.btnManageBooks.Name = "btnManageBooks";
            this.btnManageBooks.Size = new System.Drawing.Size(200, 55);
            this.btnManageBooks.TabIndex = 2;
            this.btnManageBooks.Text = "Manage Books";
            this.btnManageBooks.UseVisualStyleBackColor = false;
            this.btnManageBooks.Click += new System.EventHandler(this.btnManageBooks_Click);
            // 
            // btnManageStudents
            // 
            this.btnManageStudents.BackColor = System.Drawing.Color.Navy;
            this.btnManageStudents.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageStudents.ForeColor = System.Drawing.Color.Transparent;
            this.btnManageStudents.Location = new System.Drawing.Point(629, 105);
            this.btnManageStudents.Name = "btnManageStudents";
            this.btnManageStudents.Size = new System.Drawing.Size(200, 55);
            this.btnManageStudents.TabIndex = 3;
            this.btnManageStudents.Text = "Manage Students";
            this.btnManageStudents.UseVisualStyleBackColor = false;
            this.btnManageStudents.Click += new System.EventHandler(this.btnManageStudents_Click);
            // 
            // btnIssueBooks
            // 
            this.btnIssueBooks.BackColor = System.Drawing.Color.Navy;
            this.btnIssueBooks.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIssueBooks.ForeColor = System.Drawing.Color.Transparent;
            this.btnIssueBooks.Location = new System.Drawing.Point(119, 208);
            this.btnIssueBooks.Name = "btnIssueBooks";
            this.btnIssueBooks.Size = new System.Drawing.Size(200, 55);
            this.btnIssueBooks.TabIndex = 4;
            this.btnIssueBooks.Text = "Issue Books";
            this.btnIssueBooks.UseVisualStyleBackColor = false;
            this.btnIssueBooks.Click += new System.EventHandler(this.btnIssueBooks_Click);
            // 
            // btnReturnBooks
            // 
            this.btnReturnBooks.BackColor = System.Drawing.Color.Navy;
            this.btnReturnBooks.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReturnBooks.ForeColor = System.Drawing.Color.Transparent;
            this.btnReturnBooks.Location = new System.Drawing.Point(629, 208);
            this.btnReturnBooks.Name = "btnReturnBooks";
            this.btnReturnBooks.Size = new System.Drawing.Size(200, 55);
            this.btnReturnBooks.TabIndex = 5;
            this.btnReturnBooks.Text = "Return Books\r\n";
            this.btnReturnBooks.UseVisualStyleBackColor = false;
            this.btnReturnBooks.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnViewIssueBooks
            // 
            this.btnViewIssueBooks.BackColor = System.Drawing.Color.Navy;
            this.btnViewIssueBooks.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewIssueBooks.ForeColor = System.Drawing.Color.Transparent;
            this.btnViewIssueBooks.Location = new System.Drawing.Point(119, 311);
            this.btnViewIssueBooks.Name = "btnViewIssueBooks";
            this.btnViewIssueBooks.Size = new System.Drawing.Size(200, 55);
            this.btnViewIssueBooks.TabIndex = 6;
            this.btnViewIssueBooks.Text = "View IssueBooks";
            this.btnViewIssueBooks.UseVisualStyleBackColor = false;
            this.btnViewIssueBooks.Click += new System.EventHandler(this.btnViewIssueBooks_Click);
            // 
            // btnActivityHistory
            // 
            this.btnActivityHistory.BackColor = System.Drawing.Color.Navy;
            this.btnActivityHistory.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnActivityHistory.ForeColor = System.Drawing.Color.Transparent;
            this.btnActivityHistory.Location = new System.Drawing.Point(629, 311);
            this.btnActivityHistory.Name = "btnActivityHistory";
            this.btnActivityHistory.Size = new System.Drawing.Size(200, 55);
            this.btnActivityHistory.TabIndex = 7;
            this.btnActivityHistory.Text = "Activity History";
            this.btnActivityHistory.UseVisualStyleBackColor = false;
            this.btnActivityHistory.Click += new System.EventHandler(this.btnActivityHistory_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.Navy;
            this.btnExit.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.Transparent;
            this.btnExit.Location = new System.Drawing.Point(372, 436);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(200, 55);
            this.btnExit.TabIndex = 8;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(984, 611);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnActivityHistory);
            this.Controls.Add(this.btnViewIssueBooks);
            this.Controls.Add(this.btnReturnBooks);
            this.Controls.Add(this.btnIssueBooks);
            this.Controls.Add(this.btnManageStudents);
            this.Controls.Add(this.btnManageBooks);
            this.Controls.Add(this.lblHeading);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Library Management System";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Button btnManageBooks;
        private System.Windows.Forms.Button btnManageStudents;
        private System.Windows.Forms.Button btnIssueBooks;
        private System.Windows.Forms.Button btnReturnBooks;
        private System.Windows.Forms.Button btnViewIssueBooks;
        private System.Windows.Forms.Button btnActivityHistory;
        private System.Windows.Forms.Button btnExit;
    }
}

