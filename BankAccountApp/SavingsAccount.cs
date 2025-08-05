using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountApp
{
    public class SavingsAccount : BankAccount
    {
        public decimal InterestRate { get; set; }
        public SavingsAccount(string owner, decimal interestRate) : base(owner + " (" + interestRate + "%)")
        {
            InterestRate = interestRate;
        }

        public override string Deposit(decimal amount)
        {
            if (amount <= 0)
                return $"Deposit amount must be greater than {amount}.";

            if (amount > 999.999m)
                return $"Deposit amount cannot exceed 999.999.";

            decimal InterestAmount = (InterestRate / 100) * amount;
            Balance += amount + InterestAmount;
            return $"Deposit successful. New balance: {Balance:C}.";
        }

        public override string Withdraw(decimal amount)
        {
            if (amount <= 0)
                return $"You cannot withdraw {amount}.";

            decimal fee = (InterestRate / 100) * amount;
            decimal totalAmount = amount + fee;

            if (totalAmount > Balance)
                return $"You don't have enough money to withdraw {amount:C} plus {fee:C} in fees.";

            Balance -= totalAmount;
            return $"Withdraw successful. Fee: {fee:C}. New balance: {Balance:C}.";
        }

    }
}
