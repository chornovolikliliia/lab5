using Hotel.DAL.Entities;

namespace Hotel.Api.Dtos;

public record RoomTypeDto(int Id, string Name, string? Description);
public record SaveRoomTypeDto(string Name, string? Description);

public record RoomDto(
    int Id,
    int RoomTypeId,
    string Number,
    int Floor,
    decimal PricePerNight,
    int Capacity);

public record SaveRoomDto(
    int RoomTypeId,
    string Number,
    int Floor,
    decimal PricePerNight,
    int Capacity);

public static class HotelMappingExtensions
{
    public static RoomTypeDto ToDto(this RoomType roomType) =>
        new(roomType.Id, roomType.Name, roomType.Description);

    public static RoomDto ToDto(this Room room) =>
        new(room.Id, room.RoomTypeId, room.Number, room.Floor, room.PricePerNight, room.Capacity);
}
