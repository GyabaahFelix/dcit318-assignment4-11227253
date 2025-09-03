using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace PharmacySystem
{
    public partial class EditMedicineForm : Form
    {
        private readonly string connStr =
            ConfigurationManager.ConnectionStrings["PharmacyDB"].ConnectionString;
        private int medicineId;

        public EditMedicineForm(int id)
        {
            InitializeComponent();
            medicineId = id;

            this.Load += EditMedicineForm_Load;
            btnSave.Click += btnSave_Click;
        }

        private void EditMedicineForm_Load(object sender, EventArgs e)
        {
            // Load existing medicine details
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT Name, Price, Stock FROM Medicines WHERE MedicineID = @id", conn);
                cmd.Parameters.AddWithValue("@id", medicineId);

                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtName.Text = dr["Name"].ToString();
                    txtPrice.Text = dr["Price"].ToString();
                    txtStock.Text = dr["Stock"].ToString();
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand(
                        "UPDATE Medicines SET Name=@n, Price=@p, Stock=@s WHERE MedicineID=@id", conn);

                    cmd.Parameters.AddWithValue("@n", txtName.Text);
                    cmd.Parameters.AddWithValue("@p", decimal.Parse(txtPrice.Text));
                    cmd.Parameters.AddWithValue("@s", int.Parse(txtStock.Text));
                    cmd.Parameters.AddWithValue("@id", medicineId);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("✅ Medicine updated successfully!");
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
