using LicensesBusinessLayer;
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
    public partial class FrmRenewLicenseApp : Form
    {


        clsBusApplications _Application;
        clsBusLicenses _Licenses;

        int LicenseID = -1;


        clsBusLicenses _OldLicense;


        public FrmRenewLicenseApp()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (textBox1.Text!=null && int.TryParse(textBox1.Text, out int result))
            {
                LicenseID = result;
            }

            else
            {
                MessageBox.Show("الادخال خاطئ", "فشل", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string NationalNo=clsBusLicenses.GetNationalNoByLicenseID(LicenseID);

            colDriverLicenseInfo11.LoadData(LicenseID);
            colRenewLicense1.LoadData();


        }


        private void FrmRenewLicenseApp_Load(object sender, EventArgs e)
        {
            _Application = new clsBusApplications();
            _Licenses=new clsBusLicenses();
        }


        private void button4_Click(object sender, EventArgs e)
        {


            if (colDriverLicenseInfo11.DriverID == -1)
            {
                MessageBox.Show(" ادخل الرخصة القديمة اولا", "فشل", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (colDriverLicenseInfo11.ExpirationDate > DateTime.Now)
            {
                MessageBox.Show("فشل الحفظ,تاريخ الرخصة ما زال ساري", "فشل", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            if (colDriverLicenseInfo11.IsActive=="No")
            {
                MessageBox.Show("فشل الحفظ, الرخصة غير مفعلة", "فشل", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            string NationalNo = clsBusLicenses.GetNationalNoByLicenseID(LicenseID);

            _Application.ApplicantPersonID = clsBusPerson.GetPersonIDByNationalNo(NationalNo);
            _Application.ApplicationDate = Convert.ToDateTime(colRenewLicense1.ApplicationDate);
            _Application.ApplicationTypeID = 2;
            _Application.ApplicationStatus = 3;
            _Application.LastStatusDate=DateTime.Now;
            _Application.PaidFees = Convert.ToDecimal(colRenewLicense1.ApplicationFees);
            _Application.CreatedByUserID=clsGlobalUser.UserID;

            if (!_Application.Save())
            {
                MessageBox.Show("فشل الحفظ", "فشل", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            colRenewLicense1.RenewAppID = _Application.ApplicationID;

            _Licenses.ApplicationID = _Application.ApplicationID;
            _Licenses.DriverID = clsBusDrivers.GetDriverIDByPersonID(clsBusPerson.GetPersonIDByNationalNo(NationalNo));
            _Licenses.LicenseClass = clsBusLicenseClass.GetClassIDByClassName(colDriverLicenseInfo11.ClassName);
            _Licenses.IssueDate = DateTime.Now;
            _Licenses.Notes=colDriverLicenseInfo11.Notes;
            _Licenses.PaidFees=clsBusLicenseClass.GetClassFeesByName(colDriverLicenseInfo11.ClassName);
            _Licenses.IsActive = true;
            _Licenses.IssueReason = 2;
            _Licenses.CreatedByUserID = clsGlobalUser.UserID;
            _Licenses.ExpirationDate = DateTime.Now.AddYears(clsBusLicenseClass.ValditLengthWithLicenseClass(colDriverLicenseInfo11.ClassName));

            _OldLicense = clsBusLicenses.Find(LicenseID);

            if (_OldLicense != null)
            {

                colDriverLicenseInfo11.IsActive = "No";

                if (_Licenses.Save())
                {
                    colRenewLicense1.RenewLicenseID = _Licenses.LicenseID;
                    colRenewLicense1.OldLicenseID = LicenseID;
                    colRenewLicense1.LicenseFees = clsBusLicenseClass.GetClassFeesByName(colDriverLicenseInfo11.ClassName);
                    colRenewLicense1.ExpirationDate = DateTime.Now.AddYears(clsBusLicenseClass.ValditLengthWithLicenseClass(colDriverLicenseInfo11.ClassName)).ToString();

                    decimal fees = Convert.ToDecimal(colRenewLicense1.LicenseFees);
                    decimal appFees = Convert.ToDecimal(colRenewLicense1.ApplicationFees);

                    colRenewLicense1.TotalFees = (fees + appFees).ToString();

                    _OldLicense.IsActive = false;

                    if (!_OldLicense.Save())
                    {
                        MessageBox.Show("فشل الحفظ", "فشل", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    MessageBox.Show("تم الحفظ", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    button4.Enabled = false;
                }

                else
                {
                    MessageBox.Show("فشل الحفظ", "فشل", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }

            }

        }


        private void button2_Click(object sender, EventArgs e)
        {

            FrmShowPersonLicenseHistory frm = new FrmShowPersonLicenseHistory(colDriverLicenseInfo11.NationalNo);
            frm.ShowDialog();
        }


        private void button5_Click(object sender, EventArgs e)
        {
            int PersonID = clsBusPerson.GetPersonIDByNationalNo(colDriverLicenseInfo11.NationalNo);

            int NationalID = clsBusInternationalLicense.GetInternationalLicenseIDByPersonID(PersonID);
            FrmShowDriverLicense frm= new FrmShowDriverLicense(LicenseID);
            frm.ShowDialog();
        }


    }
}
