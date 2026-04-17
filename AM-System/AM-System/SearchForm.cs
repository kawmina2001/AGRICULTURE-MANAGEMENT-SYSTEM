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
    public partial class SearchForm : Form
    {
        public SearchForm()
        {
            InitializeComponent();
            lblUserName.Text = LogUser.name;
        }

        private void btnSearch_click(object sender, EventArgs e)
        {
            if (txtSerch.Text != "")
            {
                string connection = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\Projects\acpProject\AM-System\AM-System\Agry.mdf;Integrated Security=True";
                SqlConnection sqlConnection = new SqlConnection(connection);

                string searchName = txtSerch.Text;

                try
                {
                    sqlConnection.Open();
                    string searchQ = "SELECT * FROM Details WHERE Name = @searchName";
                    SqlCommand sqlCommand = new SqlCommand(searchQ, sqlConnection);
                    sqlCommand.Parameters.AddWithValue("searchName", searchName);
                    sqlCommand.CommandType = CommandType.Text;
                    SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();


                    if (sqlDataReader.Read())
                    {
                        txtPlantName.Text = sqlDataReader.GetValue(1).ToString();
                        txtWater.Text = sqlDataReader.GetValue(2).ToString();
                        txtHeight.Text = sqlDataReader.GetValue(3).ToString();
                        txtFertilizer.Text = sqlDataReader.GetValue(4).ToString();
                        txtLife.Text = sqlDataReader.GetValue(5).ToString();
                        txtTemp.Text = sqlDataReader.GetValue(6).ToString();
                        txtDiscription.Text = sqlDataReader.GetValue(7).ToString();
                    }
                    else
                    {
                        MessageBox.Show("No records found.");
                    }


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    sqlConnection.Close();
                }
            }
            

        }

        private void btnAboutUs_click(object sender, EventArgs e)
        {
            AboutUs aboutUs = new AboutUs();
            aboutUs.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnHelp_click(object sender, EventArgs e)
        {
            HelpCenter helpCenter = new HelpCenter();
            helpCenter.Show();
        }

        private void txtSerch_Validating(object sender, CancelEventArgs e)
        {
            if (txtSerch.Text == "")
            {
                errorProvider1.SetError(txtSerch, "Enter User Name");
            }
            else
            {

            }
        }
    }
}
