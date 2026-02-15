namespace BankAccountsApp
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
            label2 = new Label();
            OwnerTxt = new TextBox();
            numericUpDown1 = new NumericUpDown();
            CreateAccountBTN = new Button();
            BankAccountGrid = new DataGridView();
            DepositBTN = new Button();
            WithdrawBTN = new Button();
            IntRate = new Label();
            IntRateNum = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)BankAccountGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)IntRateNum).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(84, 24);
            label1.Name = "label1";
            label1.Size = new Size(79, 30);
            label1.TabIndex = 0;
            label1.Text = "Owner:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(84, 281);
            label2.Name = "label2";
            label2.Size = new Size(93, 30);
            label2.TabIndex = 1;
            label2.Text = "Amount:";
            // 
            // OwnerTxt
            // 
            OwnerTxt.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            OwnerTxt.Location = new Point(156, 31);
            OwnerTxt.Name = "OwnerTxt";
            OwnerTxt.Size = new Size(156, 25);
            OwnerTxt.TabIndex = 2;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numericUpDown1.Location = new Point(169, 286);
            numericUpDown1.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
            numericUpDown1.Minimum = new decimal(new int[] { 9999999, 0, 0, int.MinValue });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(143, 25);
            numericUpDown1.TabIndex = 3;
            // 
            // CreateAccountBTN
            // 
            CreateAccountBTN.BackColor = SystemColors.ActiveBorder;
            CreateAccountBTN.Location = new Point(156, 127);
            CreateAccountBTN.Name = "CreateAccountBTN";
            CreateAccountBTN.Size = new Size(157, 38);
            CreateAccountBTN.TabIndex = 4;
            CreateAccountBTN.Text = "Create Account";
            CreateAccountBTN.UseVisualStyleBackColor = false;
            CreateAccountBTN.Click += CreateAccountBTN_Click;
            // 
            // BankAccountGrid
            // 
            BankAccountGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            BankAccountGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            BankAccountGrid.Location = new Point(433, 12);
            BankAccountGrid.Name = "BankAccountGrid";
            BankAccountGrid.Size = new Size(644, 232);
            BankAccountGrid.TabIndex = 5;
            // 
            // DepositBTN
            // 
            DepositBTN.BackColor = SystemColors.ActiveBorder;
            DepositBTN.Location = new Point(433, 250);
            DepositBTN.Name = "DepositBTN";
            DepositBTN.Size = new Size(293, 61);
            DepositBTN.TabIndex = 6;
            DepositBTN.Text = "Deposit";
            DepositBTN.UseVisualStyleBackColor = false;
            DepositBTN.Click += DepositBTN_Click;
            // 
            // WithdrawBTN
            // 
            WithdrawBTN.BackColor = SystemColors.ActiveBorder;
            WithdrawBTN.Location = new Point(784, 250);
            WithdrawBTN.Name = "WithdrawBTN";
            WithdrawBTN.Size = new Size(293, 61);
            WithdrawBTN.TabIndex = 7;
            WithdrawBTN.Text = "Withdraw";
            WithdrawBTN.UseVisualStyleBackColor = false;
            WithdrawBTN.Click += WithdrawBTN_Click;
            // 
            // IntRate
            // 
            IntRate.AutoSize = true;
            IntRate.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            IntRate.Location = new Point(51, 74);
            IntRate.Name = "IntRate";
            IntRate.Size = new Size(160, 30);
            IntRate.TabIndex = 8;
            IntRate.Text = "Interest Rate(%)";
            // 
            // IntRateNum
            // 
            IntRateNum.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            IntRateNum.Location = new Point(217, 79);
            IntRateNum.Name = "IntRateNum";
            IntRateNum.Size = new Size(95, 25);
            IntRateNum.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1124, 450);
            Controls.Add(IntRateNum);
            Controls.Add(IntRate);
            Controls.Add(WithdrawBTN);
            Controls.Add(DepositBTN);
            Controls.Add(BankAccountGrid);
            Controls.Add(CreateAccountBTN);
            Controls.Add(numericUpDown1);
            Controls.Add(OwnerTxt);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)BankAccountGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)IntRateNum).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox OwnerTxt;
        private NumericUpDown numericUpDown1;
        private Button CreateAccountBTN;
        private DataGridView BankAccountGrid;
        private Button DepositBTN;
        private Button WithdrawBTN;
        private Label IntRate;
        private NumericUpDown IntRateNum;
    }
}
