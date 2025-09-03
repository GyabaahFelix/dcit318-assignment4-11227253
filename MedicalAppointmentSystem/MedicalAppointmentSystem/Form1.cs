using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace MedicalAppointmentSystem
{
    public partial class Form1 : Form
    {
        // ✅ Connection string from App.config
        private readonly string connStr = ConfigurationManager.ConnectionStrings["MedicalDB"].ConnectionString;

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;  // Attach Load event
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    MessageBox.Show("✅ Connection to MedicalDB successful!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error: " + ex.Message);
            }
        }
    }
}
