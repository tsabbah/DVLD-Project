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
    public partial class Manage_People : Form
    {

        public Manage_People()
        {
            InitializeComponent();
        }


        private void Manage_People_Load(object sender, EventArgs e)
        {

            _RefrechData();
        }


        private void _RefrechData()
        {
            dataGridView1.DataSource = clsBusPerson.List();
        }


        private void FilterByPersonID(int personID)
        {

            DataTable dtPeople = (DataTable)dataGridView1.DataSource;

            if (dtPeople == null) return;

            dtPeople.DefaultView.RowFilter = $"PersonID={personID}";
        }


        private void FilterByGendor(int Gendor)
        {

            DataTable dtPeople = (DataTable)dataGridView1.DataSource;
            if (dtPeople == null) return;
            dtPeople.DefaultView.RowFilter = $"Gendor = {Gendor}";
        }


        private void FilterTextColumn(string columnName, string searchValue)
        {
            DataTable dtPeople = (DataTable)dataGridView1.DataSource;
            if (dtPeople == null) return;

            columnName = columnName.Replace(" ", "");
            dtPeople.DefaultView.RowFilter = $"[{columnName.Trim()}] LIKE '{searchValue}%'";
        }


        private void button2_Click(object sender, EventArgs e)
        {
            DataTable dtPeople = (DataTable)dataGridView1.DataSource;

            if (comboBox1.SelectedIndex == 0 || string.IsNullOrEmpty(comboBox1.Text) || txtSearch.Text == "")
            {
                dtPeople.DefaultView.RowFilter = "";
                return;
            }


            string ComboSelection = comboBox1.Text.Trim();


            if (!string.IsNullOrEmpty(txtSearch.Text))
            {

                if (ComboSelection == "Person ID")
                {
                    if (int.TryParse(txtSearch.Text, out int personID))
                    {
                        FilterByPersonID(personID);
                    }
                    else
                    {
                        MessageBox.Show("Invalid Enter of PersonID Value");
                    }
                }


                else if (ComboSelection == "Gendor")
                {
                    if (int.TryParse(txtSearch.Text, out int Gendor))
                    {
                        FilterByGendor(Gendor);
                    }
                    else
                    {
                        MessageBox.Show("Invalid Enter of PersonID Value");
                    }
                }

                else if (ComboSelection == "First Name" || ComboSelection == "Second Name" || ComboSelection == "Third Name" || ComboSelection == "Last Name" || ComboSelection == "Natinolity" || ComboSelection == "Email" || ComboSelection == "Phone")
                {
                    FilterTextColumn(comboBox1.Text, txtSearch.Text);
                }

                else
                {
                    MessageBox.Show("Invalid search option selected!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }


            }


        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            DataTable dtPeople = (DataTable)dataGridView1.DataSource;

            if (string.IsNullOrEmpty(txtSearch.Text))
                dtPeople.DefaultView.RowFilter = "";


            if(comboBox1.Text=="Person ID")
            {
                dtPeople.DefaultView.RowFilter = string.Format("Convert(PersonID,'System.String') LIKE '%{0}%'", txtSearch.Text.Trim());
                return;
            }

            if(comboBox1.Text=="Nationality Country ID")
            {
                dtPeople.DefaultView.RowFilter = string.Format("Convert(NationalityCountryID,'System.String') LIKE '%{0}%'", txtSearch.Text.Trim());
                return;
            }


            if(comboBox1.Text=="First Name")
            {
                dtPeople.DefaultView.RowFilter=string.Format("FirstName LIKE '%{0}%'",txtSearch.Text.Trim());
                return;
            }


            if (comboBox1.Text == "Second Name")
            {
                dtPeople.DefaultView.RowFilter = string.Format("SecondName LIKE '%{0}%'", txtSearch.Text.Trim());
                return;
            }


            if (comboBox1.Text == "Third Name")
            {
                dtPeople.DefaultView.RowFilter = string.Format("ThirdName LIKE '%{0}%'", txtSearch.Text.Trim());
                return;
            }


            if (comboBox1.Text == "Last Name")
            {
                dtPeople.DefaultView.RowFilter = string.Format("LastName LIKE '%{0}%'", txtSearch.Text.Trim());
                return;
            }


            if (comboBox1.Text == "Gendor")
            {
                dtPeople.DefaultView.RowFilter = string.Format("Convert(Gendor,'System.String') LIKE '%{0}%'", txtSearch.Text.Trim());
                return;
            }


            if (comboBox1.Text == "Nationality")
            {
                dtPeople.DefaultView.RowFilter = string.Format("NationalNo LIKE '%{0}%'", txtSearch.Text.Trim());
                return;
            }


            if (comboBox1.Text == "Email")
            {
                dtPeople.DefaultView.RowFilter = string.Format("Email LIKE '%{0}%'", txtSearch.Text.Trim());
                return;
            }


            if (comboBox1.Text == "Phone")
            {
                dtPeople.DefaultView.RowFilter = string.Format("Phone LIKE '%{0}%'", txtSearch.Text.Trim());
                return;
            }


        }


        private void label6_Click(object sender, EventArgs e)
        {
            FrmAddEditPerson frm = new FrmAddEditPerson(-1);
            frm.ShowDialog();
            _RefrechData();
        }

        private void eToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int ID = (int)dataGridView1.CurrentRow.Cells["PersonID"].Value;

                FrmAddEditPerson frm = new FrmAddEditPerson(ID);
                frm.ShowDialog();
                _RefrechData();
            }

        }


        private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {

            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                if (e.Button == MouseButtons.Right)
                {
                    dataGridView1.ClearSelection();
                    dataGridView1.Rows[e.RowIndex].Selected= true;

                    dataGridView1.CurrentCell= dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex];

                    contextMenuStrip1.Show(Cursor.Position);


                }

            }

        }


        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int ID = (int)dataGridView1.CurrentRow.Cells["PersonID"].Value;
            if (ID != null)
            {
                clsBusPerson.Delete(ID);
                _RefrechData();
            }
        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex!=0)
            {
                txtSearch.Visible = true;
            }
            else
            {
                txtSearch.Visible=false;
            }
        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }


    }
}
