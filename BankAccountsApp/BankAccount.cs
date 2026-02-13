using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountsApp
{
    public class BankAccount
    {
        public string Owner { get; set; }
        public Guid AccountNumber { get; set; }
        public decimal Balance { get; private set; }

        public BankAccount(string owner)
        {
            Owner = owner;
            AccountNumber = Guid.NewGuid();
            Balance = 0;
        }


        public string Deposit(decimal amount)
        {
            if (amount < 0)
            {
                return "Deposit amount must be positive.";
            }

            if (amount > 50000)
            {
                return "Amount Deposit money reached";
            }

            Balance += amount;
            return "Deposit completed succesfully ";
        }


        public string Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                return "Withdrawal amount must be positive.";
            }
            if (amount > Balance)
            {
                return "Insufficient funds for this withdrawal.";
            }
            Balance -= amount;
            return "Withdrawal completed succesfully ";
        }
    }
}
