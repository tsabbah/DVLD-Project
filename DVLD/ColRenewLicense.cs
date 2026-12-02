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
    public partial class ColRenewLicense : UserControl
    {


        public string ApplicationDate
        {
            get { return label1.Text; }
            set { label1.Text = value; }
        }


        public string ExpirationDate
        {
            get { return labelDate.Text; }
            set { labelDate.Text = value; }
        }


        public string TotalFees
        {
            get { return label15.Text; }
            set { label15.Text = value; }
        }


        public decimal LicenseFees
        {
            get { return Decimal.TryParse(labelFees.Text,out decimal r)? r:-1; }
            set { labelFees.Text = value.ToString(); }
        }


        public string ApplicationFees
        {
            get { return label10.Text; }
            set { label10.Text = value; }
        }


        public int RenewAppID
        {
            get { return int.TryParse(labelRenewAppID.Text, out int r) ? r : -1; }
            set { labelRenewAppID.Text = value.ToString(); }
        }


        public int RenewLicenseID
        {
            get { return int.TryParse(lblRenewLicenseID.Text, out int r) ? r : -1; }
            set { lblRenewLicenseID.Text = value.ToString(); }
        }


        public int OldLicenseID
        {
            get { return int.TryParse(lblOldLicenseID.Text, out int r) ? r : -1; }
            set { lblOldLicenseID.Text = value.ToString(); }
        }


        public ColRenewLicense()
        {
            InitializeComponent();
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {


        }


        public void LoadData()
        {
            label1.Text = DateTime.Now.ToShortDateString();
            label3.Text = DateTime.Now.ToShortDateString();
            label10.Text = clsBusApplicationTypes.FindAppFeesByName("Renew Driving License Service").ToString();
            labelCreatedBy.Text = clsGlobalUser.UserName;

        }


    }
}
