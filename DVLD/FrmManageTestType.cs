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
    public partial class FrmManageTestType : Form
    {


        public FrmManageTestType()
        {
            InitializeComponent();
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


        private void FrmManageTestType_Load(object sender, EventArgs e)
        {
            ReferechData();
        }


        private void ReferechData()
        {

            dataGridView1.DataSource = clsBusTestTypes.List();

            dataGridView1.Columns[1].AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill;
            dataGridView1.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;


        }


        private void button2_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int ID=(int)dataGridView1.CurrentRow.Cells[0].Value;

            FrmEditTestTypes frm = new FrmEditTestTypes(ID);
            frm.ShowDialog();
            ReferechData();
        }


    }
}
