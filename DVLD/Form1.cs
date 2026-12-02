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
    public partial class Form1 : Form
    {

        int _PersonID = -1;
        int _UserID = -1;


        public Form1()
        {
            InitializeComponent();
        }


        public Form1(int PersonID,int UserID)
        {
            InitializeComponent();

            _PersonID=PersonID;
            _UserID=UserID;

        }


        private void button4_Click(object sender, EventArgs e)
        {
            if (panelMenue.Visible == false)
            {
                panelMenue.Visible = true;
            }
            else
            {
                panelMenue.Visible = false;
            }
        }


        private void Form1_Load_1(object sender, EventArgs e)
        {

            label11.Text = DateTime.Now.ToString("yyyy-MM-dd");

            label12.Text = DateTime.Now.ToString("HH:mm:ss:tt");

            panelMenue.Visible = false;
        }


        private void panel7_MouseEnter_1(object sender, EventArgs e)
        {
            panel7.BackColor = SystemColors.Menu;
            label2.ForeColor = Color.Black;
        }

        private void panel7_MouseLeave_1(object sender, EventArgs e)
        {
            panel7.BackColor = Color.SlateGray;
            label2.ForeColor = Color.White;
        }

        private void panel8_MouseEnter_1(object sender, EventArgs e)
        {
            panel8.BackColor = SystemColors.Menu;
            label4.ForeColor = Color.Black;
        }

        private void panel8_MouseLeave_1(object sender, EventArgs e)
        {
            panel8.BackColor = Color.SlateGray;
            label4.ForeColor = Color.White;
        }

        private void panel9_MouseEnter_1(object sender, EventArgs e)
        {
            panel9.BackColor = SystemColors.Menu;
            label5.ForeColor = Color.Black;
        }

        private void panel9_MouseLeave_1(object sender, EventArgs e)
        {
            panel9.BackColor = Color.SlateGray;
            label5.ForeColor = Color.White;
        }


        private void panel10_MouseEnter(object sender, EventArgs e)
        {
            panel10.BackColor = SystemColors.Menu;
            label6.ForeColor = Color.Black;
        }

        private void panel10_MouseLeave(object sender, EventArgs e)
        {
            panel10.BackColor = Color.SlateGray;
            label6.ForeColor = Color.White;
        }

        private void panel11_MouseEnter_1(object sender, EventArgs e)
        {
            panel11.BackColor = SystemColors.Menu;
            label8.ForeColor = Color.Black;
        }

        private void panel11_MouseLeave_1(object sender, EventArgs e)
        {
            panel11.BackColor = Color.SlateGray;
            label8.ForeColor = Color.White;
        }

        private void panel6_MouseEnter(object sender, EventArgs e)
        {
            panel6.BackColor = SystemColors.Menu;
            label9.ForeColor = Color.Black;
        }

        private void panel6_MouseLeave_1(object sender, EventArgs e)
        {
            panel6.BackColor = Color.SlateGray;
            label9.ForeColor = Color.White;
        }

        private void panel8_MouseClick(object sender, MouseEventArgs e)
        {
            Manage_People frm=new Manage_People();
            frm.ShowDialog();
        }

        private void panel25_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }


        private void panel24_MouseEnter_1(object sender, EventArgs e)
        {
            panel24.BackColor = SystemColors.Menu;
            label13.ForeColor = Color.Black;
        }

        private void panel24_MouseLeave_1(object sender, EventArgs e)
        {
            panel24.BackColor = Color.SlateGray;
            label13.ForeColor = Color.White;
        }

        private void panel26_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            FrmManageUsers frm=new FrmManageUsers();
            frm.ShowDialog();
        }

        private void panel24_Click(object sender, EventArgs e)
        {
            this.Close();
            FrmLogin frm=new FrmLogin();
            frm.Show();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            contextMenuStrip1.Show(label8, 0, label8.Height);
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmShowDetails frm=new FrmShowDetails(_PersonID,_UserID);
            frm.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Change_Password frm=new Change_Password(_PersonID, _UserID);
            frm.ShowDialog();
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            FrmLogin frm=new FrmLogin();
            frm.Show();
        }

        private void panel7_Click(object sender, EventArgs e)
        {
            contextMenuStrip2.Show(Cursor.Position);
        }

        private void manageApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmManageApplicationTypes frm=new FrmManageApplicationTypes();
            frm.ShowDialog();
        }

        private void manageTestTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmManageTestType frm=new FrmManageTestType();
            frm.ShowDialog();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            contextMenuStrip2.Show(label2, 0, label2.Height);
        }

        private void localLicenseToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmNewLocalLicense frm=new FrmNewLocalLicense();
            frm.ShowDialog();

        }


        private void qToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmManageApplications frm = new FrmManageApplications();
            frm.ShowDialog();
        }

        private void qToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmManageInternationalApplications frm=new FrmManageInternationalApplications();
            frm.ShowDialog();
        }

        private void internationalLicenseToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmInternationalLicenseApplications frm=new FrmInternationalLicenseApplications();
            frm.ShowDialog();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            FrmManageDrivers frm=new FrmManageDrivers();
            frm.ShowDialog();
        }

        private void renewDrivingLicenseToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmRenewLicenseApp frm=new FrmRenewLicenseApp();
            frm.ShowDialog();
        }

        private void replacementForLostOrDamagedLicenseToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmReplacmentLicense frm=new FrmReplacmentLicense();
            frm.ShowDialog();
        }

        private void detainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmDeatinReleaseLicense frm=new FrmDeatinReleaseLicense(-1,0);
            frm.ShowDialog();
        }

        private void releaseDetinedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmDeatinReleaseLicense frm = new FrmDeatinReleaseLicense(0, -1);
            frm.ShowDialog();
        }

        private void manageDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmManageDetainsLicense frm = new FrmManageDetainsLicense();
            frm.ShowDialog();
        }


        private int seconds = DateTime.Now.Second;
        private int minutes = DateTime.Now.Minute;
        private int hours = DateTime.Now.Hour;

        private void timer1_Tick(object sender, EventArgs e)
        {
            seconds++;

            if (seconds == 60)
            {
                seconds = 0;
                minutes++;
            }

            if (minutes == 60)
            {
                minutes = 0;
                hours++;
            }

            label12.Text = string.Format("{0:D2}:{1:D2}:{2:D2}", hours, minutes, seconds);
        }

        private void manageTestTypeToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FrmManageTestType frm = new FrmManageTestType();
            frm.ShowDialog();
        }

        private void manageApplicationTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmManageApplicationTypes frm = new FrmManageApplicationTypes();
            frm.ShowDialog();
        }

        private void retakeTestToolStripMenuItem1_Click(object sender, EventArgs e)
        {
           FrmTakeTest frm = new FrmTakeTest();
            frm.ShowDialog();
        }

        private void releaseDetainedDrivingLicenseToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmDeatinReleaseLicense frm = new FrmDeatinReleaseLicense();
            frm.ShowDialog();
        }


    }
}
