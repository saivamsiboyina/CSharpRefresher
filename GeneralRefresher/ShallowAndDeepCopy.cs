using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralRefresher
{

    public class Address
    {
        public string address;
    }

    public class ShallowCopyDemo
    {
        public string Name;

        public Address address;

        public ShallowCopyDemo(string name) 
        {
            this.Name = name;
        }

        // Copy constructor
        public ShallowCopyDemo(ShallowCopyDemo d1)
        {
            this.address = d1.address;
        }
    }

    public class DeepCopyDemo
    {
        public string Name;

        public Address address;

        public DeepCopyDemo(string name)
        {
            this.Name = name;
        }

        // Copy constructor
        public DeepCopyDemo(DeepCopyDemo d1)
        {
            this.Name = d1.Name;
            //this.address = d1.address; - in ShallowCopy we give this directly leaving the reference 
            // Instead of passing the reference we are passing the new object created
            this.address = new Address()
            {
                address = d1.address.address,
            };
        }
    }

    internal class ShallowAndDeepCopy
    {
        public static void Run()
        {
            ShallowCopyDemo demo = new ShallowCopyDemo("ramu")
            {
                // Object initializer 
                address = new Address() { address = "Ranu" }
            };
            ShallowCopyDemo demo2 = new ShallowCopyDemo(demo);
            demo2.address.address = "Something";

            Console.WriteLine(demo.address.address);

            DeepCopyDemo demo11 = new DeepCopyDemo("ramu11")
            {
                // Object initializer 
                address = new Address() { address = "Ranu" }
            };
            DeepCopyDemo demo22 = new DeepCopyDemo(demo11);
            demo22.address.address = "Something";

            Console.WriteLine(demo11.address.address);


        }
    }
}
