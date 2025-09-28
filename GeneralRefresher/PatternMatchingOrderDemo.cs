namespace GeneralRefresher
{
    // We wanted to show How the order status for orders can be done using the switch pattern 
    public abstract record Order;

    public record Pending(string customerName, string trackingId) : Order;

    public record Delivered(string  customerName, string DeliveredDate) : Order;

    public record Cancelled(string  customerName, string Reason) : Order;

    internal class PatternMatchingOrderDemo
    {
        static string GetStatus(Order order) =>
         order switch
         {
             Pending pending => $"{pending.customerName} with order id {pending.trackingId} is pending",
             Delivered delivered => $"{delivered.customerName} order is delivered on {delivered.DeliveredDate}",
             Cancelled c => $"{c.customerName} cancelled the order due to {c.Reason}",
             _ => $"Invalid details"
         };

        public static void Run()
        {
  

            Order o1 = new Pending("Raju", "1223");
            Order o2 = new Delivered("Ramu", "27/09/25");
            Order o3 = new Cancelled("Raaa", "Just like that");

            Console.WriteLine(GetStatus(o1));
            Console.WriteLine(GetStatus(o2));
            Console.WriteLine(GetStatus(o3));
        }
    }
}
