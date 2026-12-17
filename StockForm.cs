
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using InventoryTrackingSystem.Data;

namespace InventoryTrackingSystem
{
    public partial class StockForm : Form
    {

        public StockForm()
        {
            InitializeComponent();

            LoadProducts();
            LoadLocations();
            LoadStock();
        }


        private void LoadProducts()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    string query =
                        "SELECT ProductID, Name FROM Products ORDER BY Name";

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(query, connection))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        cmbProduct.DataSource = table;
                        cmbProduct.DisplayMember = "Name";
                        cmbProduct.ValueMember = "ProductID";
                        cmbProduct.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading products: " + ex.Message);
            }
        }

        private void LoadLocations()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    string query =
                        "SELECT LocationID, Name FROM Locations ORDER BY Name";

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(query, connection))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        cmbLocation.DataSource = table;
                        cmbLocation.DisplayMember = "Name";
                        cmbLocation.ValueMember = "LocationID";
                        cmbLocation.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading locations: " + ex.Message);
            }
        }


        private void LoadStock()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    string query =
                        "SELECT p.Name AS Product, " +
                        "l.Name AS Location, " +
                        "s.Quantity " +
                        "FROM StockOnHand s " +
                        "INNER JOIN Products p ON s.ProductID = p.ProductID " +
                        "INNER JOIN Locations l ON s.LocationID = l.LocationID " +
                        "ORDER BY p.Name, l.Name";

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(query, connection))
                    {
                        DataTable table = new DataTable();

                        adapter.Fill(table);

                        dgvStock.DataSource = table;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading stock: " + ex.Message);
            }
        }


        private void btnAddStock_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a product.");
                return;
            }

            if (cmbLocation.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a location.");
                return;
            }

            int productID = Convert.ToInt32(cmbProduct.SelectedValue);
            int locationID = Convert.ToInt32(cmbLocation.SelectedValue);
            int quantity = Convert.ToInt32(nudQuantity.Value);

            if (quantity <= 0)
            {
                MessageBox.Show("Quantity must be greater than zero.");
                return;
            }

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "UPDATE StockOnHand WITH (UPDLOCK, SERIALIZABLE) " +
                        "SET Quantity = Quantity + @Quantity " +
                        "WHERE ProductID = @ProductID " +
                        "AND LocationID = @LocationID; " +
                        "IF @@ROWCOUNT = 0 " +
                        "INSERT INTO StockOnHand " +
                        "(ProductID, LocationID, Quantity) " +
                        "VALUES (@ProductID, @LocationID, @Quantity);";

                    using (SqlTransaction transaction =
                        connection.BeginTransaction())
                    {
                        using (SqlCommand command =
                            new SqlCommand(query, connection, transaction))
                        {
                            command.Parameters.AddWithValue(
                                "@ProductID", productID);
                            command.Parameters.AddWithValue(
                                "@LocationID", locationID);
                            command.Parameters.AddWithValue(
                                "@Quantity", quantity);

                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                }

                MessageBox.Show("Stock added successfully!");

                LoadStock();

                nudQuantity.Value = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding stock: " + ex.Message);
            }
        }


        private void btnRemoveStock_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a product.");
                cmbProduct.Focus();
                return;
            }

            if (cmbLocation.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a location.");
                cmbLocation.Focus();
                return;
            }

            int productID = Convert.ToInt32(cmbProduct.SelectedValue);
            int locationID = Convert.ToInt32(cmbLocation.SelectedValue);
            int quantity = Convert.ToInt32(nudQuantity.Value);

            if (quantity <= 0)
            {
                MessageBox.Show("Quantity must be greater than zero.");
                return;
            }

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "UPDATE StockOnHand " +
                        "SET Quantity = Quantity - @Quantity " +
                        "WHERE ProductID = @ProductID " +
                        "AND LocationID = @LocationID " +
                        "AND Quantity >= @Quantity";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@ProductID", productID);
                        command.Parameters.AddWithValue(
                            "@LocationID", locationID);
                        command.Parameters.AddWithValue(
                            "@Quantity", quantity);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            MessageBox.Show(
                                "Not enough stock available, or no stock record exists.");
                            return;
                        }
                    }
                }

                MessageBox.Show("Stock removed successfully!");

                LoadStock();

                nudQuantity.Value = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error removing stock: " + ex.Message);
            }
        }


        private void btnClear_Click(object sender, EventArgs e)
        {
            cmbProduct.SelectedIndex = -1;
            cmbLocation.SelectedIndex = -1;

            nudQuantity.Value = 1;

            dgvStock.ClearSelection();

            cmbProduct.Focus();
        }

    }
}
