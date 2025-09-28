using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static GeneralRefresher.StaticAndInstance;

namespace GeneralRefresher
{
    internal class StaticAndInstance
    {
        public class Student
        {
            private string Name;   // instance member 
            public static int count;  // static member 

            public Student(string Name)
            {
                this.Name = Name;
                Console.WriteLine($"Added student - {Name}");
                count++;
            }
        }

        public static void Run()
        {
            Student c1 = new Student("ramu");
            Student c2 = new Student("ramu1");
            Student c3 = new Student("ramu2");
            Student c4 = new Student("ramu22");
            Student c5 = new Student("ramu23");
            
            Console.WriteLine($"Number of students {Student.count}");
        }
    }
}
