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
    public partial class FrmTakeTest : Form
    {

        int _AppointmentID = -1;
        int _LDLAppID = -1;

        int _TestType = -1;

        clsBusTestAppointments _Appointment;
        clsBusLocalDrivLicenseApp _LDLApp;

        clsBusTests _Test;


        public FrmTakeTest()
        {
            InitializeComponent();
        }


        public FrmTakeTest(int LDLApp,int AppointmentID,int TestType)
        {
            InitializeComponent();

            _AppointmentID = AppointmentID;
            _LDLAppID = LDLApp;
            _TestType = TestType;
        }


        private void FrmTakeTest_Load(object sender, EventArgs e)
        {

            schedual_Test1.LoadData(_LDLAppID, _TestType);

            schedual_Test1.VisabelPanel = true;

            _Appointment = clsBusTestAppointments.Find(_AppointmentID);
            _LDLApp=clsBusLocalDrivLicenseApp.Find(_LDLAppID);

            _Test = new clsBusTests();

        }


        private void button1_Click(object sender, EventArgs e)
        {

            if (!radioButton1.Checked && !radioButton2.Checked)
            {
                MessageBox.Show("يرجى تحديد نتيجة الاختبار (ناجح / راسب) أولاً!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_Appointment == null)
            {
                MessageBox.Show("خطأ: لم يتم العثور على موعد الاختبار!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _Appointment.IsLocked = true;

            _Test.TestAppointmentID = _AppointmentID;
            _Test.TestResult = radioButton1.Checked;
            _Test.Notes = richTextBox1.Text.Trim();
            _Test.CreatedByUserID = clsGlobalUser.UserID;

            if (_Appointment.Save())
            {
                if (_Test.Save())
                {
                    MessageBox.Show("تم حفظ نتيجة الاختبار بنجاح", "حفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    button1.Enabled = false;
                }
                else
                {
                    MessageBox.Show("فشل في حفظ نتيجة الاختبار!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("فشل في تحديث حالة الموعد!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }


        private void button2_Click(object sender, EventArgs e)
        {

            this.Close();
        }


    }
}
