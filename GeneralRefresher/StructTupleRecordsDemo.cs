using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralRefresher
{
    // Struct Record Tuple Sting stringBuilder

    // Struct cannot inherit class but can extend interface

    public interface ICatch
    {
        public void Something();
    }

    public struct Point : ICatch
    {
        public int x;
        public int y;

        public Point(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public void Something()
        {
            Console.WriteLine("Implemented the interface for the struct");
        }
    }

    public class TupleDemo
    {
        Tuple<int, int> tuple =  new (5,7); 
    }

    public record ThisRecord(string name, string subject);

    internal class StructTupleRecordsDemo
    {
        public static void Run()
        {
            Point p1 = new Point(2, 5);
            Point p2 = p1;

            p2.x = 200;
            Console.WriteLine($"P1 value and P2 value of x is {p1.x} and {p2.x}");


            var tuple = (Id: "Something", Val: "Someotherthing");
            Console.WriteLine($"Value of Id: {tuple.Id} and Val of Val : {tuple.Val}");
            tuple.Id = "Somesomesome";
            tuple.Val = "I dont know";
            Console.WriteLine($"Value of Id: {tuple.Id} and Val of Val : {tuple.Val}");


            // Usage of Records
            var l1 = new ThisRecord("Ramu", "ranu");


            // String interning
            string v1 = "hello";
            string v2 = "Hello";
            Console.WriteLine($"Both v1 and v2 are same - {Object.ReferenceEquals(v1,v2)} ");


            // String Builder usage 
            var sb = new StringBuilder();
            for(int i = 0; i < 1000; i++ )
            {
                sb.Append( v1 );
            }
            string finalVal = sb.ToString();
            Console.WriteLine(finalVal);

        }
    }

    
}
