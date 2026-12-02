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
    public partial class FrmShowPersonLicenseHistory : Form
    {


        int _LDLAppID;
        clsBusLocalDrivLicenseApp _LDLApp;

        string _NationalNo;


        public FrmShowPersonLicenseHistory()
        {
            InitializeComponent();
        }


        public FrmShowPersonLicenseHistory(string NationalNo)
        {
            InitializeComponent();

            _NationalNo=NationalNo;

        }


        private void FrmShowPersonLicenseHistory_Load(object sender, EventArgs e)
        {
            int PersonID = clsBusPerson.GetPersonIDByNationalNo(_NationalNo);

            if (PersonID == -1)
            {
                MessageBox.Show("لم يتم العثور على بيانات الطلب!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            personalDetails1.LoadData(PersonID, clsGlobalUser.UserID);

            dataGridView1.DataSource = clsBusLicenses.GetDriverLicensesByPersonID(PersonID);
            dataGridView2.DataSource = clsBusInternationalLicense.GetDriverInternationalLicensesByPersonID(PersonID);

            dataGridView1.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID=(int)dataGridView1.CurrentRow.Cells[0].Value;
            FrmShowDriverLicense frm = new FrmShowDriverLicense(LicenseID);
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

                    if (tabControl1.SelectedTab == tabPage1)
                    {
                        contextMenuStrip1.Show(Cursor.Position);

                    }


                }
            }
        }


        private void showInternationalInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int DriverID = (int)dataGridView2.CurrentRow.Cells[2].Value;
            int PersonID = clsBusDrivers.GetPersonIDByDriverID(DriverID);

            int NationalNo = (int)dataGridView2.CurrentRow.Cells[0].Value;
            FrmShowInternatioalLicenseInfo frm = new FrmShowInternatioalLicenseInfo(PersonID, NationalNo);
            frm.ShowDialog();
        }


        private void dataGridView2_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {

            if (e.Button == MouseButtons.Right)
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {

                    dataGridView2.ClearSelection();
                    dataGridView2.CurrentCell = dataGridView2.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    dataGridView2.CurrentRow.Selected = true;

                    if (tabControl1.SelectedTab == tabPage2)
                    {
                        contextMenuStrip2.Show(Cursor.Position);
                    }

                }
            }

        }


    }
}
