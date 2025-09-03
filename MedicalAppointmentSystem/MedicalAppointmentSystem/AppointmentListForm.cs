using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace MedicalAppointmentSystem
{
    public partial class AppointmentListForm : Form
    {
        private readonly string connStr =
            ConfigurationManager.ConnectionStrings["MedicalDB"].ConnectionString;

        public AppointmentListForm()
        {
            InitializeComponent();
            this.Load += AppointmentListForm_Load;
        }

        private void AppointmentListForm_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string query = @"
                        SELECT a.AppointmentID,
                               p.FullName AS PatientName,
                               d.FullName AS DoctorName,
                               a.AppointmentDate,
                               a.Notes
                        FROM Appointments a
                        LEFT JOIN Patients p ON a.PatientID = p.PatientID
                        LEFT JOIN Doctors d ON a.DoctorID = d.DoctorID";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error loading appointments: " + ex.Message);
            }
        }
    }
}
