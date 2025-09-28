using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralRefresher
{
    internal class PropertiesDemo
    {
        public class Bank
        {
            private decimal _value;

            //public decimal GetAmount {  get; set; }

            public decimal GetAmount 
            {  get { return _value; }
               set { _value = value; } 
            }
        }

        public static void Run()
        {
            // Can set the value and get the value with the same method
            Bank bank = new Bank();
            bank.GetAmount = 3;

            Console.WriteLine(bank.GetAmount);
        }
    }
}
