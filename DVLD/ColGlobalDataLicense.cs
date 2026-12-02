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
    public partial class ColGlobalDataLicense : UserControl
    {

        public string GetDLAppID()
        {
            return lblDLApp.Text;
        }

        public string GetClassLicense()
        {
            return labelclassLicense.Text;
        }

        public string GetPassedTests()
        {
            return labelPassedTest.Text;
        }

        public string GetApplicationID()
        {
            return labelID.Text;
        }

        public string GetStatus()
        {
            return labelStatus.Text;
        }

        public decimal GetFees()
        {
            if (decimal.TryParse(labelFees.Text, out decimal fees))
            {
                return fees;
            }

            return 0;
        }

        public string GetApplicationType()
        {
            return labelType.Text;
        }

        public string GetApplicantName()
        {
            return labelAplicant.Text;
        }

        public string GetApplicationDate()
        {
            return labelDate.Text;
        }

        public DateTime GetStatusDate()
        {
            return Convert.ToDateTime(labelStatusDate.Text);
        }

        public string GetCreatedBy()
        {
            return labelCreatedBy.Text;
        }

        public clsBusLocalDrivLicenseApp GetSelectedApplicationInfo()
        {
            return _LDLApp;
        }


        public bool GroupBox1Visible
        {
            set { groupBox1.Visible = value; }
        }


        clsBusLocalDrivLicenseApp _LDLApp;
        public ColGlobalDataLicense()
        {
            InitializeComponent();
        }

        private void ColGlobalDataLicense_Load(object sender, EventArgs e)
        {


        }


        public void LoadData(int _LDLAppID)
        {

             _LDLApp = clsBusLocalDrivLicenseApp.Find(_LDLAppID);
            if (_LDLApp == null)
            {
                MessageBox.Show("No Application with ID = " + _LDLAppID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


                lblDLApp.Text = _LDLApp.LocalDrivingLicenseApplicationID.ToString();
                labelclassLicense.Text = _LDLApp.LicenseClassName;
                labelPassedTest.Text = _LDLApp.PassedTests.ToString();
                labelID.Text = _LDLApp.ApplicationID.ToString();
                labelStatus.Text = _LDLApp.StatusText;
                labelType.Text = _LDLApp.ApplicationTypeName;
                labelAplicant.Text = _LDLApp.ApplicantFullName;
                labelDate.Text = _LDLApp.ApplicationDate.ToString();
                labelStatusDate.Text = _LDLApp.LastStatusDate.ToString();
                labelCreatedBy.Text = _LDLApp.CreatedByUserName.ToString();

        }


        private void linkLabelViewInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmShowDetails frm = new FrmShowDetails(_LDLApp.ApplicantPersonID, _LDLApp.CreatedByUserID);
            frm.ShowDialog();
        }


    }
}
