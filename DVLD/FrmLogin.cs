using PersonsBussinesLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace UserControls
{
    public partial class FrmLogin : Form
    {


        clsBusUsers _User;


        public FrmLogin()
        {
            InitializeComponent();
        }


        private void txtUserName_Enter(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            if (txtUserName.Text.Trim() == "Enter Your UserName")
            {
                txtUserName.Text = "";
                txtUserName.TextAlign = HorizontalAlignment.Left;
                txtUserName.ForeColor = Color.Black;
            }
        }


        private void txtUserName_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text.Trim()))
            {

                txtUserName.ForeColor = SystemColors.ScrollBar;
                txtUserName.TextAlign = HorizontalAlignment.Center;
                txtUserName.Text = "Enter Your UserName";

            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            _User = null;

            if (txtUserName.Text.Trim() != "Enter Your UserName")
            {
                _User = clsBusUsers.FindUserByUserName(txtUserName.Text);
            }

            if (_User != null)
            {

                if (txtUserName.Text.Trim() != _User.UserName || string.IsNullOrWhiteSpace(txtUserName.Text))
                {
                    MessageBox.Show("اسم المستخدم غير صحيح", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    errorProvider1.SetError(txtUserName, "اسم المستخدم غير صحيح");
                    return;
                }
                else
                {
                    errorProvider1.SetError(txtUserName, "");

                }

                if (txtPass.Text.Trim() != _User.Password || string.IsNullOrWhiteSpace(txtPass.Text))
                {
                    MessageBox.Show(" كلمة المرور غير صحيحة", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    errorProvider1.SetError(txtPass, " كلمة المرور غير صحيحة");
                    return;
                }
                else
                {
                    errorProvider1.SetError(txtPass, "");

                }


                if (_User.IsActive == false)
                {
                    MessageBox.Show("المستخدم غير نشط", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    errorProvider1.SetError(txtPass, " المستخدم غير نشط");
                    return;
                }


                clsGlobalUser.UserID = _User.UserID;
                clsGlobalUser.UserName=_User.UserName;

                Form1 frm = new Form1(_User.PersonID,_User.UserID);
                frm.ShowDialog();

            }

            else
            {
                MessageBox.Show("المستخدم غير موجود", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void txtPass_Enter_1(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            if (txtPass.Text.Trim() == "Enter Your Password")
            {
                txtPass.Text = "";
                txtPass.TextAlign = HorizontalAlignment.Left;
                txtPass.ForeColor = Color.Black;
                txtPass.PasswordChar = checkBox2.Checked ? '\0' : '*';
            }
        }


        private void txtPass_Leave_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPass.Text))
            {
                txtPass.PasswordChar='\0';
                txtPass.ForeColor = SystemColors.ScrollBar;
                txtPass.TextAlign = HorizontalAlignment.Center;
                txtPass.Text = "Enter Your Password";

            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (txtPass.Text == "Enter Your Password")
            {
                return;
            }


            if (checkBox2.Checked)
            {
                txtPass.PasswordChar = '\0';
            }
            else
            {
                txtPass.PasswordChar = '*';
            }

        }


    }
}
