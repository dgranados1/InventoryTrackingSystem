
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using InventoryTrackingSystem.Data;
using InventoryTrackingSystem.Models;
using InventoryTrackingSystem.Interfaces;

namespace InventoryTrackingSystem
{
    public partial class LocationsForm : Form
    {
        public LocationsForm()
        {
            InitializeComponent();

            LoadLocations();
        }

        private void LoadLocations()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "SELECT LocationID, Name, Address, Type FROM Locations";

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(query, connection))
                    {
                        DataTable table = new DataTable();

                        adapter.Fill(table);

                        dgvLocations.DataSource = table;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading locations: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string address = txtAddress.Text.Trim();
            string type = cmbType.Text;

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter a location name.");
                txtName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(address))
            {
                MessageBox.Show("Please enter an address.");
                txtAddress.Focus();
                return;
            }

            if (cmbType.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a location type.");
                cmbType.Focus();
                return;
            }

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "INSERT INTO Locations (Name, Address, Type) " +
                        "VALUES (@Name, @Address, @Type)";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Name", name);
                        command.Parameters.AddWithValue("@Address", address);
                        command.Parameters.AddWithValue("@Type", type);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Location added successfully!");

                LoadLocations();

                txtName.Clear();
                txtAddress.Clear();
                cmbType.SelectedIndex = -1;

                txtName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding location: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvLocations.CurrentRow == null ||
                dgvLocations.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Please select a location to update.");
                return;
            }

            int locationID = Convert.ToInt32(
                dgvLocations.CurrentRow.Cells["LocationID"].Value);

            string name = txtName.Text.Trim();
            string address = txtAddress.Text.Trim();
            string type = cmbType.Text;

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter a location name.");
                txtName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(address))
            {
                MessageBox.Show("Please enter an address.");
                txtAddress.Focus();
                return;
            }

            if (cmbType.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a location type.");
                cmbType.Focus();
                return;
            }

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query =
                        "UPDATE Locations SET Name = @Name, " +
                        "Address = @Address, Type = @Type " +
                        "WHERE LocationID = @LocationID";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@LocationID", locationID);
                        command.Parameters.AddWithValue("@Name", name);
                        command.Parameters.AddWithValue("@Address", address);
                        command.Parameters.AddWithValue("@Type", type);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Location updated successfully!");
                        }
                        else
                        {
                            MessageBox.Show("Location not found.");
                        }
                    }
                }

                LoadLocations();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating location: " + ex.Message);
            }
        }

        private void dgvLocations_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvLocations.Rows[e.RowIndex];

            txtName.Text = row.Cells["Name"].Value.ToString();

            txtAddress.Text =
                row.Cells["Address"].Value == DBNull.Value
                ? "" : row.Cells["Address"].Value.ToString();

            cmbType.Text =
                row.Cells["Type"].Value == DBNull.Value
                ? "" : row.Cells["Type"].Value.ToString();

            // OOP: Create a Location using the interface
            int locationID = Convert.ToInt32(
                row.Cells["LocationID"].Value);

            IInventoryDisplay selectedItem = new Location(
                locationID,
                txtName.Text,
                txtAddress.Text,
                cmbType.Text);

            // Polymorphism: Calls the Location version of GetDetails()
            MessageBox.Show(
                selectedItem.GetDetails(),
                "Location Details");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvLocations.CurrentRow == null ||
                dgvLocations.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Please select a location to delete.");
                return;
            }

            int locationID = Convert.ToInt32(
                dgvLocations.CurrentRow.Cells["LocationID"].Value);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this location?",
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
                        "DELETE FROM Locations WHERE LocationID = @LocationID";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@LocationID", locationID);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Location deleted successfully!");
                        }
                        else
                        {
                            MessageBox.Show("Location not found.");
                        }
                    }
                }

                LoadLocations();

                txtName.Clear();
                txtAddress.Clear();
                cmbType.SelectedIndex = -1;
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show(
                    "This location cannot be deleted because it " +
                    "has inventory records assigned to it.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting location: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtAddress.Clear();

            cmbType.SelectedIndex = -1;

            dgvLocations.ClearSelection();

            txtName.Focus();
        }
    }
}
