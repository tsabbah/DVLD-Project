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
    public partial class FrmNewLocalLicense : Form
    {
        clsBusLocalDrivLicenseApp _LDLApp;
        clsBusApplications _App;


        private int _LDLAppID = -1;


        enum enMode { AddNew,Update};
        enMode Mode = enMode.AddNew;


        public FrmNewLocalLicense()
        {
            InitializeComponent();
        }


        public FrmNewLocalLicense(int LDLAppID)
        {
            _LDLAppID = LDLAppID;

            InitializeComponent();
            if (_LDLAppID == -1)
            {
                Mode = enMode.AddNew;
                return;
            }

            Mode = enMode.Update;
        }


        private void button4_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(mainUserControl1.PersonID.ToString()) && mainUserControl1.PersonID!=-1 ){

                tabControl1.SelectedTab = tabPage2;

            }

            else
            {
                MessageBox.Show("اختار شخصا اولا","خطأ",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }

        }


        private void lblFees_Click(object sender, EventArgs e)
        {


            lblFees.Text = clsBusApplicationTypes.FindAppFeesByName("New Local Driving License Service").ToString();
        }


        private void FrmNewLocalLicense_Load(object sender, EventArgs e)
        {

            comboBoxClass.DataSource = clsBusLicenseClass.List();
            comboBoxClass.DisplayMember = "ClassName";
            comboBoxClass.ValueMember = "LicenseClassID";

            if (Mode == enMode.AddNew)
            {
                lblFees.Text = clsBusApplicationTypes.FindAppFeesByName("New Local Driving License Service").ToString();

                lblDate.Text = DateTime.Now.ToShortDateString();

                lblUser.Text = clsGlobalUser.UserID.ToString();

                 _LDLApp = new clsBusLocalDrivLicenseApp();
                 _App = new clsBusApplications();

                return;
            }

           Mode= enMode.Update;

            _LDLApp = clsBusLocalDrivLicenseApp.Find(_LDLAppID);

            if(_LDLApp!=null)
            _App=clsBusApplications.Find(_LDLApp.ApplicationID);


            if (_LDLApp == null)
            {
                MessageBox.Show("لم يتم العثور على طلب الرخصة المحلية!");
                this.Close();
                return;
            }

            _App = clsBusApplications.Find(_LDLApp.ApplicationID);


            lblID.Text = _LDLApp.LocalDrivingLicenseApplicationID.ToString();
            lblFees.Text = clsBusApplicationTypes.FindAppFeesByName("New Local Driving License Service").ToString();
            lblUser.Text=_App.CreatedByUserID.ToString();
            lblDate.Text=_App.ApplicationDate.ToString();
            comboBoxClass.SelectedValue = _LDLApp.LicenseClassID;
            mainUserControl1.Find(_App.ApplicantPersonID.ToString());

        }


        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void button3_Click(object sender, EventArgs e)
        {

            _App.ApplicantPersonID = mainUserControl1.PersonID;
            _App.ApplicationDate = Convert.ToDateTime(lblDate.Text);
            _App.ApplicationTypeID = 1;
            _App.ApplicationStatus = 1;
            _App.LastStatusDate = DateTime.Now;
            _App.PaidFees = Convert.ToDecimal(lblFees.Text);
            _App.CreatedByUserID = Convert.ToInt32(lblUser.Text);


            if (!_App.Save())
            {
                MessageBox.Show("فشلت عملية حفظ الطلب الرئيسي!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _LDLApp.ApplicationID = _App.ApplicationID;
            _LDLApp.LicenseClassID = Convert.ToInt32(comboBoxClass.SelectedValue);

            if (Mode == enMode.AddNew)
                if (clsBusLocalDrivLicenseApp.DoesHaveActiveApplication(_App.ApplicantPersonID, _LDLApp.LicenseClassID))
                {
                    MessageBox.Show("يوجد طلب سابق لنفس الشخص", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }


            if (_LDLApp.Save())
            {
                Mode = enMode.Update;
                lblID.Text = _LDLApp.LocalDrivingLicenseApplicationID.ToString();

                MessageBox.Show("تمت عملية حفظ البيانات بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("فشلت عملية حفظ طلب الرخصة المحلية!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab=tabPage1;

        }


    }
}
