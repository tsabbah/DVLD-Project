using LicensesBusinessLayer;
using PersonsBussinesLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UserControls
{
    public partial class FrmReplacmentLicense : Form
    {

        int OldLicenseID = -1;
        clsBusLicenses _OldLicenses;


        string NationalNo = "";

        clsBusApplications _Application;
        clsBusLicenses _NewLicenses;


        public FrmReplacmentLicense()
        {
            InitializeComponent();
        }


        private void FrmReplacmentLicense_Load(object sender, EventArgs e)
        {
            _Application = new clsBusApplications();
            _NewLicenses= new clsBusLicenses();


            label2.Text=DateTime.Now.ToShortDateString();
            labelCreatedBy.Text = clsGlobalUser.UserName;

        }


        private void button1_Click(object sender, EventArgs e)
        {
            if(textBox1!=null && int.TryParse(textBox1.Text,out int r)){
                OldLicenseID = r;
            }
            else
            {
                MessageBox.Show("الادخال خاطئ", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

             NationalNo=clsBusLicenses.GetNationalNoByLicenseID(OldLicenseID);

            colDriverLicenseInfo11.LoadData(OldLicenseID);

        }

        private void button4_Click(object sender, EventArgs e)
        {

            if( colDriverLicenseInfo11.DriverID==-1)
            {
                MessageBox.Show("ادخل رخصة اولا", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if(colDriverLicenseInfo11.IsActive == "No")
            {
                MessageBox.Show("الرخصة غير فعالة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (colDriverLicenseInfo11.ExpirationDate < DateTime.Now)
            {
                MessageBox.Show("الرخصة صلاحيتها منتهية", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if(!radioButton1.Checked && !radioButton2.Checked)
            {
                MessageBox.Show("اختر سبب التبديل اولا", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            _Application.ApplicantPersonID = clsBusPerson.GetPersonIDByNationalNo(NationalNo);
            _Application.ApplicationStatus = 3;
            _Application.CreatedByUserID = clsGlobalUser.UserID;
            _Application.ApplicationDate=DateTime.Now;

            if (radioButton1.Checked)
            {
                _Application.ApplicationTypeID = 4;
            }
            else
            {
                _Application.ApplicationTypeID = 3;

            }

            _Application.LastStatusDate=DateTime.Now;


            if (radioButton1.Checked)
            {
                _Application.PaidFees = clsBusApplicationTypes.FindAppFeesByName("Replacement for a Damaged Driving License");
            }
            else
            {
                _Application.PaidFees = clsBusApplicationTypes.FindAppFeesByName("Replacement for a Lost Driving License");

            }


            if (_Application.Save())
            {
                labelReplacmentAppID.Text=_Application.ApplicationID.ToString();

            }


            else
            {
                MessageBox.Show("فشل الحفظ", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            _NewLicenses.ApplicationID = _Application.ApplicationID;
            _NewLicenses.DriverID = colDriverLicenseInfo11.DriverID;
            _NewLicenses.LicenseClass = clsBusLicenseClass.GetClassIDByClassName(colDriverLicenseInfo11.ClassName);
            _NewLicenses.IssueDate = DateTime.Now;
            _NewLicenses.ExpirationDate = colDriverLicenseInfo11.ExpirationDate;
            _NewLicenses.Notes = null;
            _NewLicenses.PaidFees=0;


            if (radioButton1.Checked)
            {
                _NewLicenses.IssueReason = 4;
            }
            else
            {
                _NewLicenses.IssueReason = 3;
            }

            _NewLicenses.IsActive = true;
            _NewLicenses.CreatedByUserID=clsGlobalUser.UserID;


            if (_NewLicenses.Save())
            {

                _OldLicenses = clsBusLicenses.Find(OldLicenseID);
                if( _OldLicenses != null )
                {
                    _OldLicenses.IsActive = false;
                    colDriverLicenseInfo11.IsActive = "No";

                    if (!_OldLicenses.Save())
                    {
                        MessageBox.Show("فشل الحفظ", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    lblReplacedLicenseID.Text = _NewLicenses.LicenseID.ToString();
                    MessageBox.Show("تم الحفظ", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    button4.Enabled = false;
                    groupBox1.Enabled = false;
                    groupBox3.Enabled = false;

                    return;
                }


            }


        }


        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

            if (radioButton1.Checked)
            {
                label3.Text = clsBusApplicationTypes.FindAppFeesByName("Replacement for a Damaged Driving License").ToString();
            }
            else
            {
                label3.Text = clsBusApplicationTypes.FindAppFeesByName("Replacement for a Lost Driving License").ToString();
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FrmShowPersonLicenseHistory frm = new FrmShowPersonLicenseHistory(colDriverLicenseInfo11.NationalNo);

            frm.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {

            FrmShowDriverLicense frm = new FrmShowDriverLicense(OldLicenseID);
            frm.ShowDialog();
        }


    }
}
