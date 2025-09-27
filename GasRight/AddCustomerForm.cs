using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace GasRight
{
    public partial class AddCustomerForm : Form
    {
        private readonly string connectionString = "Server=DESKTOP-OA6KH6C\\SQLEXPRESS;Database=gasRight;Trusted_Connection=True;";

        public AddCustomerForm()
        {
            InitializeComponent();
        }

        private void AddCustomerForm_Load(object sender, EventArgs e)
        {
            LoadProfessions();
        }

        private void LoadProfessions()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT Id, Name FROM Profession ORDER BY Name";
                    
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            DataTable dt = new DataTable();
                            dt.Load(reader);
                            
                            cmbProfession.DisplayMember = "Name";
                            cmbProfession.ValueMember = "Id";
                            cmbProfession.DataSource = dt;
                            cmbProfession.SelectedIndex = -1;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading professions: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            string customerName = txtCustomerName.Text.Trim();
            string vinNumber = txtVinNumber.Text.Trim();

            // Validate input
            if (string.IsNullOrEmpty(customerName))
            {
                MessageBox.Show("Please enter customer name", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCustomerName.Focus();
                return;
            }

            if (cmbProfession.SelectedValue == null)
            {
                MessageBox.Show("Please select a profession", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbProfession.Focus();
                return;
            }

            if (string.IsNullOrEmpty(vinNumber))
            {
                MessageBox.Show("Please enter VIN number", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtVinNumber.Focus();
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    
                    // Check if VIN number already exists
                    string checkVinQuery = "SELECT COUNT(*) FROM Car WHERE VinNumber = @VinNumber";
                    using (SqlCommand checkCommand = new SqlCommand(checkVinQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@VinNumber", vinNumber);
                        int vinCount = (int)checkCommand.ExecuteScalar();
                        
                        if (vinCount > 0)
                        {
                            MessageBox.Show("VIN number already exists in the system", "Duplicate VIN", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtVinNumber.Focus();
                            return;
                        }
                    }

                    // Start transaction
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // Insert customer
                            string insertCustomerQuery = "INSERT INTO Customer (Name, ProfessionId) OUTPUT INSERTED.Id VALUES (@Name, @ProfessionId)";
                            int customerId;
                            
                            using (SqlCommand customerCommand = new SqlCommand(insertCustomerQuery, connection, transaction))
                            {
                                customerCommand.Parameters.AddWithValue("@Name", customerName);
                                customerCommand.Parameters.AddWithValue("@ProfessionId", cmbProfession.SelectedValue);
                                customerId = (int)customerCommand.ExecuteScalar();
                            }

                            // Insert car
                            string insertCarQuery = "INSERT INTO Car (CustomerId, VinNumber) VALUES (@CustomerId, @VinNumber)";
                            using (SqlCommand carCommand = new SqlCommand(insertCarQuery, connection, transaction))
                            {
                                carCommand.Parameters.AddWithValue("@CustomerId", customerId);
                                carCommand.Parameters.AddWithValue("@VinNumber", vinNumber);
                                carCommand.ExecuteNonQuery();
                            }

                            // Commit transaction
                            transaction.Commit();

                            MessageBox.Show("Customer added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            
                            // Clear form
                            ClearForm();
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            throw ex;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding customer: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            txtCustomerName.Clear();
            txtVinNumber.Clear();
            cmbProfession.SelectedIndex = -1;
            txtCustomerName.Focus();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MainMenu mainMenu = new MainMenu();
            mainMenu.Show();
            this.Close();
        }

        private void AddCustomerForm_FormClosed(object sender, FormClosedEventArgs e)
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

        private void cmbProfession_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}