using LicensesBusinessLayer;
using PersonsBussinesLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UserControls;


namespace UserControls
{
    public partial class FrmIssueDrivinLicense : Form
    {

        public delegate void DataBackEventHandler(object seder, int LicenseID);
        public event DataBackEventHandler DataBack;


        int ApplicationTypeID = -1;

        private int _LDLAppID = -1;
        clsBusLocalDrivLicenseApp _LDLApp;
        clsBusLicenses _License;
        clsBusLicenseClass _LicenseClass;
        clsBusDrivers _Drivers;


        public FrmIssueDrivinLicense()
        {
            InitializeComponent();
        }


        public FrmIssueDrivinLicense(int LDLAppID)
        {
            InitializeComponent();

            _LDLAppID = LDLAppID;
        }


        private void FrmIssueDrivinLicense_Load(object sender, EventArgs e)
        {
            colGlobalDataLicense1.LoadData(_LDLAppID);

            _LDLApp = colGlobalDataLicense1.GetSelectedApplicationInfo();

            if (_LDLApp == null)
            {
                MessageBox.Show("عفواً، تعذر جلب بيانات الطلب!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            _License = new clsBusLicenses();

            _LicenseClass = clsBusLicenseClass.Find(_LDLApp.LicenseClassID);

            if (_LicenseClass == null)
            {
                MessageBox.Show("لم يتم العثور على فئة الرخصة المطلوبة!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            _Drivers = new clsBusDrivers();

            switch (_LDLApp.ApplicationTypeName)
            {
                case "New Local Driving License Service":
                    ApplicationTypeID = 1;
                    break;

                case "Renew Driving License Service":
                    ApplicationTypeID = 2;
                    break;

                case "Replacement for a Damaged Driving License":
                    ApplicationTypeID = 3;
                    break;

                case "Replacement for a Lost Driving License":
                    ApplicationTypeID = 4;
                    break;

                default:
                    ApplicationTypeID = 1;
                    break;
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {


            _Drivers.PersonID = _LDLApp.ApplicantPersonID;
            _Drivers.CreatedByUserID = clsGlobalUser.UserID;
            _Drivers.CreatedDate = DateTime.Now;


            if (!_Drivers.Save())
            {
                MessageBox.Show("فشل في حفظ بيانات السائق", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            _License.ApplicationID = _LDLApp.ApplicationID;
            _License.DriverID = _Drivers.DriverID;
            _License.LicenseClass = _LDLApp.LicenseClassID;
            DateTime issueDate = colGlobalDataLicense1.GetStatusDate();
            _License.IssueDate = issueDate;
            _License.ExpirationDate = issueDate.AddYears(_LicenseClass.DefaultValidateLength);
            _License.PaidFees = colGlobalDataLicense1.GetFees();
            _License.IsActive = true;
            _License.Notes = richTextBox1.Text;
            _License.IssueReason = (byte)ApplicationTypeID;
            _License.CreatedByUserID = clsGlobalUser.UserID;


            if (_License.Save())
            {
                MessageBox.Show("تم إصدار الرخصة بنجاح برقم: " + _License.LicenseID, "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _LDLApp.ApplicationStatus = 3;
                _LDLApp.Save();
                DataBack?.Invoke(this, _License.LicenseID);
                this.Close();
            }

            else
            {
                MessageBox.Show("فشل في حفظ بيانات الرخصة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }


    }
}
