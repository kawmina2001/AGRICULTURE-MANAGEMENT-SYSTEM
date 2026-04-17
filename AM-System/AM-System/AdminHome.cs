using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AM_System
{
    public partial class AdminHome : Form
    {
        public AdminHome()
        {
            InitializeComponent();
            lblAdminName.Text = LogAdmin.admin;
        }

        private void btnAdd_click(object sender, EventArgs e)
        {
            
            AddDetails addDetails = new AddDetails();
            addDetails.Show();  
        }

        private void btnMap_click(object sender, EventArgs e)
        {
            MapForm mapForm = new MapForm();
            mapForm.Show();
        }

        private void btnSearch_click(object sender, EventArgs e)
        {
            if(txtID.Text != "")
            {
                string connection = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\Projects\acpProject\AM-System\AM-System\Agry.mdf;Integrated Security=True";
                SqlConnection sqlConnection = new SqlConnection(connection);

                string search = txtID.Text;

                try
                {
                    sqlConnection.Open();
                    string searchQ = "SELECT * FROM Details WHERE Id= @search";
                    SqlCommand sqlCommand = new SqlCommand(searchQ, sqlConnection);
                    sqlCommand.Parameters.AddWithValue("@search", search);
                    sqlCommand.CommandType = CommandType.Text;
                    SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();

                    while (sqlDataReader.Read())
                    {
                        txtSID.Text = sqlDataReader.GetValue(0).ToString();
                        txtSName.Text = sqlDataReader.GetValue(1).ToString();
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
            else
            {
                MessageBox.Show("ID is not Input.","Confirmation",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
 
        }

        private void btnDelete_click(object sender, EventArgs e)
        {
            string conn = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\Projects\acpProject\AM-System\AM-System\Agry.mdf;Integrated Security=True";
            SqlConnection sql = new SqlConnection(conn);
            string idDel = txtID.Text;

            try
            {
                sql.Open();
                string deleteQ = "DELETE FROM Details WHERE ID = @idDel";
                SqlCommand command = new SqlCommand(deleteQ, sql);
                command.Parameters.AddWithValue("@idDel", idDel);
                command.CommandType = CommandType.Text;
                int rowsAffected = command.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Record deleted successfully.", "Confirmation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No record found with the given ID.", "Confirmation", MessageBoxButtons.OK, MessageBoxIcon.Information);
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



        }

        private void btnView_click(object sender, EventArgs e)
        {
            string con = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\Projects\acpProject\AM-System\AM-System\Agry.mdf;Integrated Security=True";
            SqlConnection sqlConnection1 = new SqlConnection(con);

            try
            {
                sqlConnection1.Open();
                string viewQ = "SELECT * FROM Help";
                SqlCommand sqlCommand1 = new SqlCommand(viewQ, sqlConnection1);
                sqlCommand1.CommandType = CommandType.Text;
                SqlDataReader sqlDataReader1 = sqlCommand1.ExecuteReader();
                DataTable dataTable1 = new DataTable();
                dataTable1.Load(sqlDataReader1);
                dataGridView1.DataSource = dataTable1;


            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                sqlConnection1.Close();
            }



        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login login = new Login();
            login.Show();
        }
    }
}
