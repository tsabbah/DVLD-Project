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
    public partial class FrmShowDriverLicense : Form
    {

        int _LicenseID = -1;

        public FrmShowDriverLicense()
        {
            InitializeComponent();
        }


        public FrmShowDriverLicense(int LicenseID)
        {
            InitializeComponent();
            _LicenseID = LicenseID;
        }


        private void FrmShowDriverLicense_Load(object sender, EventArgs e)
        {
            colDriverLicenseInfo1.LoadData(_LicenseID);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
