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
    public partial class FrmShowDetails : Form
    {


        private int _PersonID = -1;
        private int _UserID = -1;

        public FrmShowDetails()
        {
            InitializeComponent();
        }

        public FrmShowDetails(int PersonID, int UserID)
        {

            InitializeComponent();

            _PersonID = PersonID;
            _UserID=UserID;

        }


        private void FrmShowDetails_Load(object sender, EventArgs e)
        {

            personalDetails1.LoadData(_PersonID, _UserID);


        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
