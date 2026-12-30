namespace Hotel.DAL.Entities;

public class Room
{
    public int Id { get; set; }
    public int RoomTypeId { get; set; }
    public RoomType RoomType { get; set; } = null!;
    public string Number { get; set; } = string.Empty;
    public int Floor { get; set; }
    public decimal PricePerNight { get; set; }
    public int Capacity { get; set; }
}
