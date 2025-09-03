using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace PharmacySystem
{
    public partial class CustomerListForm : Form
    {
        private readonly string connStr =
            ConfigurationManager.ConnectionStrings["PharmacyDB"].ConnectionString;

        public CustomerListForm()
        {
            InitializeComponent();
            this.Load += CustomerListForm_Load;

            btnAdd.Click += btnAdd_Click;
            btnEdit.Click += btnEdit_Click;
            btnDelete.Click += btnDelete_Click;
        }

        private void CustomerListForm_Load(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Customers", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvCustomers.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error loading customers: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = Microsoft.VisualBasic.Interaction.InputBox("Enter full name:", "Add Customer");
            string phone = Microsoft.VisualBasic.Interaction.InputBox("Enter phone:", "Add Customer");

            if (string.IsNullOrWhiteSpace(name)) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("INSERT INTO Customers (FullName, Phone) VALUES (@name, @phone)", conn);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.ExecuteNonQuery();
                }
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error adding customer: " + ex.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow == null)
            {
                MessageBox.Show("⚠ Please select a customer to edit.");
                return;
            }

            int id = Convert.ToInt32(dgvCustomers.CurrentRow.Cells["CustomerID"].Value);
            string currentName = dgvCustomers.CurrentRow.Cells["FullName"].Value.ToString();
            string currentPhone = dgvCustomers.CurrentRow.Cells["Phone"].Value.ToString();

            string newName = Microsoft.VisualBasic.Interaction.InputBox("Edit full name:", "Edit Customer", currentName);
            string newPhone = Microsoft.VisualBasic.Interaction.InputBox("Edit phone:", "Edit Customer", currentPhone);

            if (string.IsNullOrWhiteSpace(newName)) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE Customers SET FullName=@name, Phone=@phone WHERE CustomerID=@id", conn);
                    cmd.Parameters.AddWithValue("@name", newName);
                    cmd.Parameters.AddWithValue("@phone", newPhone);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error editing customer: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow == null)
            {
                MessageBox.Show("⚠ Please select a customer to delete.");
                return;
            }

            int id = Convert.ToInt32(dgvCustomers.CurrentRow.Cells["CustomerID"].Value);

            var confirm = MessageBox.Show("Are you sure you want to delete this customer?",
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
                        SqlCommand cmd = new SqlCommand("DELETE FROM Customers WHERE CustomerID=@id", conn);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                    LoadCustomers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("❌ Error deleting customer: " + ex.Message);
                }
            }
        }
    }
}
