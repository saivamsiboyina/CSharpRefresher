namespace LINQDemo
{
    //public static class ListExtensions
    //{
       
    //}

    static class Program
    {
        public static void GetItems<T>(this List<T> list)
        {
            foreach (T item in list) { Console.WriteLine(item); }
        }

        // LINQ operators 
        static async Task Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            // Filtering Operation and Projection
            List<int> list = new List<int>() { 1, 5, 8, 11, 12, 99 };
            Console.WriteLine($"Filtering using where");
            var items = list.Where(n => n > 6).ToList();
            GetItems(items);

            List<string> lst2 = new List<string> { "Hello", "Bye", "ESCE" };
            var items1 = lst2.Select(n => n.ToUpper()).ToList();
            Console.WriteLine($"Projection using select");
            GetItems(items1);


            //CustomLINQMethod.Run();

            // Cold Invocation - Until and unless requested will not be executed.

            IEnumerable<int> lst = Enumerable.Range(0, 10).Where(i =>
            {
                Console.WriteLine($"Filtering {i}");
                return (i % 2) == 0;
            });

            Console.WriteLine("Going ahead with processing");
            foreach (var item in lst) { Console.WriteLine(item); }


            await CustomLINQMethodAsync.Run();
        }
    }

}
