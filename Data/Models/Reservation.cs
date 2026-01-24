public class Reservation
{
    public int Id{get;set;}
    public int RoomId{get;set;}
    public string GuestId{get;set;}
    public DateTime CheckInDate{get;set;}
    public DateTime CheckOutDate{get;set;}
    public double TotalCost{get;set;}
    public string Status { get; set; } = "Confirmed";

        public void Display()
    {
        Console.WriteLine($"Booking #{Id}");
        Console.WriteLine($"  Dates: {CheckInDate:MM/dd} to {CheckOutDate:MM/dd}");
        Console.WriteLine($"  Status: {Status}");
    }
}
