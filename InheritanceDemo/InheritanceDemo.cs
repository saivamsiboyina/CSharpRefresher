using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceDemo
{
    // Vehilce as the base structure - Start and Stop
    public class Vehicle
    {
        public void Start()
        {
            Console.WriteLine("Started..Tuk Tuk");
        }

        public void Stop() { Console.WriteLine("Stopped..Tak Tak"); }
    }

    public class Bike : Vehicle 
    {
        public void BikeRepair()
        {
            Console.WriteLine("Bike repair");
        }
    }

    public class Car : Vehicle
    {
        public void CarRepair()
        {
            Console.WriteLine("Car repair");
        }
    }

    internal class InheritanceDemo
    {
       public static     void Run()
        {
            Car c1 = new Car();
            Bike b1 = new Bike();

            c1.Start();
            b1.Start();
            c1.Stop();
            b1.Stop();
            c1.CarRepair();
            b1.BikeRepair();
        }
    }
}
