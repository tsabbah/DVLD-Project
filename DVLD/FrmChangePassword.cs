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
    public partial class Change_Password : Form
    {


        clsBusUsers _User;

       private int _PersonID = -1;
       private int _UserID = -1;

        public Change_Password()
        {
            InitializeComponent();
        }


        public Change_Password(int PersonID,int UserID)
        {
            InitializeComponent();

            _PersonID= PersonID;
            _UserID = UserID;
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtcurrentPassword.Text) ||
                string.IsNullOrWhiteSpace(txtNewPassword.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmPass.Text))
            {
                MessageBox.Show("!جميع الحقول مطلوبة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _User = clsBusUsers.Find(personalDetails1.UserID);

            if (_User == null)
            {
                MessageBox.Show("!لم يتم العثور على بيانات المستخدم", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (txtcurrentPassword.Text != _User.Password)
            {
                errorProvider1.SetError(txtcurrentPassword, "!كلمة السر الحالية غير صحيحة");
                return;
            }
            else
            {
                errorProvider1.SetError(txtcurrentPassword, "");
            }

            if (txtNewPassword.Text != txtConfirmPass.Text)
            {
                errorProvider1.SetError(txtConfirmPass, "!كلمتا السر غير متطابقتين");
                return;
            }
            else
            {
                errorProvider1.SetError(txtConfirmPass, "");
            }

            if (clsBusUsers.UpdatePassword(personalDetails1.UserID, txtNewPassword.Text))
            {
                MessageBox.Show("!تم حفظ كلمة السر بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            else
            {
                MessageBox.Show("!حدث خطأ أثناء حفظ كلمة السر", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public static void IDLoadPageChangePass(int PersonID,int UserID)
        {

            PersonalDetails Frm = new PersonalDetails(PersonID,UserID);

        }


        private void Change_Password_Load(object sender, EventArgs e)
        {
          personalDetails1.LoadData(_PersonID, _UserID);

        }


        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
