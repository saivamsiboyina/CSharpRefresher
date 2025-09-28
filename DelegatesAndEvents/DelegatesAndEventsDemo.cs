using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegatesAndEvents
{
    // Delegate declaration 
    public delegate void Notify(string message);
    public delegate void NotifyInt(string message, int val);

    internal class DelegatesAndEventsDemo
    {
        public static void Run()
        {
            //Notify notify - Can hold a function pointer 
            Notify notify = ShowMessage;
            // Depending on the delegate signature even when we overload the method it will be able to point
            NotifyInt notifyInt = ShowMessage;

            notify += ShowMessageDupe;

            notify("Hellow");
            notifyInt("hellooooo",1);

            // Generic Delegates
            Action<int> message = (int val) => notifyInt("From the action block", val);
            Func<int, int, int> ret = (int v1, int v2) => { return v1 * v2; };
            Predicate<string> pc = (string message) => message!=null ? true : false;

            message(2025);
            ret(2025, 2);


            // Anonymous and Lambda
            Func<int, int, int> fc = delegate(int a, int b) { return a * b; };
            Func<int, int, int> fc1 = (int a, int b) => (a * b);

        }

        static void ShowMessage(string message) 
        { 
            Console.WriteLine(message);
        }

        static void ShowMessageDupe(string message)
        {
            Console.WriteLine($"Dupe call {message}");
        }

        static void ShowMessage(string message,int val)
        {
            Console.WriteLine(message);
        }
    }
}
