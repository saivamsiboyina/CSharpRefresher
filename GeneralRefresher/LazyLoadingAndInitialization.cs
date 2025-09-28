using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralRefresher
{
    public class Student
    {
        private List<string> Subjects;

        public List<string> GetSubjects
        {
            get
            {
                if(Subjects == null)
                {
                    Console.WriteLine("Nothing setup");
                    return new List<string>();
                }
                return Subjects;
            }
            set
            {
                Subjects = value;
            }
        }
    }

    internal class LazyLoadingAndInitialization
    {
        public static void Run()
        {
            Student st1 = new Student();
            Console.WriteLine($"Before setting up {st1.GetSubjects.Count}");
        }
    }
}
