using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfacesDemo
{
    // Experiments on Generics - Generic Class 
    public class Store<T>
    {
        public T Content { get; set; }
    }

    // This is "Primary Constructor" syntax
    public class StoreAnotherWay<T> (T content)
    {
        public T Content { get; set; } = content;
    }

    internal class GenericsDemo
    {
        public static void Run()
        {
            //Store<int> s1 = new Store<int>(1);
            //Store<string> s2 = new Store<string>("String1");
            // The above way is not the correct way to give the object initiation 

            var s1 = new Store<int>{ Content = 42};
            var s2 = new Store<string>{ Content = "420"};

            Console.WriteLine(s1.Content);
            Console.WriteLine(s2.Content);
            //Console.WriteLine(s2.Content);

            int p1 = 0;
            int p2 = 100;
            Swap<int> (ref p1,ref p2);

            Console.WriteLine($"Updated values for P1 - {p1} and P2 is {p2}");

            string p11 = "0";
            string p22 = "100";
            Swap<string>(ref p11, ref p22);

            Console.WriteLine($"Updated values for P11 - {p11} and P22 is {p22}");

        }

        // Wanted to swap between 2 things irrespective of what they are - Generic Method
        public static void Swap<T> (ref T place1,ref T place2)
        {
            T place = place1;
            //return place1 + place2;
            place1 = place2;
            place2 = place;
        }
    }
}
