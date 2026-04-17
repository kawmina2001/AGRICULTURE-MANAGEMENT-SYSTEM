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
    public partial class HelpCenter: Form
    {
        public HelpCenter()
        {
            InitializeComponent();
        }

        private void btnSend_click(object sender, EventArgs e)
        {
            string connection = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\Projects\acpProject\AM-System\AM-System\Agry.mdf;Integrated Security=True";
            string name = txtName.Text;
            string message = txtMessage.Text;
            SqlConnection sqlConnection = new SqlConnection(connection);

            try
            {
                sqlConnection.Open();
                string insertQ = "INSERT INTO Help(Name, Message) VALUES('"+name+"', '"+message+"')";
                SqlCommand sqlCommand = new SqlCommand(insertQ, sqlConnection);
                sqlCommand.CommandType = CommandType.Text;
                sqlCommand.ExecuteNonQuery();

                MessageBox.Show("Thank You Submition...!", "Message", MessageBoxButtons.OK, MessageBoxIcon.Question);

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
}
