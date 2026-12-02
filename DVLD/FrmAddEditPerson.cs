using PersonsBussinesLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static PersonsBussinesLayer.clsBusPerson;

namespace UserControls
{
    public partial class FrmAddEditPerson : Form
    {


       private int _PersonID = -1;
        clsBusPerson _Person;

        enum enMode { AddNew, Update };
        enMode _Mode = enMode.AddNew;


        public FrmAddEditPerson(int ID)
        {
            InitializeComponent();
            _PersonID = ID;

            if(_PersonID == -1)
            {
                _Mode=enMode.AddNew;
            }
            else
            {
                _Mode= enMode.Update;
            }

        }


        public delegate void DataBackEventHandler(object sender, int PersonID);
        public event DataBackEventHandler DataBack;


        private void FrmAddEditPerson_Load_1(object sender, EventArgs e)
        {
            _LoadDataCountries();


            _LoadData();

        }


        private void _LoadData()
        {

            if( _Mode==enMode.AddNew)
            {
                _Person=new clsBusPerson();
                return;
            }


            _Person = clsBusPerson.Find(_PersonID);

            if( _Person==null )
            {
                MessageBox.Show("The Person ID : "+_PersonID + "Not Found","Not Found",MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            lblTitle.Text = "Edit Person";
            panelTitle.BackgroundImage = Properties.Resources.transaction;


            txtID.Text=_Person.ID.ToString();
            txtNational.Text = _Person.NationalNo;
            txtFirstName.Text = _Person.FirstName;
            txtSecondName.Text = _Person.SecoundName;
            txtThirdName.Text = _Person.ThirdName;
            txtLastName.Text = _Person.LastName;
            txtEmail.Text = _Person.Email;
            txtPhone.Text = _Person.Phone;
            txtAddress.Text = _Person.Address;
            dateTimePicker1.Value = _Person.DateOfBirth;
            comboBoxCountry.SelectedValue = _Person.NationalyCountryID;

            if (_Person.Gendor == 0)
            {
                radioButton1.Checked = true;
            }

            else
            {
                radioButton2.Checked = true;
            }


            if (!string.IsNullOrEmpty(_Person.ImagePath) && File.Exists(_Person.ImagePath))
            {
                pictureBoxProfile.BackgroundImage = Image.FromFile(_Person.ImagePath);
                pictureBoxProfile.BackgroundImageLayout = ImageLayout.Zoom;
            }

        }


        private bool isValidateData()
        {

            if (string.IsNullOrWhiteSpace(txtNational.Text))
                return false;

            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
                return false;

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
                return false;

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
                return false;

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
                return false;

            if (string.IsNullOrWhiteSpace(txtAddress.Text))
                return false;

            if (comboBoxCountry.SelectedValue == null)
                return false;

            if (!radioButton1.Checked && !radioButton2.Checked)
                return false;

            return true;
        }


        private void panel18_Click(object sender, EventArgs e)
        {
            if (isValidateData())
            {

                if (_Mode == enMode.Update)
                {
                    _Person.ID = _PersonID;

                }

                _Person.FirstName = txtFirstName.Text.Trim();
                _Person.SecoundName = txtSecondName.Text.Trim();
                _Person.ThirdName = txtThirdName.Text.Trim();
                _Person.LastName = txtLastName.Text.Trim();
                _Person.Email = txtEmail.Text.Trim();
                _Person.Phone = txtPhone.Text.Trim();
                _Person.Address = txtAddress.Text.Trim();
                _Person.NationalNo = txtNational.Text.Trim();

                _Person.NationalyCountryID = (int)comboBoxCountry.SelectedValue;

                if (radioButton1.Checked)
                {

                    _Person.Gendor = 0;

                }
                else
                {
                    _Person.Gendor = 1;
                }


                _Person.ImagePath = pictureBoxProfile.Tag?.ToString() ?? "";


                if (_Person.Save())
                {
                    _Mode = enMode.Update;
                    _PersonID = _Person.ID;

                    DataBack?.Invoke(this, _PersonID);

                    MessageBox.Show("Data Added Sucssesfully!", "Seceesfully", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    lblTitle.Text = "Ubdate Person";
                    panelTitle.BackgroundImage = Properties.Resources.transaction;
                    txtID.Text = _Person.ID.ToString();

                }


                else
                {
                    MessageBox.Show("Data Not Added!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }

            else
            {
                MessageBox.Show("Enater All Data!","Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }


        private void _LoadDataCountries()
        {
            DataTable dt = clsBusCountries.List();

            comboBoxCountry.DisplayMember = "CountryName";
            comboBoxCountry.ValueMember = "CountryID";

            comboBoxCountry.DataSource = dt;

            comboBoxCountry.Text = "Palestine";
        }


        private bool IsValidEmail(string email)
        {
            int atIndex = email.IndexOf('@');
            int dotIndex = email.LastIndexOf('.');

            return atIndex > 0
                && dotIndex > atIndex + 1
                && dotIndex < email.Length - 1
                && !email.Contains(" ");
        }


        private void txtNational_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNational.Text))
            {
                errorProvider1.SetError(txtNational, "");
                return;
            }


            if (_Mode == enMode.Update && txtNational.Text == _Person.NationalNo)
            {
                errorProvider1.SetError(txtNational, "");
                return;
            }


            if (clsBusPerson.IsNationalNoExit(txtNational.Text))
            {
                errorProvider1.SetError(txtNational, "The National Is already there! Choose another.");
                btnSave.Enabled = false;
            }

            else
            {
                errorProvider1.SetError(txtNational, "");
                btnSave.Enabled = true;
            }
        }


        private void radioButton1_CheckedChanged_1(object sender, EventArgs e)
        {
            if (radioButton1.Checked && !linkRemove.Visible && pictureBoxProfile.Tag != null)
            {
                pictureBoxProfile.BackgroundImage = Properties.Resources.man;
                pictureBoxProfile.BackgroundImageLayout = ImageLayout.Zoom;
            }
        }


        private void radioButton2_CheckedChanged_1(object sender, EventArgs e)
        {
            if (radioButton2.Checked && !linkRemove.Visible && pictureBoxProfile.Tag != null)
            {
                pictureBoxProfile.BackgroundImage = Properties.Resources.woman;
                pictureBoxProfile.BackgroundImageLayout = ImageLayout.Zoom;
            }
        }


        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            if (IsValidEmail(txtEmail.Text) || string.IsNullOrEmpty(txtEmail.Text))
            {
                errorProvider1.SetError(txtEmail, "");
                btnSave.Enabled = true;
            }
            else
            {
                errorProvider1.SetError(txtEmail, "صيغة الايميل خاطئة");
                btnSave.Enabled = false;
            }
        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {

            if (!double.TryParse(txtPhone.Text, out double Result) && !string.IsNullOrEmpty(txtPhone.Text))
            {
                errorProvider1.SetError(txtPhone, "الرقم المدخل غير صحيح");
                btnSave.Enabled = false;
            }
            else
            {
                errorProvider1.SetError(txtPhone, "");
                btnSave.Enabled = true;
            }

        }


        private void linkLabel1_Click(object sender, EventArgs e)
        {

            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string folderPath = @"C:\DVLD_Images";

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string extension = Path.GetExtension(openFileDialog.FileName);
                string personIdentifier = string.IsNullOrEmpty(txtNational.Text) ? "Temp" : txtNational.Text;
                string newFilePath = Path.Combine(folderPath, $"{personIdentifier}{extension}");

                if (pictureBoxProfile.BackgroundImage != null)
                {
                    pictureBoxProfile.BackgroundImage.Dispose();
                    pictureBoxProfile.BackgroundImage = null;
                }

                File.Copy(openFileDialog.FileName, newFilePath, true);

                using (MemoryStream ms = new MemoryStream(File.ReadAllBytes(newFilePath)))
                {
                    pictureBoxProfile.BackgroundImage = Image.FromStream(ms);
                    pictureBoxProfile.BackgroundImageLayout = ImageLayout.Zoom;
                }
                pictureBoxProfile.Tag = newFilePath;
                linkRemove.Visible = true;
            }
            else
            {
                linkRemove.Visible = false;
            }


        }

        private void linkRemove_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {


            pictureBoxProfile.BackgroundImage = null;
            linkRemove.Visible = false;

            if (radioButton1.Checked)
            {
                pictureBoxProfile.BackgroundImage = Properties.Resources.man;
                pictureBoxProfile.BackgroundImageLayout = ImageLayout.Zoom;

            }
            else if (radioButton2.Checked)
            {
                pictureBoxProfile.BackgroundImage = Properties.Resources.woman;
                pictureBoxProfile.BackgroundImageLayout = ImageLayout.Zoom;

            }


        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker1.MaxDate = DateTime.Now.AddYears(-18);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }


    }
}
