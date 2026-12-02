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
    public partial class FrmEditTestTypes : Form
    {

        int _TestTypeID = -1;
        clsBusTestTypes _TestType;


        public FrmEditTestTypes()
        {
            InitializeComponent();
        }


        public FrmEditTestTypes(int TestTypeID)
        {
            InitializeComponent();

            _TestTypeID = TestTypeID;

        }


        private void button1_Click(object sender, EventArgs e)
        {

            _TestType.TestID=Convert.ToInt32(lblID.Text);
            _TestType.TestTitle = txtTestTypeTitle.Text;
            _TestType.TestDescription=txtDescription.Text;
            _TestType.Fees = Decimal.TryParse(txtFees.Text, out decimal fees) ? fees : -1;

            if (_TestType.Save())
            {
                MessageBox.Show("تم الحفظ بنجاح","نجح",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }

        }

        private void FrmEditTestTypes_Load(object sender, EventArgs e)
        {

            _TestType=clsBusTestTypes.Find(_TestTypeID);

            if( _TestType != null )
            {

                lblID.Text=_TestType.TestID.ToString();
                txtTestTypeTitle.Text = _TestType.TestTitle;
                txtDescription.Text = _TestType.TestDescription;
                txtFees.Text=_TestType.Fees.ToString();

            }

            else
            {
                MessageBox.Show("لم يتم العثور على بيانات","خطأ",MessageBoxButtons.OK,MessageBoxIcon.Error);
               this.Close();
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
