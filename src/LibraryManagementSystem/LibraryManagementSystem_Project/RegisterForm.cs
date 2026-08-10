using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LibraryManagementSystem_Project
{
    public partial class RegisterForm : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=PENHBOROMEY\SQLEXPRESS;Initial Catalog=LibraryManagementSystem;Integrated Security=True;Trust Server Certificate=True");
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            if (TxtEmail.Text == "" || TxtUsername.Text == "" || TxtPasswordHash.Text == "")
            {
                MessageBox.Show("Please fill all blank fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (con.State != ConnectionState.Open)
                {
                    try
                    {
                        con.Open();
                        string checkUsername = "SELECT COUNT(*) FROM Users WHERE username = @username";
                        using (SqlCommand checkCMD = new SqlCommand(checkUsername, con))
                        {
                            checkCMD.Parameters.AddWithValue("@username", TxtUsername.Text.Trim());
                            int count = (int)checkCMD.ExecuteScalar();

                            if (count >= 1)
                            {
                                MessageBox.Show($"{TxtUsername.Text.Trim()} is already taken", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }

                        string checkEmail = "SELECT COUNT(*) FROM Users WHERE email = @email";
                        using (SqlCommand checkCMD = new SqlCommand(checkEmail, con))
                        {
                            checkCMD.Parameters.AddWithValue("@email", TxtEmail.Text.Trim());
                            int count = (int)checkCMD.ExecuteScalar();

                            if (count >= 1)
                            {
                                MessageBox.Show($"{TxtEmail.Text.Trim()} is already registered", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }

                        string insertData = "INSERT INTO Users (username, password, email) VALUES (@username, @password, @email)";
                        using (SqlCommand insertCMD = new SqlCommand(insertData, con))
                        {
                            insertCMD.Parameters.AddWithValue("@username", TxtUsername.Text.Trim());
                            insertCMD.Parameters.AddWithValue("@password", TxtPasswordHash.Text.Trim());
                            insertCMD.Parameters.AddWithValue("@email", TxtEmail.Text.Trim());

                            insertCMD.ExecuteNonQuery();
                        }

                        MessageBox.Show("Registered successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        MainForm mForm = new MainForm();
                        mForm.Show();
                        this.Hide();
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
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            LoginForm lForm = new LoginForm();
            lForm.Show();
            this.Hide();
        }

        private void CkbShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            TxtPasswordHash.PasswordChar = CkbShowPassword.Checked ? '\0' : '*';
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }
    }
}
