using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralRefresher
{
    // Constructor - Parameterized Constructor - Copy Constructor - Static Constructor - Private Constructor 

    public class Constructor1
    {
        public Constructor1() { Console.WriteLine("Here we are in Normal Constructor"); }

    }

    public class Constructor2
    {
        public string Name;
        public Constructor2(string Name) 
        { 
            this.Name = Name;   
            Console.WriteLine($"Here we go! - Parametrized one - {Name}"); 
        }
    }

    public class Constructor3
    {
        private string Name;    
        public Constructor3(Constructor2 c2)
        {
            this.Name = c2.Name;
            Console.WriteLine("Copied the value");
        }
    }

    public class Constructor33
    {
        private string Name;

        public Constructor33(string name)
        {
            Name = name;
        }

        public Constructor33(Constructor33 c33)
        {
            this.Name = c33.Name;
            Console.WriteLine("Copied the value");
        }
    }

    public class Constructor4
    {
        private static string Name;

        static Constructor4()
        {
            Name = "test";
            Console.WriteLine("Here we go, in the static constructor");
        }
    }

    public class Constructor5
    {
        private static Constructor5 c5;
        private Constructor5() { }

        public static Constructor5 GetInstance()
        {
            if (c5 == null) { c5 = new Constructor5(); }
            return c5;
        }
    }

    internal class ConstructorsDemo
    {
       public static void Run()
        {
            Constructor1 c1 = new Constructor1();
            Constructor2 c2 = new Constructor2("Van");
            //Constructor3 c3 = new Constructor3 (c2);
            Constructor33 c33 = new Constructor33("Helo");
            Constructor33 c333 = new Constructor33(c33);

            Constructor4 c4 = new Constructor4();
            //Constructor5 c5 = new Constructor5();
            Constructor5 c5 = Constructor5.GetInstance();
            Constructor5 c6 = Constructor5.GetInstance();
        }
    }
}
