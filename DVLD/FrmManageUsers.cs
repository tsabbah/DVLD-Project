using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PersonsBussinesLayer;


namespace UserControls
{
    public partial class FrmManageUsers : Form
    {
        public FrmManageUsers()
        {
            InitializeComponent();
        }

        private void FrmManageUsers_Load(object sender, EventArgs e)
        {
            ReferechDataGrid();
        }


        public void ReferechDataGrid()
        {
            dataGridView1.DataSource = clsBusUsers.List();
        }


        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            DataTable dt = (DataTable)dataGridView1.DataSource;

            if (dt != null)
            {

                if (txtSearch.Text == "")
                {
                    dt.DefaultView.RowFilter = "";
                }

                if (comboBox1.Text == "Person ID")
                {
                    dt.DefaultView.RowFilter = string.Format("Convert(PersonID,'System.String')Like '%{0}%'", txtSearch.Text.Trim());
                    return;
                }

                if (comboBox1.Text == "User ID")
                {
                    dt.DefaultView.RowFilter = string.Format("Convert(UserID,'System.String') Like '%{0}%'", txtSearch.Text.Trim());
                    return;
                }

                if (comboBox1.Text == "User Name")
                {
                    dt.DefaultView.RowFilter = string.Format(" UserName LIKE '%{0}%'", txtSearch.Text.Trim());
                    return;
                }

            }

        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex != 0 && comboBox1.Text!="IsActive")
            {
                txtSearch.Visible = true;
                comboBox2.Visible = false;
                return;
            }

            if (comboBox1.Text == "IsActive")
            {
                txtSearch.Visible = false;
                comboBox2.Visible = true;
                return;
            }

            else
            {
                txtSearch.Visible = false;
                comboBox2.Visible = false;

            }
        }


        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = (DataTable)dataGridView1.DataSource;

            if (dt == null)
            {
                MessageBox.Show("Data Not Found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            if (comboBox1.Text == "IsActive")
            {

                if (comboBox2.Text == "All" || comboBox2.Text == "")
                {
                    dt.DefaultView.RowFilter = "";
                    return;
                }

                if (comboBox2.Text == "Yes")
                {
                    dt.DefaultView.RowFilter = "IsActive = true";
                    return;
                }

                if (comboBox2.Text == "No")
                {
                    dt.DefaultView.RowFilter = "IsActive = false"; ;
                    return;
                }

            }

            else
            {
                dt.DefaultView.RowFilter = "";
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            FrmAddEditUser frm= new FrmAddEditUser();
            frm.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int PersonID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PersonID"].Value);
            int UserID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["UserID"].Value);


            Change_Password Frm= new Change_Password(PersonID, UserID);
           Frm.ShowDialog();
            ReferechDataGrid();
        }


        private void dataGridView1_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {

                    dataGridView1.CurrentCell = dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    dataGridView1.ClearSelection();
                    dataGridView1.Rows[e.RowIndex].Selected = true;

                    contextMenuStrip1.Show(Cursor.Position);
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID =(int) dataGridView1.CurrentRow.Cells["PersonID"].Value;
            int UserID = (int)dataGridView1.CurrentRow.Cells["UserID"].Value;

            FrmAddEditUser frm = new FrmAddEditUser(PersonID, UserID);
            frm.ShowDialog();
            ReferechDataGrid();
        }

        private void showToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int PersonID = (int)dataGridView1.CurrentRow.Cells["PersonID"].Value;
            int UserID = (int)dataGridView1.CurrentRow.Cells["UserID"].Value;


            FrmShowDetails frm = new FrmShowDetails(PersonID, UserID);
            frm.ShowDialog();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int UserID = (int)dataGridView1.CurrentRow.Cells["UserID"].Value;
            clsBusUsers.Delete(UserID);

            ReferechDataGrid();
        }


    }
}
