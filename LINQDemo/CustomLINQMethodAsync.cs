using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQDemo
{
    public static class LINQHelperClass
    {
        public static async IAsyncEnumerable<T> ToAsyncEnumberable<T>(this IEnumerable<T> source)
        {
            foreach(var item in source)
            {
                await Task.Yield();
                yield return item;
            }
        }
    }

    public static class LINQExtensionsAsync
    {
        public static async IAsyncEnumerable<T> WhereNotAsync<T>(this IAsyncEnumerable<T> source, Func<T, bool> predicate)
        {
            await foreach (var item in source)
            {
                if (!predicate(item)) yield return item;
            }
        }
    }

    internal class CustomLINQMethodAsync
    {
        public static async Task Run()
        {
            //IEnumerable<int> ints = Enumerable.Range(0, 100);
            // The above one directly wont work because we are trying between 2 types IEnumberable and IAsyncEnumberable
            // We can make a small helper class with the conversion - HelperClass 
            IEnumerable<int> ints = Enumerable.Range(0, 100);
            //ints.WhereNotAsync(i => i % 2 != 0);
            //var result = await ints.ToAsyncEnumberable().WhereNotAsync(i => i %2 != 0);
            // Cannot awit like the above for a stream of data

            Console.WriteLine("Entered outside for await foreach");
            await foreach(var item in ints.ToAsyncEnumberable().WhereNotAsync(i => i%2!=0))
            {
                //Console.WriteLine("Entered inside for await foreach");
                Console.WriteLine(item);
            }
        }
    }
}
