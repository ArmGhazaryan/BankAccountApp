namespace BankAccountsApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            BankAccount bankAccount = new BankAccount();
            bankAccount.Owner = "Arman Ghazaryan";
            bankAccount.AccountNumber = Guid.NewGuid();
            bankAccount.Balance = 1000m;

            BankAccount bankAccount2 = new BankAccount();
            bankAccount2.Owner = "Anna Ghazaryan";
            bankAccount2.AccountNumber = Guid.NewGuid();
            bankAccount2.Balance = 12500m;


            BankAccount bankAccount3 = new BankAccount();
            bankAccount3.Owner = "Aro Ghazaryan";
            bankAccount3.AccountNumber = Guid.NewGuid();
            bankAccount3.Balance = 1500m;

            List<BankAccount> bankAccounts = new List<BankAccount>();
            bankAccounts.Add(bankAccount);
            bankAccounts.Add(bankAccount2);
            bankAccounts.Add(bankAccount3);

            BankAccountGrid.DataSource = bankAccounts;

        }
    }
}
