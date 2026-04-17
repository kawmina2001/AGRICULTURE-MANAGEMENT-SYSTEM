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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnSignup_click(object sender, EventArgs e)
        {
            this.Hide();
           Admin_Sign admin_Sign = new Admin_Sign();
            admin_Sign.Show();
        }

        private void btnSignUp_click(object sender, EventArgs e)
        {
            this.Hide();
            UserSignup userSignup = new UserSignup();
            userSignup.Show();
        }

        private void btnLoginAdmin_click(object sender, EventArgs e)
        {
            this.Hide();
            LogAdmin logAdmin = new LogAdmin();
            logAdmin.Show();
        }

        private void btnLoginUser_click(object sender, EventArgs e)
        {
            this.Hide();
            LogUser logUser = new LogUser();
            logUser.Show();
        }
    }
}
