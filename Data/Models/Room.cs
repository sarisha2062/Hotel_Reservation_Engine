public class Room
{
    public int RoomID{get;set;}
    public string RoomNumber{get;set;}
    public  RoomType Type{get; set;}
    public string RoomStatus{get;set;}

    public int Floor{get;set;}
    public int Capacity{get;set;}
    public BedType BedType{get;set;}
    public bool HasBalcony{get;set;}
    public bool IsSmokingAllowed{get;set;}

    
    public bool IsBooked {get; set;}

    public double PricePerNight{get; set;}
}