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
    public partial class AddDetails : Form
    {
        OpenFileDialog odlg;
        public AddDetails()
        {
            InitializeComponent();
            odlg = new OpenFileDialog();
            odlg.RestoreDirectory = true;
            odlg.InitialDirectory = "E:\\";
            odlg.FilterIndex = 1;
            odlg.Filter = "jpg file(*.jpg)|*.jpg|gif files(*.gif)|*.gif|png files(*.png)|*.png";
        }

        private void btnOk_click(object sender, EventArgs e)
        {
            proMark.Maximum = 100;
            proMark.Minimum = 0;
            proMark.Value = 0;
            proMark.Value = Convert.ToInt32(txtMark.Text);
        }

        private void btnAddPhoto_click(object sender, EventArgs e)
        {
            if (odlg.ShowDialog() == DialogResult.OK) {
                picBox.ImageLocation = odlg.FileName;
            }
        }

        private void btnSubmit_click(object sender, EventArgs e)
        {
            string connection = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\Projects\acpProject\AM-System\AM-System\Agry.mdf;Integrated Security=True";
            SqlConnection sqlConnection = new SqlConnection(connection);

            string Pname = txtPlantName.Text;
            int water = Convert.ToInt32(txtWater.Text);
            string fertilizer = txtFertilizer.Text;
            int height = Convert.ToInt32(txtHeight.Text);
            int life = Convert.ToInt32(txtLife.Text);
            int temp = Convert.ToInt32(txtMark.Text);
            string discription = txtDiscription.Text;

            try
            {
                sqlConnection.Open();
                string insertQ = "INSERT INTO Details(Name, Watering, Firtilizer, Hight, Life, Temp, Discription) VALUES('"+Pname+"', "+water+", '"+fertilizer+"', "+height+", "+life+", "+temp+", '"+discription+"')";
                SqlCommand sqlCommand1 = new SqlCommand(insertQ, sqlConnection);
                sqlCommand1.CommandType = CommandType.Text;
                sqlCommand1.ExecuteNonQuery();

            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                sqlConnection.Close();
            }
            



            
            



















            String name = txtPlantName.Text;
            MessageBox.Show("Add the " + name + " plant in the DateBase..!", "ADD Plants", MessageBoxButtons.OKCancel,MessageBoxIcon.Question,MessageBoxDefaultButton.Button1);
        }

        private void btnClose_click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
