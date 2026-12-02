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
    public partial class FrmManageDrivers : Form
    {

        public FrmManageDrivers()
        {
            InitializeComponent();
        }


        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmManageDrivers_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource=clsBusDrivers.GetAllDrivers();
            dataGridView1.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;

        }

        private void comboBoxFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(comboBoxFilter.SelectedIndex != 0)
            {
                txtSearch.Visible = true;
            }
            else
            {
                txtSearch.Visible=false;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            DataTable dt = (DataTable)dataGridView1.DataSource;

            if(comboBoxFilter.SelectedIndex == 0 || string.IsNullOrEmpty(txtSearch.Text))
            {
                dt.DefaultView.RowFilter = "";
            }

            else if(comboBoxFilter.SelectedIndex == 1)
            {
                dt.DefaultView.RowFilter = string.Format("Convert(DriverID,'System.String') LIKE '%{0}%'", txtSearch.Text);
            }


            else if (comboBoxFilter.SelectedIndex == 2)
            {
                dt.DefaultView.RowFilter = string.Format("Convert(PersonID,'System.String') LIKE '%{0}%'", txtSearch.Text);
            }


        }


    }
}
