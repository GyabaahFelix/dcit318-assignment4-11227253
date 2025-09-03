using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace PharmacySystem
{
    public partial class MedicineListForm : Form
    {
        private readonly string connStr =
            ConfigurationManager.ConnectionStrings["PharmacyDB"].ConnectionString;

        public MedicineListForm()
        {
            InitializeComponent();
            this.Load += MedicineListForm_Load;

            // Wire up buttons
            btnAdd.Click += btnAdd_Click;
            btnEdit.Click += btnEdit_Click;
            btnDelete.Click += btnDelete_Click;
        }

        private void MedicineListForm_Load(object sender, EventArgs e)
        {
            LoadMedicines();
        }

        private void LoadMedicines()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Medicines", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvMedicines.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error loading medicines: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var addForm = new AddMedicineForm();
            if (addForm.ShowDialog(this) == DialogResult.OK)
            {
                LoadMedicines(); // refresh only if saved
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvMedicines.CurrentRow == null)
            {
                MessageBox.Show("⚠ Please select a medicine to edit.");
                return;
            }

            int medicineId = Convert.ToInt32(dgvMedicines.CurrentRow.Cells["MedicineID"].Value);

            var editForm = new EditMedicineForm(medicineId); // ✅ simpler constructor
            if (editForm.ShowDialog(this) == DialogResult.OK)
            {
                LoadMedicines();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMedicines.CurrentRow == null)
            {
                MessageBox.Show("⚠ Please select a medicine to delete.");
                return;
            }

            int medicineId = Convert.ToInt32(dgvMedicines.CurrentRow.Cells["MedicineID"].Value);

            var confirm = MessageBox.Show("Are you sure you want to delete this medicine?",
                                          "Confirm Delete",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("DELETE FROM Medicines WHERE MedicineID = @id", conn);
                        cmd.Parameters.AddWithValue("@id", medicineId);
                        cmd.ExecuteNonQuery();
                    }
                    LoadMedicines(); // Refresh grid
                }
                catch (Exception ex)
                {
                    MessageBox.Show("❌ Error deleting medicine: " + ex.Message);
                }
            }
        }
    }
}
