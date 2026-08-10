using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LibraryManagementSystem_Project
{
    public partial class Dashboard : UserControl
    {
        private string connectionString =
        @"Data Source=PENHBOROMEY\SQLEXPRESS;
        Initial Catalog=LibraryManagementSystem;
        Integrated Security=True;
        Trust Server Certificate=True";

        public Dashboard()
        {
            InitializeComponent();
            this.VisibleChanged += Dashboard_VisibleChanged;
            RefreshData();
        }

        private void Dashboard_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                RefreshData();
            }
        }

        public void RefreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)RefreshData);
                return;
            }

            DisplayAvailableBooks();
            DisplayBorrowedBooks();
            DisplayReturnedBooks();
        }

        private void DisplayAvailableBooks()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = "SELECT COUNT(book_id) FROM Book WHERE availableqty > 0";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        object result = cmd.ExecuteScalar();
                        Dashboard_AB.Text = result != null ? result.ToString() : "0";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error Message",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayBorrowedBooks()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = "SELECT COUNT(borrowedbook_id) FROM BorrowedBook " +
                                   "WHERE return_status = 'Not Returned'";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        object result = cmd.ExecuteScalar();
                        Dashboard_BB.Text = result != null ? result.ToString() : "0";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error Message",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayReturnedBooks()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = "SELECT COUNT(returnedbook_id) FROM ReturnedBook";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        object result = cmd.ExecuteScalar();
                        Dashboard_RB.Text = result != null ? result.ToString() : "0";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error Message",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnBorrowedBookReport_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.FindForm() as MainForm;
            if (mainForm != null)
            {
                mainForm.ShowBorrowReport();
            }
        }

        private void BtnReturnedBookReport_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.FindForm() as MainForm;
            if (mainForm != null)
            {
                mainForm.ShowReturnReport();
            }
        }
    }
}