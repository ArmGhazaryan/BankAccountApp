namespace BankAccountsApp
{
    public partial class Form1 : Form
    {
        List<BankAccount> BankAccounts = new List<BankAccount>();
        public Form1()
        {
            InitializeComponent();
        }

        private void CreateAccountBTN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(OwnerTxt.Text))
            {
                MessageBox.Show("Please enter the account owner's name.");
                return;
            }

            if (IntRateNum.Value > 0)
            {
                BankAccounts.Add(new SavingsAccount(OwnerTxt.Text, IntRateNum.Value));
            }
            else
            {
                BankAccounts.Add(new BankAccount(OwnerTxt.Text));
            }

                

            RefreshGrid();
            OwnerTxt.Text = string.Empty;
            IntRateNum.Value = 0;
        }

        private void RefreshGrid()
        {
            BankAccountGrid.DataSource = null;
            BankAccountGrid.DataSource = BankAccounts;
        }

        private void DepositBTN_Click(object sender, EventArgs e)
        {
            if (BankAccountGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an account and the amount to deposit into.");
                return;
            } else if (BankAccountGrid.SelectedRows.Count == 1) {
                var selectedBankAccount = BankAccountGrid.SelectedRows[0].DataBoundItem as BankAccount;
                if (selectedBankAccount == null)
                {
                    MessageBox.Show("Selected row does not contain a BankAccount.");
                    return;
                }

                string message = selectedBankAccount.Deposit(numericUpDown1.Value);
                RefreshGrid();
                numericUpDown1.Value = 0;
                MessageBox.Show(message);
            }
        }

        private void WithdrawBTN_Click(object sender, EventArgs e)
        {
            if (BankAccountGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an account and the amount to withdraw into.");
                return;
            } else if(BankAccountGrid.SelectedRows.Count == 1) {
                var selectedBankAccount = BankAccountGrid.SelectedRows[0].DataBoundItem as BankAccount;
                if (selectedBankAccount == null)
                {
                    MessageBox.Show("Selected row does not contain a BankAccount.");
                    return;
                }

                string message = selectedBankAccount.Withdraw(numericUpDown1.Value);
                    RefreshGrid();
                    numericUpDown1.Value = 0;
                    MessageBox.Show(message);
            }
        }
    }
}
