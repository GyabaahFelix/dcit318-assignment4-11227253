using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace MedicalAppointmentSystem
{
    public partial class PatientListForm : Form
    {
        private readonly string connStr =
            ConfigurationManager.ConnectionStrings["MedicalDB"].ConnectionString;

        public PatientListForm()
        {
            InitializeComponent();
            this.Load += PatientListForm_Load;
        }

        private void PatientListForm_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Patients", conn))
                {
                    conn.Open();
                    DataTable dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());

                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error loading patients: " + ex.Message);
            }
        }
    }
}
