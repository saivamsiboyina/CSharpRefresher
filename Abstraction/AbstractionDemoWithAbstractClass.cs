using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstraction
{
    internal static class AbstractionDemoWithAbstractClass
    {

        // Abstract class
        public abstract class BaseForFigures
        {
            public abstract double Area();

            public abstract double Perimeter();

            // This is the main difference where we can put in some details as compared to interfaces 
            public void DisplayDetails()
            {
                Console.WriteLine($"Details of Perimeter and Area - {Perimeter()} and {Area()}");
            }
        }

        public class Circle : BaseForFigures
        {
            private double radius;

            public Circle(double radius)
            {
                this.radius = radius;
            }

            public override double Area()
            {
                return radius* Math.PI* radius;
            }

            public override double Perimeter()
            {
                return 2* Math.PI* radius;
            }
        }

        public class Square : BaseForFigures
        {
            private double side;

            public Square(double side)
            {
                this.side = side;
            }

            public override double Area()
            {
                return side * side;
            }

            public override double Perimeter()
            {
                return 4*side;
            }
        }

        public static void Run()
        {
            Circle cir = new Circle(2);
            Square sqr = new Square(2);

            cir.DisplayDetails();
            sqr.DisplayDetails();
        }
    }
}
