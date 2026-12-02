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
using static System.Net.Mime.MediaTypeNames;

namespace UserControls
{


    public partial class FrmManageApplications : Form
    {


        public FrmManageApplications()
        {
            InitializeComponent();
        }


        private void FrmManageApplications_Load(object sender, EventArgs e)
        {
            ReferechData();
        }


        private void ReferechData()
        {
            dataGridView1.DataSource = clsBusLocalDrivLicenseApp.List();

            dataGridView1.Columns["Driving Class"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridView1.Columns["Full Name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        }


        private void comboBoxFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSearch.Visible = comboBoxFilter.SelectedIndex != 0 ? true : false;
        }


        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            DataTable dt = (DataTable)dataGridView1.DataSource;

            string value = txtSearch.Text.Trim().Replace("'","''");

            if (!string.IsNullOrWhiteSpace(txtSearch.Text)){
                switch (comboBoxFilter.SelectedIndex)
                {
                    case 0:
                        dt.DefaultView.RowFilter = "";
                        break;

                    case 1:
                        dt.DefaultView.RowFilter = string.Format("Convert([L.D.L.AppID],'System.String') LIKE '%{0}%'", value);
                        break;

                    case 3:
                        dt.DefaultView.RowFilter = string.Format("[Full Name] LIKE '%{0}%'", value);
                        break;

                    case 2:
                        dt.DefaultView.RowFilter = string.Format("[National No] LIKE '%{0}%'", value);
                        break;

                    case 4:
                        dt.DefaultView.RowFilter = string.Format("Convert([Status],'System.String') LIKE '%{0}%'", value);
                        break;

                    default:
                        dt.DefaultView.RowFilter = "";
                        break;
                }
            }
            else
            {
                dt.DefaultView.RowFilter = "";
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            FrmNewLocalLicense frm = new FrmNewLocalLicense(-1);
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
                    dataGridView1.Rows[e.RowIndex].Selected = true;

                    contextMenuStrip1.Show(Cursor.Position);

                }
            }


        }


        private void editApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int id=-1;
            if (dataGridView1.CurrentRow != null)
            {
                 id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
            }

            FrmNewLocalLicense frm = new FrmNewLocalLicense(id);

        }


        private void deleteApplicatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int id = -1;
            if (dataGridView1.CurrentRow != null)
            {
                id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
            }

            if (clsBusLocalDrivLicenseApp.Delete(id))
            {
                MessageBox.Show("تم حذف الطلب بنجاح", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ReferechData();
            }
            else
            {
                MessageBox.Show("فشلت عملية الحذف، قد يكون الطلب مرتبطاً ببيانات أخرى!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }


        private void ionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int id = -1;
            if (dataGridView1.CurrentRow != null)
            {
                id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
            }

            if (clsBusLocalDrivLicenseApp.UpdateStatus(id,2))
            {
                MessageBox.Show("تم الغاء العملية بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ReferechData();
            }
            else
            {
                MessageBox.Show("فشل الغاء العملية ", "فشل", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void scheduleVisionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int ID = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

            FrmVisionTest frm =new FrmVisionTest(ID, 1);
            frm.ShowDialog();
            ReferechData();
        }


        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            int localDrivingLicenseAppID = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
            string status = dataGridView1.CurrentRow.Cells["Status"].Value.ToString();
            int passedTestsCount = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Passed Tests"].Value);

            clsBusLocalDrivLicenseApp _LDLApp = clsBusLocalDrivLicenseApp.Find(localDrivingLicenseAppID);
            bool isLicenseIssued = (_LDLApp != null && clsBusLicenses.GetLicenseIDForApplicationID(_LDLApp.ApplicationID) != -1);

            showLicenseToolStripMenuItem.Enabled = isLicenseIssued;

            if (status == "Completed" || isLicenseIssued)
            {
                editApplicationsToolStripMenuItem.Enabled = false;
                deleteApplicatToolStripMenuItem.Enabled = false;
                ionsToolStripMenuItem.Enabled = false;
                sechduleTestToolStripMenuItem.Enabled = false;
                issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled = false;

                showApplicationsDetailsToolStripMenuItem.Enabled = true;
                showPersonLicenseHistoryToolStripMenuItem.Enabled = true;
                return;
            }

            if (status == "Cancelled")
            {
                editApplicationsToolStripMenuItem.Enabled = false;
                deleteApplicatToolStripMenuItem.Enabled = false;
                ionsToolStripMenuItem.Enabled = false;
                sechduleTestToolStripMenuItem.Enabled = false;
                issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled = false;

                showApplicationsDetailsToolStripMenuItem.Enabled = true;
                showPersonLicenseHistoryToolStripMenuItem.Enabled = true;
                return;
            }

            editApplicationsToolStripMenuItem.Enabled = true;
            deleteApplicatToolStripMenuItem.Enabled = true;
            ionsToolStripMenuItem.Enabled = true;
            sechduleTestToolStripMenuItem.Enabled = true;
            showApplicationsDetailsToolStripMenuItem.Enabled = true;
            showPersonLicenseHistoryToolStripMenuItem.Enabled = true;

            switch (passedTestsCount)
            {
                case 0:
                    scheduleVisionTestToolStripMenuItem.Enabled = true;
                    scheduleWrittenTestToolStripMenuItem.Enabled = false;
                    scheduleStreetTestToolStripMenuItem.Enabled = false;
                    issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled = false;
                    break;

                case 1:
                    scheduleVisionTestToolStripMenuItem.Enabled = false;
                    scheduleWrittenTestToolStripMenuItem.Enabled = true;
                    scheduleStreetTestToolStripMenuItem.Enabled = false;
                    issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled = false;
                    break;

                case 2:
                    scheduleVisionTestToolStripMenuItem.Enabled = false;
                    scheduleWrittenTestToolStripMenuItem.Enabled = false;
                    scheduleStreetTestToolStripMenuItem.Enabled = true;
                    issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled = false;
                    break;

                case 3:
                    scheduleVisionTestToolStripMenuItem.Enabled = false;
                    scheduleWrittenTestToolStripMenuItem.Enabled = false;
                    scheduleStreetTestToolStripMenuItem.Enabled = false;
                    sechduleTestToolStripMenuItem.Enabled = false;
                    issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled = true;
                    break;
            }
        }


        private void scheduleWrittenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int ID = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

            FrmVisionTest frm = new FrmVisionTest(ID, 2);
            frm.ShowDialog();
            ReferechData();
        }


        private void scheduleStreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int ID = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

            FrmVisionTest frm = new FrmVisionTest(ID, 3);
            frm.ShowDialog();
            ReferechData();
        }


        private void issueDrivingLicenseFirstTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int ID = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

            FrmIssueDrivinLicense frm = new FrmIssueDrivinLicense(ID);

            frm.ShowDialog();
            ReferechData();
        }


        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LDLApp = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
            int LicenseID=clsBusLicenses.GetLicenseIDByLocalAppID(LDLApp);

            FrmShowDriverLicense frm = new FrmShowDriverLicense(LicenseID);
            frm.ShowDialog();
            ReferechData();
        }


        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string NationalNo = (String) dataGridView1.CurrentRow.Cells[2].Value;

            FrmShowPersonLicenseHistory frm = new FrmShowPersonLicenseHistory(NationalNo);
            frm.ShowDialog();
        }

        private void showApplicationsDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int ID = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
            FrmShowApplicationDetails frm = new FrmShowApplicationDetails(ID);
            frm.ShowDialog();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }


    }
}
