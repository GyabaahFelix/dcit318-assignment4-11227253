using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace MedicalAppointmentSystem
{
    public partial class ManageAppointmentsForm : Form
    {
        private readonly string connStr =
            ConfigurationManager.ConnectionStrings["MedicalDB"].ConnectionString;

        public ManageAppointmentsForm()
        {
            InitializeComponent();

            // ✅ Hook up event handlers
            this.Load += ManageAppointmentsForm_Load;
            btnAdd.Click += btnAdd_Click;
            btnEdit.Click += btnEdit_Click;
            btnDelete.Click += btnDelete_Click;
        }

        private void ManageAppointmentsForm_Load(object sender, EventArgs e)
        {
            LoadAppointments();
        }

        private void LoadAppointments()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string query = @"
                        SELECT a.AppointmentID,
                               p.FullName AS Patient,
                               d.FullName AS Doctor,
                               a.AppointmentDate,
                               a.Notes
                        FROM Appointments a
                        INNER JOIN Patients p ON a.PatientID = p.PatientID
                        INNER JOIN Doctors d ON a.DoctorID = d.DoctorID";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvAppointments.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error loading appointments: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var addForm = new AddAppointmentForm();
            addForm.ShowDialog();
            LoadAppointments(); // refresh grid after adding
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.CurrentRow == null)
            {
                MessageBox.Show("Please select an appointment to edit.");
                return;
            }

            int appointmentId = Convert.ToInt32(dgvAppointments.CurrentRow.Cells["AppointmentID"].Value);

            var editForm = new AddAppointmentForm(); // you could reuse AddAppointmentForm for editing
            // (extra logic can be added to load existing data into the form)

            editForm.ShowDialog();
            LoadAppointments(); // refresh grid after editing
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.CurrentRow == null)
            {
                MessageBox.Show("Please select an appointment to delete.");
                return;
            }

            int appointmentId = Convert.ToInt32(dgvAppointments.CurrentRow.Cells["AppointmentID"].Value);

            var confirm = MessageBox.Show("Are you sure you want to delete this appointment?",
                                          "Confirm Delete",
                                          MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("DELETE FROM Appointments WHERE AppointmentID = @id", conn);
                        cmd.Parameters.AddWithValue("@id", appointmentId);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("✅ Appointment deleted.");
                    LoadAppointments();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("❌ Error deleting appointment: " + ex.Message);
                }
            }
        }
    }
}
