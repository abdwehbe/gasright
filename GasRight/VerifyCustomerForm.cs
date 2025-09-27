using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GasRight
{
    public partial class VerifyCustomerForm : Form
    {
        private readonly string connectionString = "Server=DESKTOP-OA6KH6C\\SQLEXPRESS;Database=gasRight;Trusted_Connection=True;";

        public VerifyCustomerForm()
        {
            InitializeComponent();
        }

        private void VerifyCustomerForm_Load(object sender, EventArgs e)
        {
            // Hide results panel initially
            pnlResults.Visible = false;
        }

        private void btnVerify_Click(object sender, EventArgs e)
        {
            string vinNumber = txtVinNumber.Text.Trim();

            if (string.IsNullOrEmpty(vinNumber))
            {
                MessageBox.Show("Please enter VIN number", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtVinNumber.Focus();
                return;
            }

            VerifyCustomer(vinNumber);
        }

        private void VerifyCustomer(string vinNumber)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Query to get customer information
                    string customerQuery = @"
                        SELECT c.Id, c.Name, p.Name AS Profession, p.LimitPerWeek
                        FROM Customer c
                        INNER JOIN Profession p ON c.ProfessionId = p.Id
                        INNER JOIN Car car ON car.CustomerId = c.Id
                        WHERE car.VinNumber = @VinNumber";

                    using (SqlCommand customerCommand = new SqlCommand(customerQuery, connection))
                    {
                        customerCommand.Parameters.AddWithValue("@VinNumber", vinNumber);

                        using (SqlDataReader reader = customerCommand.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int customerId = (int)reader["Id"];
                                string customerName = reader["Name"].ToString();
                                string profession = reader["Profession"].ToString();
                                decimal gasLimitPerWeek = (decimal)reader["LimitPerWeek"];

                                reader.Close();

                                // Get gasoline history for current week
                                GetGasolineHistory(customerId, customerName, profession, gasLimitPerWeek);
                            }
                            else
                            {
                                MessageBox.Show("VIN number not found in the system", "Customer Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                pnlResults.Visible = false;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error verifying customer: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GetGasolineHistory(int customerId, string customerName, string profession, decimal gasLimitPerWeek)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Calculate the start of current week (Monday)
                    DateTime today = DateTime.Today;
                    int daysFromMonday = ((int)today.DayOfWeek - 1 + 7) % 7;
                    DateTime weekStart = today.AddDays(-daysFromMonday);

                    // Get total gas used this week
                    string weeklyGasQuery = @"
                        SELECT ISNULL(SUM(Quantity), 0) AS WeeklyTotal
                        FROM Gasoline_History
                        WHERE CustomerId = @CustomerId 
                        AND FillDate >= @WeekStart";

                    decimal weeklyGasUsed = 0;
                    using (SqlCommand weeklyCommand = new SqlCommand(weeklyGasQuery, connection))
                    {
                        weeklyCommand.Parameters.AddWithValue("@CustomerId", customerId);
                        weeklyCommand.Parameters.AddWithValue("@WeekStart", weekStart);

                        object result = weeklyCommand.ExecuteScalar();
                        if (result != DBNull.Value)
                        {
                            weeklyGasUsed = (decimal)result;
                        }
                    }

                    // Get last fill date
                    string lastFillQuery = @"
                        SELECT TOP 1 FillDate
                        FROM Gasoline_History
                        WHERE CustomerId = @CustomerId
                        ORDER BY FillDate DESC";

                    DateTime? lastFillDate = null;
                    using (SqlCommand lastFillCommand = new SqlCommand(lastFillQuery, connection))
                    {
                        lastFillCommand.Parameters.AddWithValue("@CustomerId", customerId);

                        object result = lastFillCommand.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            lastFillDate = (DateTime)result;
                        }
                    }

                    // Calculate remaining gas for the week
                    decimal remainingGas = gasLimitPerWeek - weeklyGasUsed;

                    // Display results
                    DisplayResults(customerName, profession, gasLimitPerWeek, lastFillDate, remainingGas);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving gasoline history: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayResults(string customerName, string profession, decimal gasLimitPerWeek, DateTime? lastFillDate, decimal remainingGas)
        {
            lblCustomerNameResult.Text = customerName;
            lblProfessionResult.Text = profession;
            lblGasLimitResult.Text = gasLimitPerWeek.ToString("F2") + " liters";

            if (lastFillDate.HasValue)
            {
                lblLastFillDateResult.Text = lastFillDate.Value.ToString("yyyy-MM-dd HH:mm");
            }
            else
            {
                lblLastFillDateResult.Text = "No previous fills";
            }

            lblRemainingGasResult.Text = remainingGas.ToString("F2") + " liters";

            // Set color based on remaining gas
            if (remainingGas == 0)
            {
                lblRemainingGasResult.ForeColor = System.Drawing.Color.Red;
            }
            else if (remainingGas < gasLimitPerWeek * 0.2m) // Less than 20% remaining
            {
                lblRemainingGasResult.ForeColor = System.Drawing.Color.Orange;
            }
            else
            {
                lblRemainingGasResult.ForeColor = System.Drawing.Color.Green;
            }

            pnlResults.Visible = true;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MainMenu mainMenu = new MainMenu();
            mainMenu.Show();
            this.Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtVinNumber.Clear();
            pnlResults.Visible = false;
            txtVinNumber.Focus();
        }

        private void VerifyCustomerForm_FormClosed(object sender, FormClosedEventArgs e)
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