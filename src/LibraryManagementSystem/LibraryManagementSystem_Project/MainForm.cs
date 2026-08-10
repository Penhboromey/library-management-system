using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagementSystem_Project
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            DialogResult check = MessageBox.Show("Are you sure you want to logout?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (check == DialogResult.Yes)
            {
                LoginForm lForm = new LoginForm();
                lForm.Show();
                this.Hide();
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnDashboard_Click(object sender, EventArgs e)
        {
            dashboard1.Visible = true;
            addBooks1.Visible = false;
            students1.Visible = false;
            borrowedBooks1.Visible = false;
            returnedBooks1.Visible = false;
            members1.Visible = false;
            librarians1.Visible = false;
            borrowReportUC1.Visible = false;
            returnReportUC1.Visible = false;
        }

        private void BtnAddBooks_Click(object sender, EventArgs e)
        {
            borrowReportUC1.Visible = false;
            returnReportUC1.Visible = false;
            dashboard1.Visible = false;
            librarians1.Visible = false;
            members1.Visible = false;
            borrowedBooks1.Visible = false;
            returnedBooks1.Visible = false;
            students1.Visible = false;
            addBooks1.Visible = true;
        }

        private void addBooks1_Load(object sender, EventArgs e)
        {

        }

        private void lblLogout_Click(object sender, EventArgs e)
        {
            DialogResult check = MessageBox.Show("Are you sure you want to logout?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (check == DialogResult.Yes)
            {
                LoginForm lForm = new LoginForm();
                lForm.Show();
                this.Hide();
            }
        }

        private void BtnBorrowed_Click(object sender, EventArgs e)
        {
            borrowReportUC1.Visible = false;
            returnReportUC1.Visible = false;
            dashboard1.Visible = false;
            addBooks1.Visible = false;
            returnedBooks1.Visible = false;
            students1.Visible = false;
            members1.Visible = false;
            librarians1.Visible=false;
            borrowedBooks1.Visible = true;
        }

        private void BtnReturned_Click(object sender, EventArgs e)
        {
            borrowReportUC1.Visible = false;
            returnReportUC1.Visible = false;
            dashboard1.Visible = false;
            borrowedBooks1.Visible = false;
            addBooks1.Visible = false;
            students1.Visible = false;
            members1.Visible = false;
            librarians1.Visible = false;
            returnedBooks1.Visible = true;
        }

        private void BtnStudents_Click(object sender, EventArgs e)
        {
            students1.Visible = true;
            dashboard1.Visible = false;
            borrowedBooks1.Visible = false;
            addBooks1.Visible = false;
            returnedBooks1.Visible = false;
            librarians1.Visible = false;
            members1.Visible = false;
            borrowReportUC1.Visible = false;
            returnReportUC1.Visible = false;
        }

        private void BtnMembers_Click(object sender, EventArgs e)
        {
            borrowReportUC1.Visible = false;
            returnReportUC1.Visible = false;
            dashboard1.Visible = false;
            addBooks1.Visible = false;
            students1.Visible = false;
            borrowedBooks1.Visible = false;
            returnedBooks1.Visible = false;
            librarians1.Visible = false;
            members1.Visible = true;
        }

        private void BtnLibrarians_Click(object sender, EventArgs e)
        {
            librarians1.Visible = true;
            dashboard1.Visible = false;
            addBooks1.Visible = false;
            students1.Visible = false;
            borrowedBooks1.Visible = false;
            returnedBooks1.Visible = false;
            members1.Visible = false;
            borrowReportUC1.Visible = false;   
            returnReportUC1.Visible = false;

        }

        public void ShowBorrowReport()
        {
            dashboard1.Visible = false;
            addBooks1.Visible = false;
            students1.Visible = false;
            borrowedBooks1.Visible = false;
            returnedBooks1.Visible = false;
            members1.Visible = false;
            librarians1.Visible = false;
            borrowReportUC1.Visible = true;
            returnReportUC1.Visible = false;
        }

        public void ShowReturnReport()
        {
            dashboard1.Visible = false;
            addBooks1.Visible = false;
            students1.Visible = false;
            borrowedBooks1.Visible = false;
            returnedBooks1.Visible = false;
            members1.Visible = false;
            librarians1.Visible = false;
            borrowReportUC1.Visible = false;
            returnReportUC1.Visible = true;
        }
    }
}
