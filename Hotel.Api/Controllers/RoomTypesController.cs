using Hotel.Api.Dtos;
using Hotel.DAL.Data;
using Hotel.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Api.Controllers;

[ApiController]
[Route("api/room-types")]
public class RoomTypesController : ControllerBase
{
    private readonly AppDbContext _db;

    public RoomTypesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<RoomTypeDto>>> GetAll(CancellationToken ct)
    {
        var items = await _db.RoomTypes
            .OrderBy(rt => rt.Name)
            .ToListAsync(ct);

        return items.Select(rt => rt.ToDto()).ToList();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RoomTypeDto>> GetById(int id, CancellationToken ct)
    {
        var roomType = await _db.RoomTypes.FindAsync([id], ct);
        return roomType is null ? NotFound() : roomType.ToDto();
    }

    [HttpGet("{id:int}/rooms")]
    public async Task<ActionResult<List<RoomDto>>> GetRoomsByType(int id, CancellationToken ct)
    {
        bool exists = await _db.RoomTypes.AnyAsync(rt => rt.Id == id, ct);
        if (!exists)
        {
            return NotFound();
        }

        var rooms = await _db.Rooms
            .Where(r => r.RoomTypeId == id)
            .OrderBy(r => r.Floor)
            .ThenBy(r => r.Number)
            .ToListAsync(ct);

        return rooms.Select(r => r.ToDto()).ToList();
    }

    [HttpPost]
    public async Task<ActionResult<RoomTypeDto>> Create(SaveRoomTypeDto dto, CancellationToken ct)
    {
        if (await _db.RoomTypes.AnyAsync(rt => rt.Name == dto.Name, ct))
        {
            return Conflict($"Тип номера з назвою «{dto.Name}» уже існує.");
        }

        var roomType = new RoomType
        {
            Name = dto.Name,
            Description = dto.Description
        };

        _db.RoomTypes.Add(roomType);
        await _db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = roomType.Id }, roomType.ToDto());
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, SaveRoomTypeDto dto, CancellationToken ct)
    {
        var roomType = await _db.RoomTypes.FindAsync([id], ct);
        if (roomType is null)
        {
            return NotFound();
        }

        if (await _db.RoomTypes.AnyAsync(rt => rt.Name == dto.Name && rt.Id != id, ct))
        {
            return Conflict($"Тип номера з назвою «{dto.Name}» уже зайнятий.");
        }

        roomType.Name = dto.Name;
        roomType.Description = dto.Description;
        await _db.SaveChangesAsync(ct);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var roomType = await _db.RoomTypes.FindAsync([id], ct);
        if (roomType is null)
        {
            return NotFound();
        }

        _db.RoomTypes.Remove(roomType);
        await _db.SaveChangesAsync(ct);

        return NoContent();
    }
}
