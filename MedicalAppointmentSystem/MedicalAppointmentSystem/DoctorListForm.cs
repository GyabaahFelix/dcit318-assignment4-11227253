using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace MedicalAppointmentSystem
{
    public partial class DoctorListForm : Form
    {
        private readonly string connStr =
            ConfigurationManager.ConnectionStrings["MedicalDB"].ConnectionString;

        public DoctorListForm()
        {
            InitializeComponent();
            this.Load += DoctorListForm_Load; // attach load event
        }

        private void DoctorListForm_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Doctors", conn))
                {
                    conn.Open();
                    DataTable dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());

                    dataGridView1.DataSource = dt; // show doctors in grid
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error loading doctors: " + ex.Message);
            }
        }
    }
}
