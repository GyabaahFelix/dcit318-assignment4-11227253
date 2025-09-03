using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace PharmacySystem
{
    public partial class AddMedicineForm : Form
    {
        private readonly string connStr =
            ConfigurationManager.ConnectionStrings["PharmacyDB"].ConnectionString;

        public AddMedicineForm()
        {
            InitializeComponent();
            btnSave.Click += btnSave_Click;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Medicines (Name, Price, Stock) VALUES (@n, @p, @s)", conn);

                    cmd.Parameters.AddWithValue("@n", txtName.Text);
                    cmd.Parameters.AddWithValue("@p", decimal.Parse(txtPrice.Text));
                    cmd.Parameters.AddWithValue("@s", int.Parse(txtStock.Text));

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("✅ Medicine added successfully!");
                this.DialogResult = DialogResult.OK; // important
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error: " + ex.Message);
            }
        }
    }
}
