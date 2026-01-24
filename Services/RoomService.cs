public class RoomService
{
    private List<Room> rooms;
    public RoomService(List<Room> rooms)
    {
        this.rooms = rooms;
    }

    public void AddRoom(Room room)
    {
        rooms.Add(room);
    }
    
}