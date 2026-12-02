using PersonsBussinesLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UserControls
{

    public partial class FrmVisionTest : Form
    {


        private int _TestType = -1;

        int _LDLAppID = -1;
        clsBusLocalDrivLicenseApp _LDLApp;


        public FrmVisionTest()
        {
            InitializeComponent();
        }


        public FrmVisionTest(int LDLAppID, int TestType)
        {
            InitializeComponent();

            _LDLAppID = LDLAppID;

            _TestType=TestType;
        }


        private void FrmVisionTest_Load(object sender, EventArgs e)
        {

            if (_TestType == 1)
            {
                label1.Text = " Vision Test Appoinments";
                panel5.BackgroundImage = Properties.Resources.eyetest;
            }

            if (_TestType == 2)
            {
                label1.Text = " Written Test Appoinments";
                panel5.BackgroundImage = Properties.Resources.test;
            }

            else if (_TestType == 3)
            {
                label1.Text = " Street Test Appoinments";
                panel5.BackgroundImage = Properties.Resources.hazard;
            }


            _LDLApp =clsBusLocalDrivLicenseApp.Find(_LDLAppID);
            colGlobalDataLicense1.LoadData(_LDLAppID);


            ReferechData();
        }


        public void ReferechData()
        {
            switch (_TestType)
            {

                case 1:
                    dataGridView1.DataSource = clsBusTestAppointments.FindAppoimentsByTestTypeID(_LDLAppID, 1);
                    break;

                case 2:
                    dataGridView1.DataSource = clsBusTestAppointments.FindAppoimentsByTestTypeID(_LDLAppID, 2);
                    break;

                case 3:
                    dataGridView1.DataSource = clsBusTestAppointments.FindAppoimentsByTestTypeID(_LDLAppID, 3);
                    break;

            }

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        }


        private void linkLabelViewInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmShowDetails frm = new FrmShowDetails(_LDLApp.ApplicantPersonID, _LDLApp.CreatedByUserID);
            frm.ShowDialog();
        }


        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            if (clsBusTestAppointments.IsPassVisionTest(_LDLAppID,_TestType))
            {
                MessageBox.Show("المستخدم اجتاز الاختبار فعلا", "فشل", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            else if(clsBusTestAppointments.IsActiveVisionTest(_LDLAppID))
            {
                MessageBox.Show("هناك اختبار نشط","فشل",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }

            FrmSchedualVisionAppoiments frm = new FrmSchedualVisionAppoiments(_LDLAppID, -1, _TestType);
            frm.ShowDialog();
            ReferechData();
        }


        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int ID = (int)dataGridView1.CurrentRow.Cells[0].Value;

            FrmSchedualVisionAppoiments frm = new FrmSchedualVisionAppoiments(_LDLAppID,ID, _TestType);
            frm.ShowDialog();
            ReferechData();
        }


        private void dataGridView1_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {

            if (e.Button == MouseButtons.Right)
            {

                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {

                    dataGridView1.ClearSelection();
                    dataGridView1.CurrentCell = dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    dataGridView1.CurrentRow.Selected = true;

                    contextMenuStrip1.Show(Cursor.Position);

                }

            }

        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int ID=(int)dataGridView1.CurrentRow.Cells[0].Value;

            FrmTakeTest frm = new FrmTakeTest(_LDLAppID,ID,_TestType);
            frm.ShowDialog();
            ReferechData();

        }


    }
}
