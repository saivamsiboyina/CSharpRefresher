namespace AsynchronousDemo
{
    internal class Program
    {


        //async Task MainAsync()
        //{

        //}

        private static async Task Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Task<int> task = Task.Run(() =>
            {
                Thread.Sleep(1000);
                return 44;
            });

            async Task<int> GetNonBlocking()
            {
                Console.WriteLine($"{DateTime.Now} - entered");
                await Task.Delay(5000);
                Console.WriteLine($"{DateTime.Now} - exit");
                return 444;
            }

            // As I am doing await it blocks the thread
            //int result = await GetNonBlocking();
            //Console.WriteLine(result);
            Task<int> result = GetNonBlocking();
            Console.WriteLine("Proceed ahead as its non blocking");

            // Here it blocked 
            Console.WriteLine(task.Result);
            Console.WriteLine($"This is post waiting on the thread Time - {DateTime.Now}");

            int res = await result;
            Console.WriteLine($"Result print at - {DateTime.Now} - {res}");
        }
    }
}
