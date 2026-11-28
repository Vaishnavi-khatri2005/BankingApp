namespace BankingApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            IbName = new Label();
            txtName = new TextBox();
            IbAccount = new Label();
            txtAccount = new TextBox();
            lblAmount = new Label();
            txtAmount = new TextBox();
            btnCreate = new Button();
            btnDeposit = new Button();
            btnWithdraw = new Button();
            btnBalance = new Button();
            btnClear = new Button();
            panel1 = new Panel();
            panel2 = new Panel();
            lblBalance = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tempus Sans ITC", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Crimson;
            label1.Location = new Point(91, 9);
            label1.Name = "label1";
            label1.Size = new Size(516, 39);
            label1.TabIndex = 0;
            label1.Text = "BANKING MANAGEMENT SYSTEM";
            label1.Click += label1_Click;
            // 
            // IbName
            // 
            IbName.AutoSize = true;
            IbName.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            IbName.Location = new Point(139, 50);
            IbName.Name = "IbName";
            IbName.Size = new Size(341, 50);
            IbName.TabIndex = 1;
            IbName.Text = "CUSTOMER NAME";
            IbName.Click += label2_Click;
            // 
            // txtName
            // 
            txtName.Location = new Point(153, 103);
            txtName.Name = "txtName";
            txtName.Size = new Size(309, 27);
            txtName.TabIndex = 2;
            // 
            // IbAccount
            // 
            IbAccount.AutoSize = true;
            IbAccount.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            IbAccount.Location = new Point(139, 162);
            IbAccount.Name = "IbAccount";
            IbAccount.Size = new Size(338, 46);
            IbAccount.TabIndex = 3;
            IbAccount.Text = "ACCOUNT NUMBER";
            // 
            // txtAccount
            // 
            txtAccount.Location = new Point(153, 238);
            txtAccount.Name = "txtAccount";
            txtAccount.Size = new Size(309, 27);
            txtAccount.TabIndex = 4;
            txtAccount.TextChanged += textBox1_TextChanged;
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAmount.Location = new Point(190, 286);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(236, 46);
            lblAmount.TabIndex = 5;
            lblAmount.Text = "ENTER NAME";
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(153, 361);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(309, 27);
            txtAmount.TabIndex = 6;
            txtAmount.TextChanged += txtAmount_TextChanged;
            // 
            // btnCreate
            // 
            btnCreate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCreate.Location = new Point(780, 122);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(160, 40);
            btnCreate.TabIndex = 7;
            btnCreate.Text = "Create Account";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // btnDeposit
            // 
            btnDeposit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDeposit.Location = new Point(780, 210);
            btnDeposit.Name = "btnDeposit";
            btnDeposit.Size = new Size(160, 40);
            btnDeposit.TabIndex = 8;
            btnDeposit.Text = "Deposit";
            btnDeposit.UseVisualStyleBackColor = true;
            btnDeposit.Click += btnDeposit_Click_1;
            // 
            // btnWithdraw
            // 
            btnWithdraw.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnWithdraw.Location = new Point(780, 298);
            btnWithdraw.Name = "btnWithdraw";
            btnWithdraw.Size = new Size(160, 40);
            btnWithdraw.TabIndex = 9;
            btnWithdraw.Text = "Withdraw";
            btnWithdraw.UseVisualStyleBackColor = true;
            btnWithdraw.Click += btnWithdraw_Click;
            // 
            // btnBalance
            // 
            btnBalance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBalance.Location = new Point(780, 385);
            btnBalance.Name = "btnBalance";
            btnBalance.Size = new Size(160, 40);
            btnBalance.TabIndex = 10;
            btnBalance.Text = "Check Balance";
            btnBalance.UseVisualStyleBackColor = true;
            btnBalance.Click += btnBalance_Click;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClear.Location = new Point(780, 476);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(160, 40);
            btnClear.TabIndex = 11;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.MediumTurquoise;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(32, 11);
            panel1.Name = "panel1";
            panel1.Size = new Size(668, 65);
            panel1.TabIndex = 12;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Azure;
            panel2.Controls.Add(txtAmount);
            panel2.Controls.Add(lblAmount);
            panel2.Controls.Add(txtAccount);
            panel2.Controls.Add(IbAccount);
            panel2.Controls.Add(IbName);
            panel2.Controls.Add(txtName);
            panel2.Location = new Point(32, 160);
            panel2.Name = "panel2";
            panel2.Size = new Size(677, 435);
            panel2.TabIndex = 13;
            // 
            // lblBalance
            // 
            lblBalance.AutoSize = true;
            lblBalance.ForeColor = Color.Green;
            lblBalance.Location = new Point(247, 598);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(146, 20);
            lblBalance.TabIndex = 14;
            lblBalance.Text = "Current Balance: ₹0";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SeaShell;
            ClientSize = new Size(1018, 625);
            Controls.Add(lblBalance);
            Controls.Add(panel2);
            Controls.Add(btnClear);
            Controls.Add(btnBalance);
            Controls.Add(btnWithdraw);
            Controls.Add(btnDeposit);
            Controls.Add(btnCreate);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ForeColor = Color.Navy;
            Name = "Form1";
            Text = "Banking Management System";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label IbName;
        private TextBox txtName;
        private Label IbAccount;
        private TextBox txtAccount;
        private Label lblAmount;
        private TextBox txtAmount;
        private Button btnCreate;
        private Button btnDeposit;
        private Button btnWithdraw;
        private Button btnBalance;
        private Button btnClear;
        private Panel panel1;
        private Panel panel2;
        private Label lblBalance;
    }
}
