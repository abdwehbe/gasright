namespace GasRight
{
    partial class GasFillForm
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
            this.lblVinNumber = new System.Windows.Forms.Label();
            this.txtVinNumber = new System.Windows.Forms.TextBox();
            this.lblFillQuantity = new System.Windows.Forms.Label();
            this.txtFillQuantity = new System.Windows.Forms.TextBox();
            this.lblLiters = new System.Windows.Forms.Label();
            this.btnFillGas = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.pnlInputs = new System.Windows.Forms.Panel();
            this.lblInstructions = new System.Windows.Forms.Label();
            this.pnlInputs.SuspendLayout();
            this.SuspendLayout();

            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(180, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(140, 26);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Fill Gas Tank";

            // 
            // lblInstructions
            // 
            this.lblInstructions.AutoSize = true;
            this.lblInstructions.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstructions.ForeColor = System.Drawing.Color.DimGray;
            this.lblInstructions.Location = new System.Drawing.Point(120, 65);
            this.lblInstructions.Name = "lblInstructions";
            this.lblInstructions.Size = new System.Drawing.Size(260, 15);
            this.lblInstructions.TabIndex = 1;
            this.lblInstructions.Text = "Enter VIN number and quantity to record gas fill";

            // 
            // pnlInputs
            // 
            this.pnlInputs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlInputs.Controls.Add(this.lblLiters);
            this.pnlInputs.Controls.Add(this.txtFillQuantity);
            this.pnlInputs.Controls.Add(this.lblFillQuantity);
            this.pnlInputs.Controls.Add(this.txtVinNumber);
            this.pnlInputs.Controls.Add(this.lblVinNumber);
            this.pnlInputs.Location = new System.Drawing.Point(50, 100);
            this.pnlInputs.Name = "pnlInputs";
            this.pnlInputs.Size = new System.Drawing.Size(400, 150);
            this.pnlInputs.TabIndex = 2;

            // 
            // lblVinNumber
            // 
            this.lblVinNumber.AutoSize = true;
            this.lblVinNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVinNumber.Location = new System.Drawing.Point(30, 40);
            this.lblVinNumber.Name = "lblVinNumber";
            this.lblVinNumber.Size = new System.Drawing.Size(97, 17);
            this.lblVinNumber.TabIndex = 0;
            this.lblVinNumber.Text = "VIN Number:";

            // 
            // txtVinNumber
            // 
            this.txtVinNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVinNumber.Location = new System.Drawing.Point(140, 37);
            this.txtVinNumber.MaxLength = 50;
            this.txtVinNumber.Name = "txtVinNumber";
            this.txtVinNumber.Size = new System.Drawing.Size(220, 23);
            this.txtVinNumber.TabIndex = 1;
            this.txtVinNumber.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtVinNumber_KeyDown);

            // 
            // lblFillQuantity
            // 
            this.lblFillQuantity.AutoSize = true;
            this.lblFillQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFillQuantity.Location = new System.Drawing.Point(30, 90);
            this.lblFillQuantity.Name = "lblFillQuantity";
            this.lblFillQuantity.Size = new System.Drawing.Size(102, 17);
            this.lblFillQuantity.TabIndex = 2;
            this.lblFillQuantity.Text = "Fill Quantity:";

            // 
            // txtFillQuantity
            // 
            this.txtFillQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFillQuantity.Location = new System.Drawing.Point(140, 87);
            this.txtFillQuantity.MaxLength = 10;
            this.txtFillQuantity.Name = "txtFillQuantity";
            this.txtFillQuantity.Size = new System.Drawing.Size(120, 23);
            this.txtFillQuantity.TabIndex = 3;
            this.txtFillQuantity.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtFillQuantity_KeyDown);
            this.txtFillQuantity.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFillQuantity_KeyPress);

            // 
            // lblLiters
            // 
            this.lblLiters.AutoSize = true;
            this.lblLiters.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLiters.Location = new System.Drawing.Point(270, 90);
            this.lblLiters.Name = "lblLiters";
            this.lblLiters.Size = new System.Drawing.Size(38, 17);
            this.lblLiters.TabIndex = 4;
            this.lblLiters.Text = "liters";

            // 
            // btnFillGas
            // 
            this.btnFillGas.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFillGas.Location = new System.Drawing.Point(150, 280);
            this.btnFillGas.Name = "btnFillGas";
            this.btnFillGas.Size = new System.Drawing.Size(100, 40);
            this.btnFillGas.TabIndex = 3;
            this.btnFillGas.Text = "Fill Gas";
            this.btnFillGas.UseVisualStyleBackColor = true;
            this.btnFillGas.Click += new System.EventHandler(this.btnFillGas_Click);

            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(260, 280);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(70, 40);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // 
            // btnBack
            // 
            this.btnBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.Location = new System.Drawing.Point(340, 280);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(70, 40);
            this.btnBack.TabIndex = 5;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            // 
            // GasFillForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 350);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnFillGas);
            this.Controls.Add(this.pnlInputs);
            this.Controls.Add(this.lblInstructions);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "GasFillForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GasRight - Fill Gas Tank";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.GasFillForm_FormClosed);
            this.Load += new System.EventHandler(this.GasFillForm_Load);
            this.pnlInputs.ResumeLayout(false);
            this.pnlInputs.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblInstructions;
        private System.Windows.Forms.Panel pnlInputs;
        private System.Windows.Forms.Label lblVinNumber;
        private System.Windows.Forms.TextBox txtVinNumber;
        private System.Windows.Forms.Label lblFillQuantity;
        private System.Windows.Forms.TextBox txtFillQuantity;
        private System.Windows.Forms.Label lblLiters;
        private System.Windows.Forms.Button btnFillGas;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnBack;
    }
}