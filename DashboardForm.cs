using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using InventoryTrackingSystem.Data;

namespace InventoryTrackingSystem
{
    public partial class DashboardForm : Form
    {

        public DashboardForm()
        {
            InitializeComponent();

            LoadInventory();
        }


        private void btnProducts_Click(object sender, EventArgs e)
        {
            using (ProductsForm productsForm = new ProductsForm())
            {
                productsForm.ShowDialog();
            }

            LoadInventory();
        }



        private void btnLocations_Click(object sender, EventArgs e)
        {
            using (LocationsForm locationsForm = new LocationsForm())
            {
                locationsForm.ShowDialog();
            }

            LoadInventory();
        }



        private void btnStock_Click(object sender, EventArgs e)
        {
            using (StockForm stockForm = new StockForm())
            {
                stockForm.ShowDialog();
            }

            LoadInventory();
        }




        private void LoadInventory()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    string query =
                        "SELECT p.Name AS Product, " +
                        "p.Category, " +
                        "l.Name AS Location, " +
                        "s.Quantity, " +
                        "p.UnitPrice " +
                        "FROM StockOnHand s " +
                        "INNER JOIN Products p ON s.ProductID = p.ProductID " +
                        "INNER JOIN Locations l ON s.LocationID = l.LocationID " +
                        "ORDER BY p.Name, l.Name";

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(query, connection))
                    {
                        DataTable table = new DataTable();

                        adapter.Fill(table);

                        dgvInventory.DataSource = table;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading inventory: " + ex.Message);
            }
        }


        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

    }
}