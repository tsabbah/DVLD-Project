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

namespace UserControls
{
    public partial class AddEditPerson : UserControl
    {


        private enum enMode { AddNew, Update };
        private enMode Mode = enMode.AddNew;

        private int PersonID = -1;
        private string SelectedImagePath = "";

        public string TitleText
        {
            get { return lblTitle.Text; }
            set { lblTitle.Text = value; }
        }

        public AddEditPerson()
        {
            InitializeComponent();
        }

        public AddEditPerson(int personID)
        {
            InitializeComponent();
            PersonID = personID;
        }

        public void LoadPersonInfo(int id)
        {
            PersonID = id;

            if (PersonID == -1)
            {
                Mode = enMode.AddNew;
                lblTitle.Text = "Add New Person";
                _ResetDefaultValues();
            }
            else
            {
                Mode = enMode.Update;
                lblTitle.Text = "Update Person";
                _LoadData(PersonID);
            }
        }

        private void AddNewPerson_Load(object sender, EventArgs e)
        {

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
            {
                return;
            }

            _RefrechCountries();

            if (PersonID != -1)
            {
                LoadPersonInfo(PersonID);
            }
        }

        private void _ResetDefaultValues()
        {
            txtID.Text = "[???]";
            txtFirstName.Text = "";
            txtSecondName.Text = "";
            txtThirdName.Text = "";
            txtLastName.Text = "";
            txtNational.Text = "";
            txtEmail.Text = "";
            txtPhone.Text = "";
            txtAddress.Text = "";
            radioButton1.Checked = true;
            _SetDefaultImage();
        }

        private void _LoadData(int ID)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
            {
                return;
            }

            if (PersonID == -1)
            {


            }


        }

        private void _RefrechCountries()
        {
            DataTable dt = clsBusCountries.List();

            comboBoxCountry.DisplayMember = "CountryName";
            comboBoxCountry.ValueMember = "CountryID";
            comboBoxCountry.DataSource = dt;

            comboBoxCountry.Text = "Palestine";
        }

        private void _SetDefaultImage()
        {
            if (radioButton1.Checked)
            {
                pictureBoxProfile.BackgroundImage = Properties.Resources.man;
            }
            else if (radioButton2.Checked)
            {
                pictureBoxProfile.BackgroundImage = Properties.Resources.woman;
            }
            pictureBoxProfile.BackgroundImageLayout = ImageLayout.Zoom;
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker1.MaxDate = DateTime.Now.AddYears(-18);
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked && !linkRemove.Visible)
            {
                pictureBoxProfile.BackgroundImage = Properties.Resources.man;
                pictureBoxProfile.BackgroundImageLayout = ImageLayout.Zoom;
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked && !linkRemove.Visible)
            {
                pictureBoxProfile.BackgroundImage = Properties.Resources.woman;
                pictureBoxProfile.BackgroundImageLayout = ImageLayout.Zoom;
            }
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return true;

            int atIndex = email.IndexOf('@');
            int dotIndex = email.LastIndexOf('.');

            return atIndex > 0
                && dotIndex > atIndex + 1
                && dotIndex < email.Length - 1
                && !email.Contains(" ");
        }

        private void textNational_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNational.Text))
            {
                errorProvider1.SetError(txtNational, "");
                return;
            }

            if (Mode == enMode.AddNew && clsBusPerson.IsNationalNoExit(txtNational.Text))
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

        private void panel16_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string folderPath = @"C:\DVLD_Images";

                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    string extension = Path.GetExtension(openFileDialog.FileName);
                    string personIdentifier = string.IsNullOrEmpty(txtNational.Text) ? Guid.NewGuid().ToString() : txtNational.Text;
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

                    SelectedImagePath = newFilePath;
                    linkRemove.Visible = true;
                }
            }
        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {
            if (!double.TryParse(txtPhone.Text, out _) && !string.IsNullOrEmpty(txtPhone.Text))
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

        private void linkRemove_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (pictureBoxProfile.BackgroundImage != null)
            {
                pictureBoxProfile.BackgroundImage.Dispose();
                pictureBoxProfile.BackgroundImage = null;
            }

            SelectedImagePath = "";
            linkRemove.Visible = false;
            _SetDefaultImage();
        }

        private void textBox5_Validating(object sender, CancelEventArgs e)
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
    }
}
