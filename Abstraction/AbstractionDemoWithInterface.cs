using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstraction
{
    internal static class AbstractionDemoWithInterface
    {
        private interface IDetailsFinder
        {
            public double Area();
            public double Perimeter();
        }

        public class Square : IDetailsFinder 
        {
            private double side;

            public Square(double side)
            {
                this.side = side;
            }

            public double Area()
            {
                return side * side;
            }

            public double Perimeter() 
            {
                return 4 * side;
            }
        
        }

        public class Circle : IDetailsFinder
        {
            private double radius;

            public Circle(double radius)
            {
                this.radius = radius;
            }

            public double Area()
            {
                return Math.PI * radius * radius;
            }

            public double Perimeter()
            {
                return 2 * Math.PI * radius;
            }

        }

        public static void Run()
        {
            // Over here we want to find Perimeter and Area of Circle and Square 
            Circle cir = new Circle(2);
            Square sqr  = new Square(2);

            double cirarea = cir.Area();
            double cirper = cir.Perimeter();

            double sqrarea = sqr.Area();
            double sqrper = sqr.Perimeter();

            Console.WriteLine($"Details for Square : {sqrarea} and {sqrper}");
            Console.WriteLine($"Details for Circle : {cirarea} and {cirper}");
            
        }
    }
}
