using LicensesBusinessLayer;
using PersonsBussinesLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UserControls
{
    public partial class FrmManageDetainsLicense : Form
    {
        public FrmManageDetainsLicense()
        {
            InitializeComponent();
        }

        private void FrmManageDetainsLicense_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = clsBusDetaindeLicense.List();
            dataGridView1.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dataGridView1.CurrentRow.Cells[1].Value;
            int PersonID = clsBusLicenses.GetPersonIDByLicenseID(LicenseID);

            FrmShowDetails frm = new FrmShowDetails(PersonID,clsGlobalUser.UserID);
            frm.ShowDialog();

        }

        private void showLicensDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseId= (int)dataGridView1.CurrentRow.Cells[1].Value;
            FrmShowDriverLicense frm = new FrmShowDriverLicense(LicenseId);
            frm.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int LicenseID = (int)dataGridView1.CurrentRow.Cells[1].Value;
            int PersonID = clsBusLicenses.GetPersonIDByLicenseID(LicenseID);
            string NationalNo = clsBusPerson.GetNationalNoByPersonID(PersonID);

            FrmShowPersonLicenseHistory frm = new FrmShowPersonLicenseHistory(NationalNo);
            frm.ShowDialog();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseId = (int)dataGridView1.CurrentRow.Cells[1].Value;
            int DetainID = (int)dataGridView1.CurrentRow.Cells[0].Value;

            FrmDeatinReleaseLicense frm = new FrmDeatinReleaseLicense(LicenseId, DetainID);
            frm.ShowDialog();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmDeatinReleaseLicense frm = new FrmDeatinReleaseLicense(-1,-1);
            frm.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int DetaindID = (int)dataGridView1.CurrentRow.Cells[0].Value;

            FrmDeatinReleaseLicense frm = new FrmDeatinReleaseLicense(DetaindID, -1);
            frm.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.Rows.Count == 0)
            {
                releaseDetainedLicenseToolStripMenuItem.Enabled = false;
                return;
            }

            object cellValue = dataGridView1.CurrentRow.Cells[5].Value;

            if (cellValue != null && bool.TryParse(cellValue.ToString(), out bool isReleased))
            {
                releaseDetainedLicenseToolStripMenuItem.Enabled = !isReleased;
            }
            else
            {
                releaseDetainedLicenseToolStripMenuItem.Enabled = true;
            }
        }


        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            DataTable dt = (DataTable)dataGridView1.DataSource;

            string value = txtSearch.Text.Trim().Replace("'", "''");

            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                switch (comboBoxFilter.SelectedIndex)
                {
                    case 0:
                        dt.DefaultView.RowFilter = "";
                        break;

                    case 1:
                        dt.DefaultView.RowFilter = string.Format("Convert([DetainID],'System.String') LIKE '%{0}%'", value);
                        break;

                    case 2:
                        dt.DefaultView.RowFilter = string.Format("Convert([LicenseID],'System.String') LIKE '%{0}%'", value);
                        break;

                    case 3:
                        dt.DefaultView.RowFilter = string.Format("Convert([DetainDate],'System.String') LIKE '%{0}%'", value);
                        break;

                    case 4:
                        dt.DefaultView.RowFilter = string.Format("Convert([ReleaseDate],'System.String') LIKE '%{0}%'", value);
                        break;

                    case 5:
                        dt.DefaultView.RowFilter = string.Format("[NationalNo] LIKE '%{0}%'", value);
                        break;

                    case 6:
                        dt.DefaultView.RowFilter = string.Format("[Full Name] LIKE '%{0}%'", value);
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


        private void comboBoxFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSearch.Visible = comboBoxFilter.SelectedIndex != 0 ? true : false;
        }


    }
}
