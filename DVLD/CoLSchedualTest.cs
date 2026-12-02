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
    public partial class Schedual_Test : UserControl
    {

        int _LDLAppID = -1;
        clsBusLocalDrivLicenseApp _LDLApp;


        public DateTime DateTimePicker
        {
            get { return dateTimePicker1.Value; }
            set { dateTimePicker1.Value = value; }
        }


        public int LDLApp
        {
            get { return int.TryParse(lblDLApp.Text,out int ID)? ID:-1  ; }
            set { lblDLApp.Text =value.ToString() ; }
        }


        public int TestID
        {
            get { return int.TryParse(label12.Text, out int ID) ? ID : -1; }
            set { label12.Text = value.ToString(); }
        }


        public decimal Fees
        {
            get { return decimal.TryParse(label13.Text, out decimal fees) ? fees : -1; }
            set { label13.Text = value.ToString(); }
        }


        public bool VisabelPanel
        {
            get { return panel2.Visible; }
            set { panel2.Visible = value; }
        }


        public bool EnabledlDatePicker
        {
            get { return dateTimePicker1.Enabled; }
            set { dateTimePicker1.Enabled = value; }
        }


        public Schedual_Test()
        {
            InitializeComponent();
        }


        public void LoadData(int ID, int Type)
        {
            _LDLAppID = ID;

            switch (Type)
            {
                case 1:
                    label2.Text = "Schedule Vision Test";
                    panel5.BackgroundImage = Properties.Resources.eyetest;
                    break;

                case 2:
                    label2.Text = "Scheduled Written Test";
                    panel5.BackgroundImage = Properties.Resources.test;
                    break;

                case 3:
                    label2.Text = "Scheduled Street Test";
                    panel5.BackgroundImage = Properties.Resources.hazard;
                    break;
            }

            _LDLApp = clsBusLocalDrivLicenseApp.Find(_LDLAppID);

            if (_LDLApp != null)
            {
                lblDLApp.Text = _LDLApp.LocalDrivingLicenseApplicationID.ToString();
                label10.Text = _LDLApp.ApplicantFullName;
                label9.Text = _LDLApp.LicenseClassName;

                label11.Text = clsBusTestAppointments.GetTotalTrialsPerTestType(_LDLAppID, Type).ToString();
                label13.Text = clsBusTestTypes.TestTypeFees(Type).ToString();
            }
            else
            {
                MessageBox.Show("البيانات فارغة!", "فشل", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


    }
}
