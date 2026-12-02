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
    public partial class ColInternationalLicenseInfo : UserControl
    {


        public ColInternationalLicenseInfo()
        {
            InitializeComponent();
        }


        private void ColInternationalLicenseInfo_Load(object sender, EventArgs e)
        {

        }


        public void LoadData(int PersonID, int NationalID)
        {

            clsBusPerson _Person=clsBusPerson.Find(PersonID);
            clsBusInternationalLicense _International=clsBusInternationalLicense.Find(NationalID);

            if(_International == null || _Person==null)
            {
                MessageBox.Show("","",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }

            label3.Text=_Person.FirstName + " " + _Person.SecoundName + " " + _Person.ThirdName + " " + _Person.LastName;
            label5.Text = _International.InternationalLicenseID.ToString();
            label18.Text = _Person.NationalNo;
            label15.Text = _Person.Gendor == 0 ? "Male" : "Female";
            label7.Text=_International.IssueDate.ToString();
            label14.Text=_International.ApplicationID.ToString();
            label20.Text = _International.IsActive.ToString();
            label22.Text=_Person.DateOfBirth.ToString();
            label24.Text=_International.DriverID.ToString();
            label28.Text=_International.ExpirationDate.ToString();

        }


    }
}
