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
    public partial class FrmManageInternationalApplications : Form
    {
        public FrmManageInternationalApplications()
        {
            InitializeComponent();
        }

        private void FrmManageInternationalApplications_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource=clsBusInternationalLicense.GetAllInternationalLicenses();
            dataGridView1.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void comboBoxFilter_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

            DataTable dt = (DataTable)dataGridView1.DataSource;

            string SelectedColumn = comboBoxFilter.Text;
            string FilterValue = textBox1.Text.Trim();

            if (SelectedColumn == "None" || string.IsNullOrEmpty(FilterValue))
            {
                dt.DefaultView.RowFilter = "";
                return;
            }


            switch(comboBoxFilter.SelectedIndex)
            {

                case 1:
                    dt.DefaultView.RowFilter = string.Format("Convert(InternationalLicenseID,'System.String') Like '%{0}%'", FilterValue);
                    break;


                case 2:
                    dt.DefaultView.RowFilter = string.Format("Convert(ApplicationID,'System.String') Like '%{0}%'", FilterValue);
                    break;


                case 3:
                    dt.DefaultView.RowFilter = string.Format("Convert(DriverID,'System.String') Like '%{0}%'", FilterValue);
                    break;


                case 4:
                    dt.DefaultView.RowFilter = string.Format("Convert(IssueDate,'System.String') Like '%{0}%'", FilterValue);
                    break;


                case 5:
                    dt.DefaultView.RowFilter = string.Format("Convert(ExpirationDate,'System.String') Like '%{0}%'", FilterValue);
                    break;


            }


        }


        private void button1_Click(object sender, EventArgs e)
        {
            FrmInternationalLicenseApplications frm=new FrmInternationalLicenseApplications();
            frm.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int DriverID =(int) dataGridView1.CurrentRow.Cells[2].Value;
            int PersonID=clsBusDrivers.GetPersonIDByDriverID(DriverID);
            int UserID = clsGlobalUser.UserID;

            FrmShowDetails frm=new FrmShowDetails(PersonID, UserID);
            frm.ShowDialog();

        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int InternationalID = (int)dataGridView1.CurrentRow.Cells[0].Value;

           int LicenseID=clsBusInternationalLicense.GetLocalLicenseIDByInternationalLicenseID(InternationalID);

            FrmShowDriverLicense frm = new FrmShowDriverLicense(LicenseID);
            frm.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int DriverID = (int)dataGridView1.CurrentRow.Cells[2].Value;

            string NationalNo = clsBusInternationalLicense.GetNationalNoByDriverID(DriverID);


            FrmShowPersonLicenseHistory frm =new FrmShowPersonLicenseHistory(NationalNo);
            frm.ShowDialog();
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


    }
}
