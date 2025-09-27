namespace GasRight
{
    partial class VerifyCustomerForm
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
            this.btnVerify = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.pnlResults = new System.Windows.Forms.Panel();
            this.lblResultsTitle = new System.Windows.Forms.Label();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.lblCustomerNameResult = new System.Windows.Forms.Label();
            this.lblProfession = new System.Windows.Forms.Label();
            this.lblProfessionResult = new System.Windows.Forms.Label();
            this.lblGasLimit = new System.Windows.Forms.Label();
            this.lblGasLimitResult = new System.Windows.Forms.Label();
            this.lblLastFillDate = new System.Windows.Forms.Label();
            this.lblLastFillDateResult = new System.Windows.Forms.Label();
            this.lblRemainingGas = new System.Windows.Forms.Label();
            this.lblRemainingGasResult = new System.Windows.Forms.Label();
            this.pnlResults.SuspendLayout();
            this.SuspendLayout();

            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(180, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(180, 26);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Verify Customer";

            // 
            // lblVinNumber
            // 
            this.lblVinNumber.AutoSize = true;
            this.lblVinNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVinNumber.Location = new System.Drawing.Point(50, 90);
            this.lblVinNumber.Name = "lblVinNumber";
            this.lblVinNumber.Size = new System.Drawing.Size(90, 17);
            this.lblVinNumber.TabIndex = 1;
            this.lblVinNumber.Text = "VIN Number:";

            // 
            // txtVinNumber
            // 
            this.txtVinNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVinNumber.Location = new System.Drawing.Point(150, 87);
            this.txtVinNumber.Name = "txtVinNumber";
            this.txtVinNumber.Size = new System.Drawing.Size(250, 23);
            this.txtVinNumber.TabIndex = 2;

            // 
            // btnVerify
            // 
            this.btnVerify.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVerify.Location = new System.Drawing.Point(150, 130);
            this.btnVerify.Name = "btnVerify";
            this.btnVerify.Size = new System.Drawing.Size(80, 35);
            this.btnVerify.TabIndex = 3;
            this.btnVerify.Text = "Verify";
            this.btnVerify.UseVisualStyleBackColor = true;
            this.btnVerify.Click += new System.EventHandler(this.btnVerify_Click);

            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(240, 130);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(70, 35);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // 
            // btnBack
            // 
            this.btnBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.Location = new System.Drawing.Point(320, 130);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(80, 35);
            this.btnBack.TabIndex = 5;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            // 
            // pnlResults
            // 
            this.pnlResults.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResults.Controls.Add(this.lblRemainingGasResult);
            this.pnlResults.Controls.Add(this.lblRemainingGas);
            this.pnlResults.Controls.Add(this.lblLastFillDateResult);
            this.pnlResults.Controls.Add(this.lblLastFillDate);
            this.pnlResults.Controls.Add(this.lblGasLimitResult);
            this.pnlResults.Controls.Add(this.lblGasLimit);
            this.pnlResults.Controls.Add(this.lblProfessionResult);
            this.pnlResults.Controls.Add(this.lblProfession);
            this.pnlResults.Controls.Add(this.lblCustomerNameResult);
            this.pnlResults.Controls.Add(this.lblCustomerName);
            this.pnlResults.Controls.Add(this.lblResultsTitle);
            this.pnlResults.Location = new System.Drawing.Point(30, 190);
            this.pnlResults.Name = "pnlResults";
            this.pnlResults.Size = new System.Drawing.Size(480, 250);
            this.pnlResults.TabIndex = 6;

            // 
            // lblResultsTitle
            // 
            this.lblResultsTitle.AutoSize = true;
            this.lblResultsTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultsTitle.Location = new System.Drawing.Point(180, 15);
            this.lblResultsTitle.Name = "lblResultsTitle";
            this.lblResultsTitle.Size = new System.Drawing.Size(135, 20);
            this.lblResultsTitle.TabIndex = 0;
            this.lblResultsTitle.Text = "Customer Details";

            // 
            // lblCustomerName
            // 
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerName.Location = new System.Drawing.Point(20, 50);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(117, 17);
            this.lblCustomerName.TabIndex = 1;
            this.lblCustomerName.Text = "Customer Name:";

            // 
            // lblCustomerNameResult
            // 
            this.lblCustomerNameResult.AutoSize = true;
            this.lblCustomerNameResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerNameResult.Location = new System.Drawing.Point(200, 50);
            this.lblCustomerNameResult.Name = "lblCustomerNameResult";
            this.lblCustomerNameResult.Size = new System.Drawing.Size(16, 17);
            this.lblCustomerNameResult.TabIndex = 2;
            this.lblCustomerNameResult.Text = "--";

            // 
            // lblProfession
            // 
            this.lblProfession.AutoSize = true;
            this.lblProfession.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProfession.Location = new System.Drawing.Point(20, 80);
            this.lblProfession.Name = "lblProfession";
            this.lblProfession.Size = new System.Drawing.Size(86, 17);
            this.lblProfession.TabIndex = 3;
            this.lblProfession.Text = "Profession:";

            // 
            // lblProfessionResult
            // 
            this.lblProfessionResult.AutoSize = true;
            this.lblProfessionResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProfessionResult.Location = new System.Drawing.Point(200, 80);
            this.lblProfessionResult.Name = "lblProfessionResult";
            this.lblProfessionResult.Size = new System.Drawing.Size(16, 17);
            this.lblProfessionResult.TabIndex = 4;
            this.lblProfessionResult.Text = "--";

            // 
            // lblGasLimit
            // 
            this.lblGasLimit.AutoSize = true;
            this.lblGasLimit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGasLimit.Location = new System.Drawing.Point(20, 110);
            this.lblGasLimit.Name = "lblGasLimit";
            this.lblGasLimit.Size = new System.Drawing.Size(148, 17);
            this.lblGasLimit.TabIndex = 5;
            this.lblGasLimit.Text = "Gas Limit Per Week:";

            // 
            // lblGasLimitResult
            // 
            this.lblGasLimitResult.AutoSize = true;
            this.lblGasLimitResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGasLimitResult.Location = new System.Drawing.Point(200, 110);
            this.lblGasLimitResult.Name = "lblGasLimitResult";
            this.lblGasLimitResult.Size = new System.Drawing.Size(16, 17);
            this.lblGasLimitResult.TabIndex = 6;
            this.lblGasLimitResult.Text = "--";

            // 
            // lblLastFillDate
            // 
            this.lblLastFillDate.AutoSize = true;
            this.lblLastFillDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLastFillDate.Location = new System.Drawing.Point(20, 140);
            this.lblLastFillDate.Name = "lblLastFillDate";
            this.lblLastFillDate.Size = new System.Drawing.Size(145, 17);
            this.lblLastFillDate.TabIndex = 7;
            this.lblLastFillDate.Text = "Date of Last Filling:";

            // 
            // lblLastFillDateResult
            // 
            this.lblLastFillDateResult.AutoSize = true;
            this.lblLastFillDateResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLastFillDateResult.Location = new System.Drawing.Point(200, 140);
            this.lblLastFillDateResult.Name = "lblLastFillDateResult";
            this.lblLastFillDateResult.Size = new System.Drawing.Size(16, 17);
            this.lblLastFillDateResult.TabIndex = 8;
            this.lblLastFillDateResult.Text = "--";

            // 
            // lblRemainingGas
            // 
            this.lblRemainingGas.AutoSize = true;
            this.lblRemainingGas.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRemainingGas.Location = new System.Drawing.Point(20, 170);
            this.lblRemainingGas.Name = "lblRemainingGas";
            this.lblRemainingGas.Size = new System.Drawing.Size(176, 17);
            this.lblRemainingGas.TabIndex = 9;
            this.lblRemainingGas.Text = "Remaining Gas for Week:";

            // 
            // lblRemainingGasResult
            // 
            this.lblRemainingGasResult.AutoSize = true;
            this.lblRemainingGasResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRemainingGasResult.Location = new System.Drawing.Point(200, 170);
            this.lblRemainingGasResult.Name = "lblRemainingGasResult";
            this.lblRemainingGasResult.Size = new System.Drawing.Size(21, 17);
            this.lblRemainingGasResult.TabIndex = 10;
            this.lblRemainingGasResult.Text = "--";

            // 
            // VerifyCustomerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(540, 470);
            this.Controls.Add(this.pnlResults);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnVerify);
            this.Controls.Add(this.txtVinNumber);
            this.Controls.Add(this.lblVinNumber);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "VerifyCustomerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GasRight - Verify Customer";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.VerifyCustomerForm_FormClosed);
            this.Load += new System.EventHandler(this.VerifyCustomerForm_Load);
            this.pnlResults.ResumeLayout(false);
            this.pnlResults.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblVinNumber;
        private System.Windows.Forms.TextBox txtVinNumber;
        private System.Windows.Forms.Button btnVerify;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Panel pnlResults;
        private System.Windows.Forms.Label lblResultsTitle;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.Label lblCustomerNameResult;
        private System.Windows.Forms.Label lblProfession;
        private System.Windows.Forms.Label lblProfessionResult;
        private System.Windows.Forms.Label lblGasLimit;
        private System.Windows.Forms.Label lblGasLimitResult;
        private System.Windows.Forms.Label lblLastFillDate;
        private System.Windows.Forms.Label lblLastFillDateResult;
        private System.Windows.Forms.Label lblRemainingGas;
        private System.Windows.Forms.Label lblRemainingGasResult;
    }
}