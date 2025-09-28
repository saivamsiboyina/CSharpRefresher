using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    internal class PolymorphismWithCompileTimePoly
    {
        public class Shape()
        {
            public virtual void Draw()
            {
                Console.WriteLine("Draw please");
            }
        }

        public class Circle : Shape
        {
            public override void Draw()
            {
                Console.WriteLine("Hello there from Circle!");
            }
        }

        public class Square : Shape
        {
            public override void Draw()
            {
                Console.WriteLine("Hello there from Square!");
            }
        }

        public static void Run()
        {
            Shape sh1  = new Circle();
            Shape sh2 = new Square();

            sh1.Draw();
            sh2.Draw();
        }
    }
}
