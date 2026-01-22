public class Reservation
{
    public int ReservationId{get;set;}
    public int RoomId{get;set;}
    public string GuestName{get;set;}
    public string Email{get;set;}
    public int MobileNumber{get;set;}
    public DateTime CheckInDate{get;set;}
    public DateTime CheckOutDate{get;set;}
    public double TotalCost{get;set;}
}
