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
    public partial class FrmAddEditUser : Form
    {


        clsBusUsers _User;
        clsBusPerson _Person;

        int _PersonID = -1;
        int _UserID = -1;

        public enum enMode { AddNew,Update};
        public enMode Mode = enMode.AddNew;


        public FrmAddEditUser()
        {
            InitializeComponent();
        }


        public FrmAddEditUser(int PersonID,int UserID)
        {
            InitializeComponent();

            _PersonID=PersonID;
            _UserID=UserID;

            if (PersonID == -1 && UserID == 1)
            {
                Mode = enMode.AddNew;
            }

            else
            {
                Mode = enMode.Update;
            }

        }


        private void FrmAddEditUser_Load(object sender, EventArgs e)
        {
            if (Mode == enMode.AddNew)
            {
                _User = new clsBusUsers();

                mainUserControl1.FilterGroupBoxEnabled = true;
                panel1.Visible = true;
                panelNext.Visible = true;

                return;
            }


            _Person = clsBusPerson.Find(_PersonID);
            _User = clsBusUsers.Find(_UserID);

            lblTitle.Text = "Update User";
            lblTitle2.Text = "Update User";

            if (_Person != null && _User != null)
            {

                mainUserControl1.PersonID = _Person.ID;
                mainUserControl1.Name = _Person.FirstName + " " + _Person.SecoundName + " " + _Person.ThirdName + " " + _Person.LastName;
                mainUserControl1.Address = _Person.Address;
                mainUserControl1.Phone = _Person.Phone;
                mainUserControl1.Email = _Person.Email;
                mainUserControl1.NationalNo = _Person.NationalNo;
                mainUserControl1.Gender = _Person.Gendor;
                mainUserControl1.ImagePath = _Person.ImagePath;

                mainUserControl1.Countries = clsBusCountries.FindNameByID(_Person.NationalyCountryID).CountryName;
                mainUserControl1.DateOfBirth = _Person.DateOfBirth.ToShortDateString();

                mainUserControl1.FilterGroupBoxEnabled = false;
                panel1.Visible = false;
                panelNext.Visible = false;

                txtUserName.Text = _User.UserName;
                txtPassword.Text = _User.Password;
                lblID.Text = _User.UserID.ToString();
                txtConfirm.Text = _User.Password;
                checkBoxActive.Checked = _User.IsActive;

            }
            else
            {
                MessageBox.Show("!لم يتم العثور على بيانات", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnSave_Click(object sender, EventArgs e)
        {


            _User.UserName = txtUserName.Text;
            _User.Password = txtPassword.Text;
            _User.IsActive = checkBoxActive.Checked;
            _User.PersonID = mainUserControl1.PersonID;


            if (_User.Save())
            {
                MessageBox.Show("تم حفظ البيانات بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Mode = enMode.Update;
                lblTitle.Text = "Update User";
                lblID.Text = _User.UserID.ToString();
            }
            else
            {
                MessageBox.Show("فشل حفظ البيانات!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }


        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {

            if(txtUserName.Text == "")
            {
                errorProvider1.SetError(txtUserName,"الرجاء ادخال الاسم");
                btnSave.Enabled = false;
            }
            else
            {
                errorProvider1.SetError(txtUserName, "");
                btnSave.Enabled = true;
            }

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

            if (txtPassword.Text == "")
            {
                errorProvider1.SetError(txtPassword, "الرجاء ادخال الاسم");
                btnSave.Enabled = false;
            }
            else
            {
                errorProvider1.SetError(txtPassword, "");
                btnSave.Enabled = true;
            }

        }

        private void txtConfirm_TextChanged(object sender, EventArgs e)
        {

            if (txtConfirm.Text == "")
            {
                errorProvider1.SetError(txtConfirm, "الرجاء ادخال كلمة المرور");
                btnSave.Enabled = false;
                return;
            }

            if (txtConfirm.Text != txtPassword.Text)
            {
                errorProvider1.SetError(txtConfirm, "كلمة المرور غير متطابقة!");
                btnSave.Enabled = false;
                return;
            }

            else
            {
                errorProvider1.SetError(txtConfirm, "");
                btnSave.Enabled = true;
            }


        }


        private void panel1_Click(object sender, EventArgs e)
        {

            if (!int.TryParse(mainUserControl1.PersonID.ToString(), out int ID)) {

                MessageBox.Show("الرجاء اختيار شخص أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

            DataTable dt = clsBusUsers.List();

            if (dt != null)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    if (Convert.ToInt32(dr["PersonID"]) == ID)
                    {
                        MessageBox.Show("هذا الشخص يملك حساب مستخدم بالفعل!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                }
            }


            tabControl1.SelectedTab = tabPage2;


        }


        private void panelNext_MouseEnter(object sender, EventArgs e)
        {
            panelNext.BackColor = SystemColors.Window;
        }

        private void panelNext_MouseLeave(object sender, EventArgs e)
        {
            panelNext.BackColor = Color.LightBlue;
        }


        private void Frm_DataBack(object sender, int PersonID)
        {
            mainUserControl1.Find(PersonID.ToString());
        }


        private void panel1_Click_1(object sender, EventArgs e)
        {
            FrmAddEditPerson frm=new FrmAddEditPerson(-1);

            frm.DataBack += Frm_DataBack;

            frm.ShowDialog();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage1;
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmAddEditPerson frm= new FrmAddEditPerson(mainUserControl1.PersonID);
            frm.ShowDialog();
           mainUserControl1.Find(mainUserControl1.PersonID.ToString());

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }


    }
}
