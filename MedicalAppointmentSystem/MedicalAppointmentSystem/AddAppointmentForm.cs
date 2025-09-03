using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace MedicalAppointmentSystem
{
    public partial class AddAppointmentForm : Form
    {
        private readonly string connStr =
            ConfigurationManager.ConnectionStrings["MedicalDB"].ConnectionString;

        public AddAppointmentForm()
        {
            InitializeComponent();

            // Event handlers
            this.Load += AddAppointmentForm_Load;
            btnSave.Click += btnSave_Click;
        }

        // 🔹 Load Patients + Doctors into dropdowns when form opens
        private void AddAppointmentForm_Load(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Load Patients
                SqlDataAdapter daPatients = new SqlDataAdapter(
                    "SELECT PatientID, FullName FROM Patients", conn);
                DataTable dtPatients = new DataTable();
                daPatients.Fill(dtPatients);

                cmbPatients.DataSource = dtPatients;
                cmbPatients.DisplayMember = "FullName";   // shows name
                cmbPatients.ValueMember = "PatientID";    // keeps ID

                // Load Doctors
                SqlDataAdapter daDoctors = new SqlDataAdapter(
                    "SELECT DoctorID, FullName FROM Doctors", conn);
                DataTable dtDoctors = new DataTable();
                daDoctors.Fill(dtDoctors);

                cmbDoctors.DataSource = dtDoctors;
                cmbDoctors.DisplayMember = "FullName";
                cmbDoctors.ValueMember = "DoctorID";
            }

            // 🔹 If this form is opened in EDIT mode
            if (this.Tag != null)
            {
                int appointmentId = (int)this.Tag;

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "SELECT PatientID, DoctorID, AppointmentDate, Notes " +
                        "FROM Appointments WHERE AppointmentID=@id", conn);
                    cmd.Parameters.AddWithValue("@id", appointmentId);

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        cmbPatients.SelectedValue = reader["PatientID"];
                        cmbDoctors.SelectedValue = reader["DoctorID"];
                        dtpDate.Value = Convert.ToDateTime(reader["AppointmentDate"]);
                        txtNotes.Text = reader["Notes"].ToString();
                    }
                }
            }
        }

        // 🔹 Save button = insert OR update
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    SqlCommand cmd;

                    if (this.Tag == null) // Add new
                    {
                        cmd = new SqlCommand(@"
                            INSERT INTO Appointments (DoctorID, PatientID, AppointmentDate, Notes)
                            VALUES (@DoctorID, @PatientID, @Date, @Notes)", conn);
                    }
                    else // Update existing
                    {
                        cmd = new SqlCommand(@"
                            UPDATE Appointments 
                            SET DoctorID=@DoctorID, PatientID=@PatientID, AppointmentDate=@Date, Notes=@Notes
                            WHERE AppointmentID=@id", conn);

                        cmd.Parameters.AddWithValue("@id", (int)this.Tag);
                    }

                    cmd.Parameters.AddWithValue("@DoctorID", cmbDoctors.SelectedValue);
                    cmd.Parameters.AddWithValue("@PatientID", cmbPatients.SelectedValue);
                    cmd.Parameters.AddWithValue("@Date", dtpDate.Value);
                    cmd.Parameters.AddWithValue("@Notes", txtNotes.Text);

                    cmd.ExecuteNonQuery();

                    string action = this.Tag == null ? "added" : "updated";
                    MessageBox.Show($"✅ Appointment {action} successfully!");

                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error: " + ex.Message);
            }
        }
    }
}
