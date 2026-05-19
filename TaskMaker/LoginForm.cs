using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TaskMaker
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        int attempts = 0;
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUser.Text == "admin" && txtPass.Text == "1234")
            {
                Form1 main = new Form1();
                main.Show();
                this.Hide();
            }
            else
            {
                attempts++;

                MessageBox.Show("Invalid login");

                if (attempts >= 5)
                {
                    MessageBox.Show("Account locked");
                    btnLogin.Enabled = false;
                }
            }
        }
    }
}
