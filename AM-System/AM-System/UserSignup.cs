using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace AM_System
{
    public partial class UserSignup : Form
    {
        public UserSignup()
        {
            InitializeComponent();
        }

        private void btnBack_click(object sender, EventArgs e)
        {
            this.Hide();
            Login login = new Login();
            login.Show();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
           
            txtPwd.Clear();
            txtRpwd.Clear();
            txtName.Clear();
            txtGmail.Clear();
            txtTelephonNo.Clear();
            txtAddress.Clear();
            rbMale.Checked = false;
            rbFemale.Checked = false;
            dtpDate.Value = DateTime.Now;
            txtDistrict.SelectedIndex = -1;
        }

        private void btnSingup_click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\Projects\acpProject\AM-System\AM-System\Agry.mdf;Integrated Security=True";
            SqlConnection sqlConnection = new SqlConnection(connectionString);

            
            string name = txtName.Text;
            string address = txtAddress.Text;
            string gmail = txtGmail.Text;
            string phone = txtTelephonNo.Text;
            string newPss = txtPwd.Text;
            string conPss = txtRpwd.Text;
            string district = txtDistrict.Text;

            
            if (!Regex.IsMatch(newPss, @"^\d{5}$"))
            {
                MessageBox.Show("Password must be exactly 5 digits.");
                return;
            }

            
            if (newPss != conPss)
            {
                MessageBox.Show("Passwords do not match. Please try again.");
                return;
            }

            
            if (!Regex.IsMatch(phone, @"^\d{10}$"))
            {
                MessageBox.Show("Telephone number must be exactly 10 digits.");
                return;
            }

            
            if (!Regex.IsMatch(gmail, @"^[a-zA-Z0-9._%+-]+@gmail\.com$"))
            {
                MessageBox.Show("Please enter a valid Gmail address.");
                return;
            }

            
            string insertQ = "INSERT INTO UserSing(Name, Address, Gmail, Telephone, NewPassword, ConfirmPassword, District) " +
                             "VALUES(@Name, @Address, @Gmail, @Telephone, @NewPassword, @ConfirmPassword, @District)";

            try
            {
                sqlConnection.Open();

                
                SqlCommand sqlCommand = new SqlCommand(insertQ, sqlConnection);
                sqlCommand.Parameters.AddWithValue("@Name", name);
                sqlCommand.Parameters.AddWithValue("@Address", address);
                sqlCommand.Parameters.AddWithValue("@Gmail", gmail);
                sqlCommand.Parameters.AddWithValue("@Telephone", phone);
                sqlCommand.Parameters.AddWithValue("@NewPassword", newPss);
                sqlCommand.Parameters.AddWithValue("@ConfirmPassword", conPss);
                sqlCommand.Parameters.AddWithValue("@District", district);

                sqlCommand.ExecuteNonQuery();

                MessageBox.Show("Signup completed successfully.", "Confirmation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
            finally
            {
                sqlConnection.Close();
            }
        }
    }
}
