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
    public partial class UpdateUser : UserControl
    {
        public UpdateUser()
        {
            InitializeComponent();
        }

        private void UpdateUser_Load(object sender, EventArgs e)
        {
            _LoadComboCountry();
        }


        private void _LoadComboCountry ()
        {
            comboBox1.DisplayMember = "CountryName";
            comboBox1.ValueMember = "CountryID";

            comboBox1.DataSource = clsBusCountries.List();

            comboBox1.Text = "Palestine";
        }


        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if(radioButton1.Checked && !linkRemove.Visible)
            {
                pictureBoxProfile.BackgroundImage = Properties.Resources.man;
            }
        }


        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked && !linkRemove.Visible)
            {
                pictureBoxProfile.BackgroundImage = Properties.Resources.woman;
            }
        }


        private bool isValidateEmail(string email)
        {

            int a=email.IndexOf("@");
            int b = email.IndexOf(".");

            return a > 0
                && b > a + 1
                && b < email.Length - 1
                && !email.Contains("");

        }


        private void textBox5_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(textBox5.Text) || isValidateEmail(textBox5.Text))
            {
                errorProvider1.SetError(textBox5, "");
                btnSave.Enabled = true;

            }
            else
            {
                errorProvider1.SetError(textBox5, "!الايميل غير صالح");
                btnSave.Enabled = false;

            }
        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {
            if(Double.TryParse(textBox8.Text, out double d) || string.IsNullOrEmpty(textBox8.Text))
            {
                errorProvider1.SetError(textBox8, "");
                btnSave.Enabled = true;

            }
            else
            {
                errorProvider1.SetError(textBox8, ".الرجاء ادخال رقم صحيح");
                btnSave.Enabled = false;

            }
        }

        private void textNational_TextChanged(object sender, EventArgs e)
        {

            if (clsBusPerson.IsNationalNoExit(textNational.Text))
            {
                errorProvider1.SetError(textNational, ".الرقم موجود بالفعل! اختر غيره");
                btnSave.Enabled = false;
            }
            else
            {
                errorProvider1.SetError(textNational, "");
                btnSave.Enabled = true;
            }


        }

        private void panel16_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image File| *.jpg; *.jpeg; *.png; *.bmp; *.gif";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBoxProfile.BackgroundImage = Image.FromFile(ofd.FileName);
                pictureBoxProfile.BackgroundImageLayout = ImageLayout.Zoom;
                linkRemove.Visible = true;
            }
        }


        private void linkRemove_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pictureBoxProfile.BackgroundImage = null;
            linkRemove.Visible=false;

            if (radioButton1.Checked)
            {
                pictureBoxProfile.BackgroundImage = Properties.Resources.man;
            }

            if (radioButton2.Checked)
            {
                pictureBoxProfile.BackgroundImage = Properties.Resources.woman;
            }

        }


    }
}
