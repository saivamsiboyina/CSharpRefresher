using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralRefresher
{
    // Over here, trying to do the same thing- setting up Name from properties in one class and from methods in another class

    public class Person1
    {
        private string name;

        public string GetName()
        {
            return name;
        }
        public void SetName(string name)
        {
            this.name = name;
        }
    }

    public class Person2
    {
        private string name;

        public string NameDetails { get { return name; } set { name = value; } }
    }


    internal class PropertiesandMethods
    {
        public static void Run()
        {
            Person1 person1 = new Person1();    
            Person2 person2 = new Person2();
            person1.SetName("name");
            person2.NameDetails = "name2";

            Console.WriteLine(person1.GetName());
            Console.WriteLine(person2.NameDetails);
        }
    }
}
