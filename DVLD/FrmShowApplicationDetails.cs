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
    public partial class FrmShowApplicationDetails : Form
    {

        int _LDLApp = -1;
        public FrmShowApplicationDetails()
        {
            InitializeComponent();
        }


        public FrmShowApplicationDetails(int LDLApp)
        {
            InitializeComponent();

            _LDLApp = LDLApp;

        }


        private void FrmShowApplicationDetails_Load(object sender, EventArgs e)
        {

            colGlobalDataLicense1.LoadData(_LDLApp);
            colGlobalDataLicense1.GroupBox1Visible = false;

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
