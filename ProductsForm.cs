
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using InventoryTrackingSystem.Data;
using InventoryTrackingSystem.Models;
using InventoryTrackingSystem.Interfaces;

namespace InventoryTrackingSystem
{
    public partial class ProductsForm : Form
    {
        public ProductsForm()
        {
            InitializeComponent();

            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "SELECT ProductID, Name, Description, " +
                        "Category, UnitPrice FROM Products";

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(query, connection))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        dgvProducts.DataSource = table;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading products: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string description = txtDescription.Text.Trim();
            string category = txtCategory.Text.Trim();

            decimal price;

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter a product name.");
                txtName.Focus();
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out price) || price <= 0)
            {
                MessageBox.Show("Please enter a valid price greater than 0.");
                txtPrice.Focus();
                return;
            }

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "INSERT INTO Products (Name, Description, Category, UnitPrice) " +
                        "VALUES (@Name, @Description, @Category, @UnitPrice)";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Name", name);
                        command.Parameters.AddWithValue("@Description", description);
                        command.Parameters.AddWithValue("@Category", category);

                        command.Parameters.Add("@UnitPrice", SqlDbType.Decimal).Value = price;
                        command.Parameters["@UnitPrice"].Precision = 10;
                        command.Parameters["@UnitPrice"].Scale = 2;

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Product added successfully!");

                LoadProducts();

                txtName.Clear();
                txtDescription.Clear();
                txtCategory.Clear();
                txtPrice.Clear();

                txtName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding product: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null ||
                dgvProducts.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Please select a product to update.");
                return;
            }

            int productID = Convert.ToInt32(
                dgvProducts.CurrentRow.Cells["ProductID"].Value);

            string name = txtName.Text.Trim();
            string description = txtDescription.Text.Trim();
            string category = txtCategory.Text.Trim();

            decimal price;

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter a product name.");
                txtName.Focus();
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out price) || price <= 0)
            {
                MessageBox.Show("Please enter a valid price greater than 0.");
                txtPrice.Focus();
                return;
            }

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "UPDATE Products SET Name = @Name, " +
                        "Description = @Description, " +
                        "Category = @Category, " +
                        "UnitPrice = @UnitPrice " +
                        "WHERE ProductID = @ProductID";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ProductID", productID);
                        command.Parameters.AddWithValue("@Name", name);
                        command.Parameters.AddWithValue("@Description", description);
                        command.Parameters.AddWithValue("@Category", category);

                        command.Parameters.Add("@UnitPrice", SqlDbType.Decimal).Value = price;
                        command.Parameters["@UnitPrice"].Precision = 10;
                        command.Parameters["@UnitPrice"].Scale = 2;

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Product updated successfully!");
                        }
                        else
                        {
                            MessageBox.Show("Product not found.");
                        }
                    }
                }

                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating product: " + ex.Message);
            }
        }

        private void dgvProducts_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvProducts.Rows[e.RowIndex];

            txtName.Text = row.Cells["Name"].Value.ToString();

            txtDescription.Text =
                row.Cells["Description"].Value == DBNull.Value
                ? "" : row.Cells["Description"].Value.ToString();

            txtCategory.Text =
                row.Cells["Category"].Value == DBNull.Value
                ? "" : row.Cells["Category"].Value.ToString();

            txtPrice.Text = row.Cells["UnitPrice"].Value.ToString();

            // OOP: Create a Product using the interface
            int productID = Convert.ToInt32(
                row.Cells["ProductID"].Value);

            decimal price;

            if (!decimal.TryParse(txtPrice.Text, out price))
            {
                price = 0;
            }

            IInventoryDisplay selectedItem = new Product(
                productID,
                txtName.Text,
                txtDescription.Text,
                txtCategory.Text,
                price);

            // Polymorphism: Calls the Product version of GetDetails()
            MessageBox.Show(
                selectedItem.GetDetails(),
                "Product Details");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null ||
                dgvProducts.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Please select a product to delete.");
                return;
            }

            int productID = Convert.ToInt32(
                dgvProducts.CurrentRow.Cells["ProductID"].Value);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this product?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "DELETE FROM Products WHERE ProductID = @ProductID";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@ProductID", productID);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Product deleted successfully!");
                        }
                        else
                        {
                            MessageBox.Show("Product not found.");
                        }
                    }
                }

                LoadProducts();

                txtName.Clear();
                txtDescription.Clear();
                txtCategory.Clear();
                txtPrice.Clear();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show(
                    "This product cannot be deleted because it is " +
                    "being used in inventory or another record.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting product: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtDescription.Clear();
            txtCategory.Clear();
            txtPrice.Clear();

            dgvProducts.ClearSelection();

            txtName.Focus();
        }
    }
}