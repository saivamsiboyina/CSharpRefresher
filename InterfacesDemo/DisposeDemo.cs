using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfacesDemo
{
    internal class DisposeDemo
    {
        public class MyResource() : IDisposable
        {
            public void Dispose()
            {
                // 
                Console.WriteLine("Object Disposed");
            }
        }

        public static void Run()
        {
            using (MyResource res = new MyResource())
            {
                Console.WriteLine("Enter");
            }
        }
    }
}
