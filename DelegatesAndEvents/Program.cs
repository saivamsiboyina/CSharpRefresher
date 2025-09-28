namespace DelegatesAndEvents
{
    internal class Program
    {
        public class Door
        {
            public event Action OnOpen;

            public void Open()
            {
                Console.WriteLine("Door Open Trigger");
                OnOpen?.Invoke();
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            DelegatesAndEventsDemo.Run();

            Door door = new Door();

            door.OnOpen += DoorOpened;

            door.Open();
        }

        static void DoorOpened()
        {
            Console.WriteLine("Door Got Opened");
        }
    }
}
