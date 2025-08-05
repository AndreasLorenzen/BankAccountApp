using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountApp
{
    public class BankAccount
    {
        public string Owner { get; set; }
        public Guid AccountNumber { get; set; }
        public decimal Balance { get; protected set; }


        public BankAccount(string owner)
        {
            Owner = owner;
            AccountNumber = Guid.NewGuid();
            Balance = 0;
        }


        public virtual string Deposit (decimal amount)
        {
            if (amount <= 0)
                return $"Deposit amount must be greater than {amount}.";
            
            if (amount > 999.999m)
                return $"Deposit amount cannot exceed 999.999.";
            
            Balance += amount;
            return $"Deposit successful. New balance: {Balance:C}.";
        }

        public virtual string Withdraw(decimal amount)
        {
            if (amount <= 0)
                return $"You cannot withdraw {amount}.";

            if (amount > Balance)
                return $"You con't have enough money to withdraw.";

            Balance -= amount;
            return $"withdraw successful. New balance: {Balance:C}.";
        }
    }
}
