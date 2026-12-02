using LicensesBusinessLayer;
using PersonsBussinesLayer;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace UserControls
{
    public partial class ColDriverLicenseInfo1 : UserControl
    {
        public int DriverID
        {
            get { return int.TryParse(label24.Text, out int r) ? r : -1; }
        }

        public string NationalNo
        {
            get { return label18.Text; }
        }

        public string ClassName
        {
            get { return label2.Text; }
        }

        public DateTime IssueDate
        {
            get { return Convert.ToDateTime(label7.Text); }
        }

        public string Notes
        {
            get { return label14.Text; }
        }

        public string IsActive
        {
            get { return label20.Text; }
            set { label20.Text = value; }
        }

        public DateTime ExpirationDate
        {
            get { return Convert.ToDateTime(lblExpirationDate.Text); }
        }

        clsBusLicenses _License;

        public ColDriverLicenseInfo1()
        {
            InitializeComponent();
        }

        public void LoadData(int LicenceID)
        {
            _License = clsBusLicenses.Find(LicenceID);

            if (_License == null)
            {
                MessageBox.Show("فشل العثور على بيانات الرخصة", "فشل", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int _DEtaindID = clsBusDetaindeLicense.GetDetainIDByLicenseID(_License.LicenseID);

            label2.Text = _License.ClassName;
            label3.Text = _License.FullName;
            label5.Text = _License.LicenseID.ToString();

            label18.Text = string.IsNullOrWhiteSpace(_License.NationalNo) ? "N/A" : _License.NationalNo;

            label15.Text = _License.Gendor == 0 ? "Male" : "Female";
            label7.Text = _License.IssueDate.ToShortDateString();
            label10.Text = _License.IssueReason == 1 ? "First Time" :
                           _License.IssueReason == 2 ? "Renew" :
                           _License.IssueReason == 3 ? "Replacement for Damaged" : "Replacement for Lost";
            label14.Text = string.IsNullOrWhiteSpace(_License.Notes) ? "No Notes" : _License.Notes;
            label20.Text = _License.IsActive ? "Yes" : "No";
            label22.Text = _License.DateOfBirth.ToShortDateString();
            label24.Text = _License.DriverID.ToString();
            lblExpirationDate.Text = _License.ExpirationDate.ToShortDateString();
            label28.Text = (_DEtaindID != -1) ? "Yes" : "No";

            if (!string.IsNullOrEmpty(_License.ImagePath) && System.IO.File.Exists(_License.ImagePath))
            {
                panel5.BackgroundImage = Image.FromFile(_License.ImagePath);
            }
            else
            {
                panel5.BackgroundImage = Properties.Resources.user__1_;
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
