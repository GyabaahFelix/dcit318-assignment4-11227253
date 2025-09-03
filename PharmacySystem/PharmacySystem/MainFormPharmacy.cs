using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PharmacySystem
{
    public partial class MainFormPharmacy : Form
    {
        private string connStr = ConfigurationManager.ConnectionStrings["PharmacyDB"].ConnectionString;

        public MainFormPharmacy()
        {
            InitializeComponent();

            this.Load += MainFormPharmacy_Load;

            btnMedicines.Click += btnMedicines_Click;
            btnCustomers.Click += btnCustomers_Click;
            btnSales.Click += btnSales_Click;
        }

        private void MainFormPharmacy_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    MessageBox.Show("✅ Connected to PharmacyDB successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Database connection failed: " + ex.Message);
            }
        }

        private void btnMedicines_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Medicines screen coming soon.");
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Customers screen coming soon.");
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sales screen coming soon.");
        }
    }
}
