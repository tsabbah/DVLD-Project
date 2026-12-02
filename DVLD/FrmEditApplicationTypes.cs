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
    public partial class FrmEditApplicationTypes : Form
    {

        int _AppID;
        clsBusApplicationTypes _App;
        public FrmEditApplicationTypes(int ID)
        {
            InitializeComponent();

            _AppID= ID;
        }

        private void FrmEditApplicationTypes_Load(object sender, EventArgs e)
        {

            _App = clsBusApplicationTypes.Find(_AppID);

            if (_App == null)
            {
                MessageBox.Show("لم يتم العثور على هذا النوع من الطلبات", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            lblID.Text = _App.ApplicationTypeID.ToString();
            txtAppTitle.Text = _App.ApplicationTypeTitle;
            txtFees.Text = _App.ApplicationFees.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (!decimal.TryParse(txtFees.Text.Trim(), out decimal fees))
            {
                MessageBox.Show("يرجى إدخال قيمة مالية صالحة للرسوم", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _App.ApplicationTypeID = Convert.ToInt32(lblID.Text);
            _App.ApplicationTypeTitle = txtAppTitle.Text;
            _App.ApplicationFees=fees;


            if (_App.Save())
            {
                MessageBox.Show("تم الحفظ بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("فشل الحفظ", "فشل", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
