using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    internal class OperatorOverloadingDemo
    {
        // Operator overloading

        public class Complex
        {
            private int r;
            private int i;

            public Complex(int r, int i)
            {
                this.r = r;
                this.i = i;
            }

            public static Complex operator +(Complex x, Complex y) 
            {
                Complex c = new Complex(x.r + y.r, x.i + y.i);
                return (c);
            }

        }

        public static void Run()
        {
            Complex c1 =  new Complex(1, 2);
            Complex c2 = new Complex(2, 3);
            var c = c1 + c2;
            Console.WriteLine();
        }
    }
}
