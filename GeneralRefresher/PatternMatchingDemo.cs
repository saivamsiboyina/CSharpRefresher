using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralRefresher
{
    // We try to match objects using the matching feature in C# - is

    public class Person
    {
        public string Name;
        public int Age;

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }

    internal class PatternMatchingDemo
    {
        public static void Run()
        {
            // Type patterns 
            object o1 = "hello";
            if(o1 is string t) { Console.WriteLine(t); }


            // Property Patterns 
            Person p1 = new Person("Alice",30);
            Person p2 = new Person("Alice",6);

            // Comparsion on Values
            if(p1 is { Name: "Alice", Age: > 18})
            {
                Console.WriteLine("Got the major Alice");
            }


            // Switch Patterns
            int GetMatched(string s) =>
            s switch
            {
                "Hello" => 99,
                _ => 100
            };
        }
    }
}
