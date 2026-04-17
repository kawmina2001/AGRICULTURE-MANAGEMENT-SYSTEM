using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AM_System
{
    public partial class LogUser : Form
    {
        public static String name;
        public LogUser()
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

            name = txtUserName.Text;
            string password = txtPassword.Text;
            string con1 = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\Projects\acpProject\AM-System\AM-System\Agry.mdf;Integrated Security=True";
            SqlConnection sql = new SqlConnection(con1);

            try
            {
                sql.Open();
                string searchQ = "SELECT * FROM UserSing WHERE Name = @name AND ConfirmPassword = @password";
                SqlCommand command = new SqlCommand(searchQ,sql);
                command.Parameters.AddWithValue("@name", name);
                command.Parameters.AddWithValue("@password", password);
                command.CommandType = CommandType.Text;

                using (SqlDataReader sqlDataReader = command.ExecuteReader())
                {
                    if (sqlDataReader.Read())
                    {
                        //MessageBox.Show("Welcome " + admin, "Confirmation", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.Hide();
                        SearchForm searchForm = new SearchForm();
                        searchForm.Show();
                    }
                    else
                    {
                        MessageBox.Show("Invalid Username or Password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    if (string.IsNullOrWhiteSpace(txtUserName.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
                    {
                        MessageBox.Show("Username and Password cannot be empty!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }


            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                sql.Close();
            }



           


            //DialogResult dialogResult = MessageBox.Show("Thank You....! " + name, "Confirmation", MessageBoxButtons.OKCancel,MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            /*
            if (dialogResult == DialogResult.OK) {
                this.Hide();
                SearchForm searchForm = new SearchForm();
                searchForm.Show();
            }
            */

            

        }

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            if (txtUserName.Text == "")
            {
                errorProvider1.SetError(txtUserName, "Enter User Name");
            }
            else
            {

            }
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (txtPassword.Text == "")
            {
                errorProvider2.SetError(txtPassword, "Enter User Name");
            }
            else
            {

            }
        }
    }
}
