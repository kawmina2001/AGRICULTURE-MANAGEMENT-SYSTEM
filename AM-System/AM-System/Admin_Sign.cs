using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace AM_System
{
    public partial class Admin_Sign : Form
    {
        public static string AdminName;

        public Admin_Sign()
        {
            InitializeComponent();
        }

        private void btnReset_click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtGmail.Clear();
            txtTelephonNo.Clear();
            txtPwd.Clear();
            txtRpwd.Clear();
            if (txtDistrict is ComboBox comboBox)
            {
                comboBox.SelectedIndex = -1;
            }
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login login = new Login();
            login.Show();
        }

        private void btnSignUp_click(object sender, EventArgs e)
        {
            string connString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\Projects\acpProject\AM-System\AM-System\Agry.mdf;Integrated Security=True";
            using (SqlConnection sqlConnection = new SqlConnection(connString))
            {
                string name = txtName.Text.Trim();
                string gmail = txtGmail.Text.Trim();
                string phone = txtTelephonNo.Text.Trim();
                string newPass = txtPwd.Text.Trim();
                string conPass = txtRpwd.Text.Trim();
                string district = txtDistrict.Text.Trim();

                if (!ValidateInputs(name, gmail, phone, newPass, conPass))
                {
                    return;
                }

                try
                {
                    sqlConnection.Open();
                    string insertQuery = "INSERT INTO AdminSing (Name, Gmail, Telephone, NewPassword, ConfirmPassword, District) VALUES (@Name, @Gmail, @Phone, @NewPassword, @ConfirmPassword, @District)";
                    using (SqlCommand sqlCommand = new SqlCommand(insertQuery, sqlConnection))
                    {
                        sqlCommand.Parameters.AddWithValue("@Name", name);
                        sqlCommand.Parameters.AddWithValue("@Gmail", gmail);
                        sqlCommand.Parameters.AddWithValue("@Phone", phone);
                        sqlCommand.Parameters.AddWithValue("@NewPassword", newPass);
                        sqlCommand.Parameters.AddWithValue("@ConfirmPassword", conPass);
                        sqlCommand.Parameters.AddWithValue("@District", district);

                        sqlCommand.ExecuteNonQuery();
                        MessageBox.Show("Registration Complete", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Database Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateInputs(string name, string gmail, string phone, string newPass, string conPass)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(gmail) || string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(newPass) || string.IsNullOrWhiteSpace(conPass))
            {
                MessageBox.Show("All fields are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string emailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            if (!Regex.IsMatch(gmail, emailPattern))
            {
                MessageBox.Show("Invalid email format.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string phonePattern = @"^\d{10}$"; 
            if (!Regex.IsMatch(phone, phonePattern))
            {
                MessageBox.Show("Invalid phone number. It should be exactly 10 digits.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string passwordPattern = @"^\d{5,}$";
            if (!Regex.IsMatch(newPass, passwordPattern))
            {
                MessageBox.Show("Password must be at least 5 digits long and contain only numbers.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (newPass != conPass)
            {
                MessageBox.Show("Passwords do not match.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}
