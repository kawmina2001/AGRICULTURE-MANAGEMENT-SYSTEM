using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AM_System
{
    public partial class LogAdmin : Form
    {
        public static string admin;
        public static string password;

        public LogAdmin()
        {
            InitializeComponent();
        }

        private void btnBack_click(object sender, EventArgs e)
        {
            this.Hide();
            Login login = new Login();
            login.Show();
        }

        private void btnLogin_click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Username and Password cannot be empty!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\Projects\acpProject\AM-System\AM-System\Agry.mdf;Integrated Security=True";

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                try
                {
                    sqlConnection.Open();
                    admin = txtUserName.Text;
                    password = txtPassword.Text;

                    string query = "SELECT * FROM AdminSing WHERE Name = @username AND NewPassword = @password";
                    using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                    {
                        sqlCommand.Parameters.AddWithValue("@username", admin);
                        sqlCommand.Parameters.AddWithValue("@password", password);

                        using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                        {
                            if (sqlDataReader.Read()) 
                            {
                                //MessageBox.Show("Welcome " + admin, "Confirmation", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                this.Hide();
                                AdminHome adminHome = new AdminHome();
                                adminHome.Show();
                            }
                            else
                            {
                                MessageBox.Show("Invalid Username or Password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtUserName_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if(txtUserName.Text == "")
            {
                errorProvider1.SetError(txtUserName, "Enter User Name");
            }
            else
            {

            }
        }

        private void txtPassword_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (txtPassword.Text == "")
            {
                errorProvider2.SetError(txtPassword, "Enter Password");
            }
            else
            {

            }
        }
    }
}
