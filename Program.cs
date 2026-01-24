public class Program
{
    public static void Main (string [] args)
    {
         Console.Title = "Hotel Reservation System";

        static void ShowMainMenu()
        {
            Console.Clear();
            Console.WriteLine("HOTEL RESERVATION SYSTEM");
            Console.WriteLine("=============================");
            Console.WriteLine("1. Manage Rooms");
            Console.WriteLine("2. Manage Guests");
            Console.WriteLine("3. Manage Bookings");
            Console.WriteLine("4. Search Available Rooms");
            Console.WriteLine("5. Exit");

            Console.Write("\nSelect option: ");
            int choice = Convert.ToInt32(Console.ReadLine());
            
            switch (choice)
            {
                
            }
        }
        
    }
        
    
}


