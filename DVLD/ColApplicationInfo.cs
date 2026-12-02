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
    public partial class ColApplicationInfo : UserControl
    {


        public int InternationaApplID
        {
            set { labelID.Text = value.ToString(); }
        }


        public int InternationalID
        {
            set { label5.Text = value.ToString(); }
        }


        public int LocalLicenslID
        {
            set { label7.Text = value.ToString(); }
        }


        public string AppDate
        {
            get {  return label1.Text; }
        }


        public string IssueDate
        {
            get { return label3.Text; }
        }


        public string Fees
        {
            get { return labelFees.Text; }
        }


        public string ExpirationDate
        {
            get { return labelDate.Text; }
            set { labelDate.Text=value; }
        }


        clsBusInternationalLicense _International;
        int _LicenseID = -1;


        public ColApplicationInfo()
        {
            InitializeComponent();
        }


        public void LoadData(int LicenseID)
        {
            _LicenseID = LicenseID;

            label1.Text = DateTime.Now.ToShortDateString();
            label3.Text = DateTime.Now.ToShortDateString();
            labelFees.Text = clsBusApplicationTypes.FindAppFeesByName("New International License").ToString();
            labelCreatedBy.Text = clsGlobalUser.UserName;


        }


        private void linkLabelViewInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

                FrmShowDetails frm = new FrmShowDetails(clsBusLicenses.GetPersonIDByLicenseID(_LicenseID), clsGlobalUser.UserID);
                frm.ShowDialog();

        }


    }
}
