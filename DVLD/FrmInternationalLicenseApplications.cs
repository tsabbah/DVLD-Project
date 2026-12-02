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
    public partial class FrmInternationalLicenseApplications : Form
    {


        int _LicensID = -1;

        clsBusApplications _Applications;
        clsBusInternationalLicense _International;
        clsBusLicenses _License;

        public FrmInternationalLicenseApplications()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {


            if(textBox1.Text !=null && int.TryParse(textBox1.Text,out int r)){
                _LicensID = r;
            }

            else
            {
                MessageBox.Show("القيمة المدخلة غير صحيحة","خطأ",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }

            string NationalNo = clsBusLicenses.GetNationalNoByLicenseID(_LicensID);

            colDriverLicenseInfo1.LoadData(_LicensID);
            colApplicationInfo1.LoadData(_LicensID);


        }

        private void button4_Click(object sender, EventArgs e)
        {

            if(clsBusLicenseClass.GetClassIDByClassName(colDriverLicenseInfo1.ClassName) != 3)
            {
                MessageBox.Show("يجب ان تمتلك رخصة من الدرجة الثالثة ", "فشل", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (clsBusInternationalLicense.IsInternationalLicenseExistByLocalLicenseID(_LicensID))
            {
                MessageBox.Show("يمتلك رخصة دولية بالفعل ", "فشل", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            if (colDriverLicenseInfo1.IsActive == "No")
            {
                MessageBox.Show(" رخصة غير نشطة ", "فشل", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            _License = clsBusLicenses.Find(_LicensID);
            if( _License != null)
            {
                if(_License.IsActive==false && _License.ExpirationDate>DateTime.Now && _License.LicenseClass != 3)
                {
                    MessageBox.Show("الرخصة المحلية خاطئة ", "فشل", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            _Applications.ApplicationDate =Convert.ToDateTime(colApplicationInfo1.AppDate);
            _Applications.ApplicationTypeID = 6;
            _Applications.ApplicationStatus = 1;
            _Applications.LastStatusDate = DateTime.Now;
            _Applications.PaidFees = Convert.ToDecimal(colApplicationInfo1.Fees);
            _Applications.CreatedByUserID=clsGlobalUser.UserID;
            _Applications.ApplicantPersonID=clsBusLicenses.GetPersonIDByLicenseID(_LicensID);

            if (!_Applications.Save())
            {
                MessageBox.Show("فشل تحميل الطلب","فشل",MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            colApplicationInfo1.InternationalID=_Applications.ApplicationID;


            _International.ApplicationID=_Applications.ApplicationID;
            _International.DriverID=colDriverLicenseInfo1.DriverID;
            _International.IssuedUsingLocalLicenseID = _LicensID;
            _International.IssueDate=Convert.ToDateTime(colApplicationInfo1.IssueDate);
            _International.ExpirationDate = DateTime.Now.AddYears(1);
            _International.IsActive = true;
            _International.CreatedByUserID = clsGlobalUser.UserID;
            colApplicationInfo1.LocalLicenslID= _LicensID;

            if (_International.Save())
            {
                colApplicationInfo1.InternationaApplID = _International.ApplicationID;
                colApplicationInfo1.InternationalID= _International.InternationalLicenseID;
                colApplicationInfo1.ExpirationDate = clsBusLicenseClass.ValditLengthWithLicenseClass(colDriverLicenseInfo1.ClassName).ToString();

                MessageBox.Show("تم اصدار الرخصة", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                button4.Enabled = false;
                groupBox1.Enabled = false;

                return;
            }


            else
            {
                MessageBox.Show("فشل  اصدار الرخصة", "فشل", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

        }


        private void FrmInternationalLicenseApplications_Load(object sender, EventArgs e)
        {
            _Applications= new clsBusApplications();
            _International= new clsBusInternationalLicense();
        }


        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void button2_Click(object sender, EventArgs e)
        {
            FrmShowPersonLicenseHistory frm= new FrmShowPersonLicenseHistory(colDriverLicenseInfo1.NationalNo);
            frm.ShowDialog();
        }


        private void button5_Click(object sender, EventArgs e)
        {
            int PersonID=clsBusPerson.GetPersonIDByNationalNo(colDriverLicenseInfo1.NationalNo);

            int NationalID = clsBusInternationalLicense.GetInternationalLicenseIDByPersonID(PersonID);

            FrmShowInternatioalLicenseInfo frm = new FrmShowInternatioalLicenseInfo(PersonID, NationalID);
            frm.ShowDialog();
        }


    }
}
