namespace Polymorphism
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            PolymorphismDemoWithRunTimePoly.Run();

            PolymorphismWithCompileTimePoly.Run();

            OperatorOverloadingDemo.Run();
        }
    }
}
