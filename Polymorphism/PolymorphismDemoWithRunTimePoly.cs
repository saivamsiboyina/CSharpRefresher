using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    internal class PolymorphismDemoWithRunTimePoly
    {
        public class Addition
        {
            // Polymorphism - Compile time - Method Overloading 
            public int Add(int x, int y) { return x + y; }

            public int Add(int x, int y, int z) { return x + y + z; }

            public double Add(double x, double y, double z) { return x + y + z; }

        }

        public static void Run()
        {
            Addition addition = new Addition();
            Console.WriteLine(addition.Add(1,2));
            Console.WriteLine(addition.Add(1,2,3));
            Console.WriteLine(addition.Add(1.1,2.1,3.1));
        }
    }
}
