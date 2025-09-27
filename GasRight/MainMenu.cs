using System;
using System.Windows.Forms;

namespace GasRight
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();
        }

        private void MainMenu_Load(object sender, EventArgs e)
        {

        }

        private void btnAddNewCustomer_Click(object sender, EventArgs e)
        {
            AddCustomerForm addCustomerForm = new AddCustomerForm();
            addCustomerForm.Show();
            this.Hide();
        }

        private void btnVerifyCustomer_Click(object sender, EventArgs e)
        {
            VerifyCustomerForm verifyCustomerForm = new VerifyCustomerForm();
            verifyCustomerForm.Show();
            this.Hide();
        }   

        private void btnFillGas_Click(object sender, EventArgs e)
        {
            GasFillForm gasFillForm = new GasFillForm();
            gasFillForm.Show();
            this.Hide();
        }

        private void MainMenu_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}