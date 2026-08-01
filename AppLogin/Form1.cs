using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppLogin
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                TB_PASSWORD.UseSystemPasswordChar = false;
            }
            else
            {
                TB_PASSWORD.UseSystemPasswordChar = true;
            }
        }

        private void bt_login_Click(object sender, EventArgs e)
        {
            String username = "Pimmada";
            String password = "12345";
            String get_username = TBUSER1.Text;
            String get_password = TB_PASSWORD.Text;

            if(username.Equals(get_username)&& password.Equals(get_password))
            {
                FormUser foruser = new FormUser();
                foruser.Show();
                this.Hide();

               // MessageBox.Show("Wellcome " + get_username, "Alert", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Invalid Username or Password", "alert", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
