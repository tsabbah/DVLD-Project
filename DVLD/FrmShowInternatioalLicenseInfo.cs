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
    public partial class FrmShowInternatioalLicenseInfo : Form
    {

        int _PersonID = -1;
        int _NationalID = -1;
        public FrmShowInternatioalLicenseInfo()
        {
            InitializeComponent();
        }


        public FrmShowInternatioalLicenseInfo(int PersonID, int NationalID)
        {
            InitializeComponent();

           _PersonID = PersonID;
           _NationalID = NationalID;

        }


        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmShowInternatioalLicenseInfo_Load(object sender, EventArgs e)
        {
            colInternationalLicenseInfo1.LoadData(_PersonID, _NationalID);
        }


    }
}
