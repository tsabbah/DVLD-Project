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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace UserControls
{
    public partial class MainUserControl : UserControl
    {


        clsBusPerson Person;


        public MainUserControl()
        {
            InitializeComponent();

            comboBox1.SelectedIndex = 1;
        }


        public string FullName
        {
            get { return lblName.Text; }
            set { lblName.Text = value; }
        }


        public string Countries
        {
            get { return lblCountry.Text; }
            set { lblCountry.Text = value; }
        }


        public string Phone
        {
            get { return lblPhone.Text; }
            set { lblPhone.Text = value; }
        }

        public string Email
        {
            get { return lblEmail.Text; }
            set { lblEmail.Text = value; }
        }

        public string DateOfBirth
        {
            get { return lblDate.Text; }
            set { lblDate.Text = value; }
        }

        public string Address
        {
            get { return lblAddress.Text; }
            set { lblAddress.Text = value; }
        }

        public string NationalNo
        {
            get { return lblNationalNo.Text; }
            set { lblNationalNo.Text = value; }
        }

        public int Gender
        {
            get
            {
                return (lblGender.Text.Trim() == "Female") ? 1 : 0;
            }
            set
            {
                lblGender.Text = (value == 0) ? "Male" : "Female";
            }
        }


        public int PersonID
        {
            get { return int.TryParse(lblPersonID.Text, out int ID) ? ID : -1 ;}
            set {lblPersonID.Text= value.ToString();}
        }


        public string ImagePath
        {
            get { return pictureBoxProfile.BackgroundImage.ToString(); }
            set {

                if (!string.IsNullOrEmpty(value) && System.IO.File.Exists(value))
                {
                    pictureBoxProfile.ImageLocation = value;
                }
                else
                {
                    pictureBoxProfile.BackgroundImage = Properties.Resources.man;
                }


                ; }

        }


        public bool FilterGroupBoxEnabled
        {
            get { return groupBoxSearch.Enabled; }
            set { groupBoxSearch.Enabled = value; }
        }


        private void btnFind_MouseClick_1(object sender, MouseEventArgs e)
        {
            btnFind.BackColor = Color.Green;
            btnFind.ForeColor = Color.White;
        }

        private void btnFind_MouseLeave_1(object sender, EventArgs e)
        {
            btnFind.BackColor = SystemColors.InactiveBorder;
            btnFind.ForeColor = Color.Green;
        }

        private void btnFind_MouseDown_1(object sender, MouseEventArgs e)
        {
            btnFind.BackColor = Color.AliceBlue;
            btnFind.ForeColor = Color.Green;
        }

        private void btnFind_MouseHover(object sender, EventArgs e)
        {
            btnFind.BackColor = Color.Green;
            btnFind.ForeColor = Color.White;
        }


        private void btnClear_MouseClick_1(object sender, MouseEventArgs e)
        {
            btnClear.BackColor = Color.Red;
            btnClear.ForeColor = Color.White;
        }

        private void btnClear_MouseDown_1(object sender, MouseEventArgs e)
        {
            btnClear.BackColor = Color.AliceBlue;
            btnClear.ForeColor = Color.Red;
        }

        private void btnClear_MouseHover(object sender, EventArgs e)
        {
            btnClear.BackColor = Color.Red;
            btnClear.ForeColor = Color.White;
        }

        private void btnClear_MouseLeave_1(object sender, EventArgs e)
        {
            btnClear.BackColor = SystemColors.InactiveBorder;
            btnClear.ForeColor = Color.Red;
        }


        public void FindByNationalNo(string No)
        {

            Person = clsBusPerson.FindByNationalNo(No);

            if (Person != null)
            {

                lblPersonID.Text = Person.ID.ToString();
                lblNationalNo.Text = Person.NationalNo;
                lblName.Text = Person.FirstName.ToString() + " " + Person.SecoundName.ToString() + " " + Person.ThirdName.ToString() + " " + Person.LastName.ToString();
                lblAddress.Text = Person.Address;
                lblEmail.Text = Person.Email;
                lblDate.Text = Person.DateOfBirth.ToString();
                lblCountry.Text = clsBusCountries.FindNameByID(Person.NationalyCountryID).CountryName;
                lblPhone.Text = Person.Phone;
                lblGender.Text = (Person.Gendor == 0) ? "Male" : "Female";

                object resourceImage = null;

                if (!string.IsNullOrEmpty(Person.ImagePath))
                {
                    string imageName = System.IO.Path.GetFileNameWithoutExtension(Person.ImagePath);

                    resourceImage = Properties.Resources.ResourceManager.GetObject(imageName);

                }

                if (resourceImage != null)
                {
                    pictureBoxProfile.BackgroundImage = (Image)resourceImage;
                    pictureBoxProfile.BackgroundImageLayout = ImageLayout.Zoom;
                }

                else
                {
                    pictureBoxProfile.BackgroundImage = (Person.Gendor == 0) ? Properties.Resources.man : Properties.Resources.woman;
                }
                pictureBoxProfile.BackgroundImageLayout = ImageLayout.Zoom;
            }
            else
            {
                MessageBox.Show("The Person of NationalNo= " + No + " Not Found !", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }


        public void FindByPersonID(int ID)
        {

            Person = clsBusPerson.Find(ID);

            if (Person != null)
            {
                lblPersonID.Text = Person.ID.ToString();
                lblNationalNo.Text = Person.NationalNo.ToString();
                lblName.Text = Person.FirstName.ToString() + " " + Person.SecoundName.ToString() + " " + Person.ThirdName.ToString() + " " + Person.LastName.ToString();
                lblAddress.Text = Person.Address;
                lblEmail.Text = Person.Email;
                lblDate.Text = Person.DateOfBirth.ToString();
                lblCountry.Text = clsBusCountries.FindNameByID(Person.NationalyCountryID).CountryName;
                lblPhone.Text = Person.Phone;
                lblGender.Text = (Person.Gendor == 0) ? "Male" : "Female";

                _LoadImage(Person.ImagePath, Person.Gendor);
            }

        }


            private void _LoadImage(string path, int gender)
        {
            if (!string.IsNullOrEmpty(path) && System.IO.File.Exists(path))
            {
                try
                {
                    using (var tempBmp = new Bitmap(path))
                    {
                        pictureBoxProfile.BackgroundImage = new Bitmap(tempBmp);
                    }
                }
                catch
                {
                    pictureBoxProfile.BackgroundImage = (gender == 0) ? Properties.Resources.man : Properties.Resources.woman;
                }
            }
            else
            {
                pictureBoxProfile.BackgroundImage = (gender == 0) ? Properties.Resources.man : Properties.Resources.woman;
            }

            pictureBoxProfile.BackgroundImageLayout = ImageLayout.Zoom;


        }


        public void Find(string No)
        {

            txtSearch.Text = No;

            if(comboBox1.SelectedIndex==0)
            {
             FindByNationalNo(No.ToString());
            }

            else if(comboBox1.SelectedIndex==1)
            {
                if (int.TryParse(No, out int personID))
                {
                    FindByPersonID(personID);
                }

                else
                {
                    MessageBox.Show("Please enter a valid numeric Person ID!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }


        }


        private void btnFind_Click(object sender, EventArgs e)
        {
            Find(txtSearch.Text);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            comboBox1.Text = "";
            txtSearch.Text = "";

            lblPersonID.Text = "";
            lblNationalNo.Text = "";
            lblName.Text = "";
            lblAddress.Text = "";
            lblEmail.Text = "";
            lblDate.Text = "";
            lblCountry.Text = "";
            lblPhone.Text = "";
            lblGender.Text = "";

            pictureBoxProfile.BackgroundImage = Properties.Resources.question;
            pictureBoxProfile.BackgroundImageLayout = ImageLayout.Zoom;

        }


        public string txtsearch
        {
            get { return (txtSearch.Text); }
        }


    }
}
