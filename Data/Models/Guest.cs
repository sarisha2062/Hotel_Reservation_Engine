using System.Runtime.InteropServices;

public class Guest
{
    public int Id{get;set;}
    public string Name{get;set;} = string.Empty;
    public string Email{get; set;} = string.Empty;
    public string Phone{get;set;} = string.Empty;
    public string Country{get;set;} = string.Empty;
    public string Address{get;set;} = string.Empty;
    public  string CitizenshipNumber{get;set;} = string.Empty; //I

    public void Display()
    {
        Console.WriteLine($"Guest: {Name}");
        Console.WriteLine($"Phone: {Phone}");
        Console.WriteLine($"Email: {Email}");
        Console.WriteLine($"Phone: {Country}");
        Console.WriteLine($"Address: {Address}");
        Console.WriteLine($"Citizenship: {CitizenshipNumber}");
    }

}