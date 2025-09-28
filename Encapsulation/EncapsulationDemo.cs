using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation
{
    internal static class EncapsulationDemo
    {
        public static void Run()
        {
            BankAccount account = new BankAccount();
            Console.WriteLine("Before doing anything");
            Console.WriteLine(account.GetAmount());
            account.DepositAmount(24);
            Console.WriteLine("Post deposit of money");
            Console.WriteLine(account.GetAmount());
            account.WithDrawAmount(4);
            Console.WriteLine("Post withdraw of money");
            Console.WriteLine(account.GetAmount());
        }
        
    }

    public class BankAccount
    {
        // Amount 
        private decimal _amount;

        // Deposit Amount 
        public void DepositAmount(int deposit)
        {
            _amount += deposit;
        }

        // Withdraw Amount 
        public void WithDrawAmount(int amount) 
        {
            if (amount < _amount)
            {
                _amount -= amount;
            }
        }

        // To get the private modifier details 
        public decimal GetAmount() { return _amount; }  
    }
}
