using Hotel.Api.Dtos;
using Hotel.DAL.Data;
using Hotel.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Api.Controllers;

[ApiController]
[Route("api/rooms")]
public class RoomsController : ControllerBase
{
    private readonly AppDbContext _db;

    public RoomsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<RoomDto>>> GetAll(CancellationToken ct)
    {
        var rooms = await _db.Rooms
            .OrderBy(r => r.Floor)
            .ThenBy(r => r.Number)
            .ToListAsync(ct);

        return rooms.Select(r => r.ToDto()).ToList();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RoomDto>> GetById(int id, CancellationToken ct)
    {
        var room = await _db.Rooms.FindAsync([id], ct);
        return room is null ? NotFound() : room.ToDto();
    }

    [HttpPost]
    public async Task<ActionResult<RoomDto>> Create(SaveRoomDto dto, CancellationToken ct)
    {
        if (await _db.Rooms.AnyAsync(r => r.Number == dto.Number, ct))
        {
            return Conflict($"Номер кімнати «{dto.Number}» уже зайнятий.");
        }

        var room = new Room
        {
            RoomTypeId = dto.RoomTypeId,
            Number = dto.Number,
            Floor = dto.Floor,
            PricePerNight = dto.PricePerNight,
            Capacity = dto.Capacity
        };

        _db.Rooms.Add(room);
        await _db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room.ToDto());
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, SaveRoomDto dto, CancellationToken ct)
    {
        var room = await _db.Rooms.FindAsync([id], ct);
        if (room is null)
        {
            return NotFound();
        }

        if (await _db.Rooms.AnyAsync(r => r.Number == dto.Number && r.Id != id, ct))
        {
            return Conflict($"Номер кімнати «{dto.Number}» уже зайнятий іншим записом.");
        }

        room.RoomTypeId = dto.RoomTypeId;
        room.Number = dto.Number;
        room.Floor = dto.Floor;
        room.PricePerNight = dto.PricePerNight;
        room.Capacity = dto.Capacity;

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var room = await _db.Rooms.FindAsync([id], ct);
        if (room is null)
        {
            return NotFound();
        }

        _db.Rooms.Remove(room);
        await _db.SaveChangesAsync(ct);

        return NoContent();
    }
}
