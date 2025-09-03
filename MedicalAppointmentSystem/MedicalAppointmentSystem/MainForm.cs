using System;
using System.Windows.Forms;

namespace MedicalAppointmentSystem
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            // ✅ Wire up events
            btnDoctors.Click += btnDoctors_Click;
            btnPatients.Click += btnPatients_Click;
            btnAppointments.Click += btnAppointments_Click;
            btnAddAppointment.Click += btnAddAppointment_Click;  // 👈 NEW
        }

        private void btnDoctors_Click(object sender, EventArgs e)
        {
            var f = new DoctorListForm();
            f.ShowDialog(this);
        }

        private void btnPatients_Click(object sender, EventArgs e)
        {
            var patientsForm = new PatientListForm();
            patientsForm.ShowDialog(this);
        }

        private void btnAppointments_Click(object sender, EventArgs e)
        {
            var appointmentsForm = new AppointmentListForm();
            appointmentsForm.ShowDialog(this);
        }

        // ✅ NEW: Open Add Appointment form
        private void btnAddAppointment_Click(object sender, EventArgs e)
        {
            var addForm = new AddAppointmentForm();
            addForm.ShowDialog(this);
        }
    }
}
