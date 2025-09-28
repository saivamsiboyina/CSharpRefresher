using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQDemo
{
    // Trying to build the negation operator for Where (Custom one)
    public static class LINQExtensions
    {
        public static IEnumerable<T> WhereNot<T> (this IEnumerable<T> source, Func<T,bool> predicate)
        {
            foreach (var item in source) 
            { 
                if(!predicate(item)) yield return item;
            }
        }

        public static IEnumerable<int> IsEven(IEnumerable<int> source) 
        {
            foreach(var item in source)
            {
                if (item % 2 == 0) yield return item;
            }
        }
    }


    internal class CustomLINQMethod
    {
        public static void Run()
        {
            List<int> items = new List<int>() { 1, 45, 55, 67, 22, 12, 33 };
            var bets = items.WhereNot(n => n % 2 != 0).ToList();
            Program.GetItems(bets);
            var bets1 = LINQExtensions.IsEven(items).ToList();
            Program.GetItems(bets1);
        }
    }
}
