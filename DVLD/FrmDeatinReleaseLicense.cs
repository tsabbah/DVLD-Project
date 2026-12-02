using LicensesBusinessLayer;
using PersonsBussinesLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.Remoting.Lifetime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UserControls
{

    public partial class FrmDeatinReleaseLicense : Form
    {

        int _OldLicenseID = -1;
         int _ReleasedID = -1;

        clsBusLicenses _NewLicense;
        clsBusApplications _Applications;
        clsBusDetaindeLicense _Released;


        enum enMode { Detain,Released};
        enMode Mode= enMode.Detain;

        enum enModeReleased { With, Without };
        enModeReleased ModeReleased = enModeReleased.With;


        public FrmDeatinReleaseLicense()
        {
            InitializeComponent();
        }


        public FrmDeatinReleaseLicense(int LicenseID,int Released)
        {
            InitializeComponent();

            _OldLicenseID = LicenseID;
            _ReleasedID= Released;

            if (_OldLicenseID == -1)
            {
                Mode = enMode.Detain;
            }

            else if (_OldLicenseID != -1 && _ReleasedID == -1)
            {

                Mode = enMode.Released;
                ModeReleased = enModeReleased.Without;
                groupBox3.Visible = true;
                label7.Text = "Released License";
                button4.BackgroundImage = Properties.Resources.debt;
            }

            else
            {

                Mode = enMode.Released;
                ModeReleased = enModeReleased.With;
                groupBox3.Visible = true;
                label7.Text = "Released License";
                button4.BackgroundImage = Properties.Resources.debt;
            }

        }


        private void button1_Click(object sender, EventArgs e)
        {

            if (textBox1.Text != null && int.TryParse(textBox1.Text, out int OldLicenseID))
            {
                _OldLicenseID = OldLicenseID;
            }

            else
            {
                MessageBox.Show("الادخال خاطئ", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            colDriverLicenseInfo11.LoadData(_OldLicenseID);

            lblOldLicenseID.Text = _OldLicenseID.ToString();
            labelCreatedBy.Text = clsGlobalUser.UserName;
            clsBusDetaindeLicense _Detain = clsBusDetaindeLicense.Find(clsBusDetaindeLicense.GetDetainIDByLicenseID(_OldLicenseID));
            if (_Detain != null)
            {
                numericUpDown1.Value = _Detain.FineFees;
                numericUpDown1.ReadOnly = true;
                numericUpDown1.Enabled = true;
            }
        }


        private void FrmDeatinReleaseLicense_Load(object sender, EventArgs e)
        {

            _NewLicense = new clsBusLicenses();
            _Applications = new clsBusApplications();
            _Released = new clsBusDetaindeLicense();

            if (groupBox1.Enabled)
            label3.Text = clsBusApplicationTypes.FindAppFeesByName("Release Detained Driving Licsense").ToString();


            if (Mode == enMode.Released && ModeReleased == enModeReleased.With)
            {

                _Released = clsBusDetaindeLicense.Find(_ReleasedID);
                if (_Released != null)
                {
                    groupBox3.Enabled = true;
                    lblDetainID.Text = _Released.DetainID.ToString();
                    label2.Text = _Released.DetainDate.ToString();
                    numericUpDown1.Value = _Released.FineFees;
                    numericUpDown1.ReadOnly = true;
                    numericUpDown1.Enabled = true;
                    label3.Text = clsBusApplicationTypes.FindAppFeesByName("Release Detained Driving Licsense").ToString();
                    label11.Text = (numericUpDown1.Value + Convert.ToDecimal(label3.Text)).ToString();
                    groupBox1.Enabled = false;
                    lblOldLicenseID.Text=_Released.LicenseID.ToString();
                    labelCreatedBy.Text=_Released.CreatedByUserID.ToString();

                    colDriverLicenseInfo11.LoadData(_Released.LicenseID);

                }
            }

            if (Mode == enMode.Released && ModeReleased == enModeReleased.Without)
            {

                _Released = clsBusDetaindeLicense.Find(_ReleasedID);
                if (_Released != null)
                {
                    groupBox3.Enabled = true;
                    label3.Text = clsBusApplicationTypes.FindAppFeesByName("Release Detained Driving Licsense").ToString();

                }
            }

        }


        private void button4_Click(object sender, EventArgs e)
        {

            colDriverLicenseInfo11.LoadData(_OldLicenseID);

            if (Convert.ToString(colDriverLicenseInfo11.DriverID) == null)
            {
                MessageBox.Show("قم بادخال الرخصة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            if (colDriverLicenseInfo11.ExpirationDate < DateTime.Now)
            {
                MessageBox.Show("تاريخ الرخصة منتهية", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            if (Mode==enMode.Detain && clsBusDetaindeLicense.GetDetainIDByLicenseID(_OldLicenseID) != -1)
            {
                MessageBox.Show("الرخصة محجوزة بالفعل", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            if (Mode == enMode.Detain)
            {

                _Released.LicenseID = _OldLicenseID;
                _Released.DetainDate = DateTime.Now;
                _Released.FineFees = numericUpDown1.Value;
                _Released.CreatedByUserID = clsGlobalUser.UserID;
                _Released.IsReleased = false;

                if (_Released.Save())
                {
                    lblDetainID.Text = _Released.DetainID.ToString();
                    label2.Text = DateTime.Now.ToString();

                    MessageBox.Show("تم حجز الرخصة بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;

                }
            }


            if (Mode == enMode.Released)
            {

                _Applications.ApplicantPersonID = clsBusPerson.GetPersonIDByNationalNo(colDriverLicenseInfo11.NationalNo);
                _Applications.ApplicationDate = DateTime.Now;
                _Applications.ApplicationTypeID = 5;
                _Applications.ApplicationStatus = 3;
                _Applications.LastStatusDate = DateTime.Now;
                _Applications.PaidFees = Convert.ToDecimal(label3.Text);
                _Applications.CreatedByUserID = clsGlobalUser.UserID;


                if (!_Applications.Save())
                {
                    MessageBox.Show(" فشل فك حجز الرخصة", "فشل", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _Released = clsBusDetaindeLicense.Find(clsBusDetaindeLicense.GetDetainIDByLicenseID(_OldLicenseID));

                if (_Released != null)
                {
                    lblDetainID.Text = _Released.DetainID.ToString();
                    label2.Text = _Released.DetainDate.ToString();
                    numericUpDown1.Value = _Released.FineFees;
                    numericUpDown1.ReadOnly = true;
                    numericUpDown1.Enabled = true;
                    _Released.IsReleased = true;
                    _Released.ReleaseDate = DateTime.Now;
                    _Released.ReleasedByUserID = clsGlobalUser.UserID;
                    _Released.ReleaseApplicationID = _Applications.ApplicationID;

                    if (_Released.Save())
                    {
                        lblReplacedLicenseID.Text = _Released.DetainID.ToString();
                        MessageBox.Show(" تم فك حجز الرخصة", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    else
                    {
                        MessageBox.Show(" فشل فك حجز الرخصة", "فشل", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                else
                {
                    MessageBox.Show(" لم يتم العثور على بيانات", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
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
            FrmShowDriverLicense frm = new FrmShowDriverLicense(_OldLicenseID);
            frm.ShowDialog();
        }


        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
