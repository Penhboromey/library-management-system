//------------------------ LOG IN FORM ------------------------------//
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace LibraryManagementSystem_Project
{
    public partial class LoginForm : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=PENHBOROMEY\SQLEXPRESS;Initial Catalog=LibraryManagementSystem;Integrated Security=True;Trust Server Certificate=True");
        public LoginForm()
        {
            InitializeComponent();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (TxtUsername.Text == "" || TxtPasswordHash.Text == "")
            {
                MessageBox.Show("Please fill all fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                con.Open();

                string query = "SELECT COUNT(*) FROM Users WHERE username = @username AND password = @password";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@username", TxtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@password", TxtPasswordHash.Text.Trim());

                    int count = (int)cmd.ExecuteScalar();

                    if (count == 1)
                    {
                        MessageBox.Show("Login successful!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        MainForm mFrom = new MainForm();
                        mFrom.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error connecting to Database: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close();
            }
        }

        private void CkbShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            TxtPasswordHash.PasswordChar = CkbShowPassword.Checked ? '\0' : '*';
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm rForm = new RegisterForm();
            rForm.Show();
            this.Hide();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
