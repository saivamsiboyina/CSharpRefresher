using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralRefresher
{
    // For string, I want to test if it is starting with a capital letter 
    public static class StringExtensions
    {
        public static bool StartsWithCaptial(this string name)
        {
            if (name == null) return false;
            if (char.IsUpper(name[0])) return true;
            return false;
        }

        public static bool StartsWithCaptial1(this string name) => char.IsUpper(name[0]);
    }

    // Instead of writing for each or for loop every time to iterate on the list we use this extension 

    public static class ListExtensions
    {
        // This is giving the List of Object - Not individual value
        //public static void PrintList<T>(this List<T> list) => Console.WriteLine(list);

        public static void PrintList<T>(this List<T> lst)
        {
            //foreach (var item in lst) { Console.WriteLine(item); }
            lst.ForEach(l => Console.WriteLine(l));
        }
    }

    internal class ExtensionMethodsDemo
    {
        public static void Run()
        {
            string myName = "RRahul";
            Console.WriteLine($"Compared with direct function - {myName.StartsWithCaptial()}");
            Console.WriteLine($"Compared with direct function - {myName.StartsWithCaptial1()}");

            List<int> lst = new List<int>() { 1, 2, 3, 100, 99 };
            lst.PrintList();
            List<string> lst1 = new List<string>() { "ranu", "nenranu", "bombay ki ranu" };
            lst1.PrintList();
        }
    }
}
