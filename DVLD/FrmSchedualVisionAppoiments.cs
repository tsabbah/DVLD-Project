using PersonsBussinesLayer;
using System;
using System.Data;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace UserControls
{
    public partial class FrmSchedualVisionAppoiments : Form
    {

        enum enMode { AddNew,Update};
        enMode Mode=enMode.AddNew;


       private int _TestType = -1;

        int _AppoID = -1;
        int _LDLAppID = -1;


        clsBusTestAppointments _Appointments;

        public FrmSchedualVisionAppoiments()
        {
            InitializeComponent();
        }


        public FrmSchedualVisionAppoiments(int LDLAppID , int AppoID,int TestType)
        {
            InitializeComponent();

            _AppoID = AppoID;
            _LDLAppID = LDLAppID;
            _TestType = TestType;


            if (_AppoID == -1)
            {
                Mode = enMode.AddNew;
            }
            else
            {
                Mode = enMode.Update;
            }

        }


        private void FrmSchedualVisionAppoiments_Load(object sender, EventArgs e)
        {

            schedual_Test1.LoadData(_LDLAppID, _TestType);

            if (clsBusTestAppointments.IsActiveVisionTestAndFail(_LDLAppID, _TestType))
            {
                groupBox1.Enabled = true;
                label16.Text = "5";
                label20.Text = Convert.ToInt32(schedual_Test1.Fees) + Convert.ToInt32(label16.Text).ToString();
            }


            if (Mode == enMode.AddNew)
            {
                _Appointments=new clsBusTestAppointments();
                return;
            }

            _Appointments = clsBusTestAppointments.Find(_AppoID);

            if (_Appointments == null)
            {
                MessageBox.Show("لم يتم العثور على بيانات الموعد!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            if (_Appointments.IsLocked)
            {
                schedual_Test1.EnabledlDatePicker = false;
                button1.Enabled = false;
                groupBox1.Enabled=false;
                MessageBox.Show("الاختبار انتهى","فشل",MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


        }


        private void button1_Click(object sender, EventArgs e)
        {

            _Appointments.TestTypeID = _TestType;
            _Appointments.LocalDrivingLicenseApplicationID = _LDLAppID;
            _Appointments.AppointmentDate = schedual_Test1.DateTimePicker;
            decimal totalFees = schedual_Test1.Fees;
            if (groupBox1.Enabled)
            {
                totalFees += 5;
            }

            _Appointments.PaidFees = totalFees;

            _Appointments.CreatedByUserID=clsGlobalUser.UserID;
            _Appointments.IsLocked = false;

            if (_Appointments.Save())
            {

                Mode = enMode.Update;
                _AppoID = _Appointments.TestAppointmentID;
                if (groupBox1.Enabled)
                {
                    label14.Text = _Appointments.TestAppointmentID.ToString();
                }
                MessageBox.Show("تم الحفظ بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                schedual_Test1.DateTimePicker = _Appointments.AppointmentDate;

            }

            else
            {
                MessageBox.Show("فشل الحفظ", "فشل", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void schedual_Test1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
