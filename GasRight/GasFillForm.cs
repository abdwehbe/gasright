using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GasRight
{
    public partial class GasFillForm : Form
    {
        private readonly string connectionString = "Server=DESKTOP-OA6KH6C\\SQLEXPRESS;Database=gasRight;Trusted_Connection=True;";

        public GasFillForm()
        {
            InitializeComponent();
        }

        private void GasFillForm_Load(object sender, EventArgs e)
        {
            // Focus on VIN number field
            txtVinNumber.Focus();
        }

        private void btnFillGas_Click(object sender, EventArgs e)
        {
            string vinNumber = txtVinNumber.Text.Trim();
            string fillQuantityText = txtFillQuantity.Text.Trim();

            // Validate input
            if (string.IsNullOrEmpty(vinNumber))
            {
                MessageBox.Show("Please enter VIN number", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtVinNumber.Focus();
                return;
            }

            if (string.IsNullOrEmpty(fillQuantityText))
            {
                MessageBox.Show("Please enter fill quantity", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFillQuantity.Focus();
                return;
            }

            // Validate quantity is a valid decimal
            if (!decimal.TryParse(fillQuantityText, out decimal fillQuantity))
            {
                MessageBox.Show("Please enter a valid quantity", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFillQuantity.Focus();
                txtFillQuantity.SelectAll();
                return;
            }

            if (fillQuantity <= 0)
            {
                MessageBox.Show("Fill quantity must be greater than 0", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFillQuantity.Focus();
                txtFillQuantity.SelectAll();
                return;
            }

            ProcessGasFill(vinNumber, fillQuantity);
        }

        private void ProcessGasFill(string vinNumber, decimal fillQuantity)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // First, verify VIN exists and get customer info
                    string customerQuery = @"
                        SELECT c.Id, c.Name, p.Name AS Profession, p.LimitPerWeek
                        FROM Customer c
                        INNER JOIN Profession p ON c.ProfessionId = p.Id
                        INNER JOIN Car car ON car.CustomerId = c.Id
                        WHERE car.VinNumber = @VinNumber";

                    int customerId = 0;
                    string customerName = "";
                    string profession = "";
                    decimal weeklyLimit = 0;

                    using (SqlCommand customerCommand = new SqlCommand(customerQuery, connection))
                    {
                        customerCommand.Parameters.AddWithValue("@VinNumber", vinNumber);

                        using (SqlDataReader reader = customerCommand.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                customerId = (int)reader["Id"];
                                customerName = reader["Name"].ToString();
                                profession = reader["Profession"].ToString();
                                weeklyLimit = (decimal)reader["LimitPerWeek"];
                            }
                            else
                            {
                                MessageBox.Show("VIN number not found in the system", "Customer Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                txtVinNumber.Focus();
                                txtVinNumber.SelectAll();
                                return;
                            }
                        }
                    }

                    // Check weekly limit
                    DateTime today = DateTime.Today;
                    int daysFromMonday = ((int)today.DayOfWeek - 1 + 7) % 7;
                    DateTime weekStart = today.AddDays(-daysFromMonday);

                    string weeklyUsageQuery = @"
                        SELECT ISNULL(SUM(Quantity), 0) AS WeeklyTotal
                        FROM Gasoline_History
                        WHERE CustomerId = @CustomerId 
                        AND FillDate >= @WeekStart";

                    decimal currentWeeklyUsage = 0;
                    using (SqlCommand weeklyCommand = new SqlCommand(weeklyUsageQuery, connection))
                    {
                        weeklyCommand.Parameters.AddWithValue("@CustomerId", customerId);
                        weeklyCommand.Parameters.AddWithValue("@WeekStart", weekStart);

                        object result = weeklyCommand.ExecuteScalar();
                        if (result != DBNull.Value)
                        {
                            currentWeeklyUsage = (decimal)result;
                        }
                    }

                    decimal newTotal = currentWeeklyUsage + fillQuantity;
                    decimal remaining = weeklyLimit - newTotal;

                    // Check if this fill would exceed the limit
                    if (newTotal > weeklyLimit)
                    {
                        DialogResult result = MessageBox.Show(
                            $"Warning: This fill will exceed the weekly limit!\n\n" +
                            $"Customer: {customerName}\n" +
                            $"Profession: {profession}\n" +
                            $"Weekly Limit: {weeklyLimit:F2} liters\n" +
                            $"Current Usage: {currentWeeklyUsage:F2} liters\n" +
                            $"Requested Fill: {fillQuantity:F2} liters\n" +
                            $"New Total: {newTotal:F2} liters\n" +
                            $"Excess: {Math.Abs(remaining):F2} liters\n\n" +
                            "Do you want to proceed anyway?",
                            "Weekly Limit Exceeded",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning);

                        if (result == DialogResult.No)
                        {
                            return;
                        }
                    }

                    // Insert the gas fill record
                    string insertQuery = @"
                        INSERT INTO Gasoline_History (Quantity, CustomerId, FillDate) 
                        VALUES (@Quantity, @CustomerId, @FillDate)";

                    using (SqlCommand insertCommand = new SqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@Quantity", fillQuantity);
                        insertCommand.Parameters.AddWithValue("@CustomerId", customerId);
                        insertCommand.Parameters.AddWithValue("@FillDate", DateTime.Now);

                        insertCommand.ExecuteNonQuery();
                    }

                    // Show success message with summary
                    string successMessage = $"Gas fill recorded successfully!\n\n" +
                                          $"Customer: {customerName}\n" +
                                          $"Fill Quantity: {fillQuantity:F2} liters\n" +
                                          $"Weekly Usage: {newTotal:F2} / {weeklyLimit:F2} liters\n" +
                                          $"Remaining: {remaining:F2} liters";

                    MessageBox.Show(successMessage, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Clear form for next entry
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error processing gas fill: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            txtVinNumber.Clear();
            txtFillQuantity.Clear();
            txtVinNumber.Focus();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MainMenu mainMenu = new MainMenu();
            mainMenu.Show();
            this.Close();
        }

        private void txtFillQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow only numbers, decimal point, and control characters
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // Allow only one decimal point
            if (e.KeyChar == '.' && ((TextBox)sender).Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }
        }

        private void txtVinNumber_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtFillQuantity.Focus();
            }
        }

        private void txtFillQuantity_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnFillGas_Click(sender, e);
            }
        }

        private void GasFillForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Show main menu if this form is closed without clicking back
            bool mainMenuOpen = false;
            foreach (Form form in Application.OpenForms)
            {
                if (form is MainMenu)
                {
                    mainMenuOpen = true;
                    break;
                }
            }

            if (!mainMenuOpen)
            {
                MainMenu mainMenu = new MainMenu();
                mainMenu.Show();
            }
        }
    }
}