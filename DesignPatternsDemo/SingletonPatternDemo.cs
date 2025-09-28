using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatternsDemo
{
    // Over here the need for Singleton arises because 
    // We have a bank - which has multiple branches - but as logical it needs to share on registry common one 
    // We are trying to use that class which acts as a single registry 

    // To stop inheriting we need this not be public class but sealed class
    //public class BankRegistry
    public sealed class BankRegistry
    {
        // As we are setting up in the class itself, picking an instance which will be set.
        private static BankRegistry _instance = null;

        // I can use this set in the property and all - instead we are directly using the property here 
        //private static decimal totalAmount;

        // Total amount 
        //static decimal totalAmount = 0;
        // The above is never the way to handle these
        // It is always advised to use methods for the same and while creation in the private constructor
        // It is better to have it zero rather than having it this way.
        // The reason being the private constructor will not get called (Lazy) until it is required, the fields of the class on the other end 
        // Gets intantiated, memory saving will be done if we use the other way around  

        //By defining public they even made the GetAmount method redundant as we can directly access total amount instead through another method
        public decimal TotalAmount { get; private set; }

        // Dont want this to be set from outside the class
        private BankRegistry()
        {
            Console.WriteLine("Bank registry creation invoked");
            TotalAmount = 0;
        }

        // "static" because it belongs to the class
        public static BankRegistry Instance 
        { 
            get 
            { 
                if(_instance == null)
                    _instance = new BankRegistry();

                return _instance;  
            } 
        }

        //public decimal GetAmount()
        //{
        //    return totalAmount;
        //}
        
        public void AddAmount(decimal amount)
        {
            TotalAmount += amount;
            Console.WriteLine($"Deposited amount! Total amount - {TotalAmount}");
        }
    }

    // Now the similar approach as above but in a way suited for multi threading cases
    public sealed class BankRegistryUpgraded
    {
        //private BankRegistryUpgraded _instance;
        private static readonly Lazy<BankRegistryUpgraded> _instance = new Lazy<BankRegistryUpgraded>(() =>
        {
            Console.WriteLine("Creating new bank instance");
            return new BankRegistryUpgraded();
        });

        public decimal TotalAmount { get; private set; }

        private BankRegistryUpgraded()
        {
            TotalAmount = 0;
        }

        // We can directly assign like this and the value trigger will be handled by Lazy<T>
        public static BankRegistryUpgraded Instance = _instance.Value;

        public void Deposit(decimal amount)
        {
            TotalAmount += amount;
            Console.WriteLine($"Deposited {amount}, total now {TotalAmount}");
        }
    }

    internal class SingletonPatternDemo
    {
        public static void Run()
        {
            BankRegistry b1 = BankRegistry.Instance;
            b1.AddAmount(1000);

            BankRegistry b2 = BankRegistry.Instance;
            b2.AddAmount(1999);
            b1.AddAmount(1);

            bool flag = ReferenceEquals(b1, b2);   
            Console.WriteLine($"Are the 2 objects the same - {flag}");
            //Console.WriteLine($"total amount in the bank - {b1.GetAmount()} - {b2.GetAmount()}");
            Console.WriteLine($"total amount in the bank - {b1.TotalAmount} - {b2.TotalAmount}");

        }
    }
}
