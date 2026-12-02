using PersonsBussinesLayer;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UserControls
{
    public partial class PersonalDetails : UserControl
    {

        private int _PersonID = -1;
        private int _UserID = -1;

        private clsBusPerson _Person;
        private clsBusUsers _User;


        public PersonalDetails(int PersonID, int UserID)
        {
            InitializeComponent();

            _PersonID = PersonID;
            _UserID = UserID;
        }


        public PersonalDetails()
        {
            InitializeComponent();
        }


        public int PersonalID
        {
            get
            {
                return int.TryParse(lblPersonID.Text, out int id) ? id : -1;
            }
            set
            {
                lblPersonID.Text = value.ToString();
            }
        }


        public int UserID
        {
            get
            {
                return int.TryParse(lblUserID.Text, out int id) ? id : -1;
            }
            set
            {
                lblUserID.Text = value.ToString();
            }
        }


        public string NationalNo
        {
            get { return lblName.Text; }
        }


        public void LoadData(int PersonID, int UserID)
        {
            _PersonID = PersonID;
            _UserID = UserID;

            _FillData();
        }


        private void _FillData()
        {
            if (_PersonID != -1 && _UserID != -1)
            {
                _Person = clsBusPerson.Find(_PersonID);

                if (_Person != null)
                {
                    lblPersonID.Text = _PersonID.ToString();
                    lblName.Text = $"{_Person.FirstName} {_Person.SecoundName} {_Person.ThirdName} {_Person.LastName}".Trim();
                    lblNationalNo.Text = _Person.NationalNo;
                    lblPhone.Text = _Person.Phone;
                    lblEmail.Text = _Person.Email;
                    lblAddress.Text = _Person.Address;
                    lblCountry.Text = clsBusCountries.FindNameByID(_Person.NationalyCountryID)?.CountryName ?? "UnKnown";
                    lblGender.Text = (_Person.Gendor == 0) ? "Male" : "Female";
                    lblDate.Text = _Person.DateOfBirth.ToShortDateString();

                    if (!string.IsNullOrEmpty(_Person.ImagePath) && File.Exists(_Person.ImagePath))
                    {
                        using (FileStream fs = new FileStream(_Person.ImagePath, FileMode.Open, FileAccess.Read))
                        {
                            pictureBoxProfile.BackgroundImage = Image.FromStream(fs);
                            pictureBoxProfile.BackgroundImageLayout = ImageLayout.Zoom;
                        }
                    }
                    else
                    {
                        if (_Person.Gendor == 0)
                        {
                            pictureBoxProfile.BackgroundImage = Properties.Resources.man;
                            pictureBoxProfile.BackgroundImageLayout = ImageLayout.Zoom;
                        }
                        else
                        {
                            pictureBoxProfile.BackgroundImage = Properties.Resources.woman;
                            pictureBoxProfile.BackgroundImageLayout = ImageLayout.Zoom;
                        }
                    }
                }
                else
                {
                    MessageBox.Show("!لم يتم العثور على الشخص", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _User = clsBusUsers.Find(_UserID);

                if (_User != null)
                {
                    lblUserID.Text = _User.UserID.ToString();
                    lblUserName.Text = _User.UserName;
                    lblIsActive.Text = (_User.IsActive) ? "Yes" : "No";
                }
                else
                {
                    MessageBox.Show("!لم يتم العثور على المستخدم", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void PersonalDetails_Load(object sender, EventArgs e)
        {
            if (this.DesignMode) return;

            _FillData();
        }


    }
}
