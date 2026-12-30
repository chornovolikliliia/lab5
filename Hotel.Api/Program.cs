using Hotel.DAL.Data;
using Hotel.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

namespace Hotel.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
        builder.Services.AddOpenApi();
        builder.Services.AddProblemDetails();

        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();

            if (!db.RoomTypes.Any())
            {
                var standard = new RoomType { Name = "Стандарт", Description = "Базовий номер" };
                var lux = new RoomType { Name = "Люкс", Description = "Просторий номер" };
                db.RoomTypes.AddRange(standard, lux);
                db.SaveChanges();

                db.Rooms.AddRange(
                    new Room { RoomTypeId = standard.Id, Number = "101", Floor = 1, PricePerNight = 1200m, Capacity = 2 },
                    new Room { RoomTypeId = lux.Id, Number = "204", Floor = 2, PricePerNight = 2500m, Capacity = 3 }
                );
                db.SaveChanges();
            }
        }

        app.UseExceptionHandler();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        app.UseHttpsRedirection();
        app.MapControllers();

        app.Run();
    }
}
