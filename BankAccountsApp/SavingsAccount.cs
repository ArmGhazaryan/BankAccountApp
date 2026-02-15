using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountsApp
{
    internal class SavingsAccount : BankAccount
    {
        public decimal InterestRate { get; set; }

      public  SavingsAccount(string owner, decimal intrate) : base(owner + " (" + intrate + "%)")
        {
            InterestRate = intrate;
        }


        public override string Deposit(decimal amount)
        {
            if (amount < 0)
            {
                return "Deposit amount must be positive.";
            }

            if (amount > 50000)
            {
                return "Amount Deposit money reached";
            }
            decimal interestAmount = amount * (InterestRate / 100);
            Balance += interestAmount + amount;
            return "Deposit completed succesfully ";
        }
    }   
}
