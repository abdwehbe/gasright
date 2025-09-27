namespace GasRight
{
    partial class MainMenu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnAddNewCustomer = new System.Windows.Forms.Button();
            this.btnVerifyCustomer = new System.Windows.Forms.Button();
            this.btnFillGas = new System.Windows.Forms.Button();

            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(150, 50);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(212, 29);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "GasRight System";
            // 
            // btnAddNewCustomer
            // 
            this.btnAddNewCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddNewCustomer.Location = new System.Drawing.Point(175, 120);
            this.btnAddNewCustomer.Name = "btnAddNewCustomer";
            this.btnAddNewCustomer.Size = new System.Drawing.Size(150, 50);
            this.btnAddNewCustomer.TabIndex = 1;
            this.btnAddNewCustomer.Text = "Add New Customer";
            this.btnAddNewCustomer.UseVisualStyleBackColor = true;
            this.btnAddNewCustomer.Click += new System.EventHandler(this.btnAddNewCustomer_Click);
            // 
            // btnVerifyCustomer
            // 
            this.btnVerifyCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVerifyCustomer.Location = new System.Drawing.Point(175, 190);
            this.btnVerifyCustomer.Name = "btnVerifyCustomer";
            this.btnVerifyCustomer.Size = new System.Drawing.Size(150, 50);
            this.btnVerifyCustomer.TabIndex = 2;
            this.btnVerifyCustomer.Text = "Verify Customer";
            this.btnVerifyCustomer.UseVisualStyleBackColor = true;
            this.btnVerifyCustomer.Click += new System.EventHandler(this.btnVerifyCustomer_Click);

            // 
            // btnFillGas
            // 
            this.btnFillGas.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFillGas.Location = new System.Drawing.Point(175, 230);
            this.btnFillGas.Name = "btnFillGas";
            this.btnFillGas.Size = new System.Drawing.Size(150, 50);
            this.btnFillGas.TabIndex = 3;
            this.btnFillGas.Text = "Fill Gas Tank";
            this.btnFillGas.UseVisualStyleBackColor = true;
            this.btnFillGas.Click += new System.EventHandler(this.btnFillGas_Click);

            // 
            // MainMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 300);
            this.Controls.Add(this.btnFillGas);
            this.Controls.Add(this.btnVerifyCustomer);
            this.Controls.Add(this.btnAddNewCustomer);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GasRight - Main Menu";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainMenu_FormClosed);
            this.Load += new System.EventHandler(this.MainMenu_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnAddNewCustomer;
        private System.Windows.Forms.Button btnVerifyCustomer;
        private System.Windows.Forms.Button btnFillGas;

    }
}